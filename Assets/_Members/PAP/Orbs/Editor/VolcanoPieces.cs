using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 화산 섬에 구슬을 꽂았을 때 조각마다 서는 장면. 평야는 화산재에 일군 포도밭, 사막은 유황을 캐는 곳,
    /// 강은 물을 끌어다 쇠를 식히는 담금질 터, 얼음은 김이 얼어붙어 솟은 얼음 탑, 화산은 흑요석을 떼어 내는 곳이다.
    /// 자리는 구슬 다섯에서 모두 비어 있는 땅만 골랐다. 판 남쪽에는 화면을 가리지 않게 1m보다 낮은 것만 놓는다.
    /// </summary>
    public static class VolcanoPieces
    {
        private static readonly Color Wood = Hex("765640"), Pale = Hex("A07B58"), Bark = Hex("6E5846"), Hemp = Hex("8C7A5A"), Iron = Hex("3E3C46"), Steel = Hex("6C707C");
        private static readonly Color Lavastone = Hex("5F565A"), Sulfur = Hex("CBB95E"), Water = Hex("44697A"), Snow = Hex("DDE7EF"), Ice = Hex("9CC3D6"), Glass = Hex("35303F");

        // 용암 바닥 둘레: 남쪽 턱 둘, 동쪽 둘
        private static readonly Vector2 BowlSouth = V(4.2f, -16.1f), BowlCorner = V(9.4f, -16f), BowlEast = V(15.6f, -6.2f), BowlFar = V(15.6f, -10.3f);

        // 서쪽 단: 북쪽 벼랑 끝 둘, 서쪽 벼랑 끝
        private static readonly Vector2 StepNorth = V(-25.2f, 9.1f), StepWest = V(-39.4f, 0.2f), StepBack = V(-30f, 8.9f);

        // 북쪽 고원: 서쪽, 서북쪽 모서리, 동쪽
        private static readonly Vector2 HighWest = V(11.9f, 23.2f), HighCorner = V(12.6f, 28f), HighEast = V(33.4f, 22f);

        /// <summary>장면이 서는 자리. 섬 본체의 바위와 작은 화구가 여기에 나지 않게 한다.</summary>
        public static IEnumerable<Vector2> Spots => new[] { BowlSouth, BowlCorner, BowlEast, BowlFar, StepNorth, StepWest, StepBack, HighWest, HighCorner, HighEast };

        public static void Dress(OrbWorlds world, OrbTheme theme)
        {
            switch (theme)
            {
                case OrbTheme.Plain:
                    Stand(world, "VinePits", BowlSouth, 0f, new Vector3(4f, 0.7f, 1.4f), m => VinePits(m, 2, 1));
                    Stand(world, "GrapeBaskets", BowlCorner, 10f, new Vector3(2f, 0.6f, 0.9f), GrapeBaskets);
                    Stand(world, "VinePits", BowlEast, 90f, new Vector3(4f, 0.7f, 1.4f), m => VinePits(m, 2, 3));
                    Stand(world, "GrapePress", BowlFar, -20f, new Vector3(1.6f, 2f, 1.4f), GrapePress);
                    Stand(world, "VinePits", StepNorth, 0f, new Vector3(4f, 0.7f, 1.4f), m => VinePits(m, 2, 5));
                    Stand(world, "GrapeBaskets", StepWest, 80f, new Vector3(2f, 0.6f, 0.9f), GrapeBaskets);
                    Stand(world, "GrapePress", StepBack, 15f, new Vector3(1.6f, 2f, 1.4f), GrapePress);
                    Stand(world, "VinePits", HighWest, 90f, new Vector3(4f, 0.7f, 1.4f), m => VinePits(m, 2, 7));
                    Stand(world, "GrapeBaskets", HighCorner, -6f, new Vector3(2f, 0.6f, 0.9f), GrapeBaskets);
                    Stand(world, "VinePits", HighEast, 90f, new Vector3(4f, 0.7f, 1.4f), m => VinePits(m, 2, 9));
                    break;
                case OrbTheme.Desert:
                    Stand(world, "SulfurBank", BowlSouth, 0f, new Vector3(3.6f, 0.7f, 1f), m => SulfurBank(m, 3.8f, 1));
                    Stand(world, "SulfurLoad", BowlCorner, 6f, new Vector3(2.2f, 0.7f, 0.9f), SulfurLoad);
                    Stand(world, "SulfurBank", BowlEast, 90f, new Vector3(3.4f, 0.7f, 1f), m => SulfurBank(m, 3.6f, 3));
                    Stand(world, "Shoring", BowlFar, 0f, new Vector3(2.2f, 2f, 1.4f), Shoring);
                    Stand(world, "SulfurBank", StepNorth, 0f, new Vector3(3.8f, 0.7f, 1f), m => SulfurBank(m, 4f, 5));
                    Stand(world, "SulfurLoad", StepWest, 90f, new Vector3(2.2f, 0.7f, 0.9f), SulfurLoad);
                    Stand(world, "Shoring", StepBack, 0f, new Vector3(2.2f, 2f, 1.4f), Shoring);
                    Stand(world, "SulfurBank", HighWest, 90f, new Vector3(3.6f, 0.7f, 1f), m => SulfurBank(m, 3.8f, 7));
                    Stand(world, "Shoring", HighCorner, 8f, new Vector3(2.2f, 2f, 1.4f), Shoring);
                    Stand(world, "SulfurLoad", HighEast, 90f, new Vector3(2.2f, 0.7f, 0.9f), SulfurLoad);
                    break;
                case OrbTheme.River:
                    Stand(world, "Flume", BowlSouth, 0f, new Vector3(4f, 0.8f, 0.8f), m => Flume(m, 4f, 0.72f, 0.46f));
                    Stand(world, "QuenchTub", BowlCorner, 14f, new Vector3(1.9f, 0.8f, 1.2f), QuenchTub);
                    Stand(world, "Flume", BowlEast, 90f, new Vector3(3.6f, 1.5f, 0.8f), m => Flume(m, 3.6f, 1.46f, 1f));
                    Stand(world, "Anvil", BowlFar, -24f, new Vector3(1.6f, 1f, 1.2f), Anvil);
                    Stand(world, "Flume", StepNorth, 0f, new Vector3(4f, 1.5f, 0.8f), m => Flume(m, 4f, 1.5f, 1f));
                    Stand(world, "QuenchTub", StepWest, 80f, new Vector3(1.9f, 0.8f, 1.2f), QuenchTub);
                    Stand(world, "Anvil", StepBack, 20f, new Vector3(1.6f, 1f, 1.2f), Anvil);
                    Stand(world, "Flume", HighWest, 90f, new Vector3(3.8f, 1.5f, 0.8f), m => Flume(m, 3.8f, 1.5f, 1f));
                    Stand(world, "QuenchTub", HighCorner, 0f, new Vector3(1.9f, 0.8f, 1.2f), QuenchTub);
                    Stand(world, "Anvil", HighEast, 90f, new Vector3(1.6f, 1f, 1.2f), Anvil);
                    break;
                case OrbTheme.Ice:
                    Stand(world, "SnowRidges", BowlSouth, 4f, new Vector3(3.8f, 0.4f, 1.2f), m => SnowRidges(m, 1));
                    Stand(world, "SnowRidges", BowlCorner, -8f, new Vector3(2.4f, 0.4f, 1.2f), m => SnowRidges(m, 2, 0.62f));
                    Stand(world, "SteamTowers", BowlEast, 90f, new Vector3(3.2f, 2f, 1.3f), m => SteamTowers(m, 3, 3));
                    Stand(world, "RouteCairn", BowlFar, 0f, new Vector3(1.4f, 1.4f, 1.2f), RouteCairn);
                    Stand(world, "SteamTowers", StepNorth, 0f, new Vector3(3.8f, 2f, 1.3f), m => SteamTowers(m, 4, 5));
                    Stand(world, "RouteCairn", StepWest, 70f, new Vector3(1.4f, 1.4f, 1.2f), RouteCairn);
                    Stand(world, "SteamTowers", StepBack, 0f, new Vector3(2f, 2f, 1.3f), m => SteamTowers(m, 2, 6));
                    Stand(world, "SteamTowers", HighWest, 90f, new Vector3(3.2f, 2f, 1.3f), m => SteamTowers(m, 3, 8));
                    Stand(world, "RouteCairn", HighCorner, -20f, new Vector3(1.4f, 1.4f, 1.2f), RouteCairn);
                    Stand(world, "SnowRidges", HighEast, 88f, new Vector3(3f, 0.4f, 1.2f), m => SnowRidges(m, 9, 0.8f));
                    break;
                default:
                    Stand(world, "ObsidianBed", BowlSouth, 0f, new Vector3(3.8f, 0.8f, 1.1f), m => ObsidianBed(m, 3.9f, 0.6f, 1));
                    Stand(world, "Knapping", BowlCorner, 6f, new Vector3(2f, 0.6f, 1.1f), Knapping);
                    Stand(world, "ObsidianBed", BowlEast, 90f, new Vector3(3.4f, 1.4f, 1.1f), m => ObsidianBed(m, 3.5f, 1.15f, 3));
                    Stand(world, "StoneSled", BowlFar, -18f, new Vector3(1.4f, 0.9f, 2.2f), StoneSled);
                    Stand(world, "ObsidianBed", StepNorth, 0f, new Vector3(3.9f, 1.4f, 1.1f), m => ObsidianBed(m, 4f, 1.2f, 5));
                    Stand(world, "Knapping", StepWest, 84f, new Vector3(2f, 0.6f, 1.1f), Knapping);
                    Stand(world, "StoneSled", StepBack, 70f, new Vector3(1.4f, 0.9f, 2.2f), StoneSled);
                    Stand(world, "ObsidianBed", HighWest, 90f, new Vector3(3.6f, 1.4f, 1.1f), m => ObsidianBed(m, 3.7f, 1.2f, 7));
                    Stand(world, "Knapping", HighCorner, -10f, new Vector3(2f, 0.6f, 1.1f), Knapping);
                    Stand(world, "StoneSled", HighEast, 4f, new Vector3(1.4f, 0.9f, 2.2f), StoneSled);
                    break;
            }
        }

        // 조각 안쪽이면 풀과 바위가 비켜 나도록 Set으로 세운다. 가장자리에 걸친 자리는 바로 놓는다
        private static void Stand(OrbWorlds world, string name, Vector2 at, float yaw, Vector3 size, Action<LowPolyMesh> build)
        {
            if (world.CanSet(at, 0.5f))
            {
                world.Set(name, at.x, at.y, yaw, size, build);
                return;
            }

            // On은 구멍 가운데에서 잰 자리를 받는다
            Vector3 hole = world.On(Vector2.zero);
            Vector3 foot = world.On(at - V(hole.x, hole.z));
            // 조각 밖에서는 On이 땅보다 0.3m 낮은 높이를 준다. 섬 땅의 높이로 올린다
            land ??= VolcanoIsle.Plan();
            foot.y = Mathf.Max(foot.y, land.Height(at));
            GameObject thing = BuildKit.Model(world.Root, name, $"Orb_Volcano_{world.Theme}_{name}_{Mathf.RoundToInt(at.x)}_{Mathf.RoundToInt(at.y)}", foot, yaw, build);
            OrbWorlds.Block(thing, Vector3.up * (size.y * 0.5f), size);
        }

        // 조각 밖의 땅 높이를 재는 데 쓴다
        private static IslandPlan land;

        private static Vector3 Round(float angle, float reach, float y = 0f) => new Vector3(Mathf.Cos(angle) * reach, y, Mathf.Sin(angle) * reach);

        // 앞뒤가 다 보이는 세모
        private static void Sheet(LowPolyMesh m, Vector3 a, Vector3 b, Vector3 c, Color color)
        {
            m.Tri(a, b, c, color);
            m.Tri(a, c, b, Shade(color, 0.84f));
        }

        // 널을 둘러 쇠테로 조인 통. 안쪽은 fill 높이까지 찬다
        private static void Tub(LowPolyMesh m, Vector3 at, float reach, float tall, Color fill, float level, int seed)
        {
            m.Turned(at, Vector3.up, Shade(Wood, 0.55f), 20, new Vector2(reach * 0.9f, 0f), new Vector2(reach * 0.96f, tall * 0.96f), new Vector2(reach * 0.84f, tall * 0.96f), new Vector2(reach * 0.82f, level), new Vector2(0f, level));
            m.Turned(at + Vector3.up * (level + 0.004f), Vector3.up, fill, 20, new Vector2(reach * 0.84f, 0f), new Vector2(reach * 0.8f, 0.006f), new Vector2(0f, 0.008f));
            int count = Mathf.RoundToInt(reach * 42f);
            for (int i = 0; i < count; i++)
            {
                float angle = i * Mathf.PI * 2f / count;
                m.Slab(at + Round(angle, reach * 0.95f, tall * 0.5f), new Vector3(Mathf.PI * 2f * reach / count * 0.93f, tall, reach * 0.12f), 90f - angle * Mathf.Rad2Deg, Shade(Wood, 0.85f + (i * 5 + seed) % 7 * 0.06f), seed + i, 0.008f, 0.006f);
            }

            foreach (float y in new[] { 0.2f, 0.78f }) m.Turned(at + Vector3.up * (tall * y), Vector3.up, Iron, 24, new Vector2(reach * 1f, 0f), new Vector2(reach * 1.045f, 0.01f), new Vector2(reach * 1.045f, 0.05f), new Vector2(reach * 1f, 0.06f));
        }

        // 버들로 짠 바구니
        private static void Basket(LowPolyMesh m, Vector3 at, float reach, float tall, int seed)
        {
            m.Turned(at, Vector3.up, Shade(Bark, 0.55f), 16, new Vector2(reach * 0.72f, 0f), new Vector2(reach * 0.94f, tall * 0.96f), new Vector2(reach * 0.86f, tall * 0.96f), new Vector2(reach * 0.7f, tall * 0.5f), new Vector2(0f, tall * 0.5f));
            int rows = Mathf.RoundToInt(tall / 0.045f);
            for (int row = 0; row <= rows; row++)
            {
                float t = row / (float)rows, girth = Mathf.Lerp(reach * 0.74f, reach, t);
                var line = Enumerable.Range(0, 25).Select(i => at + Round(i * Mathf.PI / 12f, girth + ((i + row) % 2 * 2 - 1) * 0.012f, t * tall)).ToList();
                float thick = row == rows ? 0.03f : 0.022f;
                m.Bar(line, _ => thick, Shade(Pale, 0.72f + (row * 3 + seed) % 5 * 0.07f), 5);
            }
        }

        // ---------------------------------------------------------------- 평야: 화산재에 일군 포도밭

        // 바람을 막는 반달 돌담마다 포도나무 한 그루가 들어앉았다
        private static void VinePits(LowPolyMesh m, int count, int seed)
        {
            var random = new System.Random(seed);
            for (int pit = 0; pit < count; pit++)
            {
                var at = new Vector3((pit - (count - 1) * 0.5f) * 2f, 0f, 0f);
                m.Blob(at + new Vector3(0f, -0.02f, -0.06f), new Vector3(0.66f, 0.09f, 0.54f), Hex("2A2527"), Hex("3D353A"), seed + pit, 0.08f, 3);
                for (int row = 0; row < 3; row++)
                    for (int i = 0; i < 11 - row; i++)
                    {
                        // 남쪽이 트인 반달
                        float angle = Mathf.Lerp(-18f + row * 14f, 198f - row * 14f, (i + row * 0.3f) / (10f - row)) * Mathf.Deg2Rad;
                        Vector3 spot = at + new Vector3(Mathf.Cos(angle) * 0.86f, 0.08f + row * 0.17f, Mathf.Sin(angle) * 0.6f);
                        var half = new Vector3(Range(random, 0.13f, 0.17f), Range(random, 0.09f, 0.12f), Range(random, 0.11f, 0.14f));
                        new Chunk(spot, half, Quaternion.Euler(Range(random, -8f, 8f), 90f - angle * Mathf.Rad2Deg + Range(random, -16f, 16f), Range(random, -8f, 8f)), seed * 90 + pit * 40 + row * 12 + i, 7, 10).Draw(m, Shade(Lavastone, Range(random, 0.75f, 1.15f)), i);
                    }

                // 비틀린 줄기와 뻗은 가지
                Vector3 head = at + new Vector3(0.05f, 0.4f, 0f);
                m.Bar(new[] { at + new Vector3(-0.04f, -0.08f, 0f), at + new Vector3(0.04f, 0.14f, 0.03f), at + new Vector3(-0.02f, 0.28f, -0.02f), head }, t => Mathf.Lerp(0.062f, 0.036f, t), Bark, 7);
                for (int arm = 0; arm < 7; arm++)
                {
                    float turn = arm * 0.898f + Range(random, -0.2f, 0.2f), reach = Range(random, 0.34f, 0.52f);
                    Vector3 middle = head + Round(turn, reach * 0.55f, Range(random, 0.08f, 0.18f)), tip = head + new Vector3(Mathf.Cos(turn) * reach * 1.15f, Range(random, -0.08f, 0.06f), Mathf.Sin(turn) * reach * 0.85f);
                    m.Bar(new[] { head, middle, tip }, t => Mathf.Lerp(0.02f, 0.008f, t), Shade(Bark, 1.1f), 5);
                    for (int i = 0; i < 9; i++)
                    {
                        float t = 0.2f + i * 0.1f;
                        Vector3 stem = Vector3.Lerp(Vector3.Lerp(head, middle, t), Vector3.Lerp(middle, tip, t), t);
                        Leaf(m, stem + new Vector3(Range(random, -0.09f, 0.09f), Range(random, 0f, 0.09f), Range(random, -0.09f, 0.09f)), Range(random, 0f, 360f), Range(random, 0.075f, 0.115f), Color.Lerp(Hex("49652C"), Hex("8A9A45"), Range(random, 0f, 1f)), random);
                    }

                    if (arm % 2 == 0) Bunch(m, middle + new Vector3(0f, -0.1f, 0f), 0.15f, seed + arm);
                }
            }
        }

        // 다섯 갈래로 갈라진 포도 잎
        private static void Leaf(LowPolyMesh m, Vector3 at, float yaw, float size, Color color, System.Random random)
        {
            Quaternion turn = Quaternion.Euler(Range(random, -35f, 35f), yaw, Range(random, -35f, 35f));
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 1.2566f;
                Vector3 tip = at + turn * Round(angle, size, -size * 0.2f), left = at + turn * Round(angle - 0.63f, size * 0.62f), right = at + turn * Round(angle + 0.63f, size * 0.62f);
                Sheet(m, at, tip, left, Shade(color, 1.05f));
                Sheet(m, at, right, tip, Shade(color, 0.94f));
            }
        }

        private static void Bunch(LowPolyMesh m, Vector3 top, float length, int seed)
        {
            for (int i = 0; i < 16; i++)
            {
                float t = i / 15f, reach = Mathf.Lerp(0.052f, 0.006f, t * t);
                m.Blob(top + Round(i * 2.399f, reach, -t * length), Vector3.one * 0.026f, Hex("241A36"), Hex("4B3560"), seed + i, 0.02f, 1);
            }
        }

        // 갓 딴 포도를 담은 바구니들
        private static void GrapeBaskets(LowPolyMesh m)
        {
            foreach ((float x, float z, float reach, float tall, int seed) in new[] { (-0.68f, 0.08f, 0.34f, 0.42f, 1), (0.04f, -0.1f, 0.38f, 0.36f, 2), (0.74f, 0.1f, 0.3f, 0.44f, 3) })
            {
                var at = new Vector3(x, 0f, z);
                Basket(m, at, reach, tall, seed);
                for (int i = 0; i < 74; i++)
                {
                    float spread = Mathf.Sqrt((i + 0.5f) / 74f);
                    m.Blob(at + Round(i * 2.399f, spread * reach * 0.88f, tall * 0.9f + (1f - spread * spread) * 0.12f), Vector3.one * 0.042f, Hex("241A36"), i % 5 == 0 ? Hex("6B4A72") : Hex("4B3560"), seed * 80 + i, 0.02f, 1);
                }

                var random = new System.Random(seed);
                for (int i = 0; i < 5; i++) Leaf(m, at + Round(i * 1.3f + seed, reach * 0.8f, tall + 0.06f), i * 70f, 0.12f, Hex("5E7A35"), random);
            }
        }

        // 나사를 돌려 누르는 포도 짜는 틀
        private static void GrapePress(LowPolyMesh m)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                m.Timber(new Vector3(s * 0.62f, -0.1f, 0f), new Vector3(s * 0.62f, 1.78f, 0f), 0.17f, 0.17f, Wood, 3 + s);
                m.Timber(new Vector3(s * 0.62f, 0.06f, -0.55f), new Vector3(s * 0.62f, 0.06f, 0.55f), 0.16f, 0.14f, Wood, 6 + s);
            }

            m.Timber(new Vector3(-0.84f, 1.62f, 0f), new Vector3(0.84f, 1.62f, 0f), 0.24f, 0.24f, Shade(Wood, 0.92f), 9);
            m.Slab(new Vector3(0f, 0.22f, 0f), new Vector3(1.24f, 0.13f, 1f), 0f, Shade(Wood, 0.85f), 11, 0.02f, 0.01f);
            Tub(m, new Vector3(0f, 0.28f, 0f), 0.42f, 0.62f, Hex("3B2348"), 0.44f, 12);
            m.Turned(new Vector3(0f, 0.8f, 0f), Vector3.up, Pale, 18, new Vector2(0.33f, 0f), new Vector2(0.33f, 0.09f), new Vector2(0.12f, 0.1f), new Vector2(0.12f, 0.18f), new Vector2(0f, 0.18f));
            m.Tube(new Vector3(0f, 0.95f, 0f), new Vector3(0f, 2.08f, 0f), 0.058f, 0.058f, 12, Shade(Wood, 0.8f), Shade(Wood, 0.9f));
            m.Coil(new Vector3(0f, 1.5f, 0f), Vector3.up, 0.062f, 0.014f, 16, Shade(Wood, 0.7f));
            m.Tube(new Vector3(-0.52f, 1.94f, 0.2f), new Vector3(0.52f, 1.94f, -0.2f), 0.034f, 0.03f, 8, Pale, Pale);
            // 즙을 받는 나무 그릇
            Tub(m, new Vector3(0f, -0.02f, -0.66f), 0.2f, 0.18f, Hex("3B2348"), 0.1f, 40);
        }

        // ---------------------------------------------------------------- 사막: 유황을 캐는 곳

        // 김이 새는 틈을 따라 유황이 엉겨 붙은 바위
        private static void SulfurBank(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            int count = Mathf.RoundToInt(length * 5.5f);
            for (int i = 0; i < count; i++)
            {
                float x = Mathf.Lerp(-length * 0.5f, length * 0.5f, (i + 0.5f) / count), body = 1f - Mathf.Pow(Mathf.Abs(x) / (length * 0.5f), 2f) * 0.55f;
                float size = Range(random, 0.2f, 0.32f) * body + 0.05f;
                var rock = new Chunk(new Vector3(x, size * 0.45f, Range(random, -0.28f, 0.28f)), new Vector3(size, size * Range(random, 0.8f, 1.15f), size * 0.9f), Quaternion.Euler(Range(random, -14f, 14f), Range(random, 0f, 360f), Range(random, -14f, 14f)), seed * 60 + i, 7, 14);
                rock.Draw(m, Shade(Hex("8A7352"), Range(random, 0.75f, 1.1f)), i);
                rock.Cover(m, Shade(Sulfur, Range(random, 0.8f, 1.05f)), 0.62f, 0.02f, 0.5f, i);
            }

            // 갈라진 틈에 돋은 바늘 결정
            for (int i = 0; i < length * 26f; i++)
            {
                float x = Range(random, -length * 0.44f, length * 0.44f);
                Vector3 foot = new Vector3(x, Range(random, 0.08f, 0.34f), Range(random, -0.36f, 0.3f)), way = new Vector3(Range(random, -0.6f, 0.6f), 1f, Range(random, -0.8f, 0.4f)).normalized;
                m.Tube(foot, foot + way * Range(random, 0.08f, 0.2f), 0.022f, 0.003f, 5, Shade(Sulfur, 0.85f), Shade(Hex("EBD676"), 1f));
            }
        }

        // 멜대에 건 유황 바구니 한 짝
        private static void SulfurLoad(LowPolyMesh m)
        {
            var random = new System.Random(7);
            for (int s = -1; s <= 1; s += 2)
            {
                var at = new Vector3(s * 0.7f, 0f, s * 0.05f);
                Basket(m, at, 0.33f, 0.36f, 4 + s);
                for (int i = 0; i < 15; i++)
                {
                    float spread = Mathf.Sqrt((i + 0.5f) / 15f), size = Range(random, 0.08f, 0.13f);
                    new Chunk(at + Round(i * 2.399f, spread * 0.23f, 0.33f + (1f - spread) * 0.16f), Vector3.one * size, Quaternion.Euler(i * 40f, i * 67f, i * 23f), 30 + i + s * 20, 7, 6).Draw(m, Shade(Sulfur, Range(random, 0.82f, 1.1f)), i);
                }

                for (int i = 0; i < 3; i++) m.Tube(at + Round(i * 2.094f + 0.5f, 0.33f, 0.36f), at + new Vector3(0f, 0.72f, 0f), 0.012f, 0.012f, 5, Hemp, Hemp);
            }

            m.Bar(new[] { new Vector3(-0.98f, 0.7f, -0.05f), new Vector3(-0.4f, 0.75f, -0.02f), new Vector3(0.4f, 0.75f, 0.02f), new Vector3(0.98f, 0.7f, 0.05f) }, _ => 0.032f, Pale, 8);
            // 캐는 쇠지레
            m.Tube(new Vector3(-0.5f, 0.03f, -0.52f), new Vector3(0.62f, 0.04f, -0.4f), 0.02f, 0.017f, 7, Iron, Steel);
        }

        // 유황 굴 입구를 받친 나무틀과 사다리
        private static void Shoring(LowPolyMesh m)
        {
            var random = new System.Random(12);
            for (int s = -1; s <= 1; s += 2)
                for (int z = 0; z < 2; z++) m.Timber(new Vector3(s * 0.78f, -0.2f, -0.35f + z * 0.8f), new Vector3(s * 0.66f, 1.76f - z * 0.2f, -0.35f + z * 0.8f), 0.16f, 0.16f, Wood, 3 + s + z * 4);
            for (int z = 0; z < 2; z++) m.Timber(new Vector3(-0.96f, 1.8f - z * 0.2f, -0.35f + z * 0.8f), new Vector3(0.96f, 1.8f - z * 0.2f, -0.35f + z * 0.8f), 0.18f, 0.18f, Shade(Wood, 0.92f), 14 + z);
            for (int i = 0; i < 6; i++) m.Slab(new Vector3(-0.72f + i * 0.29f, 1.82f, 0.08f), new Vector3(0.26f, 0.06f, 1.06f), 0f, Shade(Pale, 0.7f + i * 5 % 4 * 0.09f), 20 + i, 0.012f, 0.012f, Quaternion.Euler(13f, i * 7 % 5 - 2f, 0f));
            m.Slab(new Vector3(0f, 0.75f, 0.52f), new Vector3(1.3f, 1.7f, 0.1f), 0f, Hex("171012"), 30, 0.05f, 0f);
            // 틀을 감싼 바위
            for (int i = 0; i < 17; i++)
            {
                float angle = Mathf.Lerp(-6f, 186f, i / 16f) * Mathf.Deg2Rad, size = Range(random, 0.26f, 0.36f);
                var rock = new Chunk(new Vector3(Mathf.Cos(angle) * 0.98f, Mathf.Max(0.1f, Mathf.Sin(angle) * 1.62f), 0.5f + Range(random, -0.05f, 0.16f)), new Vector3(size, size, size * 0.9f), Quaternion.Euler(Range(random, -20f, 20f), i * 53f, Range(random, -20f, 20f)), 60 + i, 7, 14);
                rock.Draw(m, Shade(Hex("8A7352"), Range(random, 0.7f, 1.05f)), i);
                if (i % 3 != 1) rock.Cover(m, Shade(Sulfur, Range(random, 0.85f, 1.05f)), 0.45f, 0.022f, 0.7f, i);
            }

            for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(0.1f + s * 0.17f, -0.05f, -0.72f), new Vector3(0.1f + s * 0.15f, 1.98f, -0.3f), 0.028f, 0.024f, 7, Pale, Pale);
            for (int i = 0; i < 6; i++) m.Tube(new Vector3(-0.1f, 0.25f + i * 0.29f, -0.655f + i * 0.06f), new Vector3(0.3f, 0.25f + i * 0.29f, -0.655f + i * 0.06f), 0.018f, 0.018f, 6, Wood, Wood);
        }

        // ---------------------------------------------------------------- 강: 쇠를 식히는 담금질 터

        // 가위다리에 얹어 물을 흘려보내는 나무 홈통. 왼쪽이 높다
        private static void Flume(LowPolyMesh m, float length, float high, float low)
        {
            Vector3 from = new Vector3(-length * 0.5f, high - 0.16f, 0f), to = new Vector3(length * 0.5f, low - 0.16f, 0f);
            m.Timber(from, to, 0.42f, 0.05f, Shade(Wood, 0.85f), 1);
            for (int s = -1; s <= 1; s += 2) m.Timber(from + new Vector3(0f, 0.1f, s * 0.2f), to + new Vector3(0f, 0.1f, s * 0.2f), 0.05f, 0.24f, Shade(Wood, 1f + s * 0.06f), 3 + s);
            m.Timber(from + Vector3.up * 0.11f, to + Vector3.up * 0.11f, 0.35f, 0.02f, Water, 6);
            int legs = Mathf.RoundToInt(length / 1.25f) + 1;
            for (int i = 0; i < legs; i++)
            {
                float t = Mathf.Lerp(0.06f, 0.94f, i / (legs - 1f));
                Vector3 at = Vector3.Lerp(from, to, t);
                for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(at.x, -0.2f, s * 0.36f), new Vector3(at.x, at.y + 0.2f, -s * 0.27f), 0.042f, 0.034f, 7, Bark, Shade(Bark, 1.2f));
                m.Coil(new Vector3(at.x, at.y - 0.03f, 0f), Vector3.right, 0.07f, 0.014f, 3, Hemp);
                m.Timber(new Vector3(at.x, at.y + 0.24f, -0.25f), new Vector3(at.x, at.y + 0.24f, 0.25f), 0.06f, 0.05f, Pale, 20 + i);
            }

            // 낮은 끝에서 돌 웅덩이로 떨어진다
            Vector3 pool = new Vector3(length * 0.5f + 0.16f, 0f, 0f);
            m.Bar(new[] { to + new Vector3(-0.02f, 0.11f, 0f), to + new Vector3(0.1f, 0.05f, 0f), new Vector3(pool.x, 0.08f, 0f) }, t => Mathf.Lerp(0.1f, 0.07f, t), Shade(Water, 1.35f), 9);
            m.Turned(pool, Vector3.up, Water, 16, new Vector2(0.32f, 0f), new Vector2(0.3f, 0.08f), new Vector2(0f, 0.085f));
            for (int i = 0; i < 9; i++) new Chunk(pool + Round(i * 0.698f, 0.36f, 0.06f), new Vector3(0.14f, 0.1f, 0.11f), Quaternion.Euler(0f, 90f - i * 40f, 6f), 40 + i, 7, 12).Draw(m, Shade(Lavastone, 0.8f + i % 3 * 0.13f), i);
        }

        // 물통에 달군 날을 꽂아 두었다. 옆에 집게가 기대 있다
        private static void QuenchTub(LowPolyMesh m)
        {
            Tub(m, new Vector3(-0.3f, 0f, 0.05f), 0.46f, 0.66f, Water, 0.54f, 2);
            foreach ((float x, float lean, int seed) in new[] { (-0.44f, -0.16f, 1), (-0.18f, 0.2f, 2) })
            {
                Vector3 foot = new Vector3(x, 0.4f, 0f), tip = new Vector3(x + lean, 1.06f, 0.1f);
                m.Timber(foot, tip, 0.07f, 0.014f, Steel, seed);
                m.Tube(tip, tip + (tip - foot).normalized * 0.13f, 0.013f, 0.009f, 6, Iron, Iron);
            }

            for (int s = -1; s <= 1; s += 2) m.Bar(new[] { new Vector3(0.52f + s * 0.05f, 0f, -0.46f), new Vector3(0.42f - s * 0.012f, 0.42f, -0.24f), new Vector3(0.36f - s * 0.03f, 0.68f, -0.1f), new Vector3(0.33f, 0.76f, -0.05f) }, _ => 0.014f, Iron, 6);
            // 다 식은 쇠막대 묶음
            for (int i = 0; i < 8; i++) m.Timber(new Vector3(0.36f + i % 4 * 0.075f, 0.04f + i / 4 * 0.05f, 0.5f), new Vector3(0.4f + i % 4 * 0.07f, 0.04f + i / 4 * 0.05f, -0.42f + i % 3 * 0.04f), 0.045f, 0.045f, Shade(Steel, 0.7f + i * 3 % 4 * 0.1f), 10 + i);
            m.Timber(new Vector3(0.28f, 0.02f, 0.3f), new Vector3(0.76f, 0.02f, 0.3f), 0.08f, 0.05f, Pale, 30);
        }

        // 그루터기에 박은 모루와 망치
        private static void Anvil(LowPolyMesh m)
        {
            m.Turned(Vector3.down * 0.1f, Vector3.up, Bark, 18, new Vector2(0.36f, 0f), new Vector2(0.33f, 0.2f), new Vector2(0.32f, 0.56f), new Vector2(0.3f, 0.58f), new Vector2(0f, 0.58f));
            m.Coil(new Vector3(0f, 0.36f, 0f), Vector3.up, 0.325f, 0.018f, 2, Iron);
            m.Slab(new Vector3(0f, 0.53f, 0f), new Vector3(0.44f, 0.1f, 0.28f), 0f, Iron, 1, 0.02f, 0f);
            m.Slab(new Vector3(0f, 0.63f, 0f), new Vector3(0.24f, 0.14f, 0.16f), 0f, Iron, 2, 0.02f, 0f);
            m.Slab(new Vector3(0.05f, 0.76f, 0f), new Vector3(0.52f, 0.15f, 0.21f), 0f, Shade(Steel, 0.8f), 3, 0.015f, 0f);
            m.Tube(new Vector3(-0.2f, 0.77f, 0f), new Vector3(-0.52f, 0.81f, 0f), 0.085f, 0.012f, 12, Shade(Steel, 0.8f), Shade(Steel, 0.95f));
            // 모루에 걸쳐 둔 망치
            m.Tube(new Vector3(0.1f, 0.87f, 0.02f), new Vector3(0.44f, 0.86f, -0.4f), 0.018f, 0.02f, 7, Pale, Pale);
            m.Slab(new Vector3(0.09f, 0.88f, 0.03f), new Vector3(0.24f, 0.09f, 0.09f), 39f, Iron, 6, 0.012f, 0f);
            for (int i = 0; i < 6; i++) m.Timber(new Vector3(-0.6f + i * 0.05f, 0.03f + i % 2 * 0.04f, -0.42f), new Vector3(-0.46f + i * 0.03f, 0.03f + i % 2 * 0.04f, 0.36f), 0.05f, 0.03f, Shade(Steel, 0.7f + i % 3 * 0.12f), 12 + i);
            Tub(m, new Vector3(0.58f, 0f, 0.3f), 0.2f, 0.3f, Hex("231E22"), 0.2f, 60);
        }

        // ---------------------------------------------------------------- 얼음: 김이 얼어붙은 얼음 탑

        // 땅에서 새는 김이 얼며 쌓인 속 빈 탑들
        private static void SteamTowers(LowPolyMesh m, int count, int seed)
        {
            var random = new System.Random(seed);
            for (int t = 0; t < count; t++)
            {
                float x = (t - (count - 1) * 0.5f) * 0.98f, tall = t % 2 == 0 ? Range(random, 1.7f, 2.3f) : Range(random, 0.8f, 1.2f), girth = Mathf.Lerp(0.3f, 0.46f, tall / 2.3f);
                var at = new Vector3(x, -0.1f, Range(random, -0.14f, 0.14f));
                float lean = Range(random, -0.14f, 0.14f), phase = Range(random, 0f, 6f);
                const int sides = 18, rings = 13;
                Vector3[] Ring(float k, float shrink) => Enumerable.Range(0, sides).Select(i =>
                {
                    float angle = i * Mathf.PI * 2f / sides, bulge = 1f + 0.13f * Mathf.Sin(k * 15f + phase) + 0.09f * Mathf.Sin(angle * 3f + phase + k * 5f) + 0.05f * Mathf.Sin(angle * 7f - k * 9f);
                    float reach = girth * Mathf.Lerp(1.12f, 0.42f, Mathf.Pow(k, 0.8f)) * bulge * shrink;
                    return at + new Vector3(Mathf.Cos(angle) * reach + lean * k * k, k * tall + 0.05f * Mathf.Sin(angle * 2f + phase) * k, Mathf.Sin(angle) * reach);
                }).ToArray();
                var shell = Enumerable.Range(0, rings + 1).Select(r => Ring(r / (float)rings, 1f)).ToList();
                shell.Add(Ring(0.985f, 0.62f));
                shell.Add(Ring(0.72f, 0.4f));
                m.Loft(shell, Color.Lerp(Ice, Snow, 0.35f + t % 2 * 0.25f));
                // 바람 닿는 쪽에 깃털처럼 자란 서리
                for (int i = 0; i < tall * 34f; i++)
                {
                    float k = Range(random, 0.08f, 0.98f), angle = Range(random, 2.4f, 5.4f), reach = girth * Mathf.Lerp(1.12f, 0.42f, Mathf.Pow(k, 0.8f));
                    Vector3 foot = at + new Vector3(Mathf.Cos(angle) * reach + lean * k * k, k * tall, Mathf.Sin(angle) * reach);
                    m.Tube(foot, foot + new Vector3(Mathf.Cos(angle), Range(random, 0.1f, 0.6f), Mathf.Sin(angle)) * Range(random, 0.07f, 0.17f), 0.03f, 0.004f, 5, Snow, Shade(Snow, 1.05f));
                }

                m.Blob(at + new Vector3(0f, 0.1f, 0f), new Vector3(girth * 1.7f, 0.16f, girth * 1.4f), Shade(Snow, 0.86f), Snow, seed + t, 0.1f, 3);
            }
        }

        // 바람이 깎아 층진 눈 이랑
        private static void SnowRidges(LowPolyMesh m, int seed, float wide = 1f)
        {
            var random = new System.Random(seed);
            for (int ridge = 0; ridge < 4; ridge++)
            {
                float z = -0.48f + ridge * 0.32f, half = Range(random, 1.35f, 1.9f) * wide, shift = Range(random, -0.2f, 0.2f) * wide, tall = Range(random, 0.22f, 0.4f);
                // 한쪽으로 쏠리며 높아지는 이랑
                for (int layer = 0; layer < 5; layer++)
                {
                    float k = layer / 4f;
                    m.Blob(new Vector3(shift + k * half * 0.42f, tall * k * 0.5f, z + Mathf.Sin(k * 4f + ridge) * 0.05f), new Vector3(half * (1f - k * 0.5f), tall * 0.5f, 0.24f - k * 0.08f), Color.Lerp(Shade(Snow, 0.8f), Shade(Snow, 0.92f), k), Snow, seed * 30 + ridge * 5 + layer, 0.06f, 3);
                }

                // 바람 맞은 쪽으로 내민 부리
                m.Tube(new Vector3(shift + half * 0.5f, tall * 0.7f, z), new Vector3(shift + half * 1.06f, tall * 0.8f, z + 0.03f), 0.13f, 0.008f, 10, Snow, Snow);
            }
        }

        // 길을 표시한 돌무더기. 꽂아 둔 장대에 헝겊이 얼어붙었다
        private static void RouteCairn(LowPolyMesh m)
        {
            var random = new System.Random(4);
            for (int row = 0; row < 6; row++)
            {
                int count = Mathf.Max(1, 8 - row * 2 + row / 4);
                float reach = 0.44f * (1f - row / 5.4f);
                for (int i = 0; i < count; i++)
                {
                    var stone = new Chunk(Round(i * Mathf.PI * 2f / count + row * 0.6f, reach, 0.08f + row * 0.155f), new Vector3(Range(random, 0.18f, 0.24f), 0.1f, Range(random, 0.15f, 0.2f)), Quaternion.Euler(Range(random, -7f, 7f), Range(random, 0f, 360f), Range(random, -7f, 7f)), 20 + row * 9 + i, 7, 14);
                    stone.Draw(m, Shade(Lavastone, Range(random, 0.75f, 1.15f)), i);
                    if (row > 0 || i % 2 == 0) stone.Cover(m, Snow, 0.7f, 0.035f, 0.85f, i);
                }
            }

            Vector3 foot = new Vector3(0.14f, 0f, 0.06f), top = new Vector3(0.3f, 1.86f, 0.1f);
            m.Tube(foot, top, 0.03f, 0.022f, 7, Pale, Shade(Pale, 0.9f));
            m.Coil(top + new Vector3(-0.012f, -0.12f, 0f), top - foot, 0.03f, 0.012f, 4, Hemp);
            // 뻣뻣하게 언 헝겊
            for (int i = 0; i < 6; i++)
            {
                float a = i / 6f, b = (i + 1) / 6f;
                Vector3 Hem(float t, float drop) => top + new Vector3(0.02f + t * 0.52f, -0.06f - drop * (1f - t * 0.35f) - t * 0.1f, Mathf.Sin(t * 7f) * 0.06f);
                Color tone = Shade(Hex("A6523A"), 0.85f + i % 2 * 0.15f);
                Sheet(m, Hem(a, 0f), Hem(b, 0f), Hem(b, 0.3f), tone);
                Sheet(m, Hem(a, 0f), Hem(b, 0.3f), Hem(a, 0.3f), tone);
                m.Tube(Hem(a, 0.29f), Hem(a, 0.29f) + Vector3.down * (0.07f + i % 3 * 0.04f), 0.014f, 0.002f, 5, Ice, Ice);
            }

            m.Blob(new Vector3(0f, 0f, 0f), new Vector3(0.74f, 0.1f, 0.62f), Shade(Snow, 0.86f), Snow, 9, 0.1f, 3);
        }

        // ---------------------------------------------------------------- 화산: 흑요석을 떼어 내는 곳

        // 유리처럼 깨진 흑요석 바위. 윗면에 떼어 낸 자국이 층진다
        private static void ObsidianBed(LowPolyMesh m, float length, float tall, int seed)
        {
            var random = new System.Random(seed);
            int count = Mathf.RoundToInt(length / 0.42f);
            for (int i = 0; i < count; i++)
            {
                float x = Mathf.Lerp(-length * 0.5f + 0.2f, length * 0.5f - 0.2f, i / (count - 1f)), body = 0.62f + 0.38f * Mathf.Sin((i + seed) * 1.9f);
                for (int row = 0; row < 2; row++)
                {
                    float high = Mathf.Max(0.16f, tall * body * (row == 0 ? 0.55f : 1f));
                    var block = new Chunk(new Vector3(x + row * 0.12f, high * 0.42f, -0.26f + row * 0.44f), new Vector3(Range(random, 0.24f, 0.33f), high * 0.55f, Range(random, 0.22f, 0.3f)), Quaternion.Euler(Range(random, -12f, 12f), Range(random, -40f, 40f), Range(random, -14f, 14f)), seed * 70 + i * 3 + row, 13, 2);
                    block.Draw(m, Color.Lerp(Glass, Hex("77708A"), Range(random, 0f, 0.7f)), i);
                }
            }

            // 발치에 흩어진 날카로운 조각
            for (int i = 0; i < length * 9f; i++)
            {
                Vector3 at = new Vector3(Range(random, -length * 0.5f, length * 0.5f), 0.02f, Range(random, -0.78f, -0.4f));
                float size = Range(random, 0.05f, 0.12f), turn = Range(random, 0f, 6f);
                Sheet(m, at + Round(turn, size), at + Round(turn + 2.4f, size * 0.7f, 0.04f), at + Round(turn + 4f, size * 0.9f), Color.Lerp(Glass, Hex("6A6378"), Range(random, 0f, 1f)));
            }

            // 틈에 박은 나무 쐐기
            for (int i = 0; i < 3; i++) m.Timber(new Vector3(-length * 0.26f + i * length * 0.24f, tall * 0.62f, -0.1f), new Vector3(-length * 0.26f + i * length * 0.24f + 0.05f, tall * 0.62f + 0.3f, -0.18f), 0.1f, 0.06f, Pale, 80 + i);
        }

        // 가죽을 깔고 앉아 흑요석을 다듬던 자리
        private static void Knapping(LowPolyMesh m)
        {
            var random = new System.Random(5);
            const int sides = 16;
            for (int i = 0; i < sides; i++)
            {
                Vector3 Hem(int k) => new Vector3(-0.15f, 0.035f, 0f) + Round(k * Mathf.PI * 2f / sides, 1f + 0.12f * Mathf.Sin(k % sides * 2.3f)) * 0.62f;
                m.Tri(new Vector3(-0.15f, 0.05f, 0f), Hem(i + 1), Hem(i), Shade(Hex("B79A68"), 0.62f + i % 3 * 0.04f));
            }

            new Chunk(new Vector3(-0.2f, 0.2f, 0.1f), new Vector3(0.32f, 0.2f, 0.26f), Quaternion.Euler(0f, 24f, 0f), 11, 6, 26).Draw(m, Lavastone, 1);
            new Chunk(new Vector3(-0.22f, 0.46f, 0.08f), new Vector3(0.15f, 0.1f, 0.12f), Quaternion.Euler(8f, 50f, 0f), 12, 14, 2).Draw(m, Glass, 2);
            foreach ((float x, float z) in new[] { (0.02f, 0.02f), (0.24f, -0.34f) }) m.Rock(new Vector3(x, z > 0f ? 0.42f : 0.1f, z), new Vector3(0.08f, 0.06f, 0.06f), Hex("8B8F88"), 14, 8, 30f, 2);
            // 다 만든 날을 줄 맞춰 놓았다
            for (int i = 0; i < 6; i++)
            {
                Vector3 at = new Vector3(0.62f + i % 3 * 0.17f, 0.05f, -0.22f + i / 3 * 0.44f);
                for (int s = -1; s <= 1; s += 2)
                {
                    m.Tri(at + new Vector3(0f, 0.02f, 0f), s > 0 ? at + Vector3.forward * 0.19f : at + new Vector3(-0.05f, 0f, -0.06f), s > 0 ? at + new Vector3(0.05f, 0f, -0.06f) : at + Vector3.forward * 0.19f, Shade(Hex("4A4456"), s > 0 ? 1.2f : 0.8f));
                    m.Tri(at + new Vector3(0f, 0.02f, 0f), s > 0 ? at + new Vector3(0.05f, 0f, -0.06f) : at + Vector3.back * 0.15f, s > 0 ? at + Vector3.back * 0.15f : at + new Vector3(-0.05f, 0f, -0.06f), Shade(Hex("4A4456"), s > 0 ? 1f : 0.7f));
                }
            }

            m.Timber(new Vector3(0.5f, 0.02f, 0f), new Vector3(1.08f, 0.02f, 0f), 0.86f, 0.04f, Shade(Wood, 0.8f), 21);
            for (int i = 0; i < 46; i++)
            {
                Vector3 at = Round(i * 2.399f, Mathf.Sqrt(i / 46f) * 0.66f, 0.07f) + new Vector3(-0.2f, 0f, -0.2f);
                float size = Range(random, 0.03f, 0.075f), turn = Range(random, 0f, 6f);
                Sheet(m, at + Round(turn, size), at + Round(turn + 2.3f, size * 0.7f, 0.02f), at + Round(turn + 4.1f, size), Color.Lerp(Glass, Hex("6A6378"), Range(random, 0f, 1f)));
            }
        }

        // 떼어 낸 덩이를 묶어 나르는 나무 썰매
        private static void StoneSled(LowPolyMesh m)
        {
            for (int s = -1; s <= 1; s += 2) m.Bar(new[] { new Vector3(s * 0.46f, 0.1f, 1.05f), new Vector3(s * 0.46f, 0.08f, -0.6f), new Vector3(s * 0.45f, 0.14f, -0.95f), new Vector3(s * 0.43f, 0.34f, -1.18f) }, _ => 0.07f, Shade(Wood, 0.9f + s * 0.06f), 8);
            for (int i = 0; i < 6; i++) m.Slab(new Vector3(0f, 0.19f, -0.72f + i * 0.33f), new Vector3(1.12f, 0.07f, 0.2f), i * 7 % 5 - 2f, Shade(Pale, 0.72f + i * 5 % 4 * 0.08f), i, 0.014f, 0.014f);
            new Chunk(new Vector3(-0.08f, 0.52f, 0.28f), new Vector3(0.42f, 0.34f, 0.46f), Quaternion.Euler(4f, 28f, 0f), 41, 14, 2).Draw(m, Glass, 1);
            new Chunk(new Vector3(0.16f, 0.4f, -0.5f), new Vector3(0.28f, 0.22f, 0.26f), Quaternion.Euler(0f, 62f, 8f), 42, 13, 2).Draw(m, Color.Lerp(Glass, Hex("4A4456"), 0.4f), 2);
            // 덩이를 감아 맨 밧줄
            foreach (float z in new[] { 0.12f, 0.46f }) m.Bar(new[] { new Vector3(-0.54f, 0.2f, z), new Vector3(-0.46f, 0.6f, z), new Vector3(-0.2f, 0.89f, z), new Vector3(0.14f, 0.87f, z), new Vector3(0.38f, 0.58f, z), new Vector3(0.54f, 0.2f, z) }, _ => 0.022f, Hemp, 6);
            m.Bar(new[] { new Vector3(-0.42f, 0.32f, -1.14f), new Vector3(-0.1f, 0.08f, -1.42f), new Vector3(0.16f, 0.05f, -1.3f), new Vector3(0.42f, 0.32f, -1.14f) }, _ => 0.02f, Hemp, 6);
        }
    }
}
