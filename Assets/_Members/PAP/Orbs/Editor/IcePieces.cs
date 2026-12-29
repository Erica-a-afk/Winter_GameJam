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
    /// 얼음 섬에 구슬을 꽂았을 때 조각마다 서는 장면. 평야는 양치기의 여름 목장, 사막은 말라붙은 바다 바닥,
    /// 강은 어부의 물가, 얼음은 얼음을 켜는 곳, 화산은 온천이다.
    /// 조각마다 판을 빼면 둘레의 좁은 띠만 남는다. 판 남쪽에는 화면을 가리지 않게 낮은 것만, 동쪽과 북쪽에는 키 큰 것을 놓는다.
    /// </summary>
    public static class IcePieces
    {
        private static readonly Color Bark = Hex("6E5846"), Pale = Hex("8C7660"), Hemp = Hex("8C7A5A"), Iron = Hex("3E3C46"), Hay = Hex("D0AE5C");
        private static readonly Color Bone = Hex("CFC4AC"), Sand = Structures.Sandstone, Ice = Hex("9CC3D6"), Snow = Hex("DDE7EF"), Slate = Hex("6F7F93");
        private static readonly Vector3 LowBox = new Vector3(4.6f, 0.9f, 1f), SideBox = new Vector3(1.4f, 1.8f, 1.2f), WallBox = new Vector3(3.4f, 1.6f, 0.6f), CornerBox = new Vector3(2f, 0.9f, 0.8f);

        public static void Dress(OrbWorlds world, OrbTheme theme)
        {
            // 골짜기 한가운데: 동쪽 가장자리와 남쪽 턱
            // 서쪽 빙벽: 남쪽 턱과 북쪽 모서리
            // 동북 고원: 북서쪽과 남동쪽 모서리. 판의 북쪽과 동쪽은 좁아서 거북이가 도는 줄만 남는다
            switch (theme)
            {
                case OrbTheme.Plain:
                    Stand(world, "HayRack", 12.5f, -5.6f, 80f, SideBox, m => HayRack(m, 1.5f, 1));
                    Stand(world, "DryWall", 6f, -16.2f, 2f, LowBox, m => DryWall(m, 4.8f, 3));
                    Stand(world, "Trough", -35f, -12.5f, -4f, new Vector3(2.4f, 0.7f, 0.8f), Trough);
                    Stand(world, "HayRack", -32.8f, 2.1f, 8f, SideBox, m => HayRack(m, 1.5f, 5));
                    Stand(world, "HayRack", 22.3f, 26.8f, 0f, SideBox, m => HayRack(m, 1.5f, 7));
                    Stand(world, "DryWall", 39.1f, 14.4f, -6f, CornerBox, m => DryWall(m, 2f, 9));
                    break;
                case OrbTheme.Desert:
                    Stand(world, "Anchor", 12.5f, -5.6f, 30f, SideBox, Anchor);
                    Stand(world, "Keel", 6f, -16.2f, 3f, LowBox, m => Keel(m, 4));
                    Stand(world, "SeaSkull", -35f, -12.5f, 82f, new Vector3(1.3f, 0.9f, 2.6f), SeaSkull);
                    Stand(world, "Anchor", -32.8f, 2.1f, -24f, SideBox, Anchor);
                    Stand(world, "Shells", 22.3f, 26.8f, 20f, new Vector3(1.6f, 0.6f, 0.8f), Shells);
                    Stand(world, "Shells", 38.8f, 14.4f, 20f, new Vector3(1.6f, 0.6f, 0.8f), Shells);
                    break;
                case OrbTheme.River:
                    Stand(world, "FishRack", 12.5f, -5.6f, 82f, SideBox, m => FishRack(m, 1.5f, 1));
                    Stand(world, "TurnedBoat", 6f, -16.2f, 92f, new Vector3(1.4f, 0.8f, 3.6f), TurnedBoat);
                    Stand(world, "FishTraps", -35f, -12.5f, 6f, new Vector3(2.8f, 0.6f, 0.9f), FishTraps);
                    Stand(world, "FishRack", -32.8f, 2.1f, 6f, SideBox, m => FishRack(m, 1.5f, 3));
                    Stand(world, "FishRack", 22.3f, 26.8f, 0f, SideBox, m => FishRack(m, 1.5f, 5));
                    Stand(world, "FishTraps", 39.2f, 14.4f, -5f, new Vector3(2.6f, 0.6f, 0.9f), FishTraps);
                    break;
                case OrbTheme.Ice:
                    Stand(world, "IceHoist", 12.5f, -5.6f, 40f, SideBox, IceHoist);
                    Stand(world, "CutIce", 6f, -16.2f, 0f, LowBox, m => CutIce(m, 4));
                    Stand(world, "CutIce", -35f, -12.5f, 3f, LowBox, m => CutIce(m, 11));
                    Stand(world, "IceHoist", -32.8f, 2.1f, -20f, SideBox, IceHoist);
                    Stand(world, "SnowWall", 22.3f, 27.2f, 0f, WallBox, SnowWall);
                    Stand(world, "IceHoist", 39.1f, 14.4f, 15f, SideBox, IceHoist);
                    break;
                default:
                    Stand(world, "Chimneys", 12.5f, -5.6f, 90f, SideBox, m => Chimneys(m, 1.2f, 1));
                    Stand(world, "HotSpring", 6f, -16.2f, 0f, new Vector3(4.4f, 0.6f, 1.2f), m => Terraces(m, 3));
                    Stand(world, "HotSpring", -33.6f, -12.5f, 180f, new Vector3(4.4f, 0.6f, 1.2f), m => Terraces(m, 8));
                    Stand(world, "Chimneys", -32.8f, 2.1f, 0f, SideBox, m => Chimneys(m, 1.2f, 5));
                    Stand(world, "Chimneys", 22.3f, 26.8f, 0f, SideBox, m => Chimneys(m, 1.2f, 9));
                    Stand(world, "Chimneys", 39.1f, 14.4f, 0f, SideBox, m => Chimneys(m, 1.2f, 13));
                    break;
            }
        }

        // 조각 안쪽이면 풀과 나무가 비켜 나도록 Set으로 세운다. 가장자리에 걸친 것은 조각이 섬 땅까지 덮은 자리라 바로 놓는다
        private static void Stand(OrbWorlds world, string name, float x, float z, float yaw, Vector3 size, Action<LowPolyMesh> build)
        {
            if (world.CanSet(V(x, z), 0.5f))
            {
                world.Set(name, x, z, yaw, size, build);
                return;
            }

            // On은 구멍 가운데에서 잰 자리를 받는다
            Vector3 hole = world.On(Vector2.zero);
            Vector3 foot = world.On(V(x - hole.x, z - hole.z));
            // 조각 밖에서는 On이 땅보다 0.3m 낮은 높이를 준다. 섬 땅의 높이로 올린다
            land ??= IceIsle.Plan();
            foot.y = Mathf.Max(foot.y, land.Height(V(x, z)));
            GameObject thing = BuildKit.Model(world.Root, name, $"Orb_Ice_{world.Theme}_{name}_{Mathf.RoundToInt(x)}", foot, yaw, build);
            OrbWorlds.Block(thing, Vector3.up * (size.y * 0.5f), size);
        }

        // 조각 밖의 땅 높이를 재는 데 쓴다
        private static IslandPlan land;

        private static Chunk Cut(Vector3 center, Vector3 half, Vector3 angles, int seed, int breaks = 7) => new Chunk(center, half, Quaternion.Euler(angles), seed, breaks, 10);

        // ---------------------------------------------------------------- 평야: 양치기의 여름 목장

        // 모르타르 없이 쌓은 낮은 돌담. 한쪽이 무너져 내렸다
        private static void DryWall(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            for (int row = 0; row < 3; row++)
            {
                float x = -length * 0.5f + row * 0.14f, end = length * 0.5f - row * 0.62f;
                for (int i = 0; x < end; i++)
                {
                    float wide = Range(random, 0.34f, 0.62f), tall = 0.13f - row * 0.01f;
                    Chunk stone = Cut(new Vector3(x + wide * 0.5f, 0.08f + row * 0.22f, Range(random, -0.03f, 0.03f)), new Vector3(wide * 0.53f, tall, 0.26f - row * 0.03f), new Vector3(Range(random, -4f, 4f), Range(random, -7f, 7f), Range(random, -4f, 4f)), seed * 40 + row * 12 + i, 3);
                    stone.Draw(m, Shade(Hex("8A8880"), Range(random, 0.85f, 1.12f)), i);
                    if (row == 2 && i % 2 == 0) stone.Cover(m, Shade(Hex("6F8440"), 0.7f), 0.8f, 0.03f, 0.9f, i);
                    x += wide;
                }
            }

            for (int i = 0; i < 5; i++) Cut(new Vector3(length * 0.5f - 0.5f + Range(random, -0.4f, 0.4f), 0.06f, (i % 2 * 2 - 1) * Range(random, 0.36f, 0.6f)), new Vector3(0.18f, 0.12f, 0.15f), new Vector3(0f, i * 50f, 8f), seed + 90 + i).Draw(m, Shade(Hex("8A8880"), 0.95f), i);
        }

        // 통나무 속을 파낸 구유와 앉은뱅이 의자
        private static void Trough(LowPolyMesh m)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                m.Timber(new Vector3(-1.05f, 0.42f, s * 0.26f), new Vector3(1.05f, 0.42f, s * 0.26f), 0.1f, 0.36f, Bark, 4 + s);
                m.Timber(new Vector3(s * 1f, 0.42f, -0.24f), new Vector3(s * 1f, 0.42f, 0.24f), 0.1f, 0.34f, Pale, 8 + s);
                for (int k = -1; k <= 1; k += 2) m.Tube(new Vector3(s * 0.8f, -0.1f, k * 0.32f), new Vector3(s * 0.74f, 0.34f, k * 0.12f), 0.055f, 0.045f, 7, Bark, Pale);
            }

            m.Timber(new Vector3(-1f, 0.27f, 0f), new Vector3(1f, 0.27f, 0f), 0.46f, 0.08f, Shade(Bark, 0.8f), 12);
            Tufts(m, new Vector3(-0.1f, 0.36f, 0f), new Vector3(0.75f, 0.14f, 0.14f), 90, 5);
            m.Turned(new Vector3(1.65f, 0.3f, 0.1f), Vector3.up, Pale, 14, new Vector2(0.2f, 0f), new Vector2(0.21f, 0.03f), new Vector2(0.2f, 0.07f), new Vector2(0f, 0.07f));
            for (int i = 0; i < 3; i++) m.Tube(new Vector3(1.65f + Mathf.Cos(i * 2.1f) * 0.2f, -0.06f, 0.1f + Mathf.Sin(i * 2.1f) * 0.2f), new Vector3(1.65f + Mathf.Cos(i * 2.1f) * 0.1f, 0.32f, 0.1f + Mathf.Sin(i * 2.1f) * 0.1f), 0.028f, 0.03f, 6, Bark, Bark);
        }

        // 다리를 엇걸어 세운 시렁에 건초를 걸쳐 말린다
        private static void HayRack(LowPolyMesh m, float length, int seed)
        {
            int frames = Mathf.Max(2, Mathf.RoundToInt(length / 1.5f) + 1);
            for (int i = 0; i < frames; i++)
            {
                float x = Mathf.Lerp(-length * 0.5f, length * 0.5f, i / (frames - 1f));
                for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(x + s * 0.03f, -0.15f, s * 0.46f), new Vector3(x + s * 0.05f, 1.72f, -s * 0.1f), 0.05f, 0.036f, 7, Bark, Pale);
            }

            for (int k = 0; k < 3; k++)
                for (int s = -1; s <= 1; s += 2)
                    if (k < 2 || s > 0) m.Tube(new Vector3(-length * 0.5f - 0.16f, 0.5f + k * 0.5f, s * (0.3f - k * 0.15f)), new Vector3(length * 0.5f + 0.16f, 0.52f + k * 0.5f, s * (0.3f - k * 0.15f)), 0.034f, 0.03f, 6, Pale, Pale);
            // 가로대마다 늘어진 건초 뭉치
            var random = new System.Random(seed);
            int bundles = Mathf.RoundToInt(length * 2.4f);
            for (int i = 0; i < bundles; i++)
                for (int s = -1; s <= 1; s += 2)
                {
                    if (random.Next(7) == 0) continue;
                    float x = Mathf.Lerp(-length * 0.5f + 0.18f, length * 0.5f - 0.18f, bundles == 1 ? 0.5f : i / (bundles - 1f)), fall = Range(random, 0.5f, 0.72f);
                    Tufts(m, new Vector3(x, 1.02f - fall * 0.32f, s * 0.24f), new Vector3(0.2f, fall * 0.5f, 0.07f), 46, seed * 30 + i * 2 + s);
                }
        }

        // 가는 줄기를 한 방향으로 겹쳐 놓은 더미
        private static void Tufts(LowPolyMesh m, Vector3 center, Vector3 half, int count, int seed)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < count; i++)
            {
                var at = center + new Vector3(Range(random, -half.x, half.x), Range(random, -half.y, half.y), Range(random, -half.z, half.z));
                Vector3 way = new Vector3(Range(random, -0.35f, 0.35f), half.y > half.x ? -1f : Range(random, -0.1f, 0.25f), Range(random, -0.3f, 0.3f)) + (half.y > half.x ? Vector3.zero : Vector3.right * (random.Next(2) * 2 - 1));
                Vector3 side = Vector3.Cross(way, new Vector3(0.3f, 0.2f, 1f)).normalized * 0.017f, tip = at + way.normalized * Range(random, 0.16f, 0.32f);
                Color tone = Shade(Hay, Range(random, 0.62f, 1.05f));
                m.Quad(at - side, at + side, tip + side, tip - side, tone);
                m.Quad(at - side, tip - side, tip + side, at + side, Shade(tone, 0.85f));
            }
        }

        // ---------------------------------------------------------------- 사막: 말라붙은 바다 바닥

        // 모래에 묻힌 배의 용골과 부러진 늑골
        private static void Keel(LowPolyMesh m, int seed)
        {
            var random = new System.Random(seed);
            m.Timber(new Vector3(-2.3f, 0.02f, 0f), new Vector3(1.4f, 0.12f, 0f), 0.2f, 0.24f, Hex("776A60"), seed);
            m.Bar(new[] { new Vector3(1.3f, 0.1f, 0f), new Vector3(1.85f, 0.24f, 0f), new Vector3(2.2f, 0.55f, 0f), new Vector3(2.36f, 0.95f, 0f) }, t => Mathf.Lerp(0.12f, 0.08f, t), Hex("776A60"), 7);
            for (int i = 0; i < 7; i++)
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = -2f + i * 0.54f, reach = Range(random, 0.45f, 1f) * (i == 6 ? 0.7f : 1f);
                    var rib = new List<Vector3>();
                    for (int k = 0; k <= 5; k++)
                    {
                        float t = k / 5f * reach;
                        rib.Add(new Vector3(x + t * 0.05f, 0.06f + t * t * 0.78f, s * Mathf.Sin(t * 1.35f) * 0.52f));
                    }

                    m.Bar(rib, t => Mathf.Lerp(0.055f, 0.036f, t), Shade(Hex("776A60"), Range(random, 0.8f, 1.1f)), 6);
                }

            // 떨어져 나와 옆에 누운 널
            m.Timber(new Vector3(-1.4f, 0.03f, -0.5f), new Vector3(0.3f, 0.06f, -0.62f), 0.22f, 0.05f, Hex("8C7660"), seed + 3);
            m.Blob(new Vector3(-0.6f, -0.02f, 0.1f), new Vector3(1.9f, 0.13f, 0.34f), Shade(Sand, 0.95f), Shade(Sand, 1.08f), seed, 0.1f, 3);
        }

        // 바위에 기댄 채 굳은 닻과 사슬
        private static void Anchor(LowPolyMesh m)
        {
            Cut(new Vector3(0.1f, 0.2f, 0.36f), new Vector3(0.52f, 0.42f, 0.3f), new Vector3(4f, 20f, 0f), 5, 9).Draw(m, Shade(Sand, 0.86f), 5);
            Quaternion lean = Quaternion.Euler(20f, 0f, -8f);
            Color rust = Hex("6B4436");
            Vector3 At(float x, float y) => lean * new Vector3(x, y, 0f) + new Vector3(0f, 0.04f, -0.3f);
            m.Tube(At(0f, 0f), At(0f, 1.62f), 0.07f, 0.055f, 9, rust, Shade(rust, 1.15f));
            var arms = new List<Vector3>();
            for (int i = 0; i <= 12; i++)
            {
                float a = Mathf.Lerp(-1.15f, 1.15f, i / 12f);
                arms.Add(At(Mathf.Sin(a) * 0.62f, 0.62f - Mathf.Cos(a) * 0.62f));
            }

            m.Bar(arms, t => Mathf.Lerp(0.075f, 0.035f, Mathf.Abs(t * 2f - 1f)), rust, 8);
            for (int s = -1; s <= 1; s += 2) m.Slab(At(s * 0.55f, 0.4f), new Vector3(0.24f, 0.2f, 0.05f), 0f, Shade(rust, 1.1f), 6 + s, 0.02f, 0.02f, lean * Quaternion.Euler(0f, 0f, s * 38f));
            m.Timber(At(-0.5f, 1.42f), At(0.5f, 1.42f), 0.1f, 0.12f, Hex("776A60"), 9);
            m.Coil(At(0f, 1.74f), lean * Vector3.forward, 0.12f, 0.025f, 1, rust);
            for (int i = 0; i < 9; i++)
            {
                float t = i / 8f;
                var at = new Vector3(0.12f + t * 0.62f, Mathf.Lerp(1.62f, 0.05f, Mathf.Min(1f, t * 1.9f)) + 0.02f, Mathf.Lerp(0.26f, -0.42f, t));
                m.Coil(at, i % 2 == 0 ? new Vector3(1f, 0.2f, 0f) : new Vector3(0.1f, 0.6f, 1f), 0.075f, 0.018f, 1, Shade(rust, 0.9f + i % 3 * 0.08f));
            }
        }

        // 소금이 하얗게 남은 바닥에 뒹구는 커다란 조개
        private static void Shells(LowPolyMesh m)
        {
            for (int i = 0; i < 9; i++) m.Slab(new Vector3((i % 5 - 2) * 0.62f + i / 5 * 0.3f, 0f, i / 5 * 0.56f - 0.26f), new Vector3(0.58f, 0.09f, 0.52f), i * 17f, Shade(Hex("E3D9C6"), 0.92f + i % 3 * 0.05f), i, 0.04f, 0.08f);
            Shell(new Vector3(-0.5f, 0.05f, 0.05f), 0.46f, 66f, -18f);
            Shell(new Vector3(0.36f, 0.05f, -0.08f), 0.34f, 28f, 40f);
            Shell(new Vector3(0.94f, 0.05f, 0.2f), 0.22f, 80f, 130f);

            void Shell(Vector3 at, float size, float open, float yaw)
            {
                Quaternion turn = Quaternion.Euler(-open, yaw, 0f);
                const int ribs = 22, rows = 7;
                Vector3 Point(int i, int k)
                {
                    float a = Mathf.Lerp(-1.25f, 1.25f, i / (float)ribs), r = k / (float)rows;
                    float bulge = Mathf.Sin(r * Mathf.PI * 0.62f) * 0.42f * Mathf.Cos(a * 0.8f) + (i % 2 == 0 ? 0.05f : 0f) * r;
                    return at + turn * (new Vector3(Mathf.Sin(a) * r, bulge, Mathf.Cos(a) * r) * size);
                }

                for (int i = 0; i < ribs; i++)
                    for (int k = 0; k < rows; k++)
                    {
                        Color tone = Color.Lerp(Hex("C9A58C"), Hex("EFE3D2"), (k + i % 2) / (float)rows);
                        m.Quad(Point(i, k), Point(i, k + 1), Point(i + 1, k + 1), Point(i + 1, k), tone);
                        m.Quad(Point(i, k), Point(i + 1, k), Point(i + 1, k + 1), Point(i, k + 1), Shade(tone, 0.8f));
                    }
            }
        }

        // 모래에 반쯤 묻힌 고래의 머리뼈. 주둥이가 길게 뻗었다
        private static void SeaSkull(LowPolyMesh m)
        {
            Chunk back = Cut(new Vector3(0f, 0.36f, 0.78f), new Vector3(0.62f, 0.52f, 0.44f), new Vector3(-8f, 4f, 3f), 41, 12);
            back.Draw(m, Bone, 41);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Bar(new[] { new Vector3(s * 0.4f, 0.4f, 0.6f), new Vector3(s * 0.44f, 0.42f, 0.1f), new Vector3(s * 0.3f, 0.26f, -0.6f), new Vector3(s * 0.08f, 0.06f, -1.35f) }, t => Mathf.Lerp(0.17f, 0.06f, t), Shade(Bone, 0.95f), 9);
                // 눈구멍을 두른 뼈
                m.Coil(new Vector3(s * 0.58f, 0.42f, 0.42f), new Vector3(s, 0.1f, -0.2f), 0.15f, 0.045f, 1, Shade(Bone, 1.05f));
                m.Blob(new Vector3(s * 0.55f, 0.42f, 0.43f), new Vector3(0.05f, 0.12f, 0.12f), Hex("3A3128"), Hex("4A3F33"), 7 + s, 0.05f, 2);
                m.Bar(new[] { new Vector3(s * 0.75f, 0.04f, 0.7f), new Vector3(s * 0.82f, 0.09f, -0.1f), new Vector3(s * 0.6f, 0.06f, -0.9f), new Vector3(s * 0.36f, 0f, -1.4f) }, t => Mathf.Lerp(0.09f, 0.045f, t), Shade(Bone, 0.88f), 8);
            }

            m.Bar(new[] { new Vector3(0f, 0.62f, 0.55f), new Vector3(0f, 0.5f, 0.05f), new Vector3(0f, 0.3f, -0.6f), new Vector3(0f, 0.08f, -1.4f) }, t => Mathf.Lerp(0.2f, 0.05f, t), Bone, 9);
            m.Blob(new Vector3(0f, -0.02f, 0.2f), new Vector3(1f, 0.14f, 1.3f), Shade(Sand, 0.95f), Shade(Sand, 1.08f), 9, 0.1f, 3);
        }

        // ---------------------------------------------------------------- 강: 어부의 물가

        // 생선을 꼬리째 걸어 말리는 덕장
        private static void FishRack(LowPolyMesh m, float length, int seed)
        {
            int frames = Mathf.Max(2, Mathf.RoundToInt(length / 1.5f) + 1);
            for (int i = 0; i < frames; i++)
            {
                float x = Mathf.Lerp(-length * 0.5f, length * 0.5f, i / (frames - 1f));
                for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(x, -0.15f, s * 0.42f), new Vector3(x, 1.86f, -s * 0.07f), 0.045f, 0.034f, 7, Bark, Pale);
                m.Coil(new Vector3(x, 1.68f, 0f), Vector3.right, 0.075f, 0.014f, 3, Hemp);
            }

            for (int k = 0; k < 2; k++)
                for (int s = -1; s <= 1; s += 2)
                    if (k == 1 || length > 2f) m.Tube(new Vector3(-length * 0.5f - 0.2f, 1.02f + k * 0.62f, s * (k == 1 ? 0.05f : 0.19f)), new Vector3(length * 0.5f + 0.2f, 1.02f + k * 0.62f, s * (k == 1 ? 0.05f : 0.19f)), 0.03f, 0.027f, 6, Pale, Pale);
            var random = new System.Random(seed);
            for (int k = 0; k < 2; k++)
                for (float x = -length * 0.5f + 0.16f; x < length * 0.5f - 0.1f; x += Range(random, 0.15f, 0.22f))
                {
                    if (random.Next(8) == 0 || k == 0 && length < 2f) continue;
                    Fish(m, new Vector3(x, 1.6f - (1 - k) * 0.62f, (k == 1 ? -0.1f : -0.24f)), Range(random, 0.36f, 0.5f), Range(random, -16f, 16f), random.Next(100));
                }
        }

        // 꼬리가 위로 가게 매달린 생선 한 마리
        private static void Fish(LowPolyMesh m, Vector3 tail, float size, float yaw, int seed)
        {
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Color skin = Shade(Hex("8D9187"), 0.85f + seed % 5 * 0.06f);
            var rings = new List<Vector3[]>();
            float[] wide = { 0.012f, 0.02f, 0.06f, 0.085f, 0.075f, 0.045f, 0.008f }, at = { 0.12f, 0.2f, 0.42f, 0.62f, 0.8f, 0.92f, 1f };
            for (int i = 0; i < wide.Length; i++)
            {
                var ring = new Vector3[8];
                for (int k = 0; k < ring.Length; k++)
                {
                    float a = k * Mathf.PI / 4f;
                    ring[k] = tail + turn * new Vector3(Mathf.Cos(a) * wide[i] * size * 2.2f, -at[i] * size, Mathf.Sin(a) * wide[i] * size * 1.1f);
                }

                rings.Add(ring);
            }

            m.Loft(rings, skin);
            Vector3 root = tail + Vector3.down * (0.16f * size), a1 = tail + turn * new Vector3(-0.17f, 0.06f, 0f) * size, b1 = tail + turn * new Vector3(0.17f, 0.06f, 0f) * size;
            m.Tri(root, a1, b1, Shade(skin, 0.8f));
            m.Tri(root, b1, a1, Shade(skin, 0.8f));
        }

        // 겨울을 나려고 굄목 위에 엎어 둔 조각배와 노
        private static void TurnedBoat(LowPolyMesh m)
        {
            var boat = new LowPolyMesh();
            Landmarks.RowBoat(boat, Hex("8C7660"), true);
            m.Append(boat, new Vector3(0f, 0.74f, 0f), Quaternion.Euler(0f, 0f, 180f));
            // RowBoat은 바닥 한가운데가 비어 있다. 엎으면 그 틈이 위로 보여서 바닥 널로 덮는다
            const int planks = 9;
            for (int i = 0; i < planks; i++)
            {
                float a = i / (float)planks, b = (i + 1f) / planks, wideA = Bottom(a), wideB = Bottom(b), fore = (a - 0.5f) * 3.6f, aft = (b - 0.5f) * 3.6f;
                m.Quad(new Vector3(-wideA, 0.725f, fore), new Vector3(-wideB, 0.725f, aft), new Vector3(wideB, 0.725f, aft), new Vector3(wideA, 0.725f, fore), Shade(Pale, 0.9f + i % 3 * 0.07f));
            }

            m.Timber(new Vector3(0f, 0.75f, -1.7f), new Vector3(0f, 0.75f, 1.7f), 0.08f, 0.09f, Bark, 6);
            float Bottom(float t) => 0.27f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(t * Mathf.PI)), 0.6f) + 0.01f;
            for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(-0.7f, 0.08f, s * 0.95f), new Vector3(0.7f, 0.08f, s * 0.9f), 0.09f, 0.085f, 8, Bark, Bark);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Tube(new Vector3(0.78f + s * 0.04f, 0.1f, -1.2f), new Vector3(0.7f - s * 0.05f, 0.14f, 0.7f), 0.026f, 0.03f, 6, Pale, Pale);
                m.Slab(new Vector3(0.7f - s * 0.07f, 0.14f, 0.95f), new Vector3(0.15f, 0.03f, 0.56f), -3f * s, Hex("A07B58"), 3 + s, 0.012f, 0.01f);
            }
        }

        // 버들로 엮은 통발 셋과 그물추를 꿴 밧줄
        private static void FishTraps(LowPolyMesh m)
        {
            Trap(new Vector3(-0.82f, 0.26f, 0.05f), new Vector3(1f, 0f, 0.12f), 0.26f, 0.94f);
            Trap(new Vector3(0.36f, 0.24f, 0.16f), new Vector3(1f, 0f, -0.3f), 0.24f, 0.86f);
            Trap(new Vector3(1.12f, 0.02f, -0.12f), Vector3.up, 0.23f, 0.7f);
            m.Bar(new[] { new Vector3(-1.5f, 0.03f, -0.42f), new Vector3(-0.8f, 0.03f, -0.3f), new Vector3(-0.1f, 0.03f, -0.44f), new Vector3(0.6f, 0.03f, -0.34f), new Vector3(1.4f, 0.03f, -0.46f) }, _ => 0.022f, Hemp, 6);
            for (int i = 0; i < 6; i++) Cut(new Vector3(-1.3f + i * 0.5f, 0.06f, -0.37f + i % 2 * 0.04f), new Vector3(0.09f, 0.06f, 0.07f), new Vector3(0f, i * 44f, 0f), 20 + i).Draw(m, Slate, i);

            void Trap(Vector3 from, Vector3 way, float radius, float length)
            {
                way = way.normalized;
                Quaternion turn = Quaternion.FromToRotation(Vector3.up, way);
                float Wide(float t) => radius * (t < 0.7f ? 1f : Mathf.Lerp(1f, 0.38f, (t - 0.7f) / 0.3f));
                for (int i = 0; i < 6; i++) m.Coil(from + way * (length * i / 5f), way, Wide(i / 5f), 0.016f, 1, Shade(Bark, 0.9f + i % 2 * 0.15f));
                for (int k = 0; k < 16; k++)
                {
                    float a = k * Mathf.PI / 8f;
                    Vector3 side = turn * new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    m.Bar(new[] { from + side * Wide(0f), from + way * (length * 0.7f) + side * Wide(0.7f), from + way * length + side * Wide(1f) }, _ => 0.009f, Shade(Pale, 0.85f + k % 3 * 0.1f), 4);
                }
            }
        }

        // ---------------------------------------------------------------- 얼음: 얼음을 켜는 곳

        // 톱으로 켜서 줄지어 쌓은 얼음덩이와 꽂아 둔 톱
        private static void CutIce(LowPolyMesh m, int seed)
        {
            var random = new System.Random(seed);
            for (int row = 0; row < 2; row++)
                for (int i = 0; i < 6 - row * 3; i++)
                {
                    var at = new Vector3(-2f + i * 0.72f + row * 0.4f, 0.2f + row * 0.4f, Range(random, -0.04f, 0.04f));
                    m.Slab(at, new Vector3(0.66f, 0.39f, 0.78f), Range(random, -4f, 4f), Color.Lerp(Ice, Hex("CFE6F2"), Range(random, 0.1f, 0.8f)), seed * 10 + row * 7 + i, 0.03f, 0.012f);
                    if (row == 1 || i > 3) m.Slab(at + Vector3.up * 0.21f, new Vector3(0.6f, 0.05f, 0.7f), 0f, Snow, seed + i, 0.03f, 0.03f);
                }

            // 톱날은 눈에 박혀 있고 손잡이만 위로 나와 있다
            Quaternion lean = Quaternion.Euler(0f, 12f, -14f);
            Vector3 foot = new Vector3(2.02f, -0.05f, -0.2f);
            m.Slab(foot + lean * Vector3.up * 0.36f, new Vector3(0.13f, 0.76f, 0.012f), 0f, Hex("6C707C"), 61, 0.003f, 0f, lean);
            m.Tube(foot + lean * new Vector3(-0.2f, 0.78f, 0f), foot + lean * new Vector3(0.2f, 0.78f, 0f), 0.026f, 0.026f, 7, Bark, Bark);
            for (int i = 0; i < 9; i++) m.Slab(new Vector3(Range(random, 1.5f, 2.3f), 0.03f, Range(random, -0.5f, 0.45f)), new Vector3(0.14f, 0.08f, 0.1f), i * 40f, Shade(Ice, 1.15f), 70 + i, 0.02f, 0.03f);
        }

        // 세 다리 틀에 밧줄과 집게로 들어 올린 얼음덩이
        private static void IceHoist(LowPolyMesh m)
        {
            var top = new Vector3(0f, 2.05f, 0f);
            for (int i = 0; i < 3; i++)
            {
                var side = new Vector3(Mathf.Cos(i * 2.094f + 0.5f), 0f, Mathf.Sin(i * 2.094f + 0.5f));
                m.Tube(side * 0.76f + Vector3.down * 0.12f, top - side * 0.09f + Vector3.up * 0.14f, 0.055f, 0.04f, 8, Bark, Pale);
            }

            m.Coil(top + Vector3.down * 0.08f, Vector3.up, 0.09f, 0.018f, 4, Hemp);
            m.Tube(top + Vector3.down * 0.1f, new Vector3(0f, 1.26f, 0f), 0.014f, 0.014f, 5, Hemp, Hemp);
            for (int s = -1; s <= 1; s += 2) m.Bar(new[] { new Vector3(s * 0.02f, 1.28f, 0f), new Vector3(s * -0.1f, 1.14f, 0f), new Vector3(s * 0.26f, 0.98f, 0f), new Vector3(s * 0.31f, 0.82f, 0f), new Vector3(s * 0.23f, 0.76f, 0f) }, _ => 0.018f, Iron, 6);
            m.Slab(new Vector3(0f, 0.72f, 0f), new Vector3(0.48f, 0.42f, 0.56f), 0f, Hex("B7D8E6"), 5, 0.03f, 0.01f);
            // 켜낸 자리에 드러난 검푸른 물
            m.Turned(new Vector3(0f, 0.01f, 0f), Vector3.up, Hex("1F3F55"), 18, new Vector2(0.44f, 0f), new Vector2(0f, 0.012f));
            for (int i = 0; i < 10; i++) m.Slab(new Vector3(Mathf.Cos(i * 0.628f) * 0.52f, 0.05f, Mathf.Sin(i * 0.628f) * 0.52f), new Vector3(0.28f, 0.13f, 0.17f), 90f - i * 36f, i % 3 == 0 ? Ice : Snow, i, 0.04f, 0.03f);
        }

        // 바람을 막으려고 둥글게 쌓은 눈 벽돌 담. 안쪽에 썰매를 기대 두었다
        private static void SnowWall(LowPolyMesh m)
        {
            for (int row = 0; row < 5; row++)
                for (int i = 0; i < 8; i++)
                {
                    // 양 끝으로 갈수록 낮다
                    if (row > 4 - Mathf.Abs(i + row % 2 * 0.5f - 3.6f) * 0.9f + 0.6f) continue;
                    float x = -2.2f + (i + row % 2 * 0.5f) * 0.6f;
                    m.Slab(new Vector3(x, 0.16f + row * 0.31f, 0.3f - x * x * 0.08f + row * 0.02f), new Vector3(0.58f, 0.3f, 0.36f), x * 9f, Shade(Snow, 0.9f + (i * 3 + row) % 4 * 0.035f), row * 10 + i, 0.05f, 0.03f);
                }

            for (int s = -1; s <= 1; s += 2) m.Bar(new[] { new Vector3(0.3f + s * 0.24f, 0.02f, -0.36f), new Vector3(0.3f + s * 0.23f, 0.95f, -0.02f), new Vector3(0.3f + s * 0.22f, 1.3f, 0.02f), new Vector3(0.3f + s * 0.21f, 1.46f, -0.1f) }, _ => 0.03f, Bark, 6);
            // 널을 촘촘히 깔아 사다리가 아니라 썰매로 보이게 한다
            for (int i = 0; i < 9; i++) m.Timber(new Vector3(0.02f, 0.2f + i * 0.1f, -0.33f + i * 0.036f), new Vector3(0.58f, 0.2f + i * 0.1f, -0.33f + i * 0.036f), 0.03f, 0.085f, Hex("A07B58"), i);
        }

        // ---------------------------------------------------------------- 화산: 온천

        // 뜨거운 물이 흘러넘치며 쌓은 접시 모양 단들
        private static void Terraces(LowPolyMesh m, int seed)
        {
            var random = new System.Random(seed);
            Color crust = Hex("C9B79A"), rim = Hex("E6DCC8");
            (float X, float Z, float Size, float Tall)[] bowls = { (0.1f, 0.12f, 0.78f, 0.46f), (-0.95f, -0.02f, 0.66f, 0.32f), (1.12f, 0f, 0.62f, 0.3f), (-1.75f, -0.1f, 0.5f, 0.18f), (1.85f, -0.06f, 0.46f, 0.16f), (0.2f, -0.52f, 0.5f, 0.2f) };
            foreach ((float x, float z, float size, float tall) in bowls)
            {
                const int sides = 20;
                float phase = Range(random, 0f, 6f);
                Vector3[] Ring(float reach, float y) => Enumerable.Range(0, sides).Select(i =>
                {
                    float a = i * Mathf.PI * 2f / sides, wave = 1f + 0.07f * Mathf.Sin(a * 3f + phase) + 0.04f * Mathf.Sin(a * 7f + phase);
                    return new Vector3(x + Mathf.Cos(a) * size * reach * wave, y, z + Mathf.Sin(a) * size * reach * wave * 0.8f);
                }).ToArray();
                m.Loft(new List<Vector3[]> { Ring(1.16f, -0.1f), Ring(1.06f, tall * 0.55f), Ring(1f, tall) }, crust, true, false);
                m.Loft(new List<Vector3[]> { Ring(1.02f, tall - 0.03f), Ring(1f, tall + 0.03f), Ring(0.92f, tall + 0.03f), Ring(0.88f, tall - 0.06f) }, rim, false, false);
                Vector3[] pool = Ring(0.9f, tall - 0.03f);
                var middle = new Vector3(x, tall - 0.03f, z);
                // 가운데로 갈수록 깊고 푸르다
                for (int i = 0; i < sides; i++) m.Tri(middle, pool[(i + 1) % sides], pool[i], Hex("2C7F8C"), Hex("8CC4BE"), Hex("8CC4BE"));
            }
        }

        // 열수가 솟던 자리에 광물이 자라 만든 굴뚝들
        private static void Chimneys(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            int count = Mathf.RoundToInt(3f + length * 1.6f);
            for (int i = 0; i < count; i++)
            {
                float x = Mathf.Lerp(-length * 0.5f, length * 0.5f, (i + 0.5f) / count), tall = Range(random, 0.5f, 1.1f) + (i % 3 == 1 ? 0.65f : 0f), wide = Range(random, 0.2f, 0.32f);
                var foot = new Vector3(x, -0.1f, Range(random, -0.24f, 0.24f));
                Vector3 axis = new Vector3(Range(random, -0.12f, 0.12f), 1f, Range(random, -0.08f, 0.08f)).normalized;
                var profile = new List<Vector2>();
                for (int k = 0; k <= 9; k++)
                {
                    float t = k / 9f;
                    profile.Add(new Vector2(wide * (Mathf.Lerp(1.5f, 0.55f, Mathf.Sqrt(t)) + (k % 2 == 0 ? 0.09f : -0.04f) + Range(random, -0.05f, 0.05f)), t * (tall + 0.1f)));
                }

                profile.Add(new Vector2(wide * 0.3f, tall + 0.1f));
                profile.Add(new Vector2(wide * 0.22f, tall - 0.12f));
                profile.Add(new Vector2(0f, tall - 0.14f));
                m.Turned(foot, axis, Shade(i % 3 == 0 ? Hex("B7A07A") : Hex("8F7F70"), Range(random, 0.85f, 1.1f)), 11, profile.ToArray());
            }

            for (int i = 0; i < 6 + length * 2f; i++) Cut(new Vector3(Range(random, -length * 0.5f - 0.2f, length * 0.5f + 0.2f), 0.05f, Range(random, -0.55f, 0.5f)), new Vector3(0.17f, 0.12f, 0.15f), new Vector3(0f, i * 51f, 0f), seed + 30 + i).Draw(m, Shade(i % 3 == 0 ? Hex("C9A84E") : Hex("6A5F5C"), 0.9f), i);
        }
    }
}
