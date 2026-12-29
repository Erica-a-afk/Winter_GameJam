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
    /// 평야 섬에 구슬을 꽂았을 때 조각마다 서는 장면. 평야는 양털로 천을 짜는 곳, 사막은 소금을 캐는 곳, 강은 버섯을 기르는 숲,
    /// 얼음은 사냥꾼의 겨울 야영지, 화산은 종을 부어 만드는 터다.
    /// 자리는 구슬 다섯에서 모두 비어 있는 땅만 골랐다. 판과 우리의 남쪽에는 화면을 가리지 않게 1m보다 낮은 것만 놓는다.
    /// </summary>
    public static class PlainPieces
    {
        private static readonly Color Wood = Hex("765640"), Pale = Hex("A07B58"), Bark = Hex("6E5846"), Hemp = Hex("8C7A5A"), Iron = Hex("3E3C46"), Fleece = Hex("D9CFBA");
        private static readonly Color Salt = Hex("DDE7EF"), Snow = Hex("EDF3F7"), Clay = Hex("8C4F36"), Bronze = Hex("9A7434"), Char = Hex("231E22"), Hide = Hex("B79A68");

        // 낮고 긴 것이 서는 자리. 셋째 값은 길이, 넷째 값은 방향
        private static readonly Vector4[] LowRows = { new Vector4(-24.5f, -17.1f, 4f, 2f), new Vector4(8.4f, -5.35f, 3.2f, -3f), new Vector4(-32.6f, 11.8f, 3.2f, 0f) };

        // 낮고 작은 것이 서는 자리
        private static readonly Vector4[] LowSpots = { new Vector4(-30.6f, -16.9f, 2f, 8f), new Vector4(-28.2f, 12f, 1.8f, -6f), new Vector4(-36.6f, 21.8f, 1.8f, 0f) };

        // 높고 긴 것이 서는 자리
        private static readonly Vector4[] TallRows = { new Vector4(-32f, 1f, 3f, 0f), new Vector4(8f, -3.5f, 3f, 4f), new Vector4(-24.6f, 31.2f, 3f, 0f) };

        // 높고 작은 것이 서는 자리
        private static readonly Vector4[] TallSpots = { new Vector4(-33.6f, -10.6f, 1.4f, 20f), new Vector4(18.9f, -6f, 1.4f, 10f), new Vector4(-17.1f, 20.6f, 1.4f, -16f) };

        /// <summary>장면이 서는 자리. 섬 본체의 나무와 바위가 여기에 나지 않게 한다.</summary>
        public static IEnumerable<Vector2> Spots
        {
            get
            {
                foreach (Vector4 spot in LowRows.Concat(LowSpots).Concat(TallRows).Concat(TallSpots))
                {
                    // 긴 것은 양 끝까지, 남쪽은 나뭇가지가 화면에서 가리지 않을 만큼 비운다
                    float end = Mathf.Max(0f, spot.z * 0.5f - 0.6f);
                    yield return V(spot.x - end, spot.y);
                    yield return V(spot.x + end, spot.y);
                    yield return V(spot.x, spot.y - 1.8f);
                }
            }
        }

        // 조각 밖의 땅 높이를 재는 데 쓴다
        private static IslandPlan land;

        public static void Dress(OrbWorlds world, OrbTheme theme)
        {
            switch (theme)
            {
                case OrbTheme.Plain:
                    Place(world, LowRows, "FleeceRails", 0.7f, 1f, FleeceRails);
                    Place(world, LowSpots, "DyeTubs", 0.6f, 1f, (m, _, seed) => DyeTubs(m, seed));
                    Place(world, TallRows, "Loom", 1.9f, 0.9f, Loom);
                    Place(world, TallSpots, "YarnPole", 1.8f, 1f, (m, _, seed) => YarnPole(m, seed));
                    break;
                case OrbTheme.Desert:
                    Place(world, LowRows, "SaltHeaps", 0.7f, 1.1f, SaltHeaps);
                    Place(world, LowSpots, "SaltSlabs", 0.6f, 1f, (m, _, seed) => SaltSlabs(m, seed));
                    Place(world, TallRows, "SaltHut", 1.6f, 1f, SaltHut);
                    Place(world, TallSpots, "SaltScale", 1.8f, 1f, (m, _, _) => SaltScale(m));
                    break;
                case OrbTheme.River:
                    Place(world, LowRows, "MushroomLogs", 0.6f, 1f, MushroomLogs);
                    Place(world, LowSpots, "MushroomTrays", 0.5f, 1f, (m, _, seed) => MushroomTrays(m, seed));
                    Place(world, TallRows, "LeaningLogs", 1.4f, 1.1f, LeaningLogs);
                    Place(world, TallSpots, "HerbFrame", 1.7f, 1f, (m, _, seed) => HerbFrame(m, seed));
                    break;
                case OrbTheme.Ice:
                    Place(world, LowRows, "PeltLog", 0.7f, 1f, PeltLog);
                    Place(world, LowSpots, "SnowHearth", 0.4f, 1.3f, (m, _, seed) => SnowHearth(m, seed));
                    Place(world, TallRows, "SkiRack", 1.8f, 0.8f, SkiRack);
                    Place(world, TallSpots, "FoodCache", 2f, 1.3f, (m, _, _) => FoodCache(m));
                    break;
                default:
                    Place(world, LowRows, "CastingPit", 0.6f, 1.2f, CastingPit);
                    Place(world, LowSpots, "CopperStock", 0.5f, 1f, (m, _, seed) => CopperStock(m, seed));
                    Place(world, TallRows, "BellFrame", 1.9f, 1f, BellFrame);
                    Place(world, TallSpots, "BellMould", 1.5f, 1.3f, (m, _, seed) => BellMould(m, seed));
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
            land ??= PlainIsle.Plan();
            foot.y = Mathf.Max(foot.y, land.Height(at));
            GameObject thing = BuildKit.Model(world.Root, name, $"Orb_Plain_{world.Theme}_{name}_{Mathf.RoundToInt(at.x)}_{Mathf.RoundToInt(at.y)}", foot, yaw, build);
            OrbWorlds.Block(thing, Vector3.up * (size.y * 0.5f), size);
        }

        private static Vector3 Round(float angle, float reach, float y = 0f) => new Vector3(Mathf.Cos(angle) * reach, y, Mathf.Sin(angle) * reach);

        // 앞뒤가 다 보이는 얇은 잎
        private static void Blade(LowPolyMesh m, Vector3 foot, Vector3 tip, float half, Color color)
        {
            Vector3 side = Vector3.Cross(tip - foot, new Vector3(0.4f, 0.2f, 1f)).normalized * half, middle = Vector3.Lerp(foot, tip, 0.45f);
            m.Tri(foot, middle + side, middle - side, color);
            m.Tri(foot, middle - side, middle + side, Shade(color, 0.85f));
            m.Tri(middle - side, middle + side, tip, Shade(color, 1.08f));
            m.Tri(middle - side, tip, middle + side, Shade(color, 0.92f));
        }

        // 굵기 thick인 나무에 걸쳐 앞뒤로 늘어진 가죽. ragged가 크면 아랫단이 들쭉날쭉하다
        private static void Drape(LowPolyMesh m, Vector3 bar, float half, float drop, float ragged, float thick, Color color, int seed)
        {
            const int across = 6, down = 10;
            Vector3 At(int i, int k)
            {
                float t = k / (float)down * 2f - 1f, x = i / (float)across * 2f - 1f, low = Mathf.Abs(t);
                float length = drop * (1f - ragged * Mathf.Abs(Mathf.Sin(i * 2.3f + seed))), fold = Mathf.Sin(i * 2.1f + seed) * 0.022f * low;
                return bar + new Vector3(x * half * (1f - ragged * 0.4f * low * Mathf.Abs(Mathf.Sin(k * 1.9f + seed))), 0.035f - length * low * low, Mathf.Sign(t) * thick * Mathf.Min(1f, low * 1.7f) * 1.15f + fold);
            }

            for (int i = 0; i < across; i++)
                for (int k = 0; k < down; k++)
                {
                    Color tone = Shade(color, 0.92f + (i * 3 + k + seed) % 4 * 0.05f);
                    m.Quad(At(i, k), At(i, k + 1), At(i + 1, k + 1), At(i + 1, k), tone);
                    m.Quad(At(i, k), At(i + 1, k), At(i + 1, k + 1), At(i, k + 1), Shade(tone, 0.86f));
                }
        }

        // ---------------------------------------------------------------- 평야: 양털로 천을 짜는 곳

        // 씻은 양털을 걸어 말리는 낮은 난간
        private static void FleeceRails(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            int posts = Mathf.RoundToInt(length / 1.05f) + 1;
            for (int i = 0; i < posts; i++)
            {
                float x = -length * 0.5f + 0.1f + i * (length - 0.2f) / (posts - 1f);
                for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(x, -0.1f, s * 0.26f), new Vector3(x, 0.72f, -s * 0.06f), 0.034f, 0.026f, 6, Pale, Pale);
            }

            m.Tube(new Vector3(-length * 0.5f, 0.64f, 0f), new Vector3(length * 0.5f, 0.65f, 0f), 0.03f, 0.027f, 7, Wood, Pale);
            int fleeces = Mathf.RoundToInt(length / 0.8f);
            for (int i = 0; i < fleeces; i++)
            {
                float x = -length * 0.5f + (i + 0.5f) * length / fleeces;
                Color wool = i % 3 == 1 ? Hex("7B6A58") : Fleece;
                for (int k = 0; k < 40; k++)
                {
                    float t = Range(random, -1f, 1f), low = Mathf.Abs(t);
                    m.Blob(new Vector3(x + Range(random, -0.27f, 0.27f) * (1f - low * 0.25f), 0.69f - low * 0.42f, Mathf.Sign(t) * (0.03f + low * 0.09f)), new Vector3(0.085f, 0.07f, 0.05f), Shade(wool, 0.78f), Shade(wool, Range(random, 0.96f, 1.08f)), k + i * 50, 0.25f, 2);
                }
            }
        }

        // 물들이는 나무통. 하나에는 실타래를 담가 두었다
        private static void DyeTubs(LowPolyMesh m, int seed)
        {
            Color[] dyes = { Hex("7A2F2A"), Hex("33506E"), Hex("9A7A2C") };
            Vector3[] spots = { new Vector3(-0.56f, 0f, 0.12f), new Vector3(0.12f, 0f, -0.14f), new Vector3(0.68f, 0f, 0.2f) };
            for (int i = 0; i < 3; i++)
            {
                float reach = 0.31f - i * 0.03f, tall = 0.46f - i * 0.05f;
                Vector3 at = spots[i];
                for (int k = 0; k < 14; k++)
                {
                    float angle = k * Mathf.PI * 2f / 14f;
                    m.Slab(at + Round(angle, reach, tall * 0.5f), new Vector3(reach * 0.46f, tall, 0.045f), 90f - angle * Mathf.Rad2Deg, Shade(Pale, 0.72f + (k * 5 + seed) % 6 * 0.06f), seed * 20 + i * 14 + k, 0.008f, 0.004f);
                }

                foreach (float y in new[] { 0.1f, tall - 0.1f }) m.Coil(at + Vector3.up * y, Vector3.up, reach + 0.03f, 0.013f, 1, Iron);
                m.Turned(at + Vector3.up * (tall - 0.1f), Vector3.up, dyes[(i + seed) % 3], 14, new Vector2(reach, 0f), new Vector2(0f, 0.006f));
                // 통 턱에 걸쳐 물을 빼는 실타래
                if (i == 1) continue;
                for (int k = 0; k < 9; k++) m.Bar(new[] { at + new Vector3(-0.08f + k * 0.02f, tall - 0.12f, -reach * 0.6f), at + new Vector3(-0.08f + k * 0.02f, tall + 0.035f, -reach - 0.01f), at + new Vector3(-0.09f + k * 0.0225f, tall * 0.4f + k % 3 * 0.02f, -reach - 0.06f) }, _ => 0.014f, Shade(dyes[(i + seed) % 3], 1.1f + k % 3 * 0.12f), 5);
            }

            m.Tube(new Vector3(0.05f, 0.3f, -0.2f), new Vector3(0.36f, 0.86f, 0.06f), 0.02f, 0.018f, 6, Wood, Pale);
        }

        // 돌추로 날실을 당기는 선 베틀. 위쪽부터 천이 짜여 내려온다
        private static void Loom(LowPolyMesh m, float length, int seed)
        {
            float half = length * 0.42f;
            for (int s = -1; s <= 1; s += 2)
            {
                m.Timber(new Vector3(s * half, -0.1f, -0.22f), new Vector3(s * half, 1.92f, 0.1f), 0.1f, 0.09f, Wood, seed + s);
                m.Timber(new Vector3(s * half, -0.1f, 0.44f), new Vector3(s * half, 1.55f, 0.08f), 0.07f, 0.07f, Shade(Wood, 0.85f), seed + 4 + s);
            }

            m.Tube(new Vector3(-half - 0.16f, 1.86f, 0.05f), new Vector3(half + 0.16f, 1.86f, 0.05f), 0.055f, 0.055f, 9, Pale, Pale);
            m.Tube(new Vector3(-half - 0.06f, 0.86f, -0.14f), new Vector3(half + 0.06f, 0.86f, -0.14f), 0.025f, 0.025f, 7, Pale, Pale);
            // 짜인 천. 띠무늬가 있다
            Vector3 At(float y) => new Vector3(0f, y, Mathf.Lerp(-0.2f, 0.02f, y / 1.86f) - 0.05f);
            const int bands = 13;
            float wide = half - 0.14f;
            for (int i = 0; i < bands; i++)
            {
                Color thread = i % 6 == 2 ? Hex("7A2F2A") : i % 6 == 4 ? Hex("33506E") : Fleece;
                Vector3 top = At(1.84f - i * 0.062f), low = At(1.84f - (i + 1) * 0.062f), side = Vector3.right * wide;
                m.Quad(top - side, top + side, low + side, low - side, Shade(thread, 0.95f));
                m.Quad(top - side, low - side, low + side, top + side, Shade(thread, 0.8f));
            }

            // 날실과 돌추
            int threads = Mathf.RoundToInt(wide * 2f / 0.05f);
            for (int i = 0; i <= threads; i++)
            {
                float x = -wide + i * wide * 2f / threads;
                m.Tube(At(1.04f) + Vector3.right * x, At(0.34f) + Vector3.right * x, 0.005f, 0.005f, 3, Fleece, Fleece);
            }

            int weights = threads / 4;
            for (int i = 0; i <= weights; i++) m.Turned(At(0.25f + i % 2 * 0.05f) + new Vector3(-wide + i * wide * 2f / weights, 0f, -0.03f), Vector3.back, Shade(Hex("8E8A82"), 0.8f + i % 3 * 0.12f), 10, new Vector2(0.02f, 0.02f), new Vector2(0.02f, 0.045f), new Vector2(0.075f, 0.045f), new Vector2(0.085f, 0f), new Vector2(0.075f, -0.03f), new Vector2(0f, -0.03f));
        }

        // 물들인 실타래를 층층이 거는 기둥
        private static void YarnPole(LowPolyMesh m, int seed)
        {
            m.Tube(Vector3.down * 0.15f, Vector3.up * 1.92f, 0.055f, 0.036f, 9, Wood, Pale);
            for (int i = 0; i < 4; i++) m.Slab(Round(i * 1.571f, 0.24f, 0.06f), new Vector3(0.5f, 0.12f, 0.1f), -i * 90f, Shade(Wood, 0.85f), seed + i, 0.012f, 0.006f);
            Color[] dyes = { Hex("8A3A30"), Hex("3A5A7A"), Hex("A8883A"), Fleece, Hex("55683A") };
            for (int row = 0; row < 3; row++)
                for (int i = 0; i < 4; i++)
                {
                    float angle = i * 1.571f + row * 0.6f + seed, y = 1.76f - row * 0.5f, reach = 0.34f + row * 0.06f;
                    Vector3 way = Round(angle, 1f), peg = way * reach + Vector3.up * y;
                    m.Tube(Vector3.up * (y - 0.03f), peg + way * 0.06f, 0.017f, 0.013f, 6, Pale, Pale);
                    Color dye = dyes[(row * 3 + i + seed) % dyes.Length];
                    Vector3 side = Vector3.Cross(way, Vector3.up);
                    for (int k = 0; k < 8; k++)
                    {
                        float away = (k - 3.5f) * 0.016f;
                        Vector3 head = peg - way * (0.05f + k % 2 * 0.012f);
                        m.Bar(new[] { head + side * away * 0.4f + Vector3.up * 0.015f, head + side * away * 1.7f + Vector3.down * 0.17f, head + side * away * 1.5f + Vector3.down * (0.36f + k % 3 * 0.012f) }, _ => 0.013f, Shade(dye, 0.85f + k % 3 * 0.12f), 5);
                    }

                    m.Coil(peg - way * 0.05f + Vector3.down * 0.1f, Vector3.up, 0.036f, 0.009f, 2, Shade(dye, 0.7f));
                }
        }

        // ---------------------------------------------------------------- 사막: 소금을 캐는 곳

        // 긁어모아 말리는 소금 더미와 나무 고무래
        private static void SaltHeaps(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            int count = Mathf.RoundToInt(length / 0.95f);
            m.Slab(new Vector3(0f, -0.01f, 0f), new Vector3(length, 0.05f, 1.1f), 0f, Shade(Salt, 0.86f), seed, 0.02f, 0.05f);
            for (int i = 0; i < count; i++)
            {
                Vector3 at = new Vector3(-length * 0.5f + (i + 0.5f) * length / count, 0f, i % 2 * 0.12f - 0.02f);
                float reach = Range(random, 0.38f, 0.46f), tall = Range(random, 0.5f, 0.68f);
                var rings = new List<Vector3[]>();
                for (int k = 0; k <= 6; k++)
                {
                    float t = k / 6f;
                    rings.Add(Enumerable.Range(0, 14).Select(j => at + Round(j * Mathf.PI / 7f, reach * (1f - t) * Range(random, 0.92f, 1.08f) + 0.015f, tall * t)).ToArray());
                }

                m.Loft(rings, Shade(Salt, 0.94f + i % 2 * 0.05f));
                for (int k = 0; k < 12; k++) new Chunk(at + Round(k * 0.52f, reach * Range(random, 0.95f, 1.25f), 0.03f), Vector3.one * Range(random, 0.03f, 0.065f), Quaternion.Euler(k * 40f, k * 70f, 0f), seed * 40 + i * 14 + k, 5, 4).Draw(m, Shade(Salt, 1.02f), k);
            }

            m.Tube(new Vector3(-length * 0.32f, 0.05f, -0.58f), new Vector3(length * 0.12f, 0.6f, -0.12f), 0.02f, 0.017f, 7, Pale, Pale);
            m.Slab(new Vector3(-length * 0.32f, 0.07f, -0.58f), new Vector3(0.07f, 0.14f, 0.44f), 0f, Wood, seed + 9, 0.01f, 0.005f);
        }

        // 널빤지처럼 켠 소금판을 줄로 묶어 쌓았다
        private static void SaltSlabs(LowPolyMesh m, int seed)
        {
            var random = new System.Random(seed);
            for (int stack = 0; stack < 2; stack++)
            {
                float x = stack * 0.92f - 0.46f;
                int count = 6 - stack * 2;
                for (int i = 0; i < count; i++) m.Slab(new Vector3(x + Range(random, -0.02f, 0.02f), 0.06f + i * 0.098f, 0.05f), new Vector3(0.8f, 0.088f, 0.52f), Range(random, -3f, 3f), Shade(Color.Lerp(Salt, Hex("C8B8A0"), Range(random, 0f, 0.35f)), Range(random, 0.88f, 1.03f)), seed * 20 + stack * 8 + i, 0.012f, 0.012f);
                float top = 0.02f + count * 0.098f;
                foreach (float away in new[] { -0.22f, 0.22f })
                {
                    m.Bar(new[] { new Vector3(x + away, 0f, -0.23f), new Vector3(x + away, top + 0.02f, -0.23f), new Vector3(x + away, top + 0.02f, 0.33f), new Vector3(x + away, 0f, 0.33f) }, _ => 0.012f, Hemp, 5);
                }
            }

            // 곡괭이
            m.Tube(new Vector3(-0.2f, 0.03f, -0.46f), new Vector3(0.62f, 0.05f, -0.4f), 0.022f, 0.019f, 7, Pale, Pale);
            m.Bar(new[] { new Vector3(0.66f, 0.04f, -0.66f), new Vector3(0.62f, 0.07f, -0.4f), new Vector3(0.64f, 0.04f, -0.12f) }, t => 0.034f - Mathf.Abs(t - 0.5f) * 0.05f, Iron, 6);
        }

        // 소금 벽돌로 쌓은 일꾼의 움막. 지붕에는 가죽을 덮었다
        private static void SaltHut(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            const int rows = 7;
            int count = Mathf.RoundToInt(length / 0.34f);
            for (int row = 0; row < rows; row++)
                for (int i = 0; i < count; i++)
                {
                    float x = -length * 0.5f + (i + 0.5f) * length / count + (row % 2 - 0.5f) * 0.08f, y = 0.09f + row * 0.18f;
                    Color tone = Shade(Color.Lerp(Salt, Hex("CBB9A6"), Range(random, 0f, 0.45f)), Range(random, 0.86f, 1.02f));
                    m.Slab(new Vector3(x, y, 0.42f), new Vector3(length / count * 0.98f, 0.175f, 0.22f), 0f, tone, seed * 90 + row * 14 + i, 0.02f, 0.012f);
                    if (Mathf.Abs(x) > 0.36f) m.Slab(new Vector3(x, y, -0.38f), new Vector3(length / count * 0.98f, 0.175f, 0.22f), 0f, tone, seed * 90 + row * 14 + i + 7, 0.02f, 0.012f);
                    if (i < 2) m.Slab(new Vector3((i * 2 - 1) * (length * 0.5f - 0.11f), y, 0.02f), new Vector3(0.22f, 0.175f, 0.62f), 0f, Shade(tone, 0.94f), seed * 90 + row * 2 + i + 300, 0.02f, 0.012f);
                }

            m.Slab(new Vector3(0f, 0.6f, 0.16f), new Vector3(length - 0.4f, 1.2f, 0.3f), 0f, Hex("1C1613"), 5, 0.01f, 0f);
            m.Timber(new Vector3(-0.56f, 1.27f, -0.38f), new Vector3(0.56f, 1.27f, -0.38f), 0.11f, 0.24f, Wood, seed);
            int beams = Mathf.RoundToInt(length / 0.4f);
            for (int i = 0; i <= beams; i++) m.Tube(new Vector3(-length * 0.47f + i * length * 0.94f / beams, 1.38f, -0.66f), new Vector3(-length * 0.47f + i * length * 0.94f / beams, 1.4f, 0.62f), 0.04f, 0.034f, 7, Bark, Pale);
            for (int i = 0; i < 5; i++) m.Slab(new Vector3(-length * 0.4f + i * length * 0.2f, 1.46f + i % 2 * 0.012f, 0f), new Vector3(length * 0.23f, 0.03f, 1.16f), i * 5f % 7f - 3f, Shade(Hide, 0.72f + i * 3 % 4 * 0.1f), seed + 40 + i, 0.02f, 0.05f);
            for (int i = 0; i < 6; i++) new Chunk(new Vector3(-length * 0.42f + i * length * 0.168f, 1.52f, i % 2 * 0.7f - 0.34f), new Vector3(0.1f, 0.06f, 0.09f), Quaternion.Euler(0f, i * 50f, 0f), seed + i, 7, 10).Draw(m, Shade(Salt, 0.92f), i);
        }

        // 소금 무게를 다는 큰 저울
        private static void SaltScale(LowPolyMesh m)
        {
            Vector3 top = new Vector3(0f, 1.84f, 0f);
            for (int i = 0; i < 3; i++) m.Tube(Round(i * 2.094f + 0.52f, 0.52f, -0.1f), top + Round(i * 2.094f + 3.66f, 0.08f, 0.08f), 0.034f, 0.026f, 7, Pale, Bark);
            m.Coil(top, Vector3.up, 0.065f, 0.015f, 4, Hemp);
            m.Tube(top, top + Vector3.down * 0.24f, 0.012f, 0.012f, 5, Hemp, Hemp);
            Vector3 hub = top + Vector3.down * 0.26f;
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 end = hub + new Vector3(s * 0.62f, s * 0.07f, 0f), pan = end + Vector3.down * 0.76f;
                m.Tube(hub, end, 0.03f, 0.02f, 7, Wood, Wood);
                m.Turned(pan, Vector3.up, Shade(Bronze, 0.9f), 16, new Vector2(0f, -0.06f), new Vector2(0.14f, -0.045f), new Vector2(0.25f, 0.02f), new Vector2(0.24f, 0.03f), new Vector2(0.13f, -0.03f), new Vector2(0f, -0.04f));
                for (int i = 0; i < 3; i++) m.Tube(pan + Round(i * 2.094f, 0.235f, 0.02f), end, 0.007f, 0.007f, 4, Hemp, Hemp);
            }

            Vector3 low = hub + new Vector3(-0.62f, -0.83f, 0f), high = hub + new Vector3(0.62f, -0.69f, 0f);
            for (int i = 0; i < 5; i++) new Chunk(low + Round(i * 1.26f, 0.08f, 0.03f + i % 2 * 0.06f), Vector3.one * 0.07f, Quaternion.Euler(i * 30f, i * 60f, 0f), i + 3, 7, 6).Draw(m, Salt, i);
            m.Turned(high + Vector3.down * 0.03f, Vector3.up, Iron, 10, new Vector2(0.09f, 0f), new Vector2(0.08f, 0.12f), new Vector2(0.03f, 0.14f), new Vector2(0.03f, 0.17f), new Vector2(0f, 0.175f));
        }

        // ---------------------------------------------------------------- 강: 버섯을 기르는 숲

        // 나무에 층층이 붙은 반달 버섯
        private static void Bracket(LowPolyMesh m, Vector3 root, Vector3 way, float reach, Color color)
        {
            Vector3 side = Vector3.Cross(Vector3.up, way).normalized;
            const int steps = 7;
            Vector3 top = root + Vector3.up * reach * 0.3f, low = root + Vector3.down * reach * 0.12f;
            Vector3 Rim(int i)
            {
                float angle = Mathf.Lerp(-1.65f, 1.65f, i / (float)steps);
                return root + (way * Mathf.Cos(angle) + side * Mathf.Sin(angle)) * reach;
            }

            for (int i = 0; i < steps; i++)
            {
                Vector3 a = Rim(i), b = Rim(i + 1), inner = Vector3.up * reach * 0.12f;
                Vector3 c = Vector3.Lerp(top, a, 0.7f) + inner, d = Vector3.Lerp(top, b, 0.7f) + inner;
                m.Tri(top, d, c, color);
                m.Tri(top, c, d, color);
                m.Quad(c, d, b, a, Shade(color, 1.28f));
                m.Quad(c, a, b, d, Shade(color, 1.28f));
                m.Tri(low, a, b, Hex("D8C9A8"));
                m.Tri(low, b, a, Hex("D8C9A8"));
            }
        }

        // 껍질 붙은 통나무에 버섯과 이끼가 났다
        private static void GrownLog(LowPolyMesh m, Vector3 from, Vector3 to, float reach, int seed)
        {
            var random = new System.Random(seed);
            m.Tube(from, to, reach, reach * 0.92f, 11, Bark, Shade(Bark, 0.9f));
            Vector3 way = (to - from).normalized;
            foreach ((Vector3 end, Vector3 face) in new[] { (from, -way), (to, way) }) m.Turned(end, face, Hex("B7A184"), 11, new Vector2(reach * 0.86f, 0.002f), new Vector2(0f, 0.008f));
            Vector3 flat = Vector3.Cross(way, Vector3.up).normalized;
            int count = Mathf.RoundToInt((to - from).magnitude * 12f);
            for (int i = 0; i < count; i++)
            {
                Vector3 face = Vector3.Slerp(flat * (random.Next(2) * 2 - 1), Vector3.Cross(flat, way).normalized, Range(random, 0f, 0.62f));
                Vector3 outward = new Vector3(face.x, 0f, face.z).normalized;
                Bracket(m, Vector3.Lerp(from, to, Range(random, 0.06f, 0.94f)) + face * reach * 0.9f, outward, Range(random, 0.05f, 0.11f), Color.Lerp(Hex("8A5A34"), Hex("B98A54"), Range(random, 0f, 1f)));
            }

            for (int i = 0; i < 5; i++) m.Blob(Vector3.Lerp(from, to, Range(random, 0.1f, 0.9f)) + Vector3.up * reach * 0.72f, new Vector3(0.12f, reach * 0.36f, 0.08f), Hex("41552B"), Hex("6F8440"), seed + i, 0.25f, 2);
        }

        // 받침목 위에 나란히 눕힌 버섯 나무
        private static void MushroomLogs(LowPolyMesh m, float length, int seed)
        {
            for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(s * length * 0.34f, 0.05f, -0.5f), new Vector3(s * length * 0.34f, 0.05f, 0.5f), 0.07f, 0.065f, 8, Bark, Bark);
            for (int i = 0; i < 3; i++) GrownLog(m, new Vector3(-length * 0.47f + i * 0.09f, 0.24f, -0.34f + i * 0.33f), new Vector3(length * 0.44f + i * 0.06f, 0.25f, -0.32f + i * 0.33f), 0.13f - i % 2 * 0.015f, seed * 10 + i);
            GrownLog(m, new Vector3(-length * 0.36f, 0.47f, -0.16f), new Vector3(length * 0.3f, 0.48f, -0.1f), 0.12f, seed * 10 + 5);
        }

        // 딴 버섯을 널어 말리는 대발
        private static void MushroomTrays(LowPolyMesh m, int seed)
        {
            var random = new System.Random(seed);
            for (int tray = 0; tray < 2; tray++)
            {
                float x = tray * 0.94f - 0.47f, y = 0.32f;
                for (int s = -1; s <= 1; s += 2)
                {
                    m.Tube(new Vector3(x - 0.42f, y, s * 0.34f), new Vector3(x + 0.42f, y, s * 0.34f), 0.022f, 0.022f, 6, Pale, Pale);
                    for (int k = -1; k <= 1; k += 2) m.Tube(new Vector3(x + k * 0.36f, -0.08f, s * 0.34f), new Vector3(x + k * 0.36f, y + 0.03f, s * 0.34f), 0.022f, 0.02f, 6, Bark, Bark);
                }

                for (int i = 0; i < 21; i++) m.Tube(new Vector3(x - 0.4f + i * 0.04f, y + 0.026f, -0.38f), new Vector3(x - 0.4f + i * 0.04f, y + 0.026f, 0.38f), 0.013f, 0.013f, 5, Shade(Hex("B7A184"), 0.85f + i % 3 * 0.1f), Hex("B7A184"));
                for (int i = 0; i < 34; i++)
                {
                    float size = Range(random, 0.035f, 0.062f);
                    var at = new Vector3(x - 0.33f + i % 7 * 0.11f + Range(random, -0.02f, 0.02f), y + 0.04f, -0.28f + i / 7 * 0.14f + Range(random, -0.02f, 0.02f));
                    m.Turned(at, new Vector3(Range(random, -0.3f, 0.3f), 1f, Range(random, -0.3f, 0.3f)).normalized, Color.Lerp(Hex("7A4E2C"), Hex("B98A54"), Range(random, 0f, 1f)), 10, new Vector2(size * 0.9f, 0f), new Vector2(size, size * 0.24f), new Vector2(size * 0.68f, size * 0.62f), new Vector2(0f, size * 0.78f));
                }
            }
        }

        // 가로대에 엇갈려 기대 세운 버섯 나무
        private static void LeaningLogs(LowPolyMesh m, float length, int seed)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                m.Tube(new Vector3(s * length * 0.45f, -0.1f, -0.2f), new Vector3(s * length * 0.45f, 1.22f, 0.06f), 0.05f, 0.04f, 7, Wood, Pale);
                m.Tube(new Vector3(s * length * 0.45f, -0.1f, 0.2f), new Vector3(s * length * 0.45f, 1.22f, -0.06f), 0.05f, 0.04f, 7, Wood, Pale);
            }

            m.Tube(new Vector3(-length * 0.5f, 1.06f, 0f), new Vector3(length * 0.5f, 1.08f, 0f), 0.05f, 0.045f, 8, Pale, Pale);
            int count = Mathf.RoundToInt(length / 0.27f);
            for (int i = 0; i < count; i++)
            {
                float x = -length * 0.41f + i * length * 0.82f / (count - 1f), side = i % 2 * 2 - 1;
                GrownLog(m, new Vector3(x, 0f, side * 0.48f), new Vector3(x + 0.02f, 1.3f + i % 3 * 0.05f, -side * 0.1f), 0.085f + i % 3 * 0.01f, seed * 20 + i);
            }
        }

        // 약초 다발을 거꾸로 매단 틀
        private static void HerbFrame(LowPolyMesh m, int seed)
        {
            var random = new System.Random(seed);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Tube(new Vector3(s * 0.62f, -0.12f, -0.28f), new Vector3(s * 0.56f, 1.74f, 0.05f), 0.034f, 0.026f, 7, Bark, Pale);
                m.Tube(new Vector3(s * 0.62f, -0.12f, 0.28f), new Vector3(s * 0.56f, 1.74f, -0.05f), 0.034f, 0.026f, 7, Bark, Pale);
            }

            Color[] herbs = { Hex("5C7038"), Hex("7C6A8E"), Hex("8A8548"), Hex("4B6340") };
            for (int row = 0; row < 2; row++)
            {
                float y = 1.64f - row * 0.72f, z = row * -0.13f;
                m.Tube(new Vector3(-0.7f, y, z), new Vector3(0.7f, y, z), 0.022f, 0.02f, 6, Pale, Pale);
                for (int i = 0; i < 5; i++)
                {
                    Vector3 knot = new Vector3(-0.44f + i * 0.22f, y - 0.09f, z);
                    Color herb = herbs[(i + row * 2 + seed) % herbs.Length];
                    m.Tube(knot + Vector3.up * 0.1f, knot, 0.007f, 0.007f, 4, Hemp, Hemp);
                    m.Coil(knot, Vector3.up, 0.026f, 0.008f, 3, Hemp);
                    for (int k = 0; k < 22; k++)
                    {
                        Vector3 tip = knot + Round(k * 2.399f, Range(random, 0.02f, 0.105f), -Range(random, 0.26f, 0.46f));
                        m.Tube(knot, tip, 0.004f, 0.003f, 3, Shade(herb, 0.8f), herb);
                        for (int j = 0; j < 3; j++) Blade(m, Vector3.Lerp(knot, tip, 0.45f + j * 0.22f), Vector3.Lerp(knot, tip, 0.6f + j * 0.22f) + Round(k + j * 2f, 0.045f), 0.015f, Shade(herb, Range(random, 0.85f, 1.25f)));
                    }
                }
            }
        }

        // ---------------------------------------------------------------- 얼음: 사냥꾼의 겨울 야영지

        // 눈 덮인 통나무에 걸쳐 둔 털가죽
        private static void PeltLog(LowPolyMesh m, float length, int seed)
        {
            m.Tube(new Vector3(-length * 0.5f, 0.36f, 0.02f), new Vector3(length * 0.5f, 0.4f, -0.02f), 0.17f, 0.14f, 12, Bark, Bark);
            for (int s = -1; s <= 1; s += 2) m.Turned(new Vector3(s * length * 0.5f, 0.38f + s * 0.02f, -s * 0.02f), Vector3.right * s, Hex("B7A184"), 12, new Vector2(0.13f, 0.002f), new Vector2(0f, 0.01f));
            for (int s = -1; s <= 1; s += 2)
                for (int k = -1; k <= 1; k += 2) m.Tube(new Vector3(s * length * 0.38f, -0.08f, k * 0.3f), new Vector3(s * length * 0.38f, 0.56f, -k * 0.14f), 0.04f, 0.035f, 7, Pale, Pale);
            int pelts = Mathf.RoundToInt(length / 0.85f);
            Color[] furs = { Hex("6B4A32"), Hex("8F8778"), Hex("A06A3C") };
            for (int i = 0; i < pelts; i++)
            {
                float x = -length * 0.5f + (i + 0.5f) * length / pelts;
                Color fur = furs[(i + seed) % 3];
                var random = new System.Random(seed * 9 + i);
                var bar = new Vector3(x, 0.545f, 0f);
                Drape(m, bar, 0.33f, 0.44f, 0.24f, 0.18f, fur, seed + i);
                // 가죽 위에 눕혀 심은 짧은 털
                for (int k = 0; k < 260; k++)
                {
                    float t = Range(random, -0.92f, 0.92f), low = Mathf.Abs(t), side = Mathf.Sign(t);
                    Vector3 foot = bar + new Vector3(Range(random, -0.29f, 0.29f) * (1f - 0.2f * low), 0.045f - 0.37f * low * low, side * (0.18f * Mathf.Min(1f, low * 1.7f) * 1.15f + 0.012f));
                    Blade(m, foot, foot + new Vector3(Range(random, -0.02f, 0.02f), 0.004f - 0.07f * low, side * (0.045f - 0.03f * low)), 0.02f, Shade(fur, Range(random, 0.8f, 1.2f)));
                }
            }
        }

        // 눈을 파고 돌을 두른, 불 꺼진 모닥불 자리
        private static void SnowHearth(LowPolyMesh m, int seed)
        {
            for (int i = 0; i < 18; i++) m.Blob(Round(i * 0.349f, 0.8f, -0.02f), new Vector3(0.36f, 0.15f + i * 5 % 4 * 0.018f, 0.36f), Hex("CBDDEF"), Snow, seed * 20 + i, 0.1f, 3);
            m.Turned(Vector3.zero, Vector3.up, Hex("4E474A"), 16, new Vector2(0.46f, 0f), new Vector2(0.4f, 0.03f), new Vector2(0f, 0.045f));
            for (int i = 0; i < 9; i++) new Chunk(Round(i * 0.698f, 0.42f, 0.07f), new Vector3(0.12f, 0.09f, 0.09f), Quaternion.Euler(0f, 90f - i * 40f, 6f), seed * 30 + i, 7, 14).Draw(m, Shade(Hex("6B6A6C"), 0.75f + i % 3 * 0.14f), i);
            for (int i = 0; i < 5; i++) m.Tube(Round(i * 1.257f + 0.3f, 0.3f, 0.05f), Round(i * 1.257f + 3.2f, 0.05f, 0.17f), 0.036f, 0.028f, 7, Bark, Char);
        }

        // 스키와 설피를 기대 세운 걸이
        private static void SkiRack(LowPolyMesh m, float length, int seed)
        {
            for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(s * length * 0.47f, -0.15f, 0.1f), new Vector3(s * length * 0.47f, 1.42f, 0.1f), 0.055f, 0.045f, 8, Bark, Bark);
            foreach (float y in new[] { 0.52f, 1.26f }) m.Tube(new Vector3(-length * 0.5f, y, 0.08f), new Vector3(length * 0.5f, y + 0.02f, 0.08f), 0.034f, 0.03f, 7, Pale, Pale);
            int skis = Mathf.RoundToInt(length * 1.35f);
            for (int i = 0; i < skis; i++)
            {
                float x = -length * 0.4f + i * 0.19f + i / 2 * 0.06f;
                Color tone = Shade(Pale, 0.8f + i / 2 % 3 * 0.12f);
                Vector3[] line = { new Vector3(x, 0f, -0.32f), new Vector3(x, 0.9f, -0.08f), new Vector3(x, 1.72f, 0.02f), new Vector3(x, 1.88f, -0.03f), new Vector3(x, 1.98f, -0.14f) };
                for (int k = 0; k + 1 < line.Length; k++) m.Timber(line[k], line[k + 1], 0.1f - k * 0.012f, 0.026f, tone, seed + i * 5 + k);
                m.Coil(new Vector3(x, 0.84f, -0.1f), Vector3.up, 0.062f, 0.012f, 3, Hex("5A4030"));
            }

            // 가죽끈을 엮은 설피
            for (int i = 0; i < 2; i++)
            {
                Vector3 middle = new Vector3(length * 0.2f + i * 0.44f - 0.02f, 0.92f, -0.02f);
                Vector3 Hoop(float t)
                {
                    float angle = t * Mathf.PI * 2f, wide = 0.19f * (1f - 0.28f * Mathf.Sin(angle));
                    return middle + new Vector3(Mathf.Cos(angle) * wide, Mathf.Sin(angle) * 0.44f, Mathf.Sin(angle) * 0.07f);
                }

                m.Bar(Enumerable.Range(0, 25).Select(k => Hoop(k / 24f)).ToList(), _ => 0.018f, Wood, 6);
                for (int k = 1; k < 9; k++)
                {
                    m.Tube(Hoop(0.25f + k * 0.055f), Hoop(0.25f - k * 0.055f), 0.006f, 0.006f, 4, Hide, Hide);
                    m.Tube(Hoop(0.25f + k * 0.055f), Hoop(0.25f - Mathf.Min(8, k + 2) * 0.055f), 0.006f, 0.006f, 4, Hide, Hide);
                }
            }
        }

        // 짐승이 닿지 못하게 높이 올린 통나무 곳간
        private static void FoodCache(LowPolyMesh m)
        {
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    m.Tube(new Vector3(x * 0.46f, -0.15f, z * 0.36f), new Vector3(x * 0.42f, 1f, z * 0.32f), 0.06f, 0.05f, 8, Bark, Bark);
                    // 짐승이 타고 오르지 못하게 끼운 둥근 나무판
                    m.Turned(new Vector3(x * 0.42f, 0.94f, z * 0.32f), Vector3.up, Pale, 12, new Vector2(0f, 0f), new Vector2(0.13f, 0f), new Vector2(0.12f, 0.035f), new Vector2(0f, 0.04f));
                }

            for (int row = 0; row < 5; row++)
            {
                float y = 1.05f + row * 0.115f;
                for (int s = -1; s <= 1; s += 2)
                {
                    if (s > 0 || row == 0 || row == 4) m.Tube(new Vector3(-0.66f, y, s * 0.42f), new Vector3(0.66f, y, s * 0.42f), 0.06f, 0.058f, 9, Shade(Bark, 0.9f + row % 2 * 0.15f), Bark);
                    m.Tube(new Vector3(s * 0.55f, y + 0.055f, -0.54f), new Vector3(s * 0.55f, y + 0.055f, 0.54f), 0.06f, 0.058f, 9, Shade(Bark, 1.05f - row % 2 * 0.12f), Bark);
                }
            }

            m.Slab(new Vector3(0f, 1.28f, -0.4f), new Vector3(1.06f, 0.42f, 0.05f), 0f, Pale, 3, 0.01f, 0.01f);
            m.Slab(new Vector3(0f, 1.28f, -0.44f), new Vector3(0.4f, 0.36f, 0.05f), 0f, Shade(Wood, 0.8f), 4, 0.01f, 0f);
            for (int s = -1; s <= 1; s += 2)
            {
                Quaternion tilt = Quaternion.Euler(s * 32f, 0f, 0f);
                for (int i = 0; i < 7; i++) m.Slab(new Vector3(-0.72f + i * 0.24f, 1.79f, s * 0.3f), new Vector3(0.23f, 0.04f, 0.78f), 0f, Shade(Wood, 0.8f + i * 3 % 4 * 0.08f), 10 + i + s * 8, 0.01f, 0.012f, tilt);
                for (int i = 0; i < 4; i++) m.Slab(new Vector3(-0.6f + i * 0.4f, 1.87f - i % 2 * 0.012f, s * 0.27f), new Vector3(0.46f, 0.13f, 0.62f + i * 3 % 4 * 0.03f), 0f, Snow, 30 + i + s * 8, 0.05f, 0.03f, tilt);
            }

            m.Tube(new Vector3(-0.8f, 2.02f, 0f), new Vector3(0.8f, 2.02f, 0f), 0.1f, 0.11f, 10, Snow, Snow);
            // 기대 놓은 통나무 사다리
            m.Tube(new Vector3(0.12f, -0.05f, -0.86f), new Vector3(0.02f, 1.12f, -0.5f), 0.075f, 0.065f, 8, Pale, Pale);
            for (int i = 0; i < 5; i++) m.Slab(Vector3.Lerp(new Vector3(0.12f, -0.05f, -0.93f), new Vector3(0.02f, 1.12f, -0.57f), 0.15f + i * 0.18f), new Vector3(0.15f, 0.045f, 0.09f), 0f, Shade(Wood, 0.65f), 60 + i, 0.006f, 0.004f);
        }

        // ---------------------------------------------------------------- 화산: 종을 부어 만드는 터

        // 옆에서 본 종의 테두리. 바깥을 올라갔다가 안쪽으로 내려온다
        private static Vector2[] BellProfile(float size) => new[]
        {
            new Vector2(0.5f, 0f), new Vector2(0.49f, 0.06f), new Vector2(0.4f, 0.2f), new Vector2(0.33f, 0.45f), new Vector2(0.3f, 0.66f), new Vector2(0.25f, 0.78f), new Vector2(0.12f, 0.84f), new Vector2(0f, 0.85f)
        }.Select(p => p * size).ToArray();

        private static void Bell(LowPolyMesh m, Vector3 lip, float size, Color color)
        {
            m.Turned(lip, Vector3.up, color, 24, BellProfile(size));
            m.Turned(lip + Vector3.up * 0.012f, Vector3.down, Hex("1E1814"), 24, new Vector2(size * 0.44f, 0f), new Vector2(0f, 0.004f));
            m.Turned(lip + Vector3.up * 0.01f, Vector3.down, Shade(color, 1.15f), 24, new Vector2(size * 0.5f, 0f), new Vector2(size * 0.44f, 0.006f));
            foreach (float y in new[] { 0.16f, 0.6f, 0.66f }) m.Coil(lip + Vector3.up * y * size, Vector3.up, size * (y < 0.3f ? 0.435f : 0.315f), size * 0.014f, 1, Shade(color, 1.15f));
        }

        // 굵은 틀에 매단 청동 종과 당목
        private static void BellFrame(LowPolyMesh m, float length, int seed)
        {
            float half = length * 0.4f;
            for (int s = -1; s <= 1; s += 2)
            {
                m.Timber(new Vector3(s * half, -0.12f, 0f), new Vector3(s * half, 1.9f, 0f), 0.17f, 0.17f, Wood, seed + s);
                m.Timber(new Vector3(s * half, 0.05f, -0.48f), new Vector3(s * half, 0.05f, 0.48f), 0.16f, 0.13f, Shade(Wood, 0.85f), seed + 4 + s);
                for (int k = -1; k <= 1; k += 2) m.Timber(new Vector3(s * half, 0.1f, k * 0.42f), new Vector3(s * half, 0.92f, k * 0.05f), 0.09f, 0.09f, Shade(Wood, 0.92f), seed + 8 + s * 2 + k);
            }

            m.Timber(new Vector3(-length * 0.5f, 1.94f, 0f), new Vector3(length * 0.5f, 1.94f, 0f), 0.19f, 0.2f, Shade(Wood, 1.05f), seed + 14);
            Vector3 lip = new Vector3(-length * 0.08f, 0.66f, 0f);
            Bell(m, lip, 1.2f, Bronze);
            for (int i = 0; i < 3; i++) m.Coil(lip + new Vector3((i - 1) * 0.07f, 1.13f, 0f), Vector3.right, 0.13f, 0.022f, 1, Iron);
            // 옆에서 밀어 치는 나무
            Vector3 log = new Vector3(length * 0.27f, 0.86f, 0f);
            m.Tube(log + Vector3.left * 0.24f, log + Vector3.right * 0.42f, 0.075f, 0.07f, 10, Pale, Pale);
            foreach (float x in new[] { -0.12f, 0.24f }) m.Tube(log + new Vector3(x, 0.05f, 0f), new Vector3(log.x + x * 0.6f, 1.86f, 0f), 0.012f, 0.012f, 5, Hemp, Hemp);
        }

        // 흙 속에 묻어 쇳물을 붓는 구덩이
        private static void CastingPit(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            m.Slab(new Vector3(0f, 0.01f, 0f), new Vector3(length * 0.92f, 0.06f, 0.9f), 0f, Hex("2E2523"), seed, 0.03f, 0.03f);
            for (int i = 0; i < length * 5f; i++)
            {
                float around = i / (length * 5f) * 2f, side = around < 1f ? -1f : 1f, x = Mathf.Lerp(-length * 0.47f, length * 0.47f, around % 1f);
                m.Slab(new Vector3(x, 0.09f, side * 0.5f), new Vector3(0.36f, 0.2f, 0.17f), Range(random, -5f, 5f), Shade(Clay, Range(random, 0.7f, 1.05f)), seed * 30 + i, 0.02f, 0.015f);
            }

            for (int s = -1; s <= 1; s += 2)
                for (int k = 0; k < 3; k++) m.Slab(new Vector3(s * length * 0.47f, 0.09f, (k - 1) * 0.3f), new Vector3(0.17f, 0.2f, 0.3f), 0f, Shade(Clay, 0.8f + k * 0.1f), seed + 90 + k + s * 4, 0.02f, 0.015f);
            // 묻힌 거푸집의 머리와 쇳물 길
            int moulds = Mathf.RoundToInt(length / 1.2f);
            for (int i = 0; i < moulds; i++)
            {
                Vector3 at = new Vector3(-length * 0.5f + (i + 0.5f) * length / moulds, 0.02f, 0.06f);
                // 항아리로 보이지 않게 네모난 나무틀로 조인 흙 거푸집으로 만든다
                m.Slab(at + Vector3.up * 0.16f, new Vector3(0.72f, 0.34f, 0.66f), i * 4f, Shade(Clay, 1.1f), seed * 70 + i, 0.03f, 0.02f);
                for (int s = -1; s <= 1; s += 2)
                {
                    foreach (float y in new[] { 0.12f, 0.27f }) m.Slab(at + new Vector3(0f, y, s * 0.36f), new Vector3(0.94f, 0.08f, 0.07f), i * 4f, Shade(Pale, 0.85f + y), seed * 70 + i * 4 + 20 + s, 0.01f, 0.006f);
                    m.Slab(at + new Vector3(s * 0.39f, 0.2f, 0f), new Vector3(0.07f, 0.09f, 0.8f), i * 4f, Wood, seed * 70 + i * 4 + 50 + s, 0.01f, 0.006f);
                    m.Turned(at + new Vector3(s * 0.17f, 0.332f, 0f), Vector3.up, Hex("1E1814"), 10, new Vector2(0.055f, 0f), new Vector2(0f, 0.006f));
                }

                for (int k = 0; k < 6; k++) new Chunk(at + Round(k * 1.05f + i, Range(random, 0.38f, 0.46f), 0.05f), Vector3.one * Range(random, 0.04f, 0.08f), Quaternion.Euler(k * 30f, k * 50f, 0f), seed * 50 + i * 6 + k, 7, 6).Draw(m, Shade(Hex("4E474A"), 0.8f + k % 3 * 0.15f), k);
            }
        }

        // 녹일 구리 덩이와 도가니, 긴 국자
        private static void CopperStock(LowPolyMesh m, int seed)
        {
            Color copper = Hex("A8633E");
            for (int row = 0; row < 3; row++)
                for (int i = 0; i < 4 - row; i++)
                {
                    // 네 귀가 뻗은 옛 구리판
                    Vector3 at = new Vector3(-0.72f + i * 0.24f + row * 0.12f, 0.06f + row * 0.085f, 0.1f);
                    m.Slab(at, new Vector3(0.2f, 0.07f, 0.44f), i * 3f, Shade(copper, 0.72f + (i + row * 2) % 4 * 0.12f), seed * 10 + row * 4 + i, 0.015f, 0.012f);
                    for (int s = -1; s <= 1; s += 2) m.Slab(at + new Vector3(0f, 0f, s * 0.21f), new Vector3(0.27f, 0.06f, 0.07f), i * 3f, Shade(copper, 0.8f + (i + row) % 3 * 0.1f), seed * 10 + 40 + row * 4 + i + s, 0.015f, 0.008f);
                }

            m.Turned(new Vector3(0.56f, 0f, 0.12f), Vector3.up, Hex("4F4540"), 16, new Vector2(0.17f, 0f), new Vector2(0.25f, 0.2f), new Vector2(0.26f, 0.4f), new Vector2(0.21f, 0.4f), new Vector2(0.19f, 0.3f), new Vector2(0f, 0.29f));
            m.Tube(new Vector3(0.6f, 0.4f, 0.02f), new Vector3(-0.3f, 0.12f, -0.52f), 0.017f, 0.015f, 6, Iron, Pale);
            m.Turned(new Vector3(0.62f, 0.37f, 0.03f), Vector3.up, Iron, 12, new Vector2(0f, -0.05f), new Vector2(0.075f, -0.03f), new Vector2(0.095f, 0.04f), new Vector2(0.08f, 0.04f), new Vector2(0.06f, -0.015f), new Vector2(0f, -0.03f));
        }

        // 거푸집을 깨는 중이라 반쪽에서 종이 드러났다
        private static void BellMould(LowPolyMesh m, int seed)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < 4; i++) m.Slab(new Vector3(-0.42f + i * 0.28f, 0.06f, 0f), new Vector3(0.26f, 0.12f, 1.1f), 0f, Shade(Wood, 0.75f + i % 3 * 0.1f), seed + i, 0.015f, 0.01f);
            Bell(m, Vector3.up * 0.13f, 1.12f, Shade(Bronze, 0.92f));
            const int around = 14, rows = 7;
            for (int row = 0; row < rows; row++)
                for (int i = 0; i < around; i++)
                {
                    float angle = (i + row % 2 * 0.5f) * Mathf.PI * 2f / around, front = Mathf.Abs(Mathf.DeltaAngle(angle * Mathf.Rad2Deg, 262f)), t = row / (float)rows;
                    if (front < 82f - row * 5f + (i * 7 + row * 3) % 5 * 5f) continue;
                    float reach = Mathf.Lerp(0.66f, 0.4f, Mathf.Sqrt(t));
                    m.Slab(Round(angle, reach, 0.22f + row * 0.15f), new Vector3(reach * 0.47f, 0.155f, 0.13f), 90f - angle * Mathf.Rad2Deg, Shade(Hex("B5623C"), Range(random, 0.7f, 0.95f)), seed * 40 + row * around + i, 0.02f, 0.02f);
                }

            for (int i = 0; i < 9; i++) new Chunk(new Vector3(Range(random, -0.6f, 0.6f), 0.05f, -0.62f - Range(random, 0f, 0.2f)), new Vector3(Range(random, 0.06f, 0.12f), 0.05f, 0.08f), Quaternion.Euler(0f, i * 40f, 10f), seed * 60 + i, 7, 10).Draw(m, Shade(Hex("B5623C"), Range(random, 0.7f, 0.95f)), i);
        }
    }
}
