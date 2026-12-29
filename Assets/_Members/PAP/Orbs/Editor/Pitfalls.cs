using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 거북이가 닿는 땅에서 움푹 꺼진 틈을 찾아 투명 벽으로 둘러싼다. 벼랑 끝의 땅은 깊이 파이는 곳이 있어 빠지면 가파른 벽에 갇힌다.
    /// 바다 쪽 가장자리 벽은 빈손일 때 열리므로, 늘 막혀 있는 벽을 따로 세운다.
    /// </summary>
    public static class Pitfalls
    {
        // 살피는 간격과, 둘레를 보는 거리들
        private const float Step = 0.3f;
        private static readonly float[] Around = { 0.5f, 0.9f, 1.3f };
        // 이만큼 높은 땅이 여덟 쪽 가운데 이만큼에 있으면 빠져나오지 못하는 틈이다
        private const float Rise = 0.4f;
        private const int Ways = 8, Shut = 6;
        // 바닥에서 벽까지의 거리와, 벽이 바닥 아래로, 가장 높은 둘레 위로 뻗는 길이
        private const float Radius = 0.6f, WallDrop = 1f, WallRise = 2f;
        private const float SkyHeight = 40f, SocketRoom = 1.5f, Lowest = 1f;

        /// <summary>틈마다 둘러싼 벽. 틈이 없으면 null.</summary>
        public static Mesh BuildWalls(IslandPlan plan, Collider terrain)
        {
            Physics.SyncTransforms();
            Rect area = plan.Bounds;
            var pits = new List<Vector3>();
            var tops = new List<float>();
            for (float x = area.xMin; x < area.xMax; x += Step)
                for (float z = area.yMin; z < area.yMax; z += Step)
                {
                    var at = new Vector2(x, z);
                    if (plan.SocketInside(at) > -SocketRoom || plan.InWaterway(at) || plan.InRamp(at)) continue;
                    if (!IsPit(at, out float low, out float top) || !IsNearWay(at)) continue;
                    pits.Add(new Vector3(x, low, z));
                    tops.Add(top);
                }

            if (pits.Count == 0) return null;
            Debug.Log($"{plan.Name} 막은 틈 {pits.Count}: " + string.Join(" ", pits.Select(pit => $"({pit.x:0.0}, {pit.y:0.0}, {pit.z:0.0})")));
            var mesh = new LowPolyMesh();
            foreach ((Vector3 pit, float top) in pits.Zip(tops, (pit, top) => (pit, top)))
                for (int i = 0; i < Ways; i++)
                {
                    Vector2 from = Way(i) * Radius, to = Way(i + 1) * Radius;
                    Vector3 a = pit + new Vector3(from.x, -WallDrop, from.y), b = pit + new Vector3(to.x, -WallDrop, to.y), up = Vector3.up * (top - pit.y + WallDrop + WallRise);
                    mesh.Quad(a, b, b + up, a + up, Color.white);
                    mesh.Quad(a, a + up, b + up, b, Color.white);
                }

            return mesh.ToMesh();

            bool IsNearWay(Vector2 at) => Enumerable.Range(0, Ways).Any(i => Around.Any(reach => plan.Walkable(at + Way(i) * reach) > 0f));

            bool IsPit(Vector2 at, out float low, out float top)
            {
                top = 0f;
                if (!Ground(at, out low) || low < Lowest) return false;
                int walls = 0;
                for (int i = 0; i < Ways; i++)
                {
                    float highest = 0f;
                    foreach (float reach in Around)
                        if (Ground(at + Way(i) * reach, out float high)) highest = Mathf.Max(highest, high);
                    if (highest - low > Rise) walls++;
                    top = Mathf.Max(top, highest);
                }

                return walls >= Shut;
            }

            bool Ground(Vector2 at, out float height)
            {
                Vector3 origin = terrain.transform.position;
                bool isHit = terrain.Raycast(new Ray(new Vector3(at.x + origin.x, SkyHeight, at.y + origin.z), Vector3.down), out RaycastHit hit, SkyHeight * 2f);
                height = isHit ? hit.point.y : 0f;
                return isHit;
            }
        }

        private static Vector2 Way(int i)
        {
            float angle = i * Mathf.PI * 2f / Ways;
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }
    }
}
