using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>칸 단위로 그린 레일의 노선. 지형을 평평하게 고를 때와 레일을 깔 때 함께 쓴다.</summary>
    public class RailTrack
    {
        public const float Cell = 2f;

        // 북, 동, 남, 서. RailYard의 비트 순서와 같다
        public static readonly Vector2Int[] Ways = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

        public readonly Vector2 Origin;
        public readonly Dictionary<Vector2Int, int> Links = new Dictionary<Vector2Int, int>();

        /// <summary>ends는 곧은 구간마다 시작 칸과 끝 칸, 네 개씩 적는다.</summary>
        public RailTrack(Vector2 origin, params int[] ends)
        {
            Origin = origin;
            for (int i = 0; i < ends.Length; i += 4)
            {
                Vector2Int cell = new Vector2Int(ends[i], ends[i + 1]), end = new Vector2Int(ends[i + 2], ends[i + 3]);
                var step = new Vector2Int(System.Math.Sign(end.x - cell.x), System.Math.Sign(end.y - cell.y));
                int way = System.Array.IndexOf(Ways, step);
                for (; cell != end; cell += step)
                {
                    Link(cell, way);
                    Link(cell + step, (way + 2) % 4);
                }
            }
        }

        private void Link(Vector2Int cell, int way) => Links[cell] = (Links.TryGetValue(cell, out int link) ? link : 0) | (1 << way);

        public Vector2 At(int i, int j) => Origin + new Vector2(i, j) * Cell;

        /// <summary>레일이 지나는 땅을 고르고 소품을 비운다.</summary>
        public void Flatten(IslandPlan plan)
        {
            foreach (Vector2Int cell in Links.Keys)
            {
                Vector2 at = At(cell.x, cell.y);
                plan.Flats.Add(new Vector3(at.x, at.y, 1.5f));
                plan.Bare.Add(new Vector3(at.x, at.y, 2f));
            }
        }
    }

    /// <summary>노선 하나에 침목과 쇠레일을 깔고 수레와 특별한 칸을 얹는다.</summary>
    public class RailSet
    {
        private const float RailGauge = 0.46f;
        private const float RailTop = 0.13f;

        private static readonly Color Rust = Hex("6B4436"), Tie = Hex("765640");

        public readonly RailTrack Track;
        public readonly Transform Root;
        public RailYard Yard => yard;
        public IReadOnlyList<Object> Carts => carts;
        private readonly IslandSite site;
        private readonly RailYard yard;
        private readonly List<Object> carts = new List<Object>(), stops = new List<Object>();
        private readonly Transform owner;
        private readonly System.Func<Vector2Int, float> lift;
        private readonly float ground;

        /// <summary>owner는 Finish가 까는 레일과 발판이 딸리는 곳, lift는 칸마다 땅이 높거나 낮은 정도. 비우면 섬에 딸린 평평한 레일이다. ground는 레일이 깔린 층의 높이.</summary>
        public RailSet(IslandSite site, string name, RailTrack track, Transform owner = null, System.Func<Vector2Int, float> lift = null, float ground = IslandPlans.Ground)
        {
            (this.site, Track, this.lift, this.ground) = (site, track, lift, ground);
            this.owner = owner != null ? owner : site.Root;
            Root = BuildKit.Child(site.Root, name, new Vector3(track.Origin.x, ground, track.Origin.y));
            yard = Root.gameObject.AddComponent<RailYard>();
        }

        private Vector3 Place(int i, int j) => Local(i, j) + Vector3.up * (lift == null ? 0f : lift(new Vector2Int(i, j)));

        /// <summary>이 노선 기준으로 칸 (i, j)의 자리.</summary>
        public static Vector3 Local(int i, int j) => new Vector3(i, 0f, j) * RailTrack.Cell;

        /// <summary>특별한 칸. 부품은 돌려받아서 채운다.</summary>
        public T AddStop<T>(string name, int i, int j, float yaw = 0f) where T : RailStop
        {
            Transform holder = BuildKit.Child(Root, name, Place(i, j));
            holder.localRotation = Quaternion.Euler(0f, yaw, 0f);
            return Join(holder.gameObject.AddComponent<T>(), i, j);
        }

        /// <summary>섬 쪽에 이미 있는 특별한 칸을 이 노선에 잇는다.</summary>
        public T Join<T>(T stop, int i, int j) where T : RailStop
        {
            SetCell(stop, "cell", new Vector2Int(i, j));
            BuildKit.SetFields(stop, ("yard", yard));
            stops.Add(stop);
            return stop;
        }

        /// <summary>쇠테를 두른 나무 수레. 무거운 수레는 바위를 가득 싣고 앞에 쇠부리를 달았다.</summary>
        public Cart AddCart(int i, int j, bool isHeavy = false)
        {
            var root = new GameObject(isHeavy ? "RamCart" : "MineCart");
            root.transform.SetParent(Root, false);
            root.transform.localPosition = Place(i, j);
            var box = root.AddComponent<BoxCollider>();
            box.center = Vector3.up * 0.68f;
            box.size = new Vector3(1.5f, 1.2f, 1.5f);
            var body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;

            Transform frame = BuildKit.Child(root.transform, "Frame", Vector3.zero);
            BuildKit.Model(frame, "Chassis", "Cart_Chassis", Vector3.zero, 0f, m =>
            {
                for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 0.34f, 0.42f, 0f), new Vector3(0.14f, 0.16f, 1.4f), 0f, Shade(Tie, 0.8f), 1 + s, 0.02f, 0.02f);
                for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(0f, 0.42f, s * 0.62f), new Vector3(0.9f, 0.16f, 0.16f), 0f, Structures.Iron, 5 + s, 0.02f, 0.01f);
            });
            var axles = new List<Object>();
            for (int s = -1; s <= 1; s += 2)
                axles.Add(BuildKit.Model(frame, "Axle", "Cart_Axle", new Vector3(0f, RailTop + 0.2f, s * 0.42f), 0f, m =>
                {
                    m.Tube(Vector3.left * 0.5f, Vector3.right * 0.5f, 0.045f, 0.045f, 8, Structures.Iron, Structures.Iron);
                    for (int e = -1; e <= 1; e += 2)
                    {
                        m.Tube(new Vector3(e * (RailGauge - 0.05f), 0f, 0f), new Vector3(e * (RailGauge + 0.05f), 0f, 0f), 0.2f, 0.2f, 16, Rust, Shade(Rust, 1.3f));
                        m.Tube(new Vector3(e * (RailGauge - 0.08f), 0f, 0f), new Vector3(e * (RailGauge - 0.05f), 0f, 0f), 0.25f, 0.25f, 16, Shade(Rust, 0.8f), Rust);
                        for (int k = 0; k < 4; k++) m.Blob(new Vector3(e * (RailGauge + 0.055f), Mathf.Cos(k * 1.571f) * 0.12f, Mathf.Sin(k * 1.571f) * 0.12f), Vector3.one * 0.028f, Structures.Iron, Structures.Iron, k, 0f, 1);
                    }
                }).transform);

            Transform tub = BuildKit.Child(root.transform, "Tub", Vector3.up * 0.5f);
            BuildKit.Model(tub, "Body", isHeavy ? "Cart_Ram" : "Cart_Tub", Vector3.zero, 0f, m => BuildTub(m, isHeavy));
            GameObject water = BuildKit.Model(tub, "Water", "Cart_Water", Vector3.up * 0.55f, 0f, m => m.FlowQuad(new Vector3(-0.58f, 0f, -0.58f), new Vector3(-0.58f, 0f, 0.58f), new Vector3(0.58f, 0f, 0.58f), new Vector3(0.58f, 0f, -0.58f), Vector2.zero, Vector2.up, Vector2.one, Vector2.right));
            water.GetComponent<Renderer>().sharedMaterial = BuildKit.Puddle;
            BuildKit.NoShadow(water);
            GameObject ice = BuildKit.Model(tub, "Ice", "Cart_Ice", Vector3.up * 0.5f, 0f, m =>
            {
                for (int k = 0; k < 7; k++) m.Rock(new Vector3(Mathf.Cos(k * 2.4f) * 0.13f * k * 0.45f, 0.06f + k % 3 * 0.07f, Mathf.Sin(k * 2.4f) * 0.13f * k * 0.45f), Vector3.one * (0.26f - k % 2 * 0.05f), Hex(k % 2 == 0 ? "9CCFE6" : "D7EEF6"), k + 3, 9, k * 50f, 2);
            });
            GameObject lava = BuildKit.Model(tub, "Lava", "Cart_Lava", Vector3.up * 0.52f, 0f, m => m.Blob(Vector3.zero, new Vector3(0.62f, 0.09f, 0.62f), Color.white, Color.white, 6, 0.08f, 3));
            lava.GetComponent<Renderer>().sharedMaterial = BuildKit.BowlLava;
            foreach (GameObject load in new[] { water, ice, lava }) load.SetActive(false);

            var cart = root.AddComponent<Cart>();
            BuildKit.SetFields(cart, ("yard", yard), ("frame", frame), ("tub", tub), ("water", water), ("ice", ice), ("lava", lava), ("dust", site.Dust(root.transform, Vector3.up * 0.15f, 1.1f)));
            BuildKit.SetArray(cart, "axles", axles);
            BuildKit.SetFlag(cart, "isHeavy", isHeavy);
            SetCell(cart, "start", new Vector2Int(i, j));
            carts.Add(cart);
            return cart;
        }

        private static void BuildTub(LowPolyMesh m, bool isHeavy)
        {
            const float half = 0.66f, height = 0.68f;
            for (int side = 0; side < 4; side++)
            {
                Quaternion turn = Quaternion.Euler(0f, side * 90f, 0f);
                // 널빤지 세 장을 쌓은 옆면과 모서리를 감싼 쇠띠
                for (int k = 0; k < 3; k++)
                    m.Slab(turn * new Vector3(0f, 0.13f + k * height / 3f, half + k * 0.012f), new Vector3(half * 2f, height / 3f * 0.94f, 0.09f), side * 90f, Shade(isHeavy ? Shade(Tie, 0.7f) : Tie, 0.9f + (k + side) % 3 * 0.1f), side * 4 + k, 0.02f, 0.02f);
                m.Slab(turn * new Vector3(half, 0.36f, half), new Vector3(0.17f, height + 0.08f, 0.17f), side * 90f, Structures.Iron, 30 + side, 0.02f, 0.01f);
                m.Slab(turn * new Vector3(0f, height + 0.03f, half + 0.02f), new Vector3(half * 2f + 0.16f, 0.07f, 0.14f), side * 90f, Shade(Structures.Iron, 1.15f), 40 + side, 0.02f, 0.01f);
            }

            m.Slab(Vector3.up * 0.04f, new Vector3(half * 2f, 0.08f, half * 2f), 0f, Shade(Tie, 0.6f), 50, 0.02f, 0.02f);
            if (!isHeavy) return;
            for (int i = 0; i < 9; i++)
                m.Rock(new Vector3((i % 3 - 1) * 0.38f, 0.66f + (i == 4 ? 0.22f : 0f), (i / 3 - 1) * 0.38f), new Vector3(0.32f, 0.3f, 0.3f), Shade(Hex("7C7A78"), 0.8f + i % 4 * 0.1f), 60 + i, 14, i * 40f, 2);
            for (int side = 0; side < 4; side++)
            {
                Quaternion turn = Quaternion.Euler(0f, side * 90f, 0f);
                m.Tube(turn * new Vector3(0f, 0.3f, half), turn * new Vector3(0f, 0.3f, half + 0.16f), 0.24f, 0.16f, 8, Structures.Iron, Shade(Structures.Iron, 1.4f));
            }
        }

        /// <summary>broken에 적은 칸에는 레일을 깔지 않는다. resetAt은 수레를 되돌리는 발판 자리.</summary>
        public void Finish(Vector2 resetAt, params Vector2Int[] broken) => Finish(site.Plan.OnGround(resetAt, 0.08f), broken);

        /// <summary>발판이 놓일 높이까지 정해 준다</summary>
        public void Finish(Vector3 resetAt, params Vector2Int[] broken)
        {
            LayTrack(owner == site.Root ? Root : owner, cell => !broken.Contains(cell));
            Transform plate = ResetPlate(site, owner, resetAt, out BoxCollider sensor);

            var serialized = new SerializedObject(yard);
            serialized.FindProperty("cellSize").floatValue = RailTrack.Cell;
            SerializedProperty cells = serialized.FindProperty("cells"), links = serialized.FindProperty("links"), lifts = serialized.FindProperty("lifts");
            cells.arraySize = links.arraySize = Track.Links.Count;
            lifts.arraySize = lift == null ? 0 : Track.Links.Count;
            int index = 0;
            foreach (KeyValuePair<Vector2Int, int> cell in Track.Links)
            {
                cells.GetArrayElementAtIndex(index).vector2IntValue = cell.Key;
                if (lift != null) lifts.GetArrayElementAtIndex(index).floatValue = lift(cell.Key);
                links.GetArrayElementAtIndex(index++).intValue = cell.Value;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            BuildKit.SetFields(yard, ("resetSensor", sensor), ("resetPlate", plate), ("resetBell", plate.parent.GetComponent<ResetBell>()));
            BuildKit.SetArray(yard, "carts", carts);
            BuildKit.SetArray(yard, "stops", stops);
        }

        /// <summary>고른 칸에만 침목과 레일을 깐다. 땅이 오르내리면 레일도 따라 휜다.</summary>
        public GameObject LayTrack(Transform parent, System.Func<Vector2Int, bool> isIn)
        {
            GameObject track = BuildKit.Model(parent, "Track", site.MeshName("RailTrack"), parent == Root ? Vector3.zero : Root.localPosition, 0f, m =>
            {
                foreach (KeyValuePair<Vector2Int, int> cell in Track.Links)
                    if (isIn(cell.Key)) BuildCell(m, cell.Key, cell.Value);
            });
            if (lift == null) return track;

            Mesh mesh = track.GetComponent<MeshFilter>().sharedMesh;
            Vector3[] points = mesh.vertices;
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 at = new Vector2(points[i].x, points[i].z) / RailTrack.Cell;
                Vector2Int cell = Vector2Int.RoundToInt(at);
                Vector2 rest = at - cell;
                Vector2Int next = cell + (Mathf.Abs(rest.x) > Mathf.Abs(rest.y) ? new Vector2Int((int)Mathf.Sign(rest.x), 0) : new Vector2Int(0, (int)Mathf.Sign(rest.y)));
                float here = lift(cell);
                points[i].y += Track.Links.ContainsKey(next) ? Mathf.Lerp(here, lift(next), Mathf.Max(Mathf.Abs(rest.x), Mathf.Abs(rest.y))) : here;
            }

            mesh.vertices = points;
            mesh.RecalculateBounds();
            return track;
        }

        // 종이 매달려 도는 축의 높이
        private const float BellAxis = 1.46f;
        private static readonly Color Bronze = Hex("A8823C");

        /// <summary>밟으면 퍼즐이 처음으로 돌아가는 발판과 그 뒤의 종.</summary>
        public static Transform ResetPlate(IslandSite site, Transform parent, Vector3 at, out BoxCollider sensor)
        {
            Transform holder = BuildKit.Child(parent, "ResetPlate", at);
            // 땅에 박힌 돌테에서 금빛 단추가 솟아 있고, 밟으면 돌테 속으로 들어간다
            BuildKit.Model(holder, "Collar", site.MeshName("ResetCollar"), Vector3.zero, 0f, m => m.Turned(Vector3.zero, Vector3.up, Shade(Structures.Stone, 0.8f), 8, new Vector2(1.42f, -0.2f), new Vector2(1.36f, 0.04f), new Vector2(1.28f, 0.08f), new Vector2(1.02f, 0.08f), new Vector2(1f, -0.06f)));
            Transform plate = BuildKit.Model(holder, "Plate", site.MeshName("ResetButton"), Vector3.zero, 0f, m =>
            {
                m.Turned(Vector3.zero, Vector3.up, Structures.Gold, 8, new Vector2(0.97f, -0.15f), new Vector2(0.97f, 0.12f), new Vector2(0.9f, 0.17f), new Vector2(0.72f, 0.17f));
                m.Turned(Vector3.zero, Vector3.up, Shade(Structures.StoneDark, 0.8f), 8, new Vector2(0.72f, 0.17f), new Vector2(0.7f, 0.14f), new Vector2(0f, 0.14f));
            }).transform;
            var top = plate.gameObject.AddComponent<BoxCollider>();
            (top.center, top.size) = (Vector3.zero, new Vector3(1.6f, 0.2f, 1.6f));
            sensor = site.Trigger(holder, "Sensor", Vector3.up * 0.6f, new Vector3(2f, 1.3f, 2f));
            // 발판 뒤에 매단 종. 밟으면 흔들리며 울려 판이 처음으로 돌아갔다는 것을 알린다
            GameObject frame = BuildKit.Model(holder, "BellFrame", site.MeshName("ResetBellFrame"), new Vector3(0f, 0f, 1.6f), 0f, m =>
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    m.Timber(new Vector3(s * 0.8f, -0.1f, 0f), new Vector3(s * 0.74f, 1.66f, 0f), 0.17f, 0.2f, Tie, 3 + s);
                    m.Timber(new Vector3(s * 0.75f, 1.2f, 0f), new Vector3(s * 0.44f, 1.56f, 0f), 0.1f, 0.12f, Tie, 6 + s);
                }

                m.Timber(new Vector3(-0.98f, 1.62f, 0f), new Vector3(0.98f, 1.62f, 0f), 0.19f, 0.22f, Shade(Tie, 1.12f), 9);
                m.Tube(new Vector3(0f, 1.6f, 0f), new Vector3(0f, BellAxis, 0f), 0.05f, 0.05f, 6, Structures.Iron, Structures.Iron);
            });
            Transform bell = BuildKit.Model(frame.transform, "Bell", "ResetBell", Vector3.up * BellAxis, 0f, m =>
            {
                m.Tube(Vector3.zero, Vector3.down * 0.12f, 0.055f, 0.07f, 8, Structures.Iron, Bronze);
                m.Turned(Vector3.zero, Vector3.up, Bronze, 20, new Vector2(0.31f, -0.76f), new Vector2(0.37f, -0.76f), new Vector2(0.355f, -0.68f), new Vector2(0.27f, -0.52f), new Vector2(0.225f, -0.32f), new Vector2(0.2f, -0.2f), new Vector2(0.13f, -0.11f), new Vector2(0f, -0.09f));
                m.Turned(Vector3.zero, Vector3.up, Shade(Bronze, 1.3f), 20, new Vector2(0.285f, -0.55f), new Vector2(0.3f, -0.53f), new Vector2(0.27f, -0.49f));
            }).transform;
            Transform clapper = BuildKit.Model(bell, "Clapper", "ResetBellClapper", Vector3.down * 0.2f, 0f, m =>
            {
                m.Tube(Vector3.zero, Vector3.down * 0.56f, 0.025f, 0.03f, 6, Structures.Iron, Structures.Iron);
                m.Tube(Vector3.down * 0.54f, Vector3.down * 0.68f, 0.08f, 0.06f, 8, Structures.Iron, Structures.Iron);
            }).transform;
            BuildKit.SetFields(holder.gameObject.AddComponent<ResetBell>(), ("bell", bell), ("clapper", clapper));
            site.Block(frame, Vector3.up * 0.8f, new Vector3(1.9f, 1.7f, 0.5f));
            return plate;
        }

        private void BuildCell(LowPolyMesh m, Vector2Int cell, int link)
        {
            Vector3 center = Local(cell.x, cell.y);
            var ways = new List<Vector3>();
            for (int w = 0; w < 4; w++)
                if ((link & (1 << w)) != 0) ways.Add(new Vector3(RailTrack.Ways[w].x, 0f, RailTrack.Ways[w].y));

            bool isCurve = ways.Count == 2 && Vector3.Dot(ways[0], ways[1]) > -0.5f;
            if (isCurve)
            {
                Vector3 pivot = center + ways[0] + ways[1];
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector3 last = default;
                    for (int k = 0; k <= 8; k++)
                    {
                        float a = k / 8f * Mathf.PI * 0.5f;
                        Vector3 p = pivot - (ways[1] * Mathf.Cos(a) + ways[0] * Mathf.Sin(a)) * (1f + s * RailGauge) + Vector3.up * RailTop;
                        if (k > 0) m.Tube(last, p, 0.045f, 0.045f, 6, Rust, Shade(Rust, 1.2f));
                        last = p;
                    }
                }

                for (int k = 0; k < 4; k++)
                {
                    float a = (k + 0.5f) / 4f * Mathf.PI * 0.5f;
                    Vector3 way = ways[1] * Mathf.Cos(a) + ways[0] * Mathf.Sin(a);
                    Sleeper(m, pivot - way, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg + 90f, k);
                }

                return;
            }

            foreach (Vector3 way in ways)
            {
                Vector3 side = new Vector3(way.z, 0f, -way.x);
                float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
                for (int s = -1; s <= 1; s += 2)
                    m.Slab(center + way * 0.5f + side * (s * RailGauge) + Vector3.up * (RailTop - 0.02f), new Vector3(0.07f, 0.09f, 1.02f), yaw, Shade(Rust, 1f + s * 0.06f), cell.x + cell.y * 7 + s, 0.012f, 0.006f);
                Sleeper(m, center + way * 0.25f, yaw, cell.x * 3 + cell.y);
                Sleeper(m, center + way * 0.75f, yaw, cell.x * 5 + cell.y + 1);
                Trestle(m, center + way * 0.5f, way, side);
            }

            // 선로가 끝나는 자리의 나무 버팀목
            if (ways.Count == 1 && GroundAt(center) > ground - 0.5f)
            {
                Vector3 end = center - ways[0] * 0.86f, side = new Vector3(ways[0].z, 0f, -ways[0].x);
                m.Slab(end + Vector3.up * 0.16f, new Vector3(Mathf.Abs(side.x) * 1.3f + 0.2f, 0.26f, Mathf.Abs(side.z) * 1.3f + 0.2f), 0f, Shade(Tie, 0.75f), cell.x + 90, 0.03f, 0.04f);
            }
        }

        private float GroundAt(Vector3 local) => site.Plan.Height(new Vector2(Track.Origin.x + local.x, Track.Origin.y + local.z));

        private static void Sleeper(LowPolyMesh m, Vector3 at, float yaw, int seed) =>
            m.Slab(at + Vector3.up * 0.045f, new Vector3(1.32f, 0.09f, 0.22f), yaw + (seed * 7 % 5 - 2) * 1.2f, Shade(Tie, 0.72f + Mathf.Abs(seed) % 4 * 0.09f), seed, 0.02f, 0.03f);

        // 바닥이 꺼진 데서는 나무 다리를 받친다
        private void Trestle(LowPolyMesh m, Vector3 at, Vector3 way, Vector3 side)
        {
            float drop = GroundAt(at) - ground;
            if (drop > -0.6f) return;
            for (int s = -1; s <= 1; s += 2)
            {
                m.Timber(at + side * (s * 0.5f) - way * 0.52f + Vector3.down * 0.12f, at + side * (s * 0.5f) + way * 0.52f + Vector3.down * 0.12f, 0.2f, 0.24f, Shade(Tie, 0.85f), 7 + s);
                m.Timber(at + side * (s * 0.95f) + Vector3.up * drop, at + side * (s * 0.42f) + Vector3.down * 0.2f, 0.2f, 0.2f, Shade(Tie, 0.7f), 11 + s);
            }

            m.Timber(at - side * 0.82f + Vector3.up * drop * 0.6f, at + side * 0.6f + Vector3.up * drop * 0.24f, 0.13f, 0.13f, Shade(Tie, 0.8f), 15);
        }

        private static void SetCell(Object target, string name, Vector2Int cell)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(name).vector2IntValue = cell;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
