using System.Collections;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 밀어서 받침에 앉히는 퍼즐. 선돌은 한 칸씩 밀리고, 얼음덩이와 물에 뜬 통나무는 막힐 때까지 미끄러진다.
    /// 제 짝인 받침에 멈춘 것만 내려앉고, 모두 앉으면 풀린다.
    /// </summary>
    public class StoneYard : MergePuzzle
    {
        private const float ResetTime = 0.7f;

        [SerializeField] private float cellSize;
        [Tooltip("판석이 깔린 칸. 돌은 이 칸으로만 밀린다")]
        [SerializeField, HideInInspector] private Vector2Int[] floor;
        [SerializeField, HideInInspector] private Vector2Int[] goals;
        [Tooltip("받침마다 맞는 돌의 종류")]
        [SerializeField, HideInInspector] private int[] goalKinds;
        [Tooltip("막힐 때까지 미끄러지는지")]
        [SerializeField] private bool slides;
        [SerializeField] private PushStone[] stones;
        [SerializeField] private ResetPlate reset;

        private bool isMoving;

        protected override Transform[] Pieces => stones.Select(stone => stone.transform).ToArray();

        public Vector3 PlaceOf(Vector2Int cell) => transform.TransformPoint(new Vector3(cell.x * cellSize, 0f, cell.y * cellSize));

        private void Awake()
        {
            foreach (PushStone stone in stones) stone.Prepare();
            reset.Pressed += OnReset;
        }

        protected override void OnParted()
        {
            isMoving = false;
            if (IsSolved) return;
            foreach (PushStone stone in stones) stone.Snap();
        }

        private void OnReset()
        {
            if (!isMoving && !IsSolved) StartCoroutine(ResetStones());
        }

        public void Push(PushStone stone, Vector3 way)
        {
            if (isMoving || IsSolved) return;
            Vector3 local = transform.InverseTransformDirection(way);
            Vector2Int step = Mathf.Abs(local.x) > Mathf.Abs(local.z) ? new Vector2Int((int)Mathf.Sign(local.x), 0) : new Vector2Int(0, (int)Mathf.Sign(local.z));
            Vector2Int next = stone.Cell;
            int count = 0;
            while (IsFree(next + step))
            {
                next += step;
                count++;
                if (!slides) break;
            }

            if (IsMerged && count > 0) StartCoroutine(Slide(stone, next, count));
            else stone.Nudge(way);
        }

        private bool IsFree(Vector2Int cell) => floor.Contains(cell) && stones.All(other => other.Cell != cell);

        private IEnumerator Slide(PushStone stone, Vector2Int next, int count)
        {
            isMoving = true;
            yield return stone.SlideTo(next, count).WaitForCompletion();
            int goal = System.Array.IndexOf(goals, next);
            if (goal >= 0 && goalKinds[goal] == stone.Kind) yield return stone.Settle().WaitForCompletion();
            isMoving = false;
            if (stones.All(other => other.IsSettled)) Solve();
        }

        private IEnumerator ResetStones()
        {
            isMoving = true;
            foreach (PushStone stone in stones) stone.Return();
            yield return new WaitForSeconds(ResetTime);
            isMoving = false;
        }
    }
}
