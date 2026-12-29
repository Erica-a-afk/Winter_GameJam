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

        /// <summary>starts는 해변에서 걸어서는 닿지 않는 땅의 시작 자리. 그 자리에서 이어진 구역도 함께 살핀다.</summary>
        public static void Prune(Transform root, Vector3 spawn, List<Vector3> starts, List<Vector3> points, List<int> zones)
        {
            Physics.SyncTransforms();
            HashSet<Vector2Int> reached = Flood(root, spawn);
            foreach (Vector3 start in starts) reached.UnionWith(Flood(root, start));
            var checkedZones = new HashSet<int>(starts.Select(start => zones[Enumerable.Range(0, points.Count).OrderBy(i => (points[i] - start).sqrMagnitude).First()])) { -1 };
            for (int i = points.Count - 1; i >= 0; i--)
            {
                if (!checkedZones.Contains(zones[i]) || IsNear(reached, ToCell(points[i]))) continue;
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

        // 걸어 다니는 바닥은 땅과 다리, 과녁 옆 바람 우물의 받침, 두껍거나 얇은 얼음뿐이다
        private static bool IsFloor(Collider collider) =>
            collider.name == "Terrain" || collider.name == "PinwheelBase" || collider.name.Contains("Bridge") ||
            collider.GetComponent<IceSurface>() != null || collider.GetComponent<IceTile>() != null || collider.GetComponent<ThinFloor>() != null;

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
