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
    /// 사막 섬에 구슬을 꽂았을 때 조각마다 서는 장면. 평야는 물을 길어 일구는 오아시스 텃밭, 사막은 묻힌 무덤을 파는 발굴터,
    /// 강은 갈대로 종이를 뜨는 곳, 얼음은 겨울 얼음을 모아 두는 흙 돔, 화산은 모래를 녹이는 유리 터다.
    /// 자리는 구슬 다섯에서 모두 비어 있는 땅만 골랐다. 판과 문의 남쪽에는 화면을 가리지 않게 1m보다 낮은 것만 놓는다.
    /// </summary>
    public static class DesertPieces
    {
        private static readonly Color Wood = Hex("765640"), Pale = Hex("A07B58"), Bark = Hex("8C7660"), Hemp = Hex("8C7A5A"), Iron = Hex("3E3C46"), Cloth = Hex("CDB888");
        private static readonly Color Mud = Hex("A9764C"), Sand = Structures.Sandstone, Straw = Hex("C9B075"), Ice = Hex("A9CCDA"), Glass = Hex("6E9E8E"), Char = Hex("231E22");

        // 낮고 긴 것이 서는 자리. 셋째 값은 길이, 넷째 값은 방향
        private static readonly Vector4[] LowRows = { new Vector4(-5.6f, -17.1f, 4f, 2f), new Vector4(26.2f, -16.9f, 3.4f, -3f), new Vector4(-38.6f, 2.6f, 3.6f, 0f) };

        // 낮고 작은 것이 서는 자리
        private static readonly Vector4[] LowSpots = { new Vector4(5.4f, -16.9f, 2f, 8f), new Vector4(41.8f, -9.2f, 2f, -12f) };

        // 높고 긴 것이 서는 자리. 서쪽의 둘은 앞면이 판을 본다
        private static readonly Vector4[] TallRows = { new Vector4(-12.6f, -11.6f, 2.8f, -90f), new Vector4(-31.2f, 19.1f, 3.6f, 0f), new Vector4(-46f, 8.6f, 3f, -90f) };

        // 높고 작은 것이 서는 자리
        private static readonly Vector4[] TallSpots = { new Vector4(9.4f, -12.2f, 1.6f, -20f), new Vector4(20.3f, 2.2f, 1.6f, 14f), new Vector4(-42.6f, 19.9f, 1.6f, 0f), new Vector4(-24.9f, 15.4f, 1.6f, -10f) };

        /// <summary>장면이 서는 자리. 섬 본체의 바위와 선인장이 여기에 나지 않게 한다.</summary>
        public static IEnumerable<Vector2> Spots => LowRows.Concat(LowSpots).Concat(TallRows).Concat(TallSpots).Select(spot => V(spot.x, spot.y));

        public static void Dress(OrbWorlds world, OrbTheme theme)
        {
            switch (theme)
            {
                case OrbTheme.Plain:
                    Place(world, LowRows, "GardenPlots", 0.4f, 1.3f, GardenPlots);
                    Place(world, LowSpots, "DateMats", 0.3f, 1.2f, (m, _, seed) => DateMats(m, seed));
                    Place(world, TallRows, "WellSweep", 2f, 1.1f, (m, length, _) => WellSweep(m, length));
                    Place(world, TallSpots, "ClayHives", 1.3f, 1f, (m, _, seed) => ClayHives(m, seed));
                    break;
                case OrbTheme.Desert:
                    Place(world, LowRows, "DigPit", 0.4f, 1.3f, DigPit);
                    Place(world, LowSpots, "DigTools", 0.5f, 1.1f, (m, _, seed) => DigTools(m, seed));
                    Place(world, TallRows, "TombDoor", 1.9f, 1.3f, TombDoor);
                    Place(world, TallSpots, "SieveTripod", 1.8f, 1.5f, (m, _, _) => SieveTripod(m));
                    break;
                case OrbTheme.River:
                    Place(world, LowRows, "PapyrusSheaves", 0.6f, 1.2f, PapyrusSheaves);
                    Place(world, LowSpots, "SoakBasin", 0.5f, 1.2f, (m, _, seed) => SoakBasin(m, seed));
                    Place(world, TallRows, "SheetRack", 1.8f, 0.9f, SheetRack);
                    Place(world, TallSpots, "SheetPress", 1.2f, 1.1f, (m, _, _) => SheetPress(m));
                    break;
                case OrbTheme.Ice:
                    Place(world, LowRows, "IceTrays", 0.3f, 1.3f, IceTrays);
                    Place(world, LowSpots, "StrawIce", 0.7f, 1.1f, (m, _, seed) => StrawIce(m, seed));
                    Place(world, TallRows, "ShadeWall", 1.8f, 0.8f, ShadeWall);
                    Place(world, TallSpots, "IceDome", 2f, 1.8f, (m, _, _) => IceDome(m));
                    break;
                default:
                    Place(world, LowRows, "RawGlass", 0.6f, 1.2f, RawGlass);
                    Place(world, LowSpots, "CastingSlab", 0.5f, 1.2f, (m, _, seed) => CastingSlab(m, seed));
                    Place(world, TallRows, "FuelStack", 1.3f, 1.1f, FuelStack);
                    Place(world, TallSpots, "GlassKiln", 1.7f, 1.7f, (m, _, _) => GlassKiln(m));
                    break;
            }
        }

        private static void Place(OrbWorlds world, Vector4[] spots, string name, float tall, float deep, Action<LowPolyMesh, float, int> build)
        {
            for (int i = 0; i < spots.Length; i++)
            {
                Vector4 spot = spots[i];
                int seed = i * 3 + 1;
                Stand(world, name, V(spot.x, spot.y), spot.w, new Vector3(spot.z, tall, deep), m => build(m, spot.z, seed));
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
            land ??= DesertIsle.Plan();
            foot.y = Mathf.Max(foot.y, land.Height(at));
            GameObject thing = BuildKit.Model(world.Root, name, $"Orb_Desert_{world.Theme}_{name}_{Mathf.RoundToInt(at.x)}_{Mathf.RoundToInt(at.y)}", foot, yaw, build);
            OrbWorlds.Block(thing, Vector3.up * (size.y * 0.5f), size);
        }

        // 조각 밖의 땅 높이를 재는 데 쓴다
        private static IslandPlan land;

        private static Vector3 Round(float angle, float reach, float y = 0f) => new Vector3(Mathf.Cos(angle) * reach, y, Mathf.Sin(angle) * reach);

        // 앞뒤가 다 보이는 얇은 잎
        private static void Blade(LowPolyMesh m, Vector3 foot, Vector3 tip, float half, Color color)
        {
            Vector3 way = tip - foot, side = Vector3.Cross(way, new Vector3(0.4f, 0.2f, 1f)).normalized * half, middle = Vector3.Lerp(foot, tip, 0.5f) + Vector3.up * (way.magnitude * 0.1f);
            m.Quad(foot - side * 0.6f, foot + side * 0.6f, middle + side, middle - side, color);
            m.Quad(foot - side * 0.6f, middle - side, middle + side, foot + side * 0.6f, Shade(color, 0.85f));
            m.Tri(middle - side, middle + side, tip, Shade(color, 1.08f));
            m.Tri(middle - side, tip, middle + side, Shade(color, 0.92f));
        }

        // 가운데를 묶은 줄기 단
        private static void Bundle(LowPolyMesh m, Vector3 from, Vector3 to, float reach, Color color, int seed)
        {
            var random = new System.Random(seed);
            Vector3 way = (to - from).normalized, side = Vector3.Cross(way, Mathf.Abs(way.y) > 0.8f ? Vector3.right : Vector3.up).normalized, up = Vector3.Cross(side, way);
            for (int i = 0; i < 34; i++)
            {
                float angle = i * 2.399f, spread = Mathf.Sqrt((i + 0.5f) / 34f) * reach;
                Vector3 across = (side * Mathf.Cos(angle) + up * Mathf.Sin(angle)) * spread;
                m.Bar(new[] { from + across * 1.15f - way * Range(random, 0f, 0.07f), Vector3.Lerp(from, to, 0.5f) + across * 0.82f, to + across * 1.2f + way * Range(random, 0f, 0.09f) }, _ => reach * 0.13f, Shade(color, Range(random, 0.75f, 1.12f)), 5);
            }

            foreach (float t in new[] { 0.3f, 0.7f }) m.Coil(Vector3.Lerp(from, to, t), way, reach * 1.05f, 0.012f, 2, Hemp);
        }

        // ---------------------------------------------------------------- 평야: 오아시스 텃밭

        // 진흙 둑으로 칸을 나눈 밭. 칸마다 싹이 줄지어 났다
        private static void GardenPlots(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            int count = Mathf.RoundToInt(length / 1.15f);
            float cell = length / count;
            for (int i = 0; i < count; i++)
            {
                float x = -length * 0.5f + (i + 0.5f) * cell;
                m.Slab(new Vector3(x, 0.03f, 0f), new Vector3(cell * 0.86f, 0.09f, 1.08f), 0f, Hex("4F3A2A"), seed + i, 0.02f, 0.02f);
                for (int row = 0; row < 3; row++)
                    for (int k = 0; k < 5; k++)
                    {
                        Vector3 at = new Vector3(x + (row - 1) * cell * 0.27f + Range(random, -0.03f, 0.03f), 0.06f, -0.42f + k * 0.21f);
                        // 칸마다 다른 채소: 넓은 잎과 가는 잎
                        int leaves = i % 2 == 0 ? 7 : 11;
                        float reach = i % 2 == 0 ? 0.13f : 0.06f, tall = i % 2 == 0 ? 0.13f : 0.32f;
                        Color green = i % 2 == 0 ? Hex("5C7F3A") : Hex("7D9648");
                        for (int j = 0; j < leaves; j++) Blade(m, at, at + Round(j * 2.399f + k, reach * Range(random, 0.7f, 1.2f), tall * Range(random, 0.7f, 1.15f)), i % 2 == 0 ? 0.036f : 0.012f, Shade(green, Range(random, 0.8f, 1.15f)));
                    }
            }

            // 손으로 다진 둑
            for (int s = -1; s <= 1; s += 2) m.Bar(Enumerable.Range(0, 13).Select(i => new Vector3(Mathf.Lerp(-length * 0.5f, length * 0.5f, i / 12f), 0.05f, s * 0.6f + Mathf.Sin(i * 2.1f + s) * 0.03f)).ToList(), _ => 0.1f, Mud, 8);
            for (int i = 0; i <= count; i++) m.Bar(Enumerable.Range(0, 7).Select(k => new Vector3(-length * 0.5f + i * cell + Mathf.Sin(k * 1.7f + i) * 0.02f, 0.05f, Mathf.Lerp(-0.6f, 0.6f, k / 6f))).ToList(), _ => 0.085f, Shade(Mud, 0.94f), 8);
        }

        // 멍석에 널어 말리는 대추야자
        private static void DateMats(LowPolyMesh m, int seed)
        {
            var random = new System.Random(seed);
            for (int mat = 0; mat < 2; mat++)
            {
                float x = -0.5f + mat * 1.02f;
                for (int i = 0; i < 18; i++) m.Slab(new Vector3(x - 0.44f + i * 0.052f, 0.035f, 0f), new Vector3(0.05f, 0.02f, 1.04f), 0f, Shade(Straw, 0.75f + i * 7 % 5 * 0.06f), i + mat * 20, 0.004f, 0.006f);
                for (int i = 0; i < 95; i++)
                {
                    Vector3 at = new Vector3(x + Range(random, -0.37f, 0.37f), 0.065f, Range(random, -0.43f, 0.43f));
                    m.Blob(at, new Vector3(0.026f, 0.02f, 0.04f), Hex("4A2415"), i % 4 == 0 ? Hex("A3622F") : Hex("7A3D20"), i, 0.02f, 1);
                }
            }

            // 야자 줄기에 달린 채 쌓아 둔 송이
            for (int i = 0; i < 3; i++)
            {
                Vector3 stem = new Vector3(-0.3f + i * 0.34f, 0.12f, 0.66f);
                m.Tube(stem + new Vector3(0f, 0.05f, 0.16f), stem, 0.018f, 0.014f, 6, Pale, Pale);
                for (int k = 0; k < 36; k++) m.Blob(stem + new Vector3(Range(random, -0.13f, 0.13f), Range(random, -0.07f, 0.12f), Range(random, -0.14f, 0.04f)), new Vector3(0.027f, 0.036f, 0.027f), Hex("7A3D20"), Hex("B87A35"), k + i * 40, 0.02f, 1);
            }
        }

        // 진흙 추를 매단 장대로 물을 긷는 방아두레박
        private static void WellSweep(LowPolyMesh m, float length)
        {
            float pivot = length * 0.08f;
            for (int s = -1; s <= 1; s += 2)
            {
                m.Turned(new Vector3(pivot, -0.1f, s * 0.36f), Vector3.up, Mud, 14, new Vector2(0.24f, 0f), new Vector2(0.2f, 0.6f), new Vector2(0.15f, 1.36f), new Vector2(0.11f, 1.5f), new Vector2(0f, 1.52f));
            }

            m.Tube(new Vector3(pivot, 1.34f, -0.42f), new Vector3(pivot, 1.34f, 0.42f), 0.045f, 0.045f, 8, Wood, Wood);
            Vector3 low = new Vector3(length * 0.46f, 0.72f, 0f), high = new Vector3(-length * 0.44f, 2.3f, 0f);
            m.Bar(new[] { low, new Vector3(pivot, 1.41f, 0f), high }, t => Mathf.Lerp(0.062f, 0.03f, t), Pale, 8);
            m.Coil(new Vector3(pivot, 1.37f, 0f), new Vector3(1f, -0.7f, 0f), 0.09f, 0.016f, 4, Hemp);
            m.Blob(low + new Vector3(-0.02f, -0.02f, 0f), new Vector3(0.24f, 0.21f, 0.21f), Shade(Mud, 0.75f), Mud, 4, 0.1f, 3);
            // 웅덩이와 가죽 두레박
            Vector3 pool = new Vector3(high.x, 0f, 0f);
            m.Turned(pool, Vector3.up, Hex("2F5A60"), 18, new Vector2(0.38f, 0f), new Vector2(0.36f, 0.05f), new Vector2(0f, 0.055f));
            for (int i = 0; i < 11; i++) new Chunk(pool + Round(i * 0.571f, 0.42f, 0.06f), new Vector3(0.15f, 0.1f, 0.11f), Quaternion.Euler(0f, 90f - i * 32.7f, 5f), 50 + i, 7, 12).Draw(m, Shade(Sand, 0.8f + i % 3 * 0.1f), i);
            m.Tube(high, pool + Vector3.up * 0.72f, 0.012f, 0.012f, 5, Hemp, Hemp);
            m.Turned(pool + Vector3.up * 0.34f, Vector3.up, Hex("7A5136"), 14, new Vector2(0f, 0f), new Vector2(0.1f, 0.02f), new Vector2(0.16f, 0.14f), new Vector2(0.15f, 0.26f), new Vector2(0.13f, 0.26f), new Vector2(0.12f, 0.12f), new Vector2(0f, 0.1f));
            for (int i = 0; i < 3; i++) m.Tube(pool + Round(i * 2.094f, 0.145f, 0.59f), pool + Vector3.up * 0.74f, 0.008f, 0.008f, 4, Hemp, Hemp);
        }

        // 진흙 대롱을 쌓아 만든 벌집
        private static void ClayHives(LowPolyMesh m, int seed)
        {
            m.Slab(new Vector3(0f, 0.09f, 0f), new Vector3(1.5f, 0.2f, 0.86f), 0f, Shade(Mud, 0.8f), seed, 0.05f, 0.03f);
            for (int row = 0; row < 4; row++)
                for (int i = 0; i < 5 - row; i++)
                {
                    Vector3 at = new Vector3((i - (4 - row) * 0.5f) * 0.285f, 0.33f + row * 0.245f, i * 3 % 4 * 0.012f);
                    m.Tube(at + Vector3.forward * 0.4f, at + Vector3.back * 0.4f, 0.142f, 0.142f, 16, Shade(Mud, 0.86f + (i * 3 + row) % 4 * 0.07f), Shade(Mud, 0.9f + (i + row) % 3 * 0.07f));
                    // 구멍 난 마개
                    m.Turned(at + Vector3.back * 0.4f, Vector3.back, Shade(Mud, 1.12f), 16, new Vector2(0.128f, 0f), new Vector2(0.12f, 0.018f), new Vector2(0.026f, 0.02f), new Vector2(0.022f, -0.02f));
                    m.Turned(at + Vector3.back * 0.402f, Vector3.back, Char, 10, new Vector2(0.026f, 0f), new Vector2(0f, 0.004f));
                }

            for (int i = 0; i < 9; i++) m.Slab(new Vector3(-0.56f + i * 0.14f, 1.27f - Mathf.Abs(i - 4) * 0.1f, 0f), new Vector3(0.15f, 0.04f, 0.98f), 0f, Shade(Straw, 0.7f + i * 5 % 4 * 0.08f), 20 + i, 0.01f, 0.014f, Quaternion.Euler(0f, 0f, (4 - i) * 9f));
        }

        // ---------------------------------------------------------------- 사막: 묻힌 무덤을 파는 발굴터

        // 줄을 쳐 나눈 구덩이. 바닥에서 돌 바닥과 토막 난 기둥이 드러났다
        private static void DigPit(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            m.Slab(new Vector3(0f, 0.02f, 0f), new Vector3(length * 0.94f, 0.07f, 1.1f), 0f, Hex("7D5636"), seed, 0.03f, 0.03f);
            int tiles = Mathf.RoundToInt(length / 0.46f);
            for (int i = 0; i < tiles; i++)
                for (int k = 0; k < 2; k++)
                    if (random.Next(4) != 0) m.Slab(new Vector3(-length * 0.42f + i * length * 0.84f / (tiles - 1f), 0.055f, -0.24f + k * 0.44f), new Vector3(0.4f, 0.07f, 0.39f), Range(random, -3f, 3f), Shade(Sand, Range(random, 0.78f, 1.02f)), seed * 40 + i * 2 + k, 0.02f, 0.02f);
            m.Tube(new Vector3(-length * 0.2f, 0.17f, -0.1f), new Vector3(length * 0.06f, 0.18f, 0.12f), 0.17f, 0.16f, 14, Shade(Sand, 1.04f), Shade(Sand, 0.95f));
            // 파낸 흙 둔덕
            for (int s = -1; s <= 1; s += 2)
            {
                m.Blob(new Vector3(s * length * 0.08f, -0.03f, s * 0.7f), new Vector3(length * 0.5f, 0.19f, 0.2f), Hex("A87645"), Hex("C4965C"), seed * 9 + s, 0.22f, 4);
                for (int i = 0; i < length * 5f; i++) new Chunk(new Vector3(Range(random, -length * 0.45f, length * 0.45f), 0.12f, s * Range(random, 0.62f, 0.8f)), Vector3.one * Range(random, 0.03f, 0.07f), Quaternion.Euler(i * 31f, i * 57f, 0f), seed * 60 + i + s * 30, 7, 6).Draw(m, Shade(Hex("B07F4B"), Range(random, 0.8f, 1.05f)), i);
            }
            // 말뚝과 줄
            int posts = Mathf.RoundToInt(length / 1.1f) + 1;
            for (int i = 0; i < posts; i++)
            {
                float x = -length * 0.5f + i * length / (posts - 1f);
                for (int s = -1; s <= 1; s += 2)
                {
                    m.Tube(new Vector3(x, -0.1f, s * 0.62f), new Vector3(x, 0.46f, s * 0.62f), 0.02f, 0.017f, 6, Pale, Pale);
                    if (i > 0) m.Tube(new Vector3(x - length / (posts - 1f), 0.4f, s * 0.62f), new Vector3(x, 0.4f, s * 0.62f), 0.007f, 0.007f, 4, Cloth, Cloth);
                }

                m.Tube(new Vector3(x, 0.4f, -0.62f), new Vector3(x, 0.4f, 0.62f), 0.007f, 0.007f, 4, Cloth, Cloth);
            }
        }

        // 흙 바구니와 삽, 솔, 골라 놓은 석판 조각
        private static void DigTools(LowPolyMesh m, int seed)
        {
            foreach ((float x, float z, float reach) in new[] { (-0.62f, 0.1f, 0.3f), (-0.06f, 0.26f, 0.25f) })
            {
                m.Turned(new Vector3(x, 0f, z), Vector3.up, Shade(Straw, 0.55f), 14, new Vector2(reach * 0.7f, 0f), new Vector2(reach * 0.96f, 0.3f), new Vector2(reach * 0.86f, 0.3f), new Vector2(reach * 0.8f, 0.24f), new Vector2(0f, 0.24f));
                for (int row = 0; row < 8; row++) m.Coil(new Vector3(x, 0.02f + row * 0.038f, z), Vector3.up, Mathf.Lerp(reach * 0.72f, reach, row / 7f), 0.021f, 1, Shade(Straw, 0.75f + row % 3 * 0.09f));
                m.Blob(new Vector3(x, 0.26f, z), new Vector3(reach * 0.84f, 0.12f, reach * 0.84f), Hex("A87645"), Hex("C4965C"), seed, 0.1f, 2);
            }

            m.Tube(new Vector3(-0.9f, 0.05f, -0.42f), new Vector3(0.12f, 0.06f, -0.3f), 0.021f, 0.018f, 7, Pale, Pale);
            m.Slab(new Vector3(0.3f, 0.06f, -0.28f), new Vector3(0.38f, 0.02f, 0.24f), -7f, Iron, seed + 2, 0.02f, 0.01f);
            // 천 위에 맞춰 놓은 석판 조각
            m.Slab(new Vector3(0.62f, 0.02f, 0.14f), new Vector3(0.84f, 0.02f, 0.66f), 6f, Cloth, seed + 3, 0.02f, 0.03f);
            for (int i = 0; i < 6; i++) new Chunk(new Vector3(0.4f + i % 3 * 0.23f, 0.06f, 0f + i / 3 * 0.26f), new Vector3(0.11f, 0.035f, 0.12f), Quaternion.Euler(0f, i * 17f, 0f), seed * 8 + i, 7, 8).Draw(m, Shade(Sand, 0.85f + i % 3 * 0.1f), i);
        }

        // 모래 언덕에서 반쯤 드러난 무덤 문
        private static void TombDoor(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            for (int row = 0; row < 5; row++)
                for (int i = 0; i < 6; i++)
                {
                    float x = (i - 2.5f) * 0.42f + row % 2 * 0.12f;
                    if (Mathf.Abs(x) < 0.5f && row < 4) continue;
                    m.Slab(new Vector3(x, 0.16f + row * 0.32f, 0.2f), new Vector3(0.43f, 0.32f, 0.52f), 0f, Shade(Sand, Range(random, 0.78f, 1f)), seed * 30 + row * 6 + i, 0.03f, 0.02f);
                }

            for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 0.5f, 0.62f, -0.12f), new Vector3(0.24f, 1.3f, 0.26f), 0f, Shade(Sand, 1.05f), seed + 60 + s, 0.03f, 0.015f);
            m.Slab(new Vector3(0f, 1.38f, -0.13f), new Vector3(1.4f, 0.26f, 0.34f), 0f, Shade(Sand, 1.08f), seed + 62, 0.03f, 0.015f);
            m.Slab(new Vector3(0f, 1.6f, -0.12f), new Vector3(1.62f, 0.14f, 0.48f), 0f, Shade(Sand, 1.02f), seed + 63, 0.04f, 0.015f);
            m.Slab(new Vector3(0f, 0.6f, 0.14f), new Vector3(0.84f, 1.26f, 0.1f), 0f, Hex("1C1410"), seed + 64, 0.02f, 0f);
            // 옆으로 밀어 놓은 막음돌
            m.Slab(new Vector3(0.86f, 0.5f, -0.4f), new Vector3(0.74f, 1.02f, 0.13f), 0f, Shade(Sand, 0.86f), seed + 65, 0.04f, 0.02f, Quaternion.Euler(16f, -9f, 5f));
            // 문을 덮고 있던 모래
            // 알처럼 매끈해 보이지 않게 낮고 넓게 겹치고, 돌 결이 입혀지는 빛깔을 쓴다
            Color low = Shade(Sand, 0.82f), high = Shade(Sand, 1.06f);
            // 문 안으로 삐져나오지 않게 벽 뒤에 둔다
            m.Blob(new Vector3(0.1f, -0.25f, 0.88f), new Vector3(length * 0.52f, 1.42f, 0.5f), low, high, seed * 20, 0.34f, 4);
            m.Blob(new Vector3(-length * 0.16f, -0.2f, 1.04f), new Vector3(length * 0.4f, 0.86f, 0.62f), low, high, seed * 20 + 1, 0.34f, 4);
            m.Blob(new Vector3(length * 0.24f, -0.2f, 1.04f), new Vector3(length * 0.34f, 0.7f, 0.6f), low, high, seed * 20 + 2, 0.34f, 4);
            for (int s = -1; s <= 1; s += 2) m.Blob(new Vector3(s * length * 0.42f, -0.2f, 0.2f), new Vector3(0.6f, 0.68f, 0.74f), low, high, seed * 20 + 5 + s, 0.36f, 4);
            // 모래에 섞여 흘러내린 돌
            for (int i = 0; i < 14; i++)
            {
                float side = i % 2 * 2 - 1, size = Range(random, 0.05f, 0.13f);
                new Chunk(new Vector3(side * Range(random, 0.62f, length * 0.5f), size * 0.5f, Range(random, -0.72f, -0.4f)), new Vector3(size, size * 0.8f, size), Quaternion.Euler(0f, i * 47f, 8f), seed * 90 + i, 7, 10).Draw(m, Shade(Sand, Range(random, 0.75f, 0.98f)), i);
            }

            for (int i = 0; i < 3; i++) m.Slab(new Vector3(0f, 0.03f + i * 0.05f, -0.68f + i * 0.17f), new Vector3(0.86f - i * 0.04f, 0.1f, 0.2f), 0f, Shade(Sand, 0.84f + i * 0.05f), seed + 70 + i, 0.02f, 0.015f);
        }

        // 세 다리에 매달아 모래를 거르는 체
        private static void SieveTripod(LowPolyMesh m)
        {
            Vector3 top = new Vector3(0f, 1.9f, 0f);
            for (int i = 0; i < 3; i++) m.Tube(Round(i * 2.094f + 0.52f, 0.78f, -0.1f), top + Round(i * 2.094f + 3.66f, 0.12f, 0.12f), 0.036f, 0.027f, 7, Pale, Bark);
            m.Coil(top + Vector3.up * 0.02f, Vector3.up, 0.075f, 0.017f, 4, Hemp);
            const float level = 0.82f;
            for (int s = -1; s <= 1; s += 2)
            {
                m.Slab(new Vector3(s * 0.36f, level, 0f), new Vector3(0.05f, 0.14f, 0.62f), 0f, Wood, 5 + s, 0.008f, 0f);
                m.Slab(new Vector3(0f, level, s * 0.29f), new Vector3(0.72f, 0.14f, 0.05f), 0f, Wood, 9 + s, 0.008f, 0f);
                for (int z = -1; z <= 1; z += 2) m.Tube(new Vector3(s * 0.36f, level + 0.06f, z * 0.28f), top, 0.01f, 0.01f, 5, Hemp, Hemp);
            }

            for (int i = 0; i < 17; i++) m.Tube(new Vector3(-0.34f + i * 0.0425f, level - 0.05f, -0.28f), new Vector3(-0.34f + i * 0.0425f, level - 0.05f, 0.28f), 0.005f, 0.005f, 3, Iron, Iron);
            for (int i = 0; i < 14; i++) m.Tube(new Vector3(-0.35f, level - 0.05f, -0.27f + i * 0.0415f), new Vector3(0.35f, level - 0.05f, -0.27f + i * 0.0415f), 0.005f, 0.005f, 3, Iron, Iron);
            m.Blob(new Vector3(0.05f, level - 0.01f, 0.02f), new Vector3(0.23f, 0.08f, 0.18f), Hex("A87645"), Hex("C4965C"), 3, 0.12f, 2);
            m.Blob(new Vector3(0f, 0f, 0f), new Vector3(0.58f, 0.34f, 0.52f), Hex("B07F4B"), Hex("D6B079"), 4, 0.06f, 3);
        }

        // ---------------------------------------------------------------- 강: 갈대로 종이를 뜨는 곳

        // 베어 온 파피루스 단. 끝에 부챗살 같은 술이 달렸다
        private static void PapyrusSheaves(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            int count = Mathf.RoundToInt(length / 0.4f);
            for (int i = 0; i < count; i++)
            {
                float x = Mathf.Lerp(-length * 0.5f + 0.2f, length * 0.5f - 0.2f, i / (count - 1f));
                int layers = i % 3 == 1 ? 2 : 1;
                for (int k = 0; k < layers; k++)
                {
                    Vector3 from = new Vector3(x + Range(random, -0.05f, 0.05f), 0.17f + k * 0.27f, -0.5f), to = from + new Vector3(Range(random, -0.1f, 0.1f), Range(random, 0f, 0.05f), 0.86f);
                    Color green = Color.Lerp(Hex("6D8A45"), Hex("A9A25C"), Range(random, 0f, 1f));
                    Bundle(m, from, to, 0.155f, green, seed * 30 + i * 2 + k);
                    for (int j = 0; j < 44; j++)
                    {
                        Vector3 foot = to + Round(j * 2.399f, 0f) + new Vector3(Range(random, -0.13f, 0.13f), Range(random, -0.1f, 0.13f), 0.03f);
                        Blade(m, foot, foot + new Vector3(Range(random, -0.22f, 0.22f), Range(random, -0.1f, 0.24f), Range(random, 0.18f, 0.32f)), 0.007f, Shade(green, Range(random, 0.95f, 1.3f)));
                    }
                }
            }
        }

        // 줄기 켠 것을 불리는 돌 물통
        private static void SoakBasin(LowPolyMesh m, int seed)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                m.Slab(new Vector3(0f, 0.2f, s * 0.4f), new Vector3(1.7f, 0.46f, 0.17f), 0f, Shade(Sand, 0.92f), seed + s, 0.04f, 0.02f);
                m.Slab(new Vector3(s * 0.78f, 0.2f, 0f), new Vector3(0.17f, 0.46f, 0.7f), 0f, Shade(Sand, 0.86f), seed + 4 + s, 0.04f, 0.02f);
            }

            m.Slab(new Vector3(0f, 0.17f, 0f), new Vector3(1.42f, 0.34f, 0.66f), 0f, Hex("3E6A6A"), seed + 8, 0.005f, 0f);
            for (int i = 0; i < 20; i++) m.Slab(new Vector3(-0.56f + i * 0.057f, 0.355f + i % 3 * 0.006f, (i * 7 % 5 - 2) * 0.03f), new Vector3(0.042f, 0.012f, 0.5f), i * 37f % 16f - 8f, Shade(Hex("C9C58A"), 0.85f + i % 4 * 0.06f), seed + 10 + i, 0.004f, 0.003f);
            // 턱에 걸쳐 물을 빼는 줄기
            for (int i = 0; i < 7; i++) m.Tube(new Vector3(0.28f + i * 0.07f, 0.46f, -0.18f), new Vector3(0.3f + i * 0.075f, 0.08f, -0.72f), 0.016f, 0.014f, 5, Hex("A9A25C"), Hex("C9C58A"));
        }

        // 떠낸 종이를 줄에 널어 말린다
        private static void SheetRack(LowPolyMesh m, float length, int seed)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                m.Tube(new Vector3(s * length * 0.47f, -0.2f, -0.34f), new Vector3(s * length * 0.46f, 1.92f, 0.05f), 0.04f, 0.03f, 7, Bark, Pale);
                m.Tube(new Vector3(s * length * 0.47f, -0.2f, 0.34f), new Vector3(s * length * 0.46f, 1.92f, -0.05f), 0.04f, 0.03f, 7, Bark, Pale);
                m.Coil(new Vector3(s * length * 0.461f, 1.8f, 0f), Vector3.right, 0.062f, 0.013f, 4, Hemp);
            }

            m.Tube(new Vector3(-length * 0.5f, 1.82f, 0f), new Vector3(length * 0.5f, 1.84f, 0f), 0.03f, 0.027f, 7, Pale, Pale);
            m.Tube(new Vector3(-length * 0.47f, 0.92f, 0.14f), new Vector3(length * 0.47f, 0.94f, 0.14f), 0.024f, 0.022f, 7, Pale, Pale);
            int count = Mathf.RoundToInt(length / 0.6f);
            for (int i = 0; i < count; i++)
                for (int row = 0; row < 2; row++)
                {
                    if ((i + row * 2 + seed) % 5 == 4) continue;
                    float x = (i - (count - 1) * 0.5f) * (length * 0.86f / count), top = 1.8f - row * 0.9f, z = row * 0.14f - 0.035f, drop = 0.72f;
                    Color paper = Shade(Hex("DCCB97"), 0.88f + (i * 3 + row) % 4 * 0.05f);
                    const int steps = 5;
                    Vector3 Hem(int k, int side) => new Vector3(x + side * 0.23f, top - drop * k / steps, z - 0.05f * Mathf.Sin(k / (float)steps * 3f + i) - side * 0.018f * k);
                    for (int k = 0; k < steps; k++)
                    {
                        // 가로세로로 겹친 줄기 결이 보이게 칸마다 밝기를 달리한다
                        Color tone = Shade(paper, 0.95f + k % 2 * 0.07f);
                        m.Quad(Hem(k, -1), Hem(k, 1), Hem(k + 1, 1), Hem(k + 1, -1), tone);
                        m.Quad(Hem(k, -1), Hem(k + 1, -1), Hem(k + 1, 1), Hem(k, 1), Shade(tone, 0.88f));
                    }
                }
        }

        // 널 사이에 젖은 종이를 끼우고 돌로 누른다
        private static void SheetPress(LowPolyMesh m)
        {
            for (int s = -1; s <= 1; s += 2) m.Timber(new Vector3(s * 0.5f, 0.08f, -0.46f), new Vector3(s * 0.5f, 0.08f, 0.46f), 0.15f, 0.2f, Wood, 3 + s);
            for (int k = 0; k < 4; k++)
            {
                float y = 0.24f + k * 0.13f;
                for (int i = 0; i < 4; i++) m.Slab(new Vector3(0f, y, -0.33f + i * 0.22f), new Vector3(1.32f, 0.055f, 0.21f), 0f, Shade(Pale, 0.74f + (i * 3 + k) % 4 * 0.08f), k * 5 + i, 0.01f, 0.01f);
                if (k < 3) m.Slab(new Vector3(0.02f, y + 0.062f, 0f), new Vector3(1.14f, 0.05f, 0.74f), k * 2f - 2f, Hex("DCCB97"), 30 + k, 0.01f, 0.016f);
            }

            foreach ((float x, float z, float size, int seed) in new[] { (-0.34f, 0.04f, 0.27f, 1), (0.28f, -0.06f, 0.3f, 2), (0f, 0.16f, 0.2f, 3) })
                new Chunk(new Vector3(x, 0.66f + size * 0.6f, z), new Vector3(size, size * 0.72f, size * 0.85f), Quaternion.Euler(0f, seed * 50f, 0f), 70 + seed, 7, 26).Draw(m, Shade(Sand, 0.8f + seed * 0.06f), seed);
        }

        // ---------------------------------------------------------------- 얼음: 겨울 얼음을 모으는 흙 돔

        // 밤새 물을 얼리는 얕은 못. 언 것을 깨어 옆에 쌓았다
        private static void IceTrays(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            int count = Mathf.RoundToInt(length / 1.2f);
            float cell = length / count;
            for (int i = 0; i < count; i++)
            {
                float x = -length * 0.5f + (i + 0.5f) * cell;
                m.Slab(new Vector3(x, 0.02f, 0f), new Vector3(cell * 0.84f, 0.12f, 0.98f), 0f, Shade(Ice, 0.8f), seed + i, 0.01f, 0f);
                // 금 간 얼음판
                int plates = i == seed % count ? 5 : 9;
                for (int k = 0; k < plates; k++) new Chunk(new Vector3(x + (k % 3 - 1) * cell * 0.26f + Range(random, -0.02f, 0.02f), 0.09f, (k / 3 - 1) * 0.31f), new Vector3(cell * 0.145f, 0.035f, 0.165f), Quaternion.Euler(Range(random, -5f, 5f), Range(random, -14f, 14f), Range(random, -5f, 5f)), seed * 50 + i * 10 + k, 7, 6).Draw(m, Shade(Ice, Range(random, 0.92f, 1.12f)), k);
            }

            for (int s = -1; s <= 1; s += 2) m.Bar(Enumerable.Range(0, 15).Select(i => new Vector3(Mathf.Lerp(-length * 0.5f, length * 0.5f, i / 14f), 0.07f, s * 0.57f + Mathf.Sin(i * 1.9f) * 0.015f)).ToList(), _ => 0.105f, Mud, 8);
            for (int i = 0; i <= count; i++) m.Bar(Enumerable.Range(0, 5).Select(k => new Vector3(-length * 0.5f + i * cell, 0.07f, Mathf.Lerp(-0.57f, 0.57f, k / 4f))).ToList(), _ => 0.09f, Shade(Mud, 0.92f), 8);
        }

        // 짚으로 싸서 옮기는 얼음 토막
        private static void StrawIce(LowPolyMesh m, int seed)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < 9; i++) m.Timber(new Vector3(-0.92f + i * 0.23f, 0.05f, -0.5f), new Vector3(-0.92f + i * 0.23f, 0.05f, 0.5f), 0.09f, 0.05f, Shade(Pale, 0.75f + i * 5 % 4 * 0.08f), i);
            foreach ((float x, float y, float z, float half) in new[] { (-0.52f, 0.27f, 0.05f, 0.23f), (0.02f, 0.26f, -0.04f, 0.22f), (0.55f, 0.27f, 0.06f, 0.23f), (-0.24f, 0.62f, 0.03f, 0.18f) })
                new Chunk(new Vector3(x, y, z), new Vector3(half, half * 0.82f, half), Quaternion.Euler(0f, Range(random, -12f, 12f), 0f), seed * 10 + Mathf.RoundToInt(x * 10f), 4, 14).Draw(m, Shade(Ice, Range(random, 0.92f, 1.1f)), 1);
            for (int i = 0; i < 260; i++)
            {
                Vector3 foot = new Vector3(Range(random, -0.95f, 0.95f), 0f, Range(random, -0.46f, 0.46f));
                bool isOnTop = Mathf.Abs(foot.x + 0.24f) < 0.2f;
                foot.y = i % 3 == 0 ? 0.09f : isOnTop ? 0.78f : 0.47f;
                if (i % 3 != 0 && foot.x > 0.35f) foot.y = 0.48f;
                Blade(m, foot, foot + new Vector3(Range(random, -0.2f, 0.2f), Range(random, -0.05f, 0.05f), Range(random, -0.2f, 0.2f)), 0.007f, Shade(Straw, Range(random, 0.75f, 1.12f)));
            }
        }

        // 낮 볕을 가려 못을 얼게 하는 높은 흙벽
        private static void ShadeWall(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            int bays = Mathf.RoundToInt(length / 0.42f);
            for (int row = 0; row < 7; row++)
                for (int i = 0; i < bays; i++)
                {
                    float x = -length * 0.5f + (i + 0.5f) * length / bays + (row % 2 - 0.5f) * 0.12f, y = 0.14f + row * 0.27f;
                    // 위쪽 한 귀퉁이가 허물어졌다
                    if (row > 4 && i > bays - 2 - (row - 4)) continue;
                    m.Slab(new Vector3(x, y, 0f), new Vector3(length / bays * 1.02f, 0.28f, 0.42f - row * 0.028f), 0f, Shade(Mud, Range(random, 0.86f, 1.1f)), seed * 60 + row * 12 + i, 0.05f, 0.022f);
                }

            // 벽을 받치는 버팀 기둥
            for (int i = 0; i < 3; i++) m.Turned(new Vector3((i - 1) * length * 0.36f, -0.1f, 0.18f), Vector3.up, Shade(Mud, 0.9f), 10, new Vector2(0.27f, 0f), new Vector2(0.2f, 0.8f), new Vector2(0.12f, 1.5f), new Vector2(0f, 1.6f));
            for (int i = 0; i < 11; i++) m.Blob(new Vector3(-length * 0.5f + i * length / 10f, 0f, -0.22f), new Vector3(0.24f, 0.09f, 0.16f), Hex("CBDDEF"), Hex("EDF3F7"), seed + i, 0.12f, 2);
            new Chunk(new Vector3(length * 0.42f, 0.1f, -0.5f), new Vector3(0.2f, 0.14f, 0.16f), Quaternion.Euler(8f, 30f, 0f), seed, 7, 16).Draw(m, Mud, 1);
        }

        // 층층이 좁아지는 흙 돔. 속은 땅 밑 얼음 창고다
        private static void IceDome(LowPolyMesh m)
        {
            var profile = new List<Vector2> { new Vector2(0.98f, -0.2f) };
            const int tiers = 9;
            for (int i = 0; i < tiers; i++)
            {
                float t = i / (float)tiers, reach = 0.96f * Mathf.Pow(1f - t, 0.62f) + 0.05f;
                profile.Add(new Vector2(reach, 0.06f + t * 2.05f));
                profile.Add(new Vector2(reach * 0.985f, 0.06f + (t + 0.8f / tiers) * 2.05f));
            }

            profile.Add(new Vector2(0.12f, 2.16f));
            profile.Add(new Vector2(0.08f, 2.28f));
            profile.Add(new Vector2(0f, 2.3f));
            m.Turned(Vector3.zero, Vector3.up, Mud, 28, profile.ToArray());
            // 허리를 굽혀 드나드는 문
            m.Slab(new Vector3(0f, 0.36f, -0.88f), new Vector3(0.44f, 0.74f, 0.22f), 0f, Hex("1C1410"), 2, 0.05f, 0f);
            for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 0.3f, 0.38f, -0.93f), new Vector3(0.17f, 0.84f, 0.32f), 0f, Shade(Mud, 1.08f), 4 + s, 0.04f, 0.02f);
            m.Slab(new Vector3(0f, 0.85f, -0.92f), new Vector3(0.82f, 0.17f, 0.36f), 0f, Shade(Mud, 1.08f), 8, 0.04f, 0.02f);
            for (int i = 0; i < 4; i++) new Chunk(new Vector3(-0.24f + i * 0.17f, 0.07f, -1.14f - i % 2 * 0.1f), new Vector3(0.09f, 0.07f, 0.08f), Quaternion.Euler(0f, i * 40f, 0f), 20 + i, 5, 8).Draw(m, Ice, i);
        }

        // ---------------------------------------------------------------- 화산: 모래를 녹이는 유리 터

        // 가마에서 깨어 낸 날유리 덩이
        private static void RawGlass(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < length * 9f; i++)
            {
                float x = Range(random, -length * 0.47f, length * 0.47f), z = Range(random, -0.4f, 0.4f), size = Range(random, 0.1f, 0.25f) * (1f - Mathf.Abs(z) * 0.7f);
                new Chunk(new Vector3(x, size * 0.5f, z), new Vector3(size, size * Range(random, 0.7f, 1.3f), size * 0.85f), Quaternion.Euler(Range(random, -25f, 25f), Range(random, 0f, 360f), Range(random, -25f, 25f)), seed * 70 + i, 12, 2).Draw(m, Color.Lerp(Shade(Glass, 0.62f), Hex("B9DCCB"), Range(random, 0f, 1f)), i);
            }

            for (int i = 0; i < length * 14f; i++)
            {
                Vector3 at = new Vector3(Range(random, -length * 0.5f, length * 0.5f), 0.025f, Range(random, -0.62f, 0.55f));
                float size = Range(random, 0.03f, 0.08f), turn = Range(random, 0f, 6f);
                m.Tri(at + Round(turn, size), at + Round(turn + 4f, size), at + Round(turn + 2.2f, size * 0.8f, 0.02f), Shade(Glass, Range(random, 0.8f, 1.4f)));
                m.Tri(at + Round(turn, size), at + Round(turn + 2.2f, size * 0.8f, 0.02f), at + Round(turn + 4f, size), Shade(Glass, Range(random, 0.7f, 1.1f)));
            }
        }

        // 돌판에 부어 굳힌 유리와 집게
        private static void CastingSlab(LowPolyMesh m, int seed)
        {
            m.Slab(new Vector3(0f, 0.16f, 0f), new Vector3(1.7f, 0.34f, 0.92f), 0f, Hex("5F565A"), seed, 0.06f, 0.03f);
            for (int i = 0; i < 6; i++)
            {
                Vector3 at = new Vector3(-0.52f + i % 3 * 0.44f, 0.335f, -0.2f + i / 3 * 0.4f);
                m.Turned(at, Vector3.up, Char, 16, new Vector2(0.165f, 0f), new Vector2(0.16f, 0.024f), new Vector2(0.135f, 0.024f));
                if (i != 4) m.Turned(at, Vector3.up, Color.Lerp(Glass, Hex("B9DCCB"), i * 3 % 5 * 0.2f), 16, new Vector2(0.14f, 0f), new Vector2(0.13f, 0.03f), new Vector2(0.08f, 0.044f), new Vector2(0f, 0.048f));
            }

            for (int s = -1; s <= 1; s += 2) m.Bar(new[] { new Vector3(0.94f + s * 0.05f, 0.03f, -0.56f), new Vector3(0.72f - s * 0.012f, 0.4f, -0.2f), new Vector3(0.6f - s * 0.04f, 0.4f, 0.04f), new Vector3(0.56f, 0.4f, 0.12f) }, _ => 0.014f, Iron, 6);
            for (int i = 0; i < 3; i++) m.Tube(new Vector3(-0.8f + i * 0.09f, 0.03f, -0.62f), new Vector3(0.4f + i * 0.05f, 0.03f, -0.56f + i * 0.02f), 0.014f, 0.014f, 6, Iron, Hex("6C707C"));
        }

        // 가마에 땔 마른 줄기 단을 쌓아 두었다
        private static void FuelStack(LowPolyMesh m, float length, int seed)
        {
            for (int row = 0; row < 3; row++)
            {
                int count = Mathf.RoundToInt(length / 0.44f) - row;
                for (int i = 0; i < count; i++)
                {
                    Vector3 at = new Vector3((i - (count - 1) * 0.5f) * 0.43f, 0.22f + row * 0.37f, 0f);
                    Bundle(m, at + Vector3.back * 0.46f, at + Vector3.forward * 0.46f, 0.2f, Color.Lerp(Bark, Straw, (i * 3 + row * 2) % 5 * 0.2f), seed * 20 + row * 8 + i);
                }
            }

            for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(s * length * 0.49f, -0.2f, 0f), new Vector3(s * length * 0.51f, 1.24f, 0f), 0.04f, 0.032f, 7, Wood, Pale);
        }

        // 옆구리로 불을 때는 벽돌 유리 가마. 불은 꺼졌다
        private static void GlassKiln(LowPolyMesh m)
        {
            m.Turned(Vector3.down * 0.1f, Vector3.up, Hex("6E4632"), 22, new Vector2(0.86f, 0f), new Vector2(0.84f, 0.95f), new Vector2(0.72f, 1.32f), new Vector2(0.44f, 1.62f), new Vector2(0.16f, 1.72f), new Vector2(0.13f, 1.68f), new Vector2(0f, 1.5f));
            for (int row = 0; row < 10; row++)
            {
                float y = 0.07f + row * 0.165f, reach = row < 6 ? 0.9f : 0.9f * Mathf.Sqrt(Mathf.Max(0.06f, 1f - Mathf.Pow((row - 5.3f) / 4.9f, 2f)));
                int count = Mathf.Max(6, Mathf.RoundToInt(reach * 17f));
                for (int i = 0; i < count; i++)
                {
                    float angle = (i + row % 2 * 0.5f) * Mathf.PI * 2f / count, front = Mathf.Abs(Mathf.DeltaAngle(angle * Mathf.Rad2Deg, 270f));
                    // 아래는 아궁이, 위는 유리를 떠내는 창
                    if ((row < 3 && front < 18f) || (row == 5 && front < 15f)) continue;
                    m.Slab(Round(angle, reach, y), new Vector3(Mathf.PI * 2f * reach / count * 0.95f, 0.15f, 0.19f), 90f - angle * Mathf.Rad2Deg, Shade(Hex("9C6B4A"), 0.7f + (i * 7 + row * 3) % 6 * 0.08f), row * 30 + i, 0.014f, 0.014f);
                }
            }

            m.Slab(new Vector3(0f, 0.24f, -0.83f), new Vector3(0.48f, 0.5f, 0.1f), 0f, Hex("140F0E"), 3, 0.04f, 0f);
            m.Slab(new Vector3(0f, 0.9f, -0.83f), new Vector3(0.42f, 0.17f, 0.1f), 0f, Hex("140F0E"), 4, 0.02f, 0f);
            m.Slab(new Vector3(0f, 0.76f, -1f), new Vector3(0.62f, 0.09f, 0.3f), 0f, Hex("5F565A"), 5, 0.02f, 0.01f);
            // 창턱에 흘러내려 굳은 유리
            for (int i = 0; i < 5; i++) m.Tube(new Vector3(-0.2f + i * 0.1f, 0.82f, -1.12f), new Vector3(-0.2f + i * 0.1f, 0.6f - i * 3 % 4 * 0.07f, -1.17f), 0.028f, 0.012f, 7, Glass, Hex("B9DCCB"));
            for (int i = 0; i < 10; i++) m.Slab(new Vector3(-0.32f + i * 0.07f, 0.03f, -1.08f - i * 3 % 4 * 0.06f), new Vector3(0.12f, 0.06f, 0.08f), i * 41f, Shade(Char, 0.9f + i % 3 * 0.25f), 60 + i, 0.015f, 0.015f);
        }
    }
}
