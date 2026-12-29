using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>칸으로 나뉜 판. 그 위의 돌과 물길 칸은 밀리면 여기에 알린다.</summary>
    public abstract class GridYard : MergePuzzle
    {
        [SerializeField] private float cellSize;

        public Vector3 PlaceOf(Vector2Int cell) => transform.TransformPoint(new Vector3(cell.x * cellSize, 0f, cell.y * cellSize));

        /// <summary>월드 방향 way 쪽으로 돌을 민다.</summary>
        public virtual void Push(PushStone stone, Vector3 way) { }

        /// <summary>물길 칸을 한 번 돌린다.</summary>
        public virtual void Turn(ChannelTile tile) { }

        protected Vector2Int ToStep(Vector3 way)
        {
            Vector3 local = transform.InverseTransformDirection(way);
            return Mathf.Abs(local.x) > Mathf.Abs(local.z) ? new Vector2Int((int)Mathf.Sign(local.x), 0) : new Vector2Int(0, (int)Mathf.Sign(local.z));
        }
    }
}
