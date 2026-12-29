using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 칸으로 나뉜 레일 한 벌. 민 수레는 레일이 끝나거나 다른 수레에 막힐 때까지 쭉 굴러간다.
    /// 갈 데가 하나뿐인 굽은 칸에서는 레일을 따라 돌고, 끊긴 곳이나 막힌 벽에서는 RailStop이 일을 정한다.
    /// </summary>
    public class RailYard : CartYard
    {
        // 북, 동, 남, 서. links의 비트 순서와 같다
        private static readonly Vector2Int[] Ways = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
        private const int MaxSteps = 60;
        private const float PressDepth = 0.14f;
        private const float PressTime = 0.18f;

        [SerializeField] private float cellSize;
        [SerializeField, HideInInspector] private Vector2Int[] cells;
        [Tooltip("칸마다 이어진 방향. 북 1, 동 2, 남 4, 서 8")]
        [SerializeField, HideInInspector] private int[] links;
        [Tooltip("칸마다 땅이 높거나 낮은 정도. 평평한 레일이면 비워 둔다")]
        [SerializeField, HideInInspector] private float[] lifts;
        [SerializeField] private Cart[] carts;
        [SerializeField] private RailStop[] stops;
        [Tooltip("밟으면 남은 수레가 모두 처음 자리로 돌아가는 발판")]
        [SerializeField] private BoxCollider resetSensor;
        [SerializeField] private Transform resetPlate;
        [SerializeField] private ResetBell resetBell;

        private readonly Dictionary<Vector2Int, int> map = new Dictionary<Vector2Int, int>();
        private readonly Dictionary<Vector2Int, float> heights = new Dictionary<Vector2Int, float>();
        private bool isMoving;
        private bool isResetPressed;

        private void Awake()
        {
            for (int i = 0; i < cells.Length; i++) map[cells[i]] = links[i];
            for (int i = 0; i < lifts.Length; i++) heights[cells[i]] = lifts[i];
        }

        // 구슬을 빼서 레일이 통째로 사라지면 남은 수레는 처음 자리로 돌아간다
        private void OnDisable()
        {
            isMoving = false;
            foreach (Cart cart in carts)
                if (cart != null) cart.Snap(PlaceOf(cart.Start));
        }

        private void FixedUpdate()
        {
            bool pressed = PressurePlate.HasTurtle(resetSensor);
            if (pressed == isResetPressed) return;
            isResetPressed = pressed;
            resetPlate.DOKill();
            resetPlate.DOLocalMoveY(pressed ? -PressDepth : 0f, PressTime).SetLink(gameObject);
            if (!pressed || isMoving) return;
            resetBell.Ring();
            StartCoroutine(ResetCarts());
        }

        public Vector3 PlaceOf(Vector2Int cell) => transform.TransformPoint(new Vector3(cell.x * cellSize, heights.TryGetValue(cell, out float height) ? height : 0f, cell.y * cellSize));

        /// <summary>월드 방향 way에 가장 가까운 레일 방향으로 수레를 민다.</summary>
        public override void Push(Cart cart, Vector3 way)
        {
            // 구슬이 없어 레일이 끊긴 동안에는 꿈쩍도 하지 않는다
            if (isMoving || !isActiveAndEnabled) return;
            Vector3 local = transform.InverseTransformDirection(way);
            Vector2Int step = Mathf.Abs(local.x) > Mathf.Abs(local.z) ? new Vector2Int((int)Mathf.Sign(local.x), 0) : new Vector2Int(0, (int)Mathf.Sign(local.z));
            StartCoroutine(Roll(cart, step));
        }

        private Vector3 DirectionOf(Vector2Int step) => transform.TransformDirection(new Vector3(step.x, 0f, step.y));

        private IEnumerator Roll(Cart cart, Vector2Int step)
        {
            isMoving = true;
            Vector2Int home = cart.Cell;
            while (true)
            {
                List<Vector2Int> path = Trace(cart, ref step, out RailStop stop);
                if (path.Count > 0)
                {
                    yield return cart.Ride(path.Select(PlaceOf).ToArray(), path.Count * cellSize);
                    cart.Cell = path[path.Count - 1];
                }

                Vector3 way = DirectionOf(step);
                if (stop == null)
                {
                    // 레일이 없는 쪽으로 밀어도 덜컹해서 안 된다는 것이 보인다
                    cart.Bump(way);
                    break;
                }

                yield return stop.Meet(cart, way, path.Count);
                if (stop.Outcome == RailOutcome.Continue) continue;
                if (stop.Outcome == RailOutcome.Bounce && cart.Cell != home)
                {
                    // 들이받은 반동으로 온 길을 그대로 되돌아간다
                    path.Reverse();
                    List<Vector2Int> back = path.Skip(1).Append(home).ToList();
                    yield return cart.Ride(back.Select(PlaceOf).ToArray(), back.Count * cellSize);
                    cart.Cell = home;
                }
                else if (stop.Outcome == RailOutcome.Lost) yield return cart.Return(PlaceOf(cart.Start));
                else if (stop.Outcome == RailOutcome.Used)
                {
                    carts = carts.Where(other => other != cart).ToArray();
                    cart.gameObject.SetActive(false);
                }

                break;
            }

            isMoving = false;
        }

        private List<Vector2Int> Trace(Cart cart, ref Vector2Int step, out RailStop stop)
        {
            var path = new List<Vector2Int>();
            Vector2Int cell = cart.Cell;
            stop = null;
            for (int i = 0; i < MaxSteps; i++)
            {
                if (!IsLinked(cell, step))
                {
                    // 굴러 들어온 굽은 칸이면 레일을 따라 돈다. 서 있던 칸에서는 돌지 않는다
                    if (path.Count == 0 || !TryTurn(cell, ref step)) break;
                }

                Vector2Int next = cell + step;
                if (carts.Any(other => other != cart && other.Cell == next)) break;

                stop = stops.FirstOrDefault(candidate => !candidate.IsPassed && candidate.Cell == next);
                if (stop != null) break;
                path.Add(next);
                cell = next;
            }

            return path;
        }

        private bool IsLinked(Vector2Int cell, Vector2Int step) => map.TryGetValue(cell, out int link) && (link & (1 << System.Array.IndexOf(Ways, step))) != 0;

        private bool TryTurn(Vector2Int cell, ref Vector2Int step)
        {
            foreach (Vector2Int way in Ways)
            {
                if (way.x * step.x + way.y * step.y != 0 || !IsLinked(cell, way)) continue;
                // 갈림길에서는 저절로 꺾이지 않는다
                if (IsLinked(cell, -way)) return false;
                step = way;
                return true;
            }

            return false;
        }

        private IEnumerator ResetCarts()
        {
            isMoving = true;
            foreach (Cart cart in carts)
                if (cart.Cell != cart.Start) yield return cart.Return(PlaceOf(cart.Start));
            isMoving = false;
        }
    }
}
