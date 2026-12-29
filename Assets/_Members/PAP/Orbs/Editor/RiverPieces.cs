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
    /// 강 섬에 구슬을 꽂았을 때 조각마다 서는 장면. 평야는 방앗간 집의 가을걷이, 사막은 흙벽돌을 굽는 곳,
    /// 강은 갈대밭의 뗏목 나루, 얼음은 나무꾼의 겨울 터, 화산은 숯 굽는 곳이다.
    /// 자리는 구슬 다섯에서 모두 비어 있는 땅만 골랐다. 판 남쪽에는 화면을 가리지 않게 1m보다 낮은 것만 놓는다.
    /// </summary>
    public static class RiverPieces
    {
        private static readonly Color Bark = Hex("6E5846"), Pale = Hex("8C7660"), Plank = Hex("A07B58"), Hemp = Hex("8C7A5A"), Straw = Hex("D0AE5C");
        private static readonly Color Stone = Hex("8B8F88"), Mud = Hex("B5623C"), Snow = Hex("DDE7EF"), Ice = Hex("9CC3D6"), Ash = Hex("4E474A"), Char = Hex("231E22");

        // 물웅덩이 둘레: 남쪽 턱, 서쪽 가장자리, 동남쪽 모서리. 남쪽 턱은 가운데의 큰 나무에 가리지 않게 서쪽으로 비켰다
        private static readonly Vector2 PondSouth = V(-5f, -16.9f), PondWest = V(-9.5f, -11.2f), PondCorner = V(11.4f, -14.9f);

        // 동쪽 단: 동쪽 벼랑 끝과 남쪽 턱
        private static readonly Vector2 StepEast = V(41.2f, -9.2f), StepSouth = V(33.4f, -12.7f);

        // 북쪽 벼랑 위: 북쪽 끝과 서북쪽 모서리
        private static readonly Vector2 CliffNorth = V(-14.5f, 26.6f), CliffWest = V(-28.3f, 23.3f);

        public static void Dress(OrbWorlds world, OrbTheme theme)
        {
            switch (theme)
            {
                case OrbTheme.Plain:
                    Stand(world, "Wattle", PondSouth, 2f, new Vector3(4.4f, 0.9f, 0.4f), m => Wattle(m, 4.4f, 1));
                    Stand(world, "Stooks", PondWest, 90f, new Vector3(2.2f, 1f, 1f), m => Stooks(m, 2.2f, 2));
                    Stand(world, "Millstones", PondCorner, -14f, new Vector3(2.2f, 1.3f, 1.3f), Millstones);
                    Stand(world, "Stooks", StepEast, 90f, new Vector3(3.4f, 1f, 1f), m => Stooks(m, 3.4f, 4));
                    Stand(world, "Wattle", StepSouth, -2f, new Vector3(3.8f, 0.9f, 0.4f), m => Wattle(m, 3.8f, 5));
                    Stand(world, "Stooks", CliffNorth, 0f, new Vector3(4.6f, 1f, 1f), m => Stooks(m, 4.6f, 6));
                    Stand(world, "Millstones", CliffWest, 12f, new Vector3(2.2f, 1.3f, 1.3f), Millstones);
                    break;
                case OrbTheme.Desert:
                    Stand(world, "BrickRows", PondSouth, 1f, new Vector3(4.4f, 0.6f, 1f), m => BrickRows(m, 4.4f, 1));
                    Stand(world, "Awning", PondWest, 90f, new Vector3(2.2f, 2f, 1.3f), Awning);
                    Stand(world, "BrickKiln", PondCorner, 0f, new Vector3(2f, 1.8f, 2f), BrickKiln);
                    Stand(world, "Awning", StepEast, 90f, new Vector3(2.2f, 2f, 1.3f), Awning);
                    Stand(world, "BrickRows", StepSouth, 0f, new Vector3(3.8f, 0.6f, 1f), m => BrickRows(m, 3.8f, 5));
                    Stand(world, "BrickRows", CliffNorth, 0f, new Vector3(4.4f, 0.6f, 1f), m => BrickRows(m, 4.4f, 8));
                    Stand(world, "BrickKiln", CliffWest, 0f, new Vector3(2f, 1.8f, 2f), BrickKiln);
                    break;
                case OrbTheme.River:
                    Stand(world, "Raft", PondSouth, 88f, new Vector3(1.7f, 0.6f, 3f), Raft);
                    Stand(world, "ReedBank", PondWest, 90f, new Vector3(2.4f, 0.8f, 1f), m => ReedBank(m, 2.6f, 2));
                    Stand(world, "RopePosts", PondCorner, 10f, new Vector3(2.2f, 1.1f, 0.9f), RopePosts);
                    Stand(world, "ReedBank", StepEast, 90f, new Vector3(3.4f, 0.8f, 1f), m => ReedBank(m, 3.6f, 4));
                    Stand(world, "Raft", StepSouth, 91f, new Vector3(1.7f, 0.6f, 3f), Raft);
                    Stand(world, "ReedBank", CliffNorth, 0f, new Vector3(4.8f, 0.8f, 0.9f), m => ReedBank(m, 5f, 6));
                    Stand(world, "RopePosts", CliffWest, -8f, new Vector3(2.2f, 1.1f, 0.9f), RopePosts);
                    break;
                case OrbTheme.Ice:
                    Stand(world, "LogStack", PondSouth, 0f, new Vector3(4.2f, 0.8f, 1f), m => LogStack(m, 3, 2, true, 1));
                    Stand(world, "SawHorse", PondWest, 90f, new Vector3(2.4f, 1.1f, 0.9f), SawHorse);
                    Stand(world, "StuckWheel", PondCorner, 8f, new Vector3(2.4f, 1.7f, 1f), StuckWheel);
                    Stand(world, "LogStack", StepEast, 90f, new Vector3(2.8f, 1.2f, 1f), m => LogStack(m, 2, 4, true, 4));
                    Stand(world, "LogStack", StepSouth, 0f, new Vector3(4.2f, 0.8f, 1f), m => LogStack(m, 3, 2, true, 5));
                    Stand(world, "LogStack", CliffNorth, 0f, new Vector3(4.2f, 1.2f, 1f), m => LogStack(m, 3, 4, true, 6));
                    Stand(world, "SawHorse", CliffWest, -10f, new Vector3(2.4f, 1.1f, 0.9f), SawHorse);
                    break;
                default:
                    Stand(world, "CharLogs", PondSouth, 0f, new Vector3(4.2f, 0.8f, 1f), m => LogStack(m, 3, 2, false, 1));
                    Stand(world, "CharFrame", PondWest, 90f, new Vector3(2.4f, 1.8f, 1.2f), CharFrame);
                    Stand(world, "CharcoalMound", PondCorner, 20f, new Vector3(2f, 1.4f, 2f), CharcoalMound);
                    Stand(world, "CharFrame", StepEast, 90f, new Vector3(2.4f, 1.8f, 1.2f), CharFrame);
                    Stand(world, "CharLogs", StepSouth, 0f, new Vector3(4.2f, 0.8f, 1f), m => LogStack(m, 3, 2, false, 5));
                    Stand(world, "CharLogs", CliffNorth, 0f, new Vector3(4.2f, 1.2f, 1f), m => LogStack(m, 3, 4, false, 6));
                    Stand(world, "CharcoalMound", CliffWest, -30f, new Vector3(2f, 1.4f, 2f), CharcoalMound);
                    break;
            }
        }

        // 조각 안쪽이면 풀과 나무가 비켜 나도록 Set으로 세운다. 가장자리에 걸친 자리는 바로 놓는다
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
            land ??= RiverIsle.Plan();
            foot.y = Mathf.Max(foot.y, land.Height(at));
            GameObject thing = BuildKit.Model(world.Root, name, $"Orb_River_{world.Theme}_{name}_{Mathf.RoundToInt(at.x)}", foot, yaw, build);
            OrbWorlds.Block(thing, Vector3.up * (size.y * 0.5f), size);
        }

        // 조각 밖의 땅 높이를 재는 데 쓴다
        private static IslandPlan land;

        private static Vector3 Round(float angle, float reach, float y = 0f) => new Vector3(Mathf.Cos(angle) * reach, y, Mathf.Sin(angle) * reach);

        // 앞뒤가 다 보이는 얇은 잎. 끝으로 갈수록 좁아지고 휜다
        private static void Blade(LowPolyMesh m, Vector3 foot, Vector3 tip, float half, Color color)
        {
            Vector3 way = tip - foot, side = Vector3.Cross(way, new Vector3(0.4f, 0f, 1f)).normalized * half, middle = Vector3.Lerp(foot, tip, 0.55f) + Vector3.up * (way.magnitude * 0.07f);
            m.Quad(foot - side, foot + side, middle + side * 0.8f, middle - side * 0.8f, color);
            m.Quad(foot - side, middle - side * 0.8f, middle + side * 0.8f, foot + side, Shade(color, 0.85f));
            m.Tri(middle - side * 0.8f, middle + side * 0.8f, tip, Shade(color, 1.08f));
            m.Tri(middle - side * 0.8f, tip, middle + side * 0.8f, Shade(color, 0.92f));
        }

        // ---------------------------------------------------------------- 평야: 방앗간 집의 가을걷이

        // 버들가지를 말뚝 사이로 엮은 낮은 울타리
        private static void Wattle(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            int posts = Mathf.RoundToInt(length / 0.5f) + 1;
            float gap = length / (posts - 1);
            for (int i = 0; i < posts; i++)
            {
                float x = -length * 0.5f + i * gap;
                m.Tube(new Vector3(x, -0.2f, 0f), new Vector3(x + Range(random, -0.03f, 0.03f), Range(random, 0.74f, 0.92f), Range(random, -0.03f, 0.03f)), 0.036f, 0.028f, 6, Bark, Pale);
            }

            for (int row = 0; row < 11; row++)
            {
                // 끝이 삭아 위쪽 가지는 짧다
                int last = posts - (row > 7 ? random.Next(1, 4) : 0);
                var line = new List<Vector3>();
                for (int i = 0; i < last; i++) line.Add(new Vector3(-length * 0.5f + i * gap, 0.06f + row * 0.06f + Range(random, -0.01f, 0.01f), ((i + row) % 2 * 2 - 1) * 0.05f));
                float thick = Range(random, 0.018f, 0.026f);
                m.Bar(line, _ => thick, Shade(Bark, Range(random, 0.85f, 1.25f)), 5);
            }
        }

        // 베어 묶어 세워 둔 밀단
        private static void Stooks(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            int count = Mathf.RoundToInt(length / 0.72f);
            for (int s = 0; s < count; s++)
            {
                var at = new Vector3(Mathf.Lerp(-length * 0.5f + 0.36f, length * 0.5f - 0.36f, count == 1 ? 0.5f : s / (count - 1f)), 0f, Range(random, -0.16f, 0.16f));
                for (int i = 0; i < 90; i++)
                {
                    float angle = i * 2.399f, spread = Mathf.Sqrt((i + 0.5f) / 90f);
                    Vector3 foot = at + Round(angle, spread * 0.27f, -0.03f), waist = at + Round(angle, spread * 0.1f, 0.55f), tip = at + Round(angle + 0.2f, spread * 0.3f, Range(random, 0.84f, 0.98f));
                    Color tone = Shade(Straw, Range(random, 0.62f, 1f));
                    Blade(m, foot, waist, 0.011f, tone);
                    Blade(m, waist, tip, 0.015f, Shade(tone, 1.08f));
                }

                m.Coil(at + Vector3.up * 0.55f, Vector3.up, 0.115f, 0.02f, 2, Hemp);
            }
        }

        // 닳아서 뺀 맷돌 둘과 밀가루 자루
        private static void Millstones(LowPolyMesh m)
        {
            Wheel(new Vector3(-0.42f, 0.12f, 0.1f), Quaternion.Euler(0f, 14f, 0f), 1);
            Wheel(new Vector3(0.36f, 0.58f, 0.42f), Quaternion.Euler(-68f, 8f, 0f), 2);
            foreach ((float x, float z, float size, int seed) in new[] { (0.62f, -0.32f, 0.3f, 3), (1f, -0.05f, 0.27f, 4), (-0.5f, 0.02f, 0.25f, 5) })
            {
                float ground = seed == 5 ? 0.26f : 0f;
                m.Blob(new Vector3(x, ground + size * 0.72f, z), new Vector3(size, size * 0.95f, size * 0.82f), Shade(Hex("CDB888"), 0.72f), Hex("CDB888"), seed, 0.09f, 3);
                m.Turned(new Vector3(x, ground + size * 1.5f, z), new Vector3(0.1f, 1f, 0.05f), Hex("CDB888"), 9, new Vector2(size * 0.28f, 0f), new Vector2(size * 0.14f, size * 0.22f), new Vector2(size * 0.3f, size * 0.46f), new Vector2(0f, size * 0.42f));
                m.Coil(new Vector3(x, ground + size * 1.72f, z), new Vector3(0.1f, 1f, 0.05f), size * 0.16f, 0.014f, 2, Hemp);
            }

            void Wheel(Vector3 at, Quaternion turn, int seed)
            {
                const int sides = 28;
                Vector3[] Ring(float reach, float y) => Enumerable.Range(0, sides).Select(i => at + turn * Round(i * Mathf.PI * 2f / sides, reach * (1f + (i * 7 + seed) % 5 * 0.006f), y)).ToArray();
                m.Loft(new List<Vector3[]> { Ring(0.09f, -0.11f), Ring(0.56f, -0.12f), Ring(0.6f, -0.08f), Ring(0.6f, 0.08f), Ring(0.56f, 0.12f), Ring(0.13f, 0.1f), Ring(0.1f, 0.02f), Ring(0.1f, -0.06f) }, Shade(Stone, 1.05f));
                // 갈리는 면에 판 홈
                for (int i = 0; i < 10; i++) m.Slab(at + turn * Round(i * 0.628f, 0.35f, 0.112f), new Vector3(0.36f, 0.012f, 0.026f), 0f, Shade(Stone, 0.6f), i, 0.003f, 0f, turn * Quaternion.Euler(0f, -i * 36f + 14f, 0f));
            }
        }

        // ---------------------------------------------------------------- 사막: 흙벽돌을 굽는 곳

        // 두 줄로 엇기대어 말리는 흙벽돌
        private static void BrickRows(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            for (int row = 0; row < 2; row++)
            {
                int count = Mathf.RoundToInt(length / 0.2f);
                for (int i = 0; i < count; i++)
                {
                    if (random.Next(14) == 0) continue;
                    float x = -length * 0.5f + 0.1f + i * 0.2f, z = row * 0.52f - 0.26f + Range(random, -0.02f, 0.02f);
                    Color tone = Shade(Mud, Range(random, 0.78f, 1.12f));
                    m.Slab(new Vector3(x, 0.15f, z), new Vector3(0.11f, 0.3f, 0.42f), Range(random, -5f, 5f), tone, seed * 50 + row * 40 + i, 0.012f, 0.012f, Quaternion.Euler(0f, Range(random, -5f, 5f), 9f));
                    if (i % 3 != 0 && i > count / 3) m.Slab(new Vector3(x, 0.36f, z), new Vector3(0.19f, 0.11f, 0.4f), 0f, Shade(tone, 1.06f), seed * 50 + row * 40 + i + 9, 0.012f, 0.012f);
                }
            }

            // 벽돌을 찍던 나무틀
            Vector3 at = new Vector3(length * 0.5f + 0.1f, 0.06f, -0.3f);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Timber(at + new Vector3(-0.26f, 0f, s * 0.13f), at + new Vector3(0.26f, 0f, s * 0.13f), 0.03f, 0.1f, Plank, seed + s);
                m.Timber(at + new Vector3(s * 0.2f, 0f, -0.14f), at + new Vector3(s * 0.2f, 0f, 0.14f), 0.03f, 0.1f, Plank, seed + 4 + s);
            }
        }

        // 벽돌로 쌓은 둥근 가마. 앞에 아궁이가 있다
        private static void BrickKiln(LowPolyMesh m)
        {
            m.Turned(Vector3.down * 0.1f, Vector3.up, Shade(Mud, 0.6f), 20, new Vector2(0.88f, 0f), new Vector2(0.86f, 0.8f), new Vector2(0.66f, 1.4f), new Vector2(0.36f, 1.72f), new Vector2(0.24f, 1.72f), new Vector2(0.2f, 1.4f), new Vector2(0f, 1.4f));
            for (int row = 0; row < 11; row++)
            {
                float y = 0.08f + row * 0.15f, reach = row < 5 ? 0.92f : Mathf.Lerp(0.92f, 0.34f, Mathf.Pow((row - 4) / 6f, 1.35f));
                int count = Mathf.Max(7, Mathf.RoundToInt(reach * 19f));
                for (int i = 0; i < count; i++)
                {
                    float angle = (i + row % 2 * 0.5f) * Mathf.PI * 2f / count;
                    // 아궁이 자리
                    if (row < 4 && Mathf.Abs(Mathf.DeltaAngle(angle * Mathf.Rad2Deg, 270f)) < 21f) continue;
                    m.Slab(Round(angle, reach, y), new Vector3(Mathf.PI * 2f * reach / count * 0.95f, 0.138f, 0.2f), 90f - angle * Mathf.Rad2Deg, Shade(Mud, 0.78f + (i * 7 + row * 3) % 6 * 0.07f), row * 30 + i, 0.014f, 0.014f);
                }
            }

            m.Slab(new Vector3(0f, 0.27f, -0.84f), new Vector3(0.56f, 0.6f, 0.1f), 0f, Hex("1E1512"), 3, 0.05f, 0f);
            for (int i = 0; i < 9; i++) m.Slab(new Vector3(-0.32f + i * 0.08f, 0.05f, -1.14f - i % 3 * 0.09f), new Vector3(0.05f, 0.05f, 0.42f), i * 23f % 60f - 30f, i % 3 == 0 ? Char : Bark, i, 0.012f, 0.012f);
        }

        // 장대 넷에 갈대발을 얹은 그늘. 밑에 벽돌이 쌓여 있다
        private static void Awning(LowPolyMesh m)
        {
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2) m.Tube(new Vector3(x * 1.02f, -0.2f, z * 0.56f), new Vector3(x * 0.98f, z > 0 ? 2.02f : 1.72f, z * 0.54f), 0.045f, 0.036f, 7, Bark, Pale);
            for (int z = -1; z <= 1; z += 2) m.Tube(new Vector3(-1.2f, z > 0 ? 1.96f : 1.66f, z * 0.55f), new Vector3(1.2f, z > 0 ? 1.98f : 1.64f, z * 0.55f), 0.034f, 0.034f, 7, Pale, Pale);
            for (int i = 0; i < 44; i++)
            {
                // 가운데가 조금 처진 갈대발
                float x = -1.16f + i * 0.054f, sag = (1f - Mathf.Pow(x / 1.16f, 2f)) * 0.05f, over = i * 7 % 5 * 0.03f;
                m.Bar(new[] { new Vector3(x, 1.6f, -0.74f - over), new Vector3(x, 1.84f - sag, 0f), new Vector3(x, 2.09f, 0.72f + over) }, _ => 0.028f, Shade(Straw, 0.66f + i * 5 % 7 * 0.05f), 5);
            }

            for (int row = 0; row < 4; row++)
                for (int i = 0; i < 5 - row / 2; i++) m.Slab(new Vector3(-0.62f + i * 0.31f + row % 2 * 0.06f, 0.08f + row * 0.15f, 0.12f), new Vector3(0.29f, 0.14f, 0.5f), (i * 3 + row) % 5 - 2f, Shade(Mud, 0.8f + (i * 3 + row * 2) % 5 * 0.07f), row * 9 + i, 0.014f, 0.014f);
        }

        // ---------------------------------------------------------------- 강: 갈대밭의 뗏목 나루

        // 촘촘히 자란 갈대와 부들
        private static void ReedBank(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < length * 95f; i++)
            {
                float x = Range(random, -length * 0.5f, length * 0.5f), edge = 1f - Mathf.Pow(Mathf.Abs(x) / (length * 0.5f), 3f) * 0.5f;
                var foot = new Vector3(x, -0.05f, Range(random, -0.42f, 0.42f) * edge);
                float tall = Range(random, 0.7f, 1.45f) * edge;
                Color tone = Color.Lerp(Hex("4F6B34"), Hex("93994F"), Range(random, 0f, 1f));
                Blade(m, foot, foot + new Vector3(Range(random, -0.24f, 0.24f) * tall, tall, Range(random, -0.2f, 0.2f) * tall), 0.02f, tone);
                if (i % 9 != 0) continue;
                // 부들 이삭
                Vector3 top = foot + new Vector3(Range(random, -0.08f, 0.08f), tall * 1.08f, 0f);
                m.Tube(foot, top, 0.009f, 0.007f, 4, tone, tone);
                m.Turned(top + Vector3.down * 0.2f, Vector3.up, Hex("6B4A2F"), 7, new Vector2(0.004f, 0f), new Vector2(0.026f, 0.02f), new Vector2(0.027f, 0.16f), new Vector2(0.004f, 0.19f));
            }
        }

        // 물가에 끌어 올린 통나무 뗏목과 삿대
        private static void Raft(LowPolyMesh m)
        {
            for (int i = 0; i < 7; i++)
            {
                float x = -0.75f + i * 0.25f;
                m.Tube(new Vector3(x, 0.17f, -1.42f - i * 5 % 3 * 0.09f), new Vector3(x + 0.01f, 0.17f, 1.4f + i * 3 % 4 * 0.08f), 0.128f, 0.112f, 10, Shade(Bark, 0.85f + i * 2 % 5 * 0.09f), Shade(Pale, 0.9f + i % 3 * 0.08f));
            }

            foreach (float z in new[] { -1.02f, 0.06f, 1.06f })
            {
                m.Tube(new Vector3(-0.93f, 0.34f, z), new Vector3(0.93f, 0.34f, z + 0.03f), 0.056f, 0.05f, 8, Bark, Pale);
                for (int i = 0; i < 7; i += 2) m.Coil(new Vector3(-0.75f + i * 0.25f, 0.31f, z), Vector3.forward, 0.1f, 0.014f, 2, Hemp);
            }

            m.Tube(new Vector3(-0.38f, 0.42f, -1.7f), new Vector3(-0.2f, 0.45f, 1.7f), 0.026f, 0.022f, 7, Pale, Pale);
            m.Coil(new Vector3(0.42f, 0.42f, 0.56f), Vector3.up, 0.2f, 0.026f, 4, Hemp);
        }

        // 뗏목을 매던 말뚝과 늘어진 밧줄
        private static void RopePosts(LowPolyMesh m)
        {
            var tops = new List<Vector3>();
            for (int i = 0; i < 3; i++)
            {
                float x = -0.95f + i * 0.92f, tall = 0.96f - i % 2 * 0.2f, z = i % 2 * 0.24f - 0.08f;
                m.Tube(new Vector3(x, -0.3f, z), new Vector3(x + 0.03f, tall, z + 0.02f), 0.115f, 0.1f, 12, Shade(Bark, 0.72f), Pale);
                m.Coil(new Vector3(x + 0.02f, tall - 0.24f, z + 0.01f), Vector3.up, 0.118f, 0.022f, 3, Hemp);
                tops.Add(new Vector3(x + 0.02f, tall - 0.26f, z - 0.1f));
            }

            for (int i = 0; i < 2; i++)
            {
                int from = i;
                m.Bar(Enumerable.Range(0, 9).Select(k => Vector3.Lerp(tops[from], tops[from + 1], k / 8f) + Vector3.down * (Mathf.Sin(k / 8f * Mathf.PI) * 0.34f)).ToList(), _ => 0.021f, Hemp, 6);
            }

            m.Coil(new Vector3(0.36f, 0.04f, -0.32f), Vector3.up, 0.19f, 0.028f, 3, Hemp);
        }

        // ---------------------------------------------------------------- 얼음과 화산: 쌓아 둔 통나무

        // 마구리를 앞으로 보인 통나무 더미. 얼음에서는 눈이 덮이고 화산에서는 검게 탔다
        private static void LogStack(LowPolyMesh m, int bays, int rows, bool isSnowy, int seed)
        {
            var random = new System.Random(seed);
            const float bay = 1.36f, girth = 0.135f;
            float length = bays * bay;
            Color skin = isSnowy ? Bark : Char, cut = isSnowy ? Hex("B7A184") : Hex("3D353A");
            for (int row = 0; row < rows; row++)
            {
                int count = Mathf.FloorToInt(length / (girth * 2f)) - row;
                for (int i = 0; i < count; i++)
                {
                    float x = -length * 0.5f + girth + (i + row * 0.5f) * girth * 2f, thick = girth * Range(random, 0.88f, 1.02f), push = Range(random, -0.05f, 0.05f);
                    var at = new Vector3(x, girth + row * girth * 1.74f, push);
                    m.Tube(at + Vector3.back * 0.44f, at + Vector3.forward * 0.44f, thick, thick * 0.94f, 10, Shade(skin, Range(random, 0.8f, 1.2f)), Shade(skin, Range(random, 0.8f, 1.2f)));
                    m.Turned(at + Vector3.back * 0.436f, Vector3.back, Shade(cut, Range(random, 0.85f, 1.1f)), 10, new Vector2(thick * 0.86f, 0f), new Vector2(thick * 0.82f, 0.012f), new Vector2(0f, 0.014f));
                    if (isSnowy && (row == rows - 1 || i == 0 || i == count - 1)) m.Blob(at + new Vector3(0f, girth * 0.82f, 0.02f), new Vector3(girth * 1.08f, 0.055f, 0.44f), Shade(Snow, 0.88f), Snow, seed * 40 + row * 20 + i, 0.08f, 2);
                }
            }

            for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(s * (length * 0.5f + 0.06f), -0.2f, 0f), new Vector3(s * (length * 0.5f + 0.09f), rows * girth * 1.8f + 0.18f, 0f), 0.05f, 0.04f, 7, skin, skin);
        }

        // 가위다리 받침에 얹어 톱질하다 만 통나무
        private static void SawHorse(LowPolyMesh m)
        {
            for (int x = -1; x <= 1; x += 2)
            {
                for (int s = -1; s <= 1; s += 2) m.Timber(new Vector3(x * 0.55f, -0.08f, s * 0.4f), new Vector3(x * 0.55f, 0.94f, -s * 0.26f), 0.09f, 0.07f, Shade(Bark, 1.05f), 3 + x + s * 3);
                m.Coil(new Vector3(x * 0.55f, 0.56f, 0f), Vector3.right, 0.1f, 0.016f, 3, Hemp);
            }

            m.Timber(new Vector3(-0.55f, 0.28f, 0f), new Vector3(0.55f, 0.28f, 0f), 0.06f, 0.07f, Pale, 9);
            m.Tube(new Vector3(-1.16f, 0.78f, 0.02f), new Vector3(1.12f, 0.8f, 0.02f), 0.17f, 0.15f, 14, Bark, Pale);
            m.Blob(new Vector3(-0.5f, 0.94f, 0.02f), new Vector3(0.56f, 0.05f, 0.13f), Shade(Snow, 0.88f), Snow, 4, 0.08f, 2);
            // 반쯤 들어간 틀톱
            m.Slab(new Vector3(0.24f, 0.93f, -0.06f), new Vector3(0.014f, 0.11f, 1.02f), 0f, Hex("6C707C"), 6, 0.003f, 0f);
            for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(0.24f, 0.86f, -0.06f + s * 0.5f), new Vector3(0.24f, 1.34f, -0.06f + s * 0.46f), 0.022f, 0.02f, 7, Plank, Plank);
            m.Tube(new Vector3(0.24f, 1.12f, -0.54f), new Vector3(0.24f, 1.12f, 0.42f), 0.018f, 0.018f, 6, Plank, Plank);
            for (int i = 0; i < 4; i++)
            {
                var at = new Vector3(1.02f - i % 2 * 0.34f, 0.13f + i / 2 * 0.02f, 0.56f - i / 2 * 1.08f);
                m.Turned(at + Vector3.down * 0.15f, new Vector3(0.05f * i, 1f, 0.03f), Bark, 12, new Vector2(0.15f, 0f), new Vector2(0.15f, 0.28f), new Vector2(0f, 0.29f));
            }
        }

        // 얼어붙은 여울에 반쯤 박힌 물레바퀴
        private static void StuckWheel(LowPolyMesh m)
        {
            var hub = new Vector3(0f, 0.5f, 0.1f);
            Quaternion lean = Quaternion.Euler(-9f, 0f, 0f);
            for (int side = -1; side <= 1; side += 2)
            {
                foreach (float reach in new[] { 1.08f, 0.82f }) m.Bar(Enumerable.Range(0, 25).Select(i => hub + lean * new Vector3(Mathf.Cos(i * Mathf.PI / 12f) * reach, Mathf.Sin(i * Mathf.PI / 12f) * reach, side * 0.24f)).ToList(), _ => 0.044f, Shade(Bark, reach > 1f ? 0.95f : 0.8f), 6);
                for (int i = 0; i < 6; i++) m.Timber(hub + lean * new Vector3(0f, 0f, side * 0.24f), hub + lean * new Vector3(Mathf.Cos(i * 1.047f) * 1.06f, Mathf.Sin(i * 1.047f) * 1.06f, side * 0.24f), 0.07f, 0.06f, Pale, i + side);
            }

            m.Tube(hub + lean * Vector3.back * 0.42f, hub + lean * Vector3.forward * 0.42f, 0.11f, 0.11f, 12, Shade(Bark, 0.8f), Bark);
            for (int i = 0; i < 14; i++)
            {
                float angle = i * Mathf.PI / 7f;
                // 삭아서 빠진 물받이가 있다
                if (i == 3 || i == 4) continue;
                m.Slab(hub + lean * new Vector3(Mathf.Cos(angle) * 0.96f, Mathf.Sin(angle) * 0.96f, 0f), new Vector3(0.3f, 0.035f, 0.5f), 0f, Shade(Plank, 0.7f + i % 4 * 0.08f), i, 0.01f, 0.01f, lean * Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg + 12f));
                if (Mathf.Sin(angle) < 0.2f) continue;
                for (int k = 0; k < 3; k++)
                {
                    Vector3 top = hub + lean * new Vector3(Mathf.Cos(angle) * 0.98f, Mathf.Sin(angle) * 0.98f, -0.2f + k * 0.2f);
                    m.Tube(top, top + Vector3.down * (0.16f + (i * 3 + k * 5) % 5 * 0.06f), 0.026f, 0.002f, 6, Hex("CFE6F2"), Ice);
                }
            }

            for (int i = 0; i < 11; i++)
            {
                float angle = i * 2.399f, size = 0.2f + i * 7 % 5 * 0.05f;
                var block = new Chunk(Round(angle, 0.45f + i * 0.055f, size * 0.32f), new Vector3(size, size * 0.75f, size * 0.85f), Quaternion.Euler(i * 7f % 20f - 10f, i * 47f, 6f), 80 + i, 7, 8);
                block.Draw(m, Color.Lerp(Ice, Hex("CFE6F2"), i * 3 % 7 / 7f), i);
                block.Cover(m, Snow, 0.8f, 0.03f, 1f, i);
            }
        }

        // ---------------------------------------------------------------- 화산: 숯 굽는 곳

        // 통나무를 세워 쌓고 흙을 덮어 태우는 숯가마. 한쪽이 헐려 속이 보인다
        private static void CharcoalMound(LowPolyMesh m)
        {
            m.Turned(Vector3.down * 0.1f, Vector3.up, Ash, 22, new Vector2(1.02f, 0f), new Vector2(0.96f, 0.34f), new Vector2(0.76f, 0.88f), new Vector2(0.44f, 1.26f), new Vector2(0.2f, 1.36f), new Vector2(0.14f, 1.3f), new Vector2(0.1f, 1f), new Vector2(0f, 1f));
            // 흙 위에 덮은 잔디 뗏장
            for (int row = 0; row < 6; row++)
            {
                float t = row / 6f, reach = Mathf.Lerp(1.02f, 0.36f, t * t * 0.7f + t * 0.3f);
                int count = Mathf.RoundToInt(reach * 13f);
                for (int i = 0; i < count; i++)
                {
                    float angle = (i + row % 2 * 0.5f) * Mathf.PI * 2f / count;
                    if (row < 3 && Mathf.Abs(Mathf.DeltaAngle(angle * Mathf.Rad2Deg, 270f)) < 27f) continue;
                    m.Slab(Round(angle, reach, 0.1f + row * 0.21f), new Vector3(Mathf.PI * 2f * reach / count * 1.02f, 0.25f, 0.13f), 0f, Shade(Ash, 0.8f + (i * 5 + row * 3) % 7 * 0.07f), row * 20 + i, 0.05f, 0.03f, Quaternion.Euler(0f, 90f - angle * Mathf.Rad2Deg, 0f) * Quaternion.Euler(-14f - row * 9f, 0f, 0f));
                }
            }

            for (int i = 0; i < 9; i++) m.Tube(new Vector3(-0.42f + i * 0.105f, -0.05f, -0.98f + Mathf.Abs(i - 4) * 0.035f), new Vector3(-0.32f + i * 0.08f, 0.62f - Mathf.Abs(i - 4) * 0.05f, -0.72f), 0.056f, 0.05f, 7, Char, Hex("3D353A"));
            for (int i = 0; i < 12; i++) m.Slab(new Vector3(-0.55f + i * 0.1f, 0.04f, -1.16f - i * 5 % 4 * 0.07f), new Vector3(0.14f, 0.09f, 0.09f), i * 53f, Shade(Char, 0.9f + i % 3 * 0.2f), 40 + i, 0.02f, 0.02f);
        }

        // 타다 남은 오두막 뼈대
        private static void CharFrame(LowPolyMesh m)
        {
            m.Timber(new Vector3(-1f, -0.2f, 0.4f), new Vector3(-0.98f, 1.72f, 0.38f), 0.14f, 0.14f, Char, 1);
            m.Timber(new Vector3(1f, -0.2f, 0.4f), new Vector3(1.04f, 1.18f, 0.44f), 0.14f, 0.14f, Char, 2);
            m.Timber(new Vector3(-1f, -0.2f, -0.44f), new Vector3(-1.02f, 0.72f, -0.46f), 0.14f, 0.14f, Char, 3);
            m.Timber(new Vector3(-1.06f, 1.66f, 0.38f), new Vector3(1.06f, 1.12f, 0.43f), 0.12f, 0.12f, Hex("3D353A"), 4);
            m.Timber(new Vector3(-0.98f, 1.6f, 0.3f), new Vector3(-0.2f, 0.04f, -0.5f), 0.11f, 0.11f, Char, 5);
            m.Timber(new Vector3(0.2f, 1.3f, 0.4f), new Vector3(0.72f, 0.05f, -0.46f), 0.1f, 0.1f, Hex("3D353A"), 6);
            // 무너진 돌 기단
            for (int i = 0; i < 9; i++) new Chunk(new Vector3(-1f + i * 0.25f, 0.1f + i % 4 / 3 * 0.18f, 0.44f + i % 2 * 0.06f), new Vector3(0.17f, 0.14f, 0.15f), Quaternion.Euler(0f, i * 31f, 4f), 20 + i, 6, 8).Draw(m, Shade(Hex("5F565A"), 0.85f + i % 3 * 0.1f), i);
            for (int i = 0; i < 8; i++) m.Slab(new Vector3(-0.8f + i * 0.22f, 0.03f, -0.2f + i * 3 % 4 * 0.12f), new Vector3(0.26f, 0.07f, 0.09f), i * 43f, Shade(Char, 0.9f + i % 3 * 0.2f), 60 + i, 0.02f, 0.02f);
        }
    }
}
