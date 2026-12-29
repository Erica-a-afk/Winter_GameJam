using System.Collections;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>평야 구슬의 퍼즐. 선돌은 판석 위로만 밀리고, 모든 받침에 돌이 앉으면 풀린다.</summary>
    public class StoneYard : MergePuzzle
    {
        private const float ResetTime = 0.7f;

        [SerializeField] private float cellSize;
        [Tooltip("판석이 깔린 칸. 돌은 이 칸으로만 밀린다")]
        [SerializeField, HideInInspector] private Vector2Int[] floor;
        [SerializeField, HideInInspector] private Vector2Int[] goals;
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
            Vector2Int next = stone.Cell + step;
            if (IsMerged && floor.Contains(next) && stones.All(other => other.Cell != next)) StartCoroutine(Slide(stone, next));
            else stone.Nudge(way);
        }

        private IEnumerator Slide(PushStone stone, Vector2Int next)
        {
            isMoving = true;
            yield return stone.SlideTo(next).WaitForCompletion();
            if (goals.Contains(next)) yield return stone.Settle().WaitForCompletion();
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
