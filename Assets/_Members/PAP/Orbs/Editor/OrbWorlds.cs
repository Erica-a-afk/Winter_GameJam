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
    public class OrbWorlds
    {
        private const float Step = 0.42f;
        // 잘린 자리보다 이만큼 넓게 덮어 끊긴 벼랑을 감춘다
        private const float Overlap = 3.2f;

        public readonly Transform Root;
        public float Radius => radius;
        /// <summary>펼쳐진 땅의 한가운데. 구슬에 담을 때 기준이 된다</summary>
        public Vector3 Center => Root.TransformPoint(new Vector3(center.x, PlainIsle.Ground, center.y));
        private readonly IslandSite site;
        private readonly Vector2 center;
        private readonly float radius;
        private readonly Func<Vector2, float> relief; // 잘린 자리 가운데 기준
        private readonly System.Random random;
        private readonly List<Vector2> stands = new List<Vector2>();

        private OrbWorlds(IslandSite site, string name, int seed, Func<Vector2, float> relief)
        {
            Vector3 hole = site.Plan.Hole;
            (this.site, center, radius, this.relief) = (site, new Vector2(hole.x, hole.y), hole.z + Overlap, relief);
            random = new System.Random(seed);
            Root = BuildKit.Child(site.Root, name, Vector3.zero);
        }

        // 어느 판도 걸치지 않는 북쪽 빈자리. 구슬마다 다른 풍경이 선다
        private static readonly Vector2 Landmark = V(-3.6f, 10.6f);

        /// <summary>
        /// 구슬 속 땅 하나. isBoard는 그 땅의 퍼즐이 차지한 자리에서 떨어진 거리(잘린 자리 가운데 기준)이고,
        /// 섬 쪽에 흩어진 다른 구슬의 조각 위에는 아무것도 놓지 않는다.
        /// </summary>
        public static OrbWorlds Create(IslandSite site, OrbTheme theme, int seed, Func<Vector2, float> board)
        {
            float Clear(Vector2 p) => Mathf.Min(board(p), p.magnitude > site.Plan.Hole.z - 1.4f ? OrbBoards.SlotDistance(p) : 9f);
            var world = new OrbWorlds(site, "OrbWorld_" + theme, seed, p => Mathf.Clamp01((Clear(p) - 0.8f) / 1.6f) * (Bump(p, Landmark.x, Landmark.y, 4.6f, theme == OrbTheme.Plain ? 1.5f : 0.7f) + 0.1f * Mathf.Sin(p.x * 1.1f + p.y * 0.6f + seed)) - 0.16f);
            float Grain(Vector2 p) => Mathf.PerlinNoise(p.x * 0.32f + 4f + seed, p.y * 0.32f);
            switch (theme)
            {
                case OrbTheme.Plain: world.BuildGround(p => Color.Lerp(Hex("5C7A33"), Hex("93A34C"), Grain(p)), 0f); break;
                case OrbTheme.Desert: world.BuildGround(p => Color.Lerp(Hex("C99A62"), Hex("E0BC85"), Grain(p)), 1f); break;
                case OrbTheme.River: world.BuildGround(p => Color.Lerp(Hex("3C5A33"), Hex("6A7E46"), Grain(p)), 0f); break;
                case OrbTheme.Ice: world.BuildGround(p => Color.Lerp(Hex("B9CEDD"), Hex("E6EEF3"), Grain(p)), 1f); break;
                default: world.BuildGround(p => Color.Lerp(Hex("2E292C"), Hex("544A4B"), Grain(p)), 1f); break;
            }

            world.Decorate(theme, seed, Clear);
            return world;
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

        public Vector3 On(Vector2 p, float lift = 0f) => new Vector3(center.x + p.x, Height(p) + lift, center.y + p.y);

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

            GameObject ground = BuildKit.Part(Root, "Ground", BuildKit.SaveMesh(site.MeshName(Root.name + "_Ground"), mesh.ToMesh(true)), GroundOf(site.Plan.Theme));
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
        public static void Block(GameObject thing, Vector3 middle, Vector3 size)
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

        private void Scatter(string[] props, int count, float from, Func<Vector2, bool> isFree, bool isSolid = false)
        {
            for (int i = 0, done = 0; i < count * 14 && done < count; i++)
            {
                float angle = Range(random, 0f, Mathf.PI * 2f), reach = Mathf.Lerp(from, radius - 0.6f, Mathf.Sqrt(Range(random, 0f, 1f)));
                Vector2 at = V(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
                if (Weight(at) < 0.2f || !isFree(at) || stands.Any(other => Vector2.Distance(other, at) < (isSolid ? 2.4f : 1.1f))) continue;
                Grow(props[random.Next(props.Length)], at, Range(random, 0.75f, 1.2f), Range(random, 0f, 360f));
                if (isSolid) stands.Add(at);
                done++;
            }
        }

        private static float Bump(Vector2 p, float x, float z, float size, float tall)
        {
            float t = Mathf.Clamp01(1f - Vector2.Distance(p, V(x, z)) / size);
            return tall * t * t * (3f - 2f * t);
        }

        /// <summary>섬의 땅 재질. 구슬 속 땅도 같은 재질이라 가장자리에서 이어진다.</summary>
        public static Material GroundOf(string theme) => theme switch
        {
            "Island_Desert" => BuildKit.Ground("Orb_Ground_Desert", Surface.Sand, Surface.Dirt),
            "Island_River" => BuildKit.Ground("Orb_Ground_River", Surface.Grass, Surface.Dirt),
            "Island_Ice" => BuildKit.Ground("Orb_Ground_Ice", Surface.Snow, Surface.Stone),
            "Island_Volcano" => BuildKit.Ground("Orb_Ground_Volcano", Surface.Ash, Surface.Dirt),
            _ => BuildKit.Ground("Orb_Ground_Plain", Surface.Grass, Surface.Dirt)
        };

        // ---------------------------------------------------------------- 구슬마다 다른 풍경

        private void Decorate(OrbTheme theme, int seed, Func<Vector2, float> clear)
        {
            bool IsFree(Vector2 p) => clear(p) > 0.7f && Vector2.Distance(p, Landmark) > 3.4f;
            bool IsWide(Vector2 p) => clear(p) > 1.8f && Vector2.Distance(p, Landmark) > 4f;
            switch (theme)
            {
                case OrbTheme.Plain:
                    BuildDolmen();
                    Stand("Menhir", 5, seed, IsWide, (m, i) => Structures.Menhir(m, 1.5f + i % 3 * 0.4f, 70 + i), new Vector3(0.9f, 1.8f, 0.7f));
                    Scatter(new[] { "Tree_A", "Tree_B", "Tree_Autumn" }, 2, 8f, IsWide, true);
                    Scatter(new[] { "Flower_White", "Flower_Violet", "TallGrass", "Grass", "Fern" }, 95, 0f, IsFree);
                    break;
                case OrbTheme.Desert:
                    BuildMine();
                    Stand("Pillar", 3, seed, IsWide, (m, i) => Structures.Pillar(m, 1.6f + i * 0.8f, 0.42f, Structures.Sandstone, true, i + 30), new Vector3(1.1f, 2f, 1.1f));
                    Scatter(new[] { "Palm" }, 3, 9f, IsWide, true);
                    Scatter(new[] { "Cactus_A", "Cactus_B", "Agave" }, 9, 3f, IsWide);
                    Scatter(new[] { "DryShrub", "DryGrass", "DryGrass", "Bones" }, 30, 2f, IsFree);
                    break;
                case OrbTheme.River:
                    BuildSpring();
                    Stand("Trilithon", 1, seed, IsWide, (m, i) => Structures.Menhir(m, 1.9f, 80 + i), new Vector3(0.9f, 1.8f, 0.7f));
                    Scatter(new[] { "Tree_B", "Sapling" }, 3, 7f, IsWide, true);
                    Scatter(new[] { "Reed", "Fern", "TallGrass", "Fern", "Mushroom" }, 90, 0f, IsFree);
                    Scatter(new[] { "Boulder_Slate" }, 4, 7f, IsWide, true);
                    break;
                case OrbTheme.Ice:
                    BuildGlacier();
                    Stand("IcePillar", 4, seed, IsWide, (m, i) => Structures.IcePillar(m, 1.8f + i % 3 * 0.7f, 90 + i), new Vector3(1.5f, 2f, 1.5f));
                    Scatter(new[] { "Pine_Snow", "Pine_Small" }, 4, 7f, IsWide, true);
                    Scatter(new[] { "IceShard", "SnowDrift", "FrostBush", "SnowDrift" }, 34, 0f, IsFree);
                    break;
                default:
                    BuildVent();
                    Stand("BasaltSpire", 4, seed, IsWide, (m, i) => Structures.BasaltSpire(m, 1.6f + i % 3 * 0.8f, 95 + i), new Vector3(1.8f, 2f, 1.8f));
                    Scatter(new[] { "DeadTree", "CharredLog" }, 4, 7f, IsWide, true);
                    Scatter(new[] { "Obsidian", "AshMound", "Ember_Rock", "AshMound" }, 30, 0f, IsFree);
                    break;
            }
        }

        // 둘레에 띄엄띄엄 선 큰 것들. 거북이가 뚫고 지나가지 못한다
        private void Stand(string name, int count, int seed, Func<Vector2, bool> isFree, Action<LowPolyMesh, int> build, Vector3 size)
        {
            for (int i = 0, done = 0; i < 40 && done < count; i++)
            {
                float angle = i * 2.399f + seed;
                Vector2 at = V(Mathf.Cos(angle), Mathf.Sin(angle)) * (radius - 3.4f - i % 3 * 1.4f);
                if (!isFree(at)) continue;
                int index = done++;
                Block(Put(name, at, i * 47f, m => build(m, index), -0.1f), Vector3.up * (size.y * 0.5f), size);
                stands.Add(at);
            }
        }

        // 언덕 위의 고인돌
        private void BuildDolmen()
        {
            Color stone = Hex("8E8A80");
            GameObject dolmen = Put("Dolmen", Landmark, 12f, m =>
            {
                for (int i = 0; i < 3; i++) m.Slab(new Vector3((i - 1) * 1.25f, 0.8f, i % 2 * 0.7f), new Vector3(0.62f, 2.1f, 0.9f), i * 11f, Shade(stone, 0.86f + i * 0.06f), i, 0.16f, 0.1f);
                m.Slab(new Vector3(0f, 2.05f, 0.3f), new Vector3(4f, 0.66f, 2.4f), 5f, Shade(stone, 1.05f), 9, 0.22f, 0.12f, Quaternion.Euler(3f, 0f, -4f));
                m.Blob(new Vector3(0.4f, 2.36f, 0.4f), new Vector3(1.2f, 0.12f, 0.7f), Hex("4E6B35"), Hex("8A9A4C"), 4, 0.2f, 3);
            });
            Block(dolmen, new Vector3(0f, 1.2f, 0.3f), new Vector3(3.6f, 2.4f, 2f));
        }

        // 붉은 바위 언덕과 그 속으로 뚫린 갱도
        private void BuildMine()
        {
            Color rock = Hex("9A6243"), rockLight = Hex("BC8257");
            GameObject hill = Put("MineHill", Landmark, 0f, m =>
            {
                for (int i = 0; i < 26; i++)
                {
                    float x = (i % 13 - 6) * 0.62f, back = i / 13 * 1.2f;
                    if (Mathf.Abs(x) < 1.3f && back < 1f) continue;
                    float tall = (4.4f - Mathf.Abs(x) * 0.62f) * Range(random, 0.8f, 1.1f) - back * 0.3f;
                    m.Slab(new Vector3(x, tall * 0.5f - 0.7f, back + Mathf.Abs(x) * 0.1f), new Vector3(Range(random, 0.9f, 1.4f), tall, Range(random, 1.1f, 1.6f)), Range(random, -18f, 18f), Color.Lerp(rock, rockLight, Range(random, 0f, 1f)), i, 0.18f, 0.12f);
                }

                m.Slab(new Vector3(0f, 2.9f, 0.4f), new Vector3(3.1f, 1.3f, 1.6f), 3f, rockLight, 60, 0.22f, 0.1f);
                m.Slab(new Vector3(0f, 1f, 1.1f), new Vector3(2.4f, 2.7f, 0.4f), 0f, Hex("17120F"), 61, 0.02f, 0f);
                for (int s = -1; s <= 1; s += 2) m.Timber(new Vector3(s * 1.05f, -0.2f, -0.5f), new Vector3(s * 0.95f, 2.3f, -0.5f), 0.32f, 0.32f, Structures.Wood, 4 + s);
                m.Timber(new Vector3(-1.5f, 2.4f, -0.5f), new Vector3(1.5f, 2.4f, -0.5f), 0.34f, 0.36f, Structures.WoodLight, 12);
            });
            Block(hill, new Vector3(0f, 1.5f, 0.6f), new Vector3(8f, 4f, 2.4f));
        }

        // 바위 틈에서 솟아 떨어지는 샘
        private void BuildSpring()
        {
            Color rock = Hex("5A6066"), light = Hex("868B84");
            GameObject spring = Put("SpringRocks", Landmark, 0f, m =>
            {
                for (int i = 0; i < 20; i++)
                {
                    float angle = Mathf.Lerp(-20f, 200f, i % 10 / 9f) * Mathf.Deg2Rad, reach = 1.5f + i / 10 * 0.9f, tall = (i / 10 == 0 ? 3.4f : 2f) * Range(random, 0.7f, 1.1f) * Mathf.Lerp(0.45f, 1f, Mathf.Sin(Mathf.Clamp(angle, 0f, Mathf.PI)));
                    m.Slab(new Vector3(Mathf.Cos(angle) * reach, tall * 0.5f - 0.4f, Mathf.Sin(angle) * reach), new Vector3(Range(random, 0.9f, 1.4f), tall, Range(random, 0.8f, 1.3f)), Range(random, 0f, 90f), Color.Lerp(rock, light, Range(random, 0f, 1f)), i, 0.2f, 0.12f);
                }

                m.Turned(new Vector3(0f, 0f, -0.6f), Vector3.up, Shade(rock, 0.7f), 26, new Vector2(1.9f, 0.02f), new Vector2(1.75f, 0.3f), new Vector2(1.5f, 0.28f), new Vector2(1.45f, 0.08f), new Vector2(0f, 0.06f));
                m.Blob(new Vector3(-1.5f, 2.2f, 1.2f), new Vector3(0.8f, 0.16f, 0.7f), Hex("2F5134"), Hex("7E9C45"), 4, 0.2f, 3);
            });
            var fall = new LowPolyMesh();
            fall.Ribbon(new[] { new Vector3(0f, 2.7f, 1.5f), new Vector3(0f, 2.68f, 1f), new Vector3(0f, 2.3f, 0.6f), new Vector3(0f, 1.2f, 0.36f), new Vector3(0f, 0.2f, 0.25f) }, new[] { 0.4f, 0.45f, 0.5f, 0.6f, 0.7f });
            BuildKit.NoShadow(BuildKit.Part(spring.transform, "SpringFall", BuildKit.SaveMesh(site.MeshName("SpringFall"), fall.ToMesh()), BuildKit.Spill));
            var pool = new LowPolyMesh();
            for (int x = -3; x < 3; x++)
                for (int z = -3; z < 3; z++)
                {
                    Vector3 A(int i, int k) => new Vector3(i, 0f, k) * 0.36f;
                    pool.FlowQuad(A(x, z), A(x, z + 1), A(x + 1, z + 1), A(x + 1, z), V(x, z) * 0.1f, V(x, z + 1) * 0.1f, V(x + 1, z + 1) * 0.1f, V(x + 1, z) * 0.1f);
                }

            GameObject water = BuildKit.Part(spring.transform, "SpringPool", BuildKit.SaveMesh(site.MeshName("SpringPool"), pool.ToMesh(true)), BuildKit.Lake);
            water.transform.localPosition = new Vector3(0f, 0.2f, -0.6f);
            BuildKit.NoShadow(water);
            Block(spring, new Vector3(0f, 1f, 0.5f), new Vector3(5f, 2.4f, 4f));
        }

        // 푸른 빙하 아치와 그 아래의 얼음 기둥
        private void BuildGlacier()
        {
            GameObject arch = Put("IceArch", Landmark, 14f, m =>
            {
                Structures.IceArch(m, 5.6f, 3.6f, 7);
                for (int i = 0; i < 7; i++) m.Rock(new Vector3((i - 3) * 0.95f, 0f, 1.1f + i % 2 * 0.6f), new Vector3(0.9f, 0.8f + i % 3 * 0.5f, 0.8f), i % 2 == 0 ? Hex("CFE1EC") : Hex("9FC4DB"), 40 + i, 13, i * 57f, 2);
            });
            Block(arch, new Vector3(0f, 1.2f, 0.8f), new Vector3(7.2f, 2.4f, 2.6f));
        }

        // 작은 화구. 목까지 용암이 차 있다
        private void BuildVent()
        {
            GameObject vent = Put("LavaVent", Landmark, 0f, m =>
            {
                for (int i = 0; i < 44; i++)
                {
                    float angle = i * 2.399f, reach = 0.95f + i / 44f * 2.6f, tall = Mathf.Lerp(2.8f, 0.5f, (reach - 0.95f) / 2.6f) * Range(random, 0.85f, 1.12f);
                    var foot = new Vector3(Mathf.Cos(angle) * reach, -0.3f, Mathf.Sin(angle) * reach);
                    m.Tube(foot, foot + new Vector3(-foot.x * 0.1f, tall + 0.3f, -foot.z * 0.1f), 0.42f, 0.38f, 6, Hex("241F26"), Shade(Hex("5F565A"), Range(random, 0.8f, 1.1f)));
                }
            });
            GameObject lava = BuildKit.Model(vent.transform, "VentLava", site.MeshName("VentLava"), Vector3.up * 2.1f, 0f, m => m.Blob(Vector3.zero, new Vector3(0.95f, 0.14f, 0.95f), Color.white, Color.white, 3, 0.08f, 3));
            lava.GetComponent<Renderer>().sharedMaterial = BuildKit.BowlLava;
            Block(vent, new Vector3(0f, 1.2f, 0f), new Vector3(5.4f, 2.6f, 5.4f));
        }
    }
}
