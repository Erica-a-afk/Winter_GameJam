using System.Collections;
using System.Linq;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 화산 구슬의 퍼즐. 용암판을 모두 한 번씩만 밟고 건너편에 닿으면 풀린다.
    /// 갈 곳이 없어지거나 판을 남기고 닿으면 처음 자리로 폴짝 돌아온다.
    /// </summary>
    public class LavaField : MergePuzzle
    {
        // 판과 판 사이에서 왔다 갔다 하지 않게, 옆 칸으로 이만큼 들어서야 옮긴 것으로 친다
        private const float Edge = 0.58f;
        private const float StuckPause = 0.7f;
        private const float ShowPause = 0.8f;

        private static readonly Vector2Int[] Ways = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

        [SerializeField] private float cellSize;
        [SerializeField] private LavaSlab[] slabs;
        [Tooltip("단단한 바위로 된 처음 칸과 건너편 칸")]
        [SerializeField] private Vector2Int startCell;
        [SerializeField] private Vector2Int goalCell;
        [SerializeField] private BoxCollider area;

        private LavaSlab current;
        private Turtle walker;
        private bool isReturning;

        protected override Transform[] Pieces => new Transform[0];

        public Vector3 PlaceOf(Vector2Int cell) => transform.TransformPoint(new Vector3(cell.x * cellSize, 0f, cell.y * cellSize));

        protected override void OnParted()
        {
            current = null;
            isReturning = false;
            foreach (LavaSlab slab in slabs) slab.Snap();
        }

        private void FixedUpdate()
        {
            if (!IsMerged || isReturning || IsSolved) return;
            Turtle turtle = FindTurtle(area);
            if (turtle == null)
            {
                if (current != null) Leave(startCell);
                return;
            }

            walker = turtle;
            Vector3 local = transform.InverseTransformPoint(turtle.transform.position) / cellSize;
            if (current != null && Mathf.Abs(local.x - current.Cell.x) < Edge && Mathf.Abs(local.z - current.Cell.y) < Edge) return;
            var cell = new Vector2Int(Mathf.RoundToInt(local.x), Mathf.RoundToInt(local.z));
            LavaSlab next = slabs.FirstOrDefault(slab => slab.Cell == cell && !slab.IsGone);
            if (next == current) return;
            if (next == null)
            {
                Leave(cell);
                return;
            }

            if (current != null) current.Sink();
            current = next;
            current.Step();
            bool canGo = Ways.Any(way => slabs.Any(slab => slab.Cell == cell + way && !slab.IsGone) || cell + way == goalCell);
            if (!canGo) StartCoroutine(GoBack(false));
        }

        // 판에서 내려섰다. 건너편이면 다 밟았는지 보고, 처음 쪽으로 물러난 것이면 판을 되돌린다
        private void Leave(Vector2Int cell)
        {
            if (current == null) return;
            if (cell != goalCell)
            {
                current = null;
                foreach (LavaSlab slab in slabs) slab.Rise();
                return;
            }

            current.Sink();
            current = null;
            if (slabs.All(slab => slab.IsGone))
            {
                Solve();
                foreach (LavaSlab slab in slabs) slab.Rise();
            }
            else StartCoroutine(GoBack(true));
        }

        private IEnumerator GoBack(bool showsLeft)
        {
            isReturning = true;
            walker.SetControl(false);
            if (showsLeft)
                foreach (LavaSlab slab in slabs.Where(slab => !slab.IsGone)) slab.Shake();
            yield return new WaitForSeconds(showsLeft ? ShowPause : StuckPause);
            Vector3 place = PlaceOf(startCell);
            place.y = walker.transform.position.y;
            yield return walker.HopTo(place);
            current = null;
            foreach (LavaSlab slab in slabs) slab.Rise();
            walker.SetControl(true);
            isReturning = false;
        }
    }
}
