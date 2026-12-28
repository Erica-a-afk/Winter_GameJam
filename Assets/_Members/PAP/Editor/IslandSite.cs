using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>만드는 중인 섬 하나. 조형물, 막는 상자, 물, 문처럼 여러 섬이 함께 쓰는 부품을 놓는다.</summary>
    public class IslandSite
    {
        public readonly IslandPlan Plan;
        public readonly Transform Root;
        public readonly List<WalkZone> Zones = new List<WalkZone>();
        private readonly System.Random random;
        private int counter;

        public IslandSite(IslandPlan plan, Transform root)
        {
            Plan = plan;
            Root = root;
            random = new System.Random(plan.Seed * 17);
            foreach (IslandPlan.Locked area in plan.LockedAreas) Zones.Add(BuildKit.Child(root, "Zone_" + area.Name, new Vector3(area.Center.x, 0f, area.Center.y)).gameObject.AddComponent<WalkZone>());
            for (int i = 0; i < Zones.Count; i++)
                if (plan.LockedAreas[i].Parent != null) BuildKit.SetFields(Zones[i], ("parent", Zone(plan.LockedAreas[i].Parent)));
        }

        public WalkZone Zone(string name) => Zones[Plan.LockedAreas.FindIndex(area => area.Name == name)];

        public string MeshName(string name) => $"{Plan.Name}_{name}_{counter++}";

        /// <summary>땅 위에 조형물을 세운다.</summary>
        public GameObject Place(string name, float x, float z, float yaw, Action<LowPolyMesh> build, float lift = 0f) =>
            BuildKit.Model(Root, name, MeshName(name), Plan.OnGround(new Vector2(x, z), lift), yaw, build);

        /// <summary>거북이와 물건을 막는 상자. 놓인 자리에는 소품이나 물건이 놓이지 않는다.</summary>
        public BoxCollider Block(GameObject owner, Vector3 center, Vector3 size, float yaw = 0f, bool isTemporary = false)
        {
            Transform holder = BuildKit.Child(owner.transform, "Block", center);
            holder.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var box = holder.gameObject.AddComponent<BoxCollider>();
            box.size = size;
            Vector3 at = Root.InverseTransformPoint(holder.position);
            Plan.Obstacles.Add(new IslandPlan.Obstacle { Center = new Vector2(at.x, at.z), Half = new Vector2(size.x, size.z) * 0.5f, Yaw = holder.eulerAngles.y, IsTemporary = isTemporary });
            return box;
        }

        /// <summary>길이 열리기 전까지 거북이만 막는 투명 벽.</summary>
        public BoxCollider TurtleBlock(Transform parent, Vector3 localCenter, Vector3 size)
        {
            var holder = new GameObject("GapBlocker") { layer = BuildKit.WallLayer };
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = localCenter;
            var box = holder.AddComponent<BoxCollider>();
            box.size = size;
            return box;
        }

        public BoxCollider Trigger(Transform parent, string name, Vector3 center, Vector3 size)
        {
            var box = BuildKit.Child(parent, name, center).gameObject.AddComponent<BoxCollider>();
            box.gameObject.layer = BuildKit.TurtleLayer;
            box.isTrigger = true;
            box.size = size;
            return box;
        }

        public ParticleSystem Dust(Transform parent, Vector3 position, float scale = 2.4f)
        {
            ParticleSystem dust = BuildKit.CreateBurst(parent, "Dust", Shade(Color.Lerp(Plan.Colors.GroundB, Plan.Colors.Path, 0.5f), 1.1f), 34, scale);
            dust.transform.localPosition = position;
            return dust;
        }

        public Cutscene Scene(Transform parent, Vector3 target, float distance, float pitch, float yaw = 0f)
        {
            Transform holder = BuildKit.Child(parent, "Cutscene", Vector3.zero);
            holder.SetPositionAndRotation(Root.position, Root.rotation);
            CinemachineCamera shot = BuildKit.CreateShot(holder, "CM Cutscene", target, distance, pitch, -1, yaw);
            var scene = holder.gameObject.AddComponent<Cutscene>();
            BuildKit.SetFields(scene, ("shot", shot));
            return scene;
        }

        /// <summary>양옆 기둥 사이에서 땅속으로 내려가는 문. 너비 방향은 x축.</summary>
        public LiftGate Gate(string name, Vector3 position, float yaw, float width, WalkZone zone, Color color, float height = 2.9f)
        {
            GameObject frame = BuildKit.Model(Root, name, MeshName(name), position, yaw, m =>
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (width * 0.5f + 0.35f);
                    for (int i = 0; i < 4; i++) m.Slab(new Vector3(x, 0.3f + i * 0.82f, 0f), new Vector3(0.78f, 0.8f, 0.9f), 0f, Shade(color, 0.86f + i % 2 * 0.12f), i + s, 0.07f, 0.03f);
                    m.Slab(new Vector3(x, 3.5f, 0f), new Vector3(0.98f, 0.3f, 1.1f), 0f, Shade(color, 1.1f), 9 + s, 0.06f);
                }
            });
            for (int s = -1; s <= 1; s += 2) Block(frame, new Vector3(s * (width * 0.5f + 0.35f), 1.6f, 0f), new Vector3(0.8f, 3.8f, 0.9f));

            GameObject door = BuildKit.Model(frame.transform, "Door", MeshName(name + "_Door"), Vector3.zero, 0f, m =>
            {
                int planks = Mathf.RoundToInt(width / 0.42f);
                for (int i = 0; i < planks; i++)
                    m.Slab(new Vector3(-width * 0.5f + (i + 0.5f) * width / planks, height * 0.5f, 0f), new Vector3(width / planks * 0.97f, height - 0.05f * (i % 3), 0.3f), 0f, Shade(Structures.Wood, 0.85f + i % 3 * 0.12f), i, 0.03f, 0.015f);
                for (int i = 0; i < 2; i++) m.Slab(new Vector3(0f, height * (0.25f + 0.5f * i), 0f), new Vector3(width, 0.22f, 0.4f), 0f, Structures.Iron, 40 + i, 0.03f, 0.01f);
            });
            Block(door, new Vector3(0f, height * 0.5f, 0f), new Vector3(width, height, 0.4f), 0f, true);

            var gate = frame.AddComponent<LiftGate>();
            BuildKit.SetFields(gate, ("door", door.transform), ("zone", zone), ("dust", Dust(frame.transform, Vector3.up * 0.2f, 1.6f)));
            return gate;
        }

        /// <summary>
        /// 한 점을 맞아 금이 간 돌벽. 맞히면 그 금을 따라 무너진다. x축 너비, y축 높이.
        /// </summary>
        public Rubble CrackedStone(Transform parent, string name, float width, float height, float thickness, Vector2 impact, Color color, int seed, float bite = 0f)
        {
            Transform holder = BuildKit.Child(parent, name, Vector3.zero);
            var fracture = new Fracture(width, height, thickness, impact, seed, bite);
            var pieces = new List<UnityEngine.Object>();
            string meshName = MeshName(name);
            for (int i = 0; i < fracture.Shards.Count; i++)
            {
                Fracture.Shard shard = fracture.Shards[i];
                int index = i;
                // 맞은 자리의 조각은 안으로 밀려 있고, 멀리 있는 조각은 거의 제자리다
                float shaken = Mathf.Clamp01(1f - Vector2.Distance(shard.Center, impact) / 2.4f);
                GameObject piece = BuildKit.Model(holder, "Piece", meshName + "_" + i, new Vector3(shard.Center.x, shard.Center.y - 0.1f, shaken * shaken * 0.16f + Range(random, -0.02f, 0.02f)), 0f, m => fracture.Build(m, index, color));
                piece.transform.localRotation = Quaternion.Euler(Range(random, -3.5f, 3.5f) * shaken, Range(random, -3.5f, 3.5f) * shaken, Range(random, -2f, 2f) * shaken);
                pieces.Add(piece.transform);
            }

            // 이미 떨어져 나와 발치에 쌓인 부스러기
            GameObject crumbs = BuildKit.Model(holder, "Crumbs", MeshName(name + "Crumbs"), Vector3.zero, 0f, m =>
            {
                for (int i = 0; i < 16; i++)
                {
                    float size = Range(random, 0.05f, 0.17f);
                    m.Rock(new Vector3(impact.x + Range(random, -1.5f, 1.5f), size * 0.4f, -thickness * 0.5f - Range(random, 0.08f, 0.8f)), new Vector3(size * 1.3f, size * 0.8f, size), Shade(color, Range(random, 0.75f, 1.05f)), i + seed, 9, i * 47f, 1);
                }
            });
            pieces.Add(crumbs.transform);

            BoxCollider blocker = Block(holder.gameObject, new Vector3(0f, height * 0.5f, 0f), new Vector3(width + 0.4f, height, thickness), 0f, true);
            return FinishRubble(holder, pieces, blocker);
        }

        public Rubble FinishRubble(Transform holder, List<UnityEngine.Object> pieces, Collider blocker)
        {
            var rubble = holder.gameObject.AddComponent<Rubble>();
            BuildKit.SetFields(rubble, ("dust", Dust(holder, Vector3.up * 0.8f)));
            BuildKit.SetArray(rubble, "pieces", pieces);
            BuildKit.SetArray(rubble, "blockers", new UnityEngine.Object[] { blocker });
            return rubble;
        }

        // ---------------------------------------------------------------- 물

        /// <summary>꺾은선을 촘촘하고 둥글게 나눈다.</summary>
        public static List<Vector2> Smoothed(Vector2[] line, float step = 0.5f)
        {
            var points = new List<Vector2>();
            for (int i = 0; i < line.Length - 1; i++)
            {
                int count = Mathf.CeilToInt(Vector2.Distance(line[i], line[i + 1]) / step);
                for (int k = 0; k < count; k++) points.Add(Vector2.Lerp(line[i], line[i + 1], k / (float)count));
            }

            points.Add(line[line.Length - 1]);
            for (int pass = 0; pass < 3; pass++)
            {
                List<Vector2> old = points.ToList();
                for (int i = 1; i < points.Count - 1; i++) points[i] = (old[i - 1] + old[i] * 2f + old[i + 1]) * 0.25f;
            }

            return points;
        }

        /// <summary>물길 표면. 바다에 이르면 폭포처럼 떨어진다.</summary>
        public GameObject Stream(Transform parent, string name, IReadOnlyList<Vector3> points, float halfWidth, Material material) =>
            Stream(parent, name, points, _ => halfWidth, material);

        public GameObject Stream(Transform parent, string name, IReadOnlyList<Vector3> points, Func<Vector3, float> halfWidth, Material material)
        {
            var mesh = new LowPolyMesh();
            mesh.Ribbon(points, points.Select(halfWidth).ToList());
            GameObject part = BuildKit.Part(parent, name, BuildKit.SaveMesh(MeshName(name), mesh.ToMesh()), material);
            BuildKit.NoShadow(part);
            return part;
        }

        public List<Vector3> AtLevel(IEnumerable<Vector2> line, float level)
        {
            var points = new List<Vector3>();
            foreach (Vector2 p in line)
            {
                float inland = Plan.Inland(p);
                if (inland < -1.2f) break;
                points.Add(new Vector3(p.x, Mathf.Lerp(-0.25f, level, Mathf.Clamp01((inland + 0.7f) / 0.8f)), p.y));
            }

            return points;
        }

        /// <summary>
        /// 물길을 따라 밀려드는 수면. 바닥 모양 그대로 덮고, UV에 가운데에서 벗어난 정도와 물길을 따라온 거리를 적어
        /// 셰이더가 물머리의 자리를 알 수 있게 한다.
        /// </summary>
        public GameObject FloodSheet(Transform parent, string name, List<Vector2> bed, Rect area, float level, Material material, Func<Vector2, bool> isInside, float bedHalfWidth = 3.3f, float startLength = 0f)
        {
            const float step = 0.36f;
            // 갈라져 나온 물길은 큰 물길의 물머리가 갈림목을 지난 뒤부터 차오른다
            var lengths = new float[bed.Count];
            lengths[0] = startLength;
            for (int i = 1; i < bed.Count; i++) lengths[i] = lengths[i - 1] + Vector2.Distance(bed[i - 1], bed[i]);

            Vector2 FlowUv(Vector2 p)
            {
                float best = float.MaxValue;
                Vector2 uv = default;
                for (int i = 0; i < bed.Count - 1; i++)
                {
                    Vector2 way = bed[i + 1] - bed[i], offset = p - bed[i];
                    float t = Mathf.Clamp01(Vector2.Dot(offset, way) / way.sqrMagnitude), distance = Vector2.Distance(offset, way * t);
                    if (distance >= best) continue;
                    best = distance;
                    uv = new Vector2(Mathf.Sign(offset.x * way.y - offset.y * way.x) * distance / bedHalfWidth, lengths[i] + way.magnitude * t);
                }

                return uv;
            }

            var mesh = new LowPolyMesh();
            for (float x = area.xMin; x < area.xMax; x += step)
            {
                for (float z = area.yMin; z < area.yMax; z += step)
                {
                    var corners = new[] { new Vector2(x, z), new Vector2(x, z + step), new Vector2(x + step, z + step), new Vector2(x + step, z) };
                    // 솟구친 물마루가 둑 위로 살짝 넘치도록 수면보다 조금 높은 땅까지 덮는다
                    if (!corners.All(isInside) || corners.All(p => Plan.Height(p) > level + 0.5f)) continue;
                    Vector3 At(Vector2 p) => new Vector3(p.x, level, p.y);
                    mesh.FlowQuad(At(corners[0]), At(corners[1]), At(corners[2]), At(corners[3]), FlowUv(corners[0]), FlowUv(corners[1]), FlowUv(corners[2]), FlowUv(corners[3]));
                }
            }

            GameObject part = BuildKit.Part(parent, name, BuildKit.SaveMesh(MeshName(name), mesh.ToMesh(true)), material);
            BuildKit.NoShadow(part);
            return part;
        }

        /// <summary>정해진 높이보다 낮은 땅을 덮는 잔잔한 수면.</summary>
        public GameObject Pool(Transform parent, string name, Rect area, float level, Material material, Func<Vector2, bool> isInside = null)
        {
            const float step = 0.5f;
            var mesh = new LowPolyMesh();
            for (float x = area.xMin; x < area.xMax; x += step)
            {
                for (float z = area.yMin; z < area.yMax; z += step)
                {
                    var corners = new[] { new Vector2(x, z), new Vector2(x, z + step), new Vector2(x + step, z + step), new Vector2(x + step, z) };
                    if (corners.All(p => Plan.Height(p) > level + 0.05f) || (isInside != null && !corners.All(isInside))) continue;
                    Vector3 At(Vector2 p) => new Vector3(p.x, level, p.y);
                    mesh.FlowQuad(At(corners[0]), At(corners[1]), At(corners[2]), At(corners[3]), corners[0] * 0.3f, corners[1] * 0.3f, corners[2] * 0.3f, corners[3] * 0.3f);
                }
            }

            GameObject part = BuildKit.Part(parent, name, BuildKit.SaveMesh(MeshName(name), mesh.ToMesh(true)), material);
            BuildKit.NoShadow(part);
            return part;
        }

        /// <summary>아치 돌다리나 널빤지 다리의 걷는 면. x축 방향.</summary>
        public void Deck(GameObject bridge, float half, float width, Func<float, float> height)
        {
            var mesh = new LowPolyMesh();
            const int steps = 14;
            for (int i = 0; i < steps; i++)
            {
                float a = Mathf.Lerp(-half - 0.25f, half + 0.25f, i / (float)steps), b = Mathf.Lerp(-half - 0.25f, half + 0.25f, (i + 1f) / steps);
                float ya = height(Mathf.Clamp(a, -half, half)), yb = height(Mathf.Clamp(b, -half, half)), z = width * 0.5f + 0.1f;
                mesh.Quad(new Vector3(a, ya, -z), new Vector3(a, ya, z), new Vector3(b, yb, z), new Vector3(b, yb, -z), Color.white);
            }

            bridge.AddComponent<MeshCollider>().sharedMesh = BuildKit.SaveMesh(MeshName(bridge.name + "_Deck"), mesh.ToMesh());
        }

        /// <summary>두 점을 잇는 다리의 높이. 양 끝 땅 중 높은 쪽에 맞춘다.</summary>
        public float BridgeBase(Vector2 a, Vector2 b) => Mathf.Max(Plan.Height(a), Plan.Height(b));
    }
}
