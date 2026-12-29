using System.Collections;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 얼음 구슬의 퍼즐. 얼음에 올라서면 바위나 눈에 닿을 때까지 곧게 미끄러진다.
    /// 막혀서 멈추면 다시 방향을 고르고, 눈을 밟으면 평소처럼 걷는다. 목표 칸에 멈추면 풀린다.
    /// </summary>
    public class SlideField : MergePuzzle
    {
        private const float TimePerCell = 0.13f;
        private const float LeastTime = 0.2f;
        private const float WishPower = 0.5f;
        private const float PressDepth = 0.1f;
        private const float PressTime = 0.3f;

        [SerializeField] private float cellSize;
        [Tooltip("미끄러지는 칸")]
        [SerializeField, HideInInspector] private Vector2Int[] ice;
        [Tooltip("멈춰 서는 눈 칸. 판 바깥에서 들어오는 자리도 여기에 든다")]
        [SerializeField, HideInInspector] private Vector2Int[] snow;
        [SerializeField] private Vector2Int goal;
        [SerializeField] private Transform goalPlate;
        [Tooltip("판 전체를 덮는 감지 상자")]
        [SerializeField] private BoxCollider area;

        private bool isSliding;

        protected override void Recall(int[] note)
        {
            if (IsSolved) goalPlate.localPosition += Vector3.down * (PressDepth + goalPlate.localPosition.y);
        }

        protected override Transform[] Pieces => new Transform[0];

        public Vector3 PlaceOf(Vector2Int cell) => transform.TransformPoint(new Vector3(cell.x * cellSize, 0f, cell.y * cellSize));

        protected override void OnParted() => isSliding = false;

        private void Update()
        {
            if (!IsMerged || isSliding || IsSolved) return;
            Turtle turtle = FindTurtle(area);
            if (turtle == null) return;
            Vector3 local = transform.InverseTransformPoint(turtle.transform.position) / cellSize;
            var cell = new Vector2Int(Mathf.RoundToInt(local.x), Mathf.RoundToInt(local.z));
            if (ice.Contains(cell)) StartCoroutine(Glide(turtle, cell));
        }

        private IEnumerator Glide(Turtle turtle, Vector2Int cell)
        {
            isSliding = true;
            Vector2Int step = ToStep(turtle.MoveWish != Vector3.zero ? turtle.MoveWish : turtle.transform.forward);
            while (true)
            {
                Vector2Int end = Trace(cell, step);
                float time = Mathf.Max(LeastTime, Mathf.Abs(end.x - cell.x + end.y - cell.y) * TimePerCell);
                yield return turtle.Slide(OnGround(turtle, end), time);
                cell = end;
                if (!ice.Contains(cell)) break;

                // 막혀 선 자리에서 나아갈 수 있는 방향을 누를 때까지 기다린다
                while (true)
                {
                    yield return null;
                    if (turtle.MoveWish.magnitude < WishPower) continue;
                    step = ToStep(turtle.MoveWish);
                    if (Trace(cell, step) != cell) break;
                }
            }

            isSliding = false;
            turtle.SetControl(true);
            if (cell != goal) yield break;
            SoundPlayer.Play(Sound.PlateDown, goalPlate.position);
            goalPlate.DOLocalMoveY(-PressDepth, PressTime).SetLink(gameObject);
            Solve();
        }

        private Vector3 OnGround(Turtle turtle, Vector2Int cell)
        {
            Vector3 place = PlaceOf(cell);
            place.y = turtle.transform.position.y;
            return place;
        }

        private Vector2Int ToStep(Vector3 way)
        {
            Vector3 local = transform.InverseTransformDirection(way);
            return Mathf.Abs(local.x) > Mathf.Abs(local.z) ? new Vector2Int((int)Mathf.Sign(local.x), 0) : new Vector2Int(0, (int)Mathf.Sign(local.z));
        }

        private Vector2Int Trace(Vector2Int cell, Vector2Int step)
        {
            while (true)
            {
                Vector2Int next = cell + step;
                if (snow.Contains(next)) return next;
                if (!ice.Contains(next)) return cell;
                cell = next;
            }
        }
    }
}
