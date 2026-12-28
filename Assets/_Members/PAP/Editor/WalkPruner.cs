using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PAP.EditorTools
{
    /// <summary>
    /// 처음부터 열린 땅의 자리 중 거북이가 실제로 걸어갈 수 없는 곳을 뺀다.
    /// 항아리는 이 자리들로 튀어나오므로, 조형물 뒤에 갇힌 자리가 섞이면 되찾을 수 없게 된다.
    /// </summary>
    public static class WalkPruner
    {
        private const float Cell = 0.35f;
        private const float MaxStep = 0.45f;
        private const float BodyRadius = 0.36f;
        private const float ProbeHeight = 14f;

        private static readonly RaycastHit[] Hits = new RaycastHit[48];
        private static readonly Collider[] Touches = new Collider[48];
        private static readonly Vector2Int[] Sides = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };

        public static void Prune(Transform root, Vector3 spawn, List<Vector3> points, List<int> zones)
        {
            Physics.SyncTransforms();
            HashSet<Vector2Int> reached = Flood(root, spawn);
            for (int i = points.Count - 1; i >= 0; i--)
            {
                if (zones[i] >= 0 || IsNear(reached, ToCell(points[i]))) continue;
                points.RemoveAt(i);
                zones.RemoveAt(i);
            }
        }

        private static HashSet<Vector2Int> Flood(Transform root, Vector3 spawn)
        {
            Vector2Int start = ToCell(spawn);
            var heights = new Dictionary<Vector2Int, float> { [start] = spawn.y };
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                Vector2Int from = queue.Dequeue();
                foreach (Vector2Int side in Sides)
                {
                    Vector2Int cell = from + side;
                    if (heights.ContainsKey(cell)) continue;
                    var ground = new Vector3(cell.x * Cell, 0f, cell.y * Cell);
                    ground.y = GetGround(root, ground);
                    if (ground.y < 0f || ground.y - heights[from] > MaxStep || IsBlocked(root, ground)) continue;
                    heights[cell] = ground.y;
                    queue.Enqueue(cell);
                }
            }

            return new HashSet<Vector2Int>(heights.Keys);
        }

        private static float GetGround(Transform root, Vector3 at)
        {
            int count = Physics.RaycastNonAlloc(new Vector3(at.x, ProbeHeight, at.z), Vector3.down, Hits, ProbeHeight + 4f, ~(1 << BuildKit.WallLayer), QueryTriggerInteraction.Ignore);
            float height = -1f;
            for (int i = 0; i < count; i++)
                if (Hits[i].transform.IsChildOf(root) && IsFloor(Hits[i].collider)) height = Mathf.Max(height, Hits[i].point.y);
            return height;
        }

        private static bool IsBlocked(Transform root, Vector3 ground)
        {
            int count = Physics.OverlapCapsuleNonAlloc(ground + Vector3.up * 0.55f, ground + Vector3.up * 0.9f, BodyRadius, Touches, ~(1 << BuildKit.TurtleLayer), QueryTriggerInteraction.Ignore);
            return Touches.Take(count).Any(touch => touch.transform.IsChildOf(root) && !IsFloor(touch));
        }

        // 걸어 다니는 바닥은 땅과 다리, 바람개비 받침, 언 호수뿐이다
        private static bool IsFloor(Collider collider) =>
            collider.name == "Terrain" || collider.name == "PinwheelBase" || collider.name.Contains("Bridge") || collider.GetComponent<IceSurface>() != null;

        private static bool IsNear(HashSet<Vector2Int> cells, Vector2Int at)
        {
            for (int x = -1; x <= 1; x++)
                for (int z = -1; z <= 1; z++)
                    if (cells.Contains(at + new Vector2Int(x, z))) return true;
            return false;
        }

        private static Vector2Int ToCell(Vector3 point) => new Vector2Int(Mathf.RoundToInt(point.x / Cell), Mathf.RoundToInt(point.z / Cell));
    }
}
