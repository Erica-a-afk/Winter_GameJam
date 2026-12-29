using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEditor;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬의 잘린 자리에 솟는 구슬 속 세계. 섬마다 구슬마다 퍼즐이 다르다.
    /// 땅은 가장자리로 갈수록 섬의 땅과 색과 높이가 같아져 이음매가 보이지 않는다.
    /// </summary>
    public partial class OrbWorlds
    {
        private const float Step = 0.42f;
        // 잘린 자리보다 이만큼 넓게 덮어 끊긴 벼랑을 감춘다
        private const float Overlap = 3.2f;
        private const float BoardLift = 0.07f;

        public readonly Transform Root;
        public float Radius => radius;
        /// <summary>펼쳐진 땅의 한가운데. 구슬에 담을 때 기준이 된다</summary>
        public Vector3 Center => Root.TransformPoint(new Vector3(center.x, PlainIsle.Ground, center.y));
        private readonly IslandSite site;
        private readonly Vector2 center;
        private readonly float radius;
        private readonly Func<Vector2, float> relief; // 잘린 자리 가운데 기준
        private readonly System.Random random;

        private OrbWorlds(IslandSite site, string name, int seed, Func<Vector2, float> relief)
        {
            Vector3 hole = site.Plan.Hole;
            (this.site, center, radius, this.relief) = (site, new Vector2(hole.x, hole.y), hole.z + Overlap, relief);
            random = new System.Random(seed);
            Root = BuildKit.Child(site.Root, name, Vector3.zero);
        }

        // 가장자리에서 0, 안쪽에서 1. 둘레는 구불구불하다
        private float Weight(Vector2 p)
        {
            float angle = Mathf.Atan2(p.y, p.x);
            float edge = radius + Mathf.Sin(angle * 3f + 1f) * 0.7f + Mathf.Sin(angle * 7f) * 0.35f + (Mathf.PerlinNoise(p.x * 0.6f + 30f, p.y * 0.6f) - 0.5f) * 2.2f;
            return Mathf.Clamp01((edge - p.magnitude) / 2.4f);
        }

        private float Height(Vector2 p)
        {
            float weight = Weight(p), soft = weight * weight * (3f - 2f * weight);
            return site.Plan.Height(center + p) + (weight > 0f ? 0.03f + soft * Mathf.Max(0.04f, 0.2f + relief(p)) : -0.3f);
        }

        private Vector3 On(Vector2 p, float lift = 0f) => new Vector3(center.x + p.x, Height(p) + lift, center.y + p.y);

        private void BuildGround(Func<Vector2, Color> tone, float sand)
        {
            int count = Mathf.CeilToInt((radius + 3f) * 2f / Step);
            var points = new Vector3[count + 1, count + 1];
            for (int x = 0; x <= count; x++)
                for (int z = 0; z <= count; z++) points[x, z] = On(V(x - count * 0.5f, z - count * 0.5f) * Step);
            var mesh = new LowPolyMesh();
            for (int x = 0; x < count; x++)
                for (int z = 0; z < count; z++)
                {
                    Face(x, z, x, z + 1, x + 1, z + 1);
                    Face(x, z, x + 1, z + 1, x + 1, z);
                }

            GameObject ground = BuildKit.Part(Root, "Ground", BuildKit.SaveMesh(site.MeshName(Root.name + "_Ground"), mesh.ToMesh(true)), site.Plan.Theme == "Island_Desert" ? BuildKit.Ground("Orb_Ground_Desert", Surface.Sand, Surface.Dirt) : BuildKit.Ground("Orb_Ground_Plain", Surface.Grass, Surface.Dirt));
            ground.name = "OrbBridge"; // 길을 살필 때 걸어 다니는 바닥으로 친다
            ground.AddComponent<MeshCollider>();

            Vector3 NormalAt(int x, int z)
            {
                Vector3 across = points[Mathf.Min(x + 1, count), z] - points[Mathf.Max(x - 1, 0), z], along = points[x, Mathf.Min(z + 1, count)] - points[x, Mathf.Max(z - 1, 0)];
                return Vector3.Cross(along, across).normalized;
            }

            void Face(int ax, int az, int bx, int bz, int cx, int cz)
            {
                (int X, int Z)[] corners = { (ax, az), (bx, bz), (cx, cz) };
                if (corners.All(c => Weight(Local(c.X, c.Z)) <= 0f)) return;
                var colors = new Color[3];
                var covers = new Vector2[3];
                var greens = new float[3];
                for (int i = 0; i < 3; i++)
                {
                    Vector2 p = Local(corners[i].X, corners[i].Z);
                    float blend = Mathf.Clamp01(Weight(p) * 2.2f + (Mathf.PerlinNoise(p.x * 1.4f, p.y * 1.4f) - 0.5f) * 0.7f) * Mathf.Clamp01(Weight(p) * 8f);
                    Vector3 at = points[corners[i].X, corners[i].Z];
                    Color host = site.Plan.GroundColor(at, Vector3.up, out Vector2 cover);
                    float fine = Mathf.PerlinNoise(p.x * 1.1f + 9f, p.y * 1.1f);
                    colors[i] = Color.Lerp(host, Shade(tone(p), 0.88f + fine * 0.24f), blend);
                    covers[i] = new Vector2(Mathf.Lerp(cover.x, 0f, blend), Mathf.Lerp(cover.y, sand, blend));
                    float green = site.Plan.Green == null ? 0f : Mathf.Clamp01(site.Plan.Green(center + p));
                    greens[i] = Mathf.Lerp(green, sand > 0.5f ? 0f : 1f, blend);
                }

                mesh.GroundTri(points[ax, az], points[bx, bz], points[cx, cz], NormalAt(ax, az), NormalAt(bx, bz), NormalAt(cx, cz), colors[0], colors[1], colors[2], greens[0], greens[1], greens[2], covers[0], covers[1], covers[2]);
            }

            Vector2 Local(int x, int z) => V(x - count * 0.5f, z - count * 0.5f) * Step;
        }

        private GameObject Put(string name, Vector2 at, float yaw, Action<LowPolyMesh> build, float lift = 0f, float scale = 1f)
        {
            GameObject thing = BuildKit.Model(Root, name, site.MeshName(name), On(at, lift), yaw, build);
            thing.transform.localScale = Vector3.one * scale;
            return thing;
        }

        // 거북이가 뚫고 지나가지 못하게 막는다. 구슬을 빼면 사라지므로 섬의 설계도에는 적지 않는다
        private static void Block(GameObject thing, Vector3 middle, Vector3 size)
        {
            var box = BuildKit.Child(thing.transform, "Block", middle).gameObject.AddComponent<BoxCollider>();
            box.size = size;
        }

        private void Grow(string prop, Vector2 at, float scale, float yaw)
        {
            GameObject plant = BuildKit.Spawn(OrbKit.Prop(prop), Root);
            plant.transform.localPosition = On(at, -0.05f);
            plant.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            plant.transform.localScale = Vector3.one * scale;
        }

        private void Scatter(string[] props, int count, float from, Func<Vector2, bool> isFree)
        {
            for (int i = 0, done = 0; i < count * 14 && done < count; i++)
            {
                float angle = Range(random, 0f, Mathf.PI * 2f), reach = Mathf.Lerp(from, radius - 0.6f, Mathf.Sqrt(Range(random, 0f, 1f)));
                Vector2 at = V(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
                if (Weight(at) < 0.2f || !isFree(at)) continue;
                Grow(props[random.Next(props.Length)], at, Range(random, 0.75f, 1.2f), Range(random, 0f, 360f));
                done++;
            }
        }

        private static float Bump(Vector2 p, float x, float z, float size, float tall)
        {
            float t = Mathf.Clamp01(1f - Vector2.Distance(p, V(x, z)) / size);
            return tall * t * t * (3f - 2f * t);
        }

        // ---------------------------------------------------------------- 사막: 모래에 묻힌 광산

        /// <summary>
        /// 붉은 바위에 묻힌 광산과 수레. track의 0번 줄이 동쪽으로 뻗어 섬의 끊긴 선로와 이어진다.
        /// carts는 칸과, 바위를 실었는지.
        /// </summary>
        public static OrbWorlds Desert(IslandSite site, RailTrack track, Func<Vector2Int, float> lift, (int I, int J, bool IsHeavy)[] carts, Vector2 resetAt, int seed, Action<RailSet> join)
        {
            Vector2 center = new Vector2(site.Plan.Hole.x, site.Plan.Hole.y);
            float Rail(Vector2 p) => track.Links.Keys.Min(cell => Vector2.Distance(p, track.At(cell.x, cell.y) - center));
            float Flat(Vector2 p) => Mathf.Clamp01((Mathf.Min(Rail(p), Vector2.Distance(p, resetAt)) - 1.6f) / 1.8f);
            float turn = seed * 1.7f;
            Vector2 Around(float angle, float reach) => V(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;

            var world = new OrbWorlds(site, "OrbWorld_Desert", seed, p =>
                Flat(p) * (Bump(p, 6.6f, 7f, 5f, 1.5f) + Bump(p, -7f, 7f, 5f, 1.3f) + Bump(p, -8.6f, -6f, 4f, 0.8f) + Bump(p, 8.6f, -7.4f, 4f, 0.9f) + 0.16f * Mathf.Sin(p.x * 1.1f + p.y * 0.5f + turn)) - 0.17f);
            world.BuildGround(p => Color.Lerp(Hex("C99A62"), Hex("E0BC85"), Mathf.PerlinNoise(p.x * 0.35f + 4f + seed, p.y * 0.35f)), 1f);

            Color rock = Hex("9A6243"), rockLight = Hex("BC8257");
            // 북쪽의 붉은 바위 언덕과 그 속으로 뚫린 굴
            GameObject hill = world.Put("MineHill", V(0f, 10f), 0f, m =>
            {
                for (int i = 0; i < 34; i++)
                {
                    float x = (i % 17 - 8) * 0.78f, back = i / 17 * 1.35f;
                    if (Mathf.Abs(x) < 1.5f && back < 1f) continue;
                    float tall = (5.4f - Mathf.Abs(x) * 0.5f) * Range(world.random, 0.8f, 1.1f) - back * 0.3f;
                    m.Slab(new Vector3(x, tall * 0.5f - 0.7f, back + Mathf.Abs(x) * 0.12f), new Vector3(Range(world.random, 1.1f, 1.7f), tall, Range(world.random, 1.3f, 1.9f)), Range(world.random, -18f, 18f), Color.Lerp(rock, rockLight, Range(world.random, 0f, 1f)), i, 0.2f, 0.14f);
                }

                m.Slab(new Vector3(0f, 3.4f, 0.5f), new Vector3(3.6f, 1.6f, 1.9f), 3f, rockLight, 60, 0.24f, 0.12f);
                m.Slab(new Vector3(0f, 1.2f, 1.3f), new Vector3(2.8f, 3.2f, 0.4f), 0f, Hex("17120F"), 61, 0.02f, 0f);
                for (int s = -1; s <= 1; s += 2)
                {
                    m.Timber(new Vector3(s * 1.2f, -0.2f, -0.6f), new Vector3(s * 1.08f, 2.7f, -0.6f), 0.36f, 0.36f, Structures.Wood, 4 + s);
                    m.Timber(new Vector3(s * 1.05f, 2f, -0.6f), new Vector3(s * 0.45f, 2.7f, -0.6f), 0.2f, 0.2f, Structures.WoodLight, 8 + s);
                }

                m.Timber(new Vector3(-1.75f, 2.8f, -0.6f), new Vector3(1.75f, 2.8f, -0.6f), 0.38f, 0.4f, Structures.WoodLight, 12);
            });
            Block(hill, new Vector3(0f, 1.5f, 0.9f), new Vector3(13f, 4f, 2.8f));

            var rails = new RailSet(site, "OrbRails", track, world.Root, lift);
            foreach ((int i, int j, bool isHeavy) in carts) rails.AddCart(i, j, isHeavy);
            join(rails);
            // 섬 쪽 칸은 섬이 이미 깔아 두었다. 여기서는 잘려 나갔던 부분만 깐다
            rails.Finish(center + resetAt, track.Links.Keys.Where(cell => !IsInside(site.Plan, track, cell)).ToArray());

            // 모래에 반쯤 묻힌 옛것들. 선로와 겹치지 않는 둘레에만 놓는다
            bool IsFree(Vector2 p) => Rail(p) > 1.9f && Vector2.Distance(p, resetAt + V(0f, 0.8f)) > 2.4f && !(p.y > 7.6f && Mathf.Abs(p.x) < 7.4f);
            void Set(string name, float angle, float reach, float yaw, Action<LowPolyMesh> build, Vector3 size, float lower = 0f, float scale = 1f)
            {
                // 겹치면 조금씩 돌려 빈자리를 찾는다
                for (int k = 0; k < 24; k++)
                {
                    Vector2 at = Around(angle + k * 0.26f, reach);
                    if (!IsFree(at) || !IsFree(at * 0.86f)) continue;
                    Block(world.Put(name, at, yaw, build, lower, scale), Vector3.up * (size.y * 0.5f), size);
                    return;
                }
            }

            Set("Obelisk", 0.6f + turn, 9.6f, 18f, m => Structures.Obelisk(m, 4.6f, Structures.Sandstone, 3), new Vector3(1.4f, 3f, 1.4f), -0.7f, 0.9f);
            Set("Ribs", 4.1f + turn, 9f, 8f, m => Landmarks.GiantRibs(m, Hex("DCCFB4"), 4), new Vector3(3.6f, 1.6f, 2.4f), -0.1f, 0.7f);
            for (int i = 0; i < 3; i++) Set("Pillar", 2.6f + i * 0.2f + turn, 9.8f - i % 2, i * 20f, m => Structures.Pillar(m, 1.6f + i * 0.9f, 0.42f, Structures.Sandstone, true, i + 30), new Vector3(1.1f, 2f, 1.1f), -0.3f);
            Set("Tent", 5.2f + turn, 9.6f, 200f, m => Landmarks.Tent(m, 2.6f, 2.8f, true), new Vector3(2.6f, 1.8f, 2.8f), 0f, 0.9f);
            Set("Pots", 0.1f + turn, 8.4f, 0f, m => Landmarks.Pots(m, 4), new Vector3(1.2f, 0.8f, 1.2f));
            Set("Crates", 3.4f + turn, 7.8f, 14f, Structures.Crates, new Vector3(2.2f, 1.2f, 1.1f), 0f, 0.8f);
            for (int i = 0; i < 6; i++)
            {
                Vector2 at = Around(i * 1.05f + turn, 10.4f - i % 2 * 0.9f);
                if (IsFree(at)) world.Grow("Palm", at, 0.85f + i % 3 * 0.14f, i * 71f);
            }

            world.Scatter(new[] { "Cactus_A", "Cactus_B", "Agave" }, 11, 3f, IsFree);
            world.Scatter(new[] { "Boulder_Sand", "Boulder_Sand", "Crag_Sand" }, 9, 6f, IsFree);
            world.Scatter(new[] { "DryShrub", "DryGrass", "DryGrass", "Bones" }, 34, 2f, p => Rail(p) > 1.3f && IsFree(p * 1.01f));
            return world;
        }

        /// <summary>그 칸의 선로가 잘려 나간 땅 위에 있는지.</summary>
        public static bool IsInside(IslandPlan plan, RailTrack track, Vector2Int cell) => Vector2.Distance(track.At(cell.x, cell.y), new Vector2(plan.Hole.x, plan.Hole.y)) < plan.Hole.z + 0.6f;

        // ---------------------------------------------------------------- 평야: 선돌을 밀어 맞추는 터

        /// <summary>
        /// 판석이 깔린 선돌 터. board는 위에서 아래로 한 줄씩, '.'는 판석, 'S'는 선돌, 'G'는 받침, 'P'는 서 있는 돌기둥, 빈칸은 풀밭이다.
        /// 돌은 판석 위로만 밀리고 거북이는 어디든 다닌다.
        /// </summary>
        public static OrbWorlds Plain(IslandSite site, string[] board, Vector2 resetAt, int seed, OrbGate gate, Cutscene scene)
        {
            const float cell = 2f;
            int width = board[0].Length, height = board.Length;
            Vector2 corner = V(-(width - 1) * cell * 0.5f, -(height - 1) * cell * 0.5f - 1.4f);
            char At(int x, int y) => board[height - 1 - y][x];
            Vector2 Spot(int x, int y) => corner + V(x, y) * cell;
            float Board(Vector2 p) => new Vector2(Mathf.Max(0f, Mathf.Abs(p.x) - width * cell * 0.5f), Mathf.Max(0f, Mathf.Abs(p.y + 1.4f) - height * cell * 0.5f)).magnitude;
            float Near(Vector2 p) => Mathf.Min(Board(p), Vector2.Distance(p, resetAt) - 1.4f);

            var world = new OrbWorlds(site, "OrbWorld_Plain", seed, p =>
                Mathf.Clamp01((Near(p) - 1.6f) / 1.8f) * (Bump(p, -1.6f, 9f, 4.6f, 1.9f) + Bump(p, -10f, -7f, 3.4f, 0.7f) + Bump(p, 10f, -8f, 3.6f, 0.8f)) - 0.16f);
            world.BuildGround(p => Color.Lerp(Hex("5C7A33"), Hex("93A34C"), Mathf.PerlinNoise(p.x * 0.3f + 4f + seed, p.y * 0.3f)), 0f);

            Color stone = Hex("8E8A80"), gold = Hex("D2A24A");
            Transform yardRoot = BuildKit.Child(world.Root, "StoneYard", world.On(corner, BoardLift));
            var yard = yardRoot.gameObject.AddComponent<StoneYard>();
            var floor = new List<Vector2Int>();
            var goals = new List<Vector2Int>();
            var stones = new List<UnityEngine.Object>();
            Vector3 Local(int x, int y) => new Vector3(x, 0f, y) * cell;
            bool IsFloor(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && At(x, y) != ' ';

            BuildKit.Model(yardRoot, "Floor", site.MeshName("StoneFloor"), Vector3.zero, 0f, m =>
            {
                for (int x = 0; x < width; x++)
                    for (int y = 0; y < height; y++)
                    {
                        if (!IsFloor(x, y)) continue;
                        int tile = x * 31 + y * 17 + seed;
                        // 큰 판석 하나를 네 조각으로 맞춘 칸. 돌이 미끄러진 자리는 닳아서 밝다
                        for (int k = 0; k < 4; k++)
                            m.Slab(Local(x, y) + new Vector3(k % 2 - 0.5f, -0.07f, k / 2 - 0.5f), new Vector3(0.95f, 0.16f, 0.95f), 0f, Shade(stone, 0.78f + (tile * 7 + k * 5) % 6 * 0.035f), tile * 4 + k, 0.045f, 0.03f);
                        // 풀밭과 만나는 쪽에만 낮은 돌턱을 둘러 어디까지 밀리는지 보인다
                        foreach (Vector2Int side in RailTrack.Ways)
                        {
                            if (IsFloor(x + side.x, y + side.y)) continue;
                            float yaw = side.x != 0 ? 90f : 0f;
                            m.Slab(Local(x, y) + new Vector3(side.x, 0f, side.y) * 1.04f + Vector3.down * 0.03f, new Vector3(2.04f, 0.2f, 0.2f), yaw, Shade(stone, 1.08f), tile + side.x * 3 + side.y * 5, 0.05f, 0.03f);
                        }

                        if (At(x, y) != 'G') continue;
                        m.Turned(Local(x, y) + Vector3.up * 0.005f, Vector3.up, Shade(stone, 0.55f), 28, new Vector2(0f, 0.01f), new Vector2(0.76f, 0.01f));
                        m.Turned(Local(x, y), Vector3.up, gold, 28, new Vector2(0.76f, 0f), new Vector2(0.78f, 0.045f), new Vector2(0.9f, 0.045f), new Vector2(0.92f, 0f));
                    }
            });
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                {
                    if (!IsFloor(x, y)) continue;
                    if (At(x, y) == 'P')
                    {
                        GameObject pillar = BuildKit.Model(yardRoot, "StandingPillar", site.MeshName("StandingPillar"), Local(x, y), 0f, m => Structures.Pillar(m, 2.8f, 0.62f, Shade(stone, 1.1f), true, seed + 5));
                        Block(pillar, Vector3.up * 1.2f, new Vector3(1.7f, 2.4f, 1.7f));
                        continue;
                    }

                    floor.Add(new Vector2Int(x, y));
                    if (At(x, y) == 'G') goals.Add(new Vector2Int(x, y));
                    if (At(x, y) == 'S') stones.Add(world.AddStone(yard, yardRoot, new Vector2Int(x, y), Local(x, y), stone, gold, seed + stones.Count));
                }

            Transform plate = RailSet.ResetPlate(site, world.Root, world.On(resetAt, 0.08f), out BoxCollider sensor);
            BuildKit.SetFields(yard, ("resetSensor", sensor), ("resetPlate", plate), ("gate", gate), ("scene", scene));
            BuildKit.SetNumber(yard, "cellSize", cell);
            BuildKit.SetArray(yard, "stones", stones);
            SetCells(yard, "floor", floor);
            SetCells(yard, "goals", goals);

            // 언덕 위의 고인돌과 큰 나무, 터를 둘러선 돌들
            GameObject dolmen = world.Put("Dolmen", V(-1.6f, 9.4f), 12f, m =>
            {
                for (int i = 0; i < 3; i++) m.Slab(new Vector3((i - 1) * 1.25f, 0.8f, i % 2 * 0.7f), new Vector3(0.62f, 2.1f, 0.9f), i * 11f, Shade(stone, 0.86f + i * 0.06f), i, 0.16f, 0.1f);
                m.Slab(new Vector3(0f, 2.05f, 0.3f), new Vector3(4f, 0.66f, 2.4f), 5f, Shade(stone, 1.05f), 9, 0.22f, 0.12f, Quaternion.Euler(3f, 0f, -4f));
                m.Blob(new Vector3(0.4f, 2.36f, 0.4f), new Vector3(1.2f, 0.12f, 0.7f), Hex("4E6B35"), Hex("8A9A4C"), 4, 0.2f, 3);
            });
            Block(dolmen, new Vector3(0f, 1.2f, 0.3f), new Vector3(3.6f, 2.4f, 2f));
            Vector2[] trees = { V(4f, 9.6f), V(-9f, 6.4f), V(9.8f, 5.4f), V(-10.6f, -2f) };
            string[] kinds = { "Tree_A", "Tree_B", "Tree_Autumn", "Tree_A" };
            for (int i = 0; i < trees.Length; i++)
                if (Near(trees[i]) > 2.2f) world.Grow(kinds[(i + seed) % 4], trees[i], 1.05f + i % 3 * 0.18f, i * 83f + seed * 20f);
            for (int i = 0; i < 13; i++)
            {
                Vector2 at = V(Mathf.Cos(i * 0.483f + seed), Mathf.Sin(i * 0.483f + seed)) * (world.radius - 3.6f);
                if (Near(at) < 2f || trees.Any(tree => Vector2.Distance(tree, at) < 1.8f) || Vector2.Distance(at, V(-1.6f, 9.4f)) < 3.2f) continue;
                Block(world.Put("Menhir", at, i * 40f, m => Structures.Menhir(m, 1.5f + i % 3 * 0.5f, 70 + i)), Vector3.up * 0.9f, new Vector3(0.9f, 1.8f, 0.7f));
            }

            bool IsFree(Vector2 p) => Near(p) > 0.3f && Vector2.Distance(p, V(-1.6f, 9.4f)) > 2.6f;
            world.Scatter(new[] { "Flower_White", "Flower_Violet", "TallGrass", "Grass", "Fern" }, 110, 0f, IsFree);
            world.Scatter(new[] { "Bush", "Boulder_Slate" }, 9, 8f, p => Near(p) > 2.4f && IsFree(p));
            return world;
        }

        // 거북이보다 키가 큰, 밀 수 있는 선돌. 밑동에 받침과 짝이 맞는 금빛 테가 있다
        private PushStone AddStone(StoneYard yard, Transform holder, Vector2Int cell, Vector3 at, Color stone, Color gold, int seed)
        {
            Transform root = BuildKit.Child(holder, "PushStone", at);
            var box = root.gameObject.AddComponent<BoxCollider>();
            box.center = Vector3.up * 1.1f;
            box.size = new Vector3(1.5f, 2.2f, 1.5f);
            var body = root.gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            GameObject model = BuildKit.Model(root, "Model", site.MeshName("PushStone"), Vector3.zero, 0f, m =>
            {
                m.Turned(Vector3.zero, Vector3.up, Shade(stone, 0.95f), 22, new Vector2(0f, 0.02f), new Vector2(0.7f, 0.02f), new Vector2(0.72f, 0.42f), new Vector2(0.62f, 0.54f), new Vector2(0f, 0.54f));
                m.Turned(new Vector3(0f, 0.24f, 0f), Vector3.up, gold, 28, new Vector2(0.7f, -0.06f), new Vector2(0.77f, 0f), new Vector2(0.7f, 0.07f));
                m.Slab(new Vector3(0f, 1.42f, 0f), new Vector3(0.94f, 2f, 0.74f), 8f + seed * 23f, stone, seed + 7, 0.18f, 0.1f, Quaternion.Euler(3f, 0f, 2f));
                m.Blob(new Vector3(0f, 2.38f, 0f), new Vector3(0.42f, 0.1f, 0.32f), Hex("4E6B35"), Hex("8A9A4C"), seed, 0.2f, 3);
            });
            var push = root.gameObject.AddComponent<PushStone>();
            BuildKit.SetFields(push, ("yard", yard), ("model", model.transform), ("dust", site.Dust(root, Vector3.up * 0.1f, 1.2f)));
            var serialized = new SerializedObject(push);
            serialized.FindProperty("start").vector2IntValue = cell;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return push;
        }

        private static void SetCells(StoneYard yard, string name, List<Vector2Int> cells)
        {
            var serialized = new SerializedObject(yard);
            SerializedProperty array = serialized.FindProperty(name);
            array.arraySize = cells.Count;
            for (int i = 0; i < cells.Count; i++) array.GetArrayElementAtIndex(i).vector2IntValue = cells[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
