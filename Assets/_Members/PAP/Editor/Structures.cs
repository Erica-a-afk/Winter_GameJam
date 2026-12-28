using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>섬마다 다른 느낌을 내는 건물·유적 조형물. 앞은 화면 쪽(-z)이다.</summary>
    public static class Structures
    {
        public static readonly Color Stone = Hex("9A948C"), StoneDark = Hex("6F6B6C"), Wood = Hex("765640"), WoodLight = Hex("A07B58");
        public static readonly Color Sandstone = Hex("C39A68"), SandstoneDark = Hex("94694A"), Iron = Hex("3E3C46"), Gold = Hex("D2A24A");

        // ---------------------------------------------------------------- 공용

        /// <summary>막돌을 쌓은 담. x축을 따라 길이만큼.</summary>
        public static void Masonry(LowPolyMesh m, Vector3 center, float length, float height, float thickness, Color color, int seed, float ragged = 0.35f, float yaw = 0f)
        {
            var random = new System.Random(seed);
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            const float row = 0.34f;
            int rows = Mathf.Max(1, Mathf.RoundToInt(height / row));
            for (int r = 0; r < rows; r++)
            {
                float x = -length * 0.5f - Range(random, 0f, 0.3f);
                while (x < length * 0.5f - 0.12f)
                {
                    float width = Mathf.Min(Range(random, 0.42f, 0.85f), length * 0.5f - x + 0.05f);
                    float crumble = Mathf.PerlinNoise((x + seed) * 0.45f, seed * 0.7f) * ragged * 2f * rows;
                    if (r < rows - crumble)
                        m.Slab(center + turn * new Vector3(x + width * 0.5f, (r + 0.5f) * row, Range(random, -0.04f, 0.04f)), new Vector3(width * 0.97f, row * 0.97f, thickness * Range(random, 0.9f, 1.06f)), yaw + Range(random, -2f, 2f),
                            Shade(color, Range(random, 0.86f, 1.12f)), random.Next(), 0.045f, 0.03f);
                    x += width;
                }
            }
        }

        /// <summary>비탈길에 놓는 돌계단. 원점에서 z 앞쪽으로 length만큼 가며 rise만큼 오른다.</summary>
        public static void Steps(LowPolyMesh m, float length, float rise, float halfWidth, Color color, int seed)
        {
            var random = new System.Random(seed);
            int count = Mathf.Max(3, Mathf.RoundToInt(length / 0.62f));
            for (int i = 0; i < count; i++)
            {
                float t = (i + 0.5f) / count;
                for (int s = -1; s <= 1; s += 2)
                    m.Slab(new Vector3(s * halfWidth * 0.47f + Range(random, -0.05f, 0.05f), rise * t - 0.12f, length * t), new Vector3(halfWidth * 0.93f, 0.32f, length / count * 0.98f), Range(random, -2f, 2f), Shade(color, Range(random, 0.85f, 1.1f)), random.Next(), 0.05f, 0.035f);
            }
        }

        public static void Pillar(LowPolyMesh m, float height, float radius, Color color, bool broken, int seed)
        {
            m.Slab(Vector3.up * 0.15f, new Vector3(radius * 3f, 0.36f, radius * 3f), 0f, color, seed);
            int drums = Mathf.Max(1, Mathf.RoundToInt(height / 0.8f));
            var random = new System.Random(seed);
            for (int i = 0; i < drums; i++)
            {
                float y = 0.3f + i * 0.8f;
                var shift = new Vector3(Range(random, -0.03f, 0.03f), 0f, Range(random, -0.03f, 0.03f));
                m.Tube(shift + Vector3.up * y, shift + Vector3.up * (y + 0.78f), radius, radius * 0.97f, 12, Shade(color, Range(random, 0.85f, 1f)), Shade(color, Range(random, 0.95f, 1.1f)));
            }

            float top = 0.3f + drums * 0.8f;
            if (broken) m.Rock(Vector3.up * top, new Vector3(radius * 0.95f, 0.35f, radius * 0.95f), color, seed, 12, 0f, 2);
            else m.Slab(Vector3.up * (top + 0.18f), new Vector3(radius * 3.1f, 0.4f, radius * 3.1f), 0f, Shade(color, 1.05f), seed + 1);
        }

        public static void FallenPillar(LowPolyMesh m, Color color, int seed)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < 4; i++)
            {
                float x = -1.9f + i * 1.15f;
                m.Tube(new Vector3(x, 0.38f, Range(random, -0.12f, 0.12f)), new Vector3(x + 0.95f, 0.38f, Range(random, -0.12f, 0.12f)), 0.46f, 0.45f, 12, Shade(color, 0.9f), color);
            }
        }

        public static void Lantern(LowPolyMesh m, Color color)
        {
            m.Slab(Vector3.up * 0.1f, new Vector3(0.6f, 0.25f, 0.6f), 0f, color, 1);
            m.Tube(Vector3.up * 0.2f, Vector3.up * 1.05f, 0.14f, 0.11f, 8, Shade(color, 0.85f), color);
            m.Slab(Vector3.up * 1.12f, new Vector3(0.52f, 0.14f, 0.52f), 0f, color, 2);
            m.Blob(Vector3.up * 1.36f, new Vector3(0.14f, 0.17f, 0.14f), Glow(Hex("F2A33C"), 0.8f), Glow(Hex("FFD98A"), 1f), 3, 0f, 2);
            for (int i = 0; i < 4; i++) m.Tube(Corner(i, 0.2f, 1.18f), Corner(i, 0.2f, 1.56f), 0.035f, 0.035f, 5, color, color);
            m.Tube(Vector3.up * 1.56f, Vector3.up * 1.92f, 0.42f, 0.04f, 4, Shade(color, 0.8f), Shade(color, 1.1f), 0.785f);
        }

        private static Vector3 Corner(int i, float reach, float y) => new Vector3((i & 1) == 0 ? -reach : reach, y, (i & 2) == 0 ? -reach : reach);

        public static void Fence(LowPolyMesh m, float length, int seed)
        {
            var random = new System.Random(seed);
            int posts = Mathf.RoundToInt(length / 1.4f);
            for (int i = 0; i <= posts; i++)
            {
                float x = -length * 0.5f + length * i / posts;
                m.Tube(new Vector3(x, -0.2f, 0f), new Vector3(x + Range(random, -0.05f, 0.05f), Range(random, 0.85f, 1.05f), 0f), 0.08f, 0.065f, 6, Wood, WoodLight);
                if (i == posts) break;
                for (int r = 0; r < 2; r++)
                    m.Tube(new Vector3(x - 0.1f, 0.38f + r * 0.36f + Range(random, -0.05f, 0.05f), 0.07f), new Vector3(x + length / posts + 0.1f, 0.38f + r * 0.36f + Range(random, -0.05f, 0.05f), 0.07f), 0.045f, 0.04f, 5, WoodLight, Wood);
            }
        }

        public static void Crates(LowPolyMesh m)
        {
            Crate(m, new Vector3(0f, 0.4f, 0f), 0.8f, 8f, 1);
            Crate(m, new Vector3(0.85f, 0.33f, 0.15f), 0.66f, -14f, 2);
            Crate(m, new Vector3(0.2f, 1.08f, 0.05f), 0.56f, 27f, 3);
            m.Tube(new Vector3(-0.85f, 0f, 0.1f), new Vector3(-0.85f, 0.45f, 0.1f), 0.3f, 0.36f, 12, Wood, WoodLight);
            m.Tube(new Vector3(-0.85f, 0.45f, 0.1f), new Vector3(-0.85f, 0.9f, 0.1f), 0.36f, 0.3f, 12, WoodLight, Wood);
        }

        private static void Crate(LowPolyMesh m, Vector3 center, float size, float yaw, int seed)
        {
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            m.Slab(center, Vector3.one * size * 0.94f, yaw, Shade(Wood, 0.9f), seed, 0.02f, 0f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 side = Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward;
                Vector3 face = center + turn * side * (size * 0.48f);
                for (int s = -1; s <= 1; s += 2)
                    m.Slab(face + Vector3.up * (s * size * 0.41f), new Vector3(i % 2 == 0 ? size : 0.07f, size * 0.16f, i % 2 == 0 ? 0.07f : size), yaw, WoodLight, seed + i, 0.015f, 0f);
            }
        }

        public static void ArchBridge(LowPolyMesh m, float half, float width, Color color)
        {
            const float arch = 0.4f;
            int steps = Mathf.RoundToInt(half * 2f / 0.42f);
            for (int i = 0; i < steps; i++)
            {
                float x = Mathf.Lerp(-half, half, (i + 0.5f) / steps), y = BridgeY(x, half, arch);
                float slope = Mathf.Atan(-2f * arch * x / (half * half)) * Mathf.Rad2Deg;
                for (int s = -1; s <= 1; s++)
                    m.Slab(new Vector3(x, y - 0.12f, s * width * 0.32f), new Vector3(0.41f, 0.3f, width * 0.315f), 0f, Shade(color, 0.9f + ((i * 7 + s * 3) % 5) * 0.05f), i * 3 + s + 9, 0.04f, 0.02f, Quaternion.Euler(0f, 0f, slope));
                for (int s = -1; s <= 1; s += 2)
                {
                    m.Slab(new Vector3(x, y + 0.24f, s * (width * 0.5f + 0.08f)), new Vector3(0.4f, 0.52f, 0.26f), 0f, Shade(color, 0.85f + (i % 3) * 0.08f), i + 50 + s, 0.05f, 0.02f, Quaternion.Euler(0f, 0f, slope));
                    m.Slab(new Vector3(x, y - 0.5f - Mathf.Abs(x) / half * 0.5f, s * width * 0.45f), new Vector3(0.42f, 0.7f + Mathf.Abs(x) / half * 0.9f, 0.35f), 0f, Shade(color, 0.72f), i + 90 + s, 0.04f, 0.02f);
                }
            }
        }

        public static float BridgeY(float x, float half, float arch = 0.4f) => arch * (1f - x / half * (x / half)) + 0.03f;

        // ---------------------------------------------------------------- 평지

        public static void RuinedHouse(LowPolyMesh m, int seed)
        {
            Masonry(m, new Vector3(0f, 0f, 2f), 5.2f, 2.9f, 0.5f, Stone, seed, 0.18f);
            Masonry(m, new Vector3(-2.4f, 0f, 0f), 4f, 2.5f, 0.5f, Stone, seed + 1, 0.3f, 90f);
            Masonry(m, new Vector3(2.4f, 0f, 0.4f), 3.2f, 1.6f, 0.5f, Stone, seed + 2, 0.4f, 90f);
            Masonry(m, new Vector3(-1.6f, 0f, -2f), 1.9f, 1.3f, 0.5f, Stone, seed + 3, 0.4f);
            for (int i = 0; i < 4; i++)
                m.Tube(new Vector3(-1.8f + i * 1.1f, 2.7f - i * 0.12f, 2f), new Vector3(-1.7f + i * 1.05f, i == 2 ? 0.15f : 2.1f - i * 0.4f, i == 2 ? -0.6f : -1.1f + i * 0.5f), 0.1f, 0.085f, 6, Wood, WoodLight);
            m.LeafCluster(new Vector3(-2.3f, 1.9f, 1.8f), new Vector3(0.8f, 0.9f, 0.6f), Hex("33502F"), Hex("839650"), 160, 0.11f, seed, 0.2f);
        }

        public static void Menhir(LowPolyMesh m, float height, int seed)
        {
            var random = new System.Random(seed);
            m.Slab(new Vector3(0f, height * 0.5f - 0.2f, 0f), new Vector3(0.95f, height, 0.62f), Range(random, -14f, 14f), StoneDark, seed, 0.14f, 0.12f, Quaternion.Euler(Range(random, -5f, 5f), 0f, Range(random, -6f, 6f)));
            for (int i = 0; i < 4; i++)
                m.Tube(new Vector3(-0.2f + 0.1f * i, height * (0.4f + 0.08f * i), -0.36f), new Vector3(0.12f, height * (0.44f + 0.08f * i), -0.37f), 0.028f, 0.028f, 4, Hex("BFC7A0"), Hex("BFC7A0"));
            m.Blob(new Vector3(0f, height - 0.22f, 0f), new Vector3(0.42f, 0.1f, 0.3f), Hex("4E6B35"), Hex("8A9A4C"), seed, 0.2f);
        }

        public static void Trilithon(LowPolyMesh m, float width, float height, Color color, int seed)
        {
            for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * width * 0.5f, height * 0.5f - 0.2f, 0f), new Vector3(0.95f, height, 0.9f), s * 5f, Shade(color, 0.92f), seed + s, 0.12f, 0.08f);
            m.Slab(new Vector3(0f, height + 0.12f, 0f), new Vector3(width + 1.7f, 0.72f, 1.05f), 1.5f, color, seed + 5, 0.12f, 0.07f);
        }

        public static void Well(LowPolyMesh m)
        {
            for (int r = 0; r < 3; r++)
                for (int i = 0; i < 10; i++)
                {
                    float angle = (i + r * 0.5f) * 36f;
                    m.Slab(Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0.15f + r * 0.3f, 0.85f), new Vector3(0.52f, 0.29f, 0.32f), angle, Shade(Stone, 0.85f + (i * 3 + r) % 4 * 0.07f), i + r * 10, 0.04f, 0.02f);
                }

            // 바닥까지 마른 우물
            m.Tube(Vector3.up * 0.3f, Vector3.up * 0.45f, 0.72f, 0.72f, 12, Hex("1B1712"), Hex("2A221B"));
            for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(s * 0.85f, 0f, 0f), new Vector3(s * 0.85f, 2.1f, 0f), 0.09f, 0.08f, 6, Wood, WoodLight);
            m.Tube(new Vector3(-0.95f, 1.7f, 0f), new Vector3(0.95f, 1.7f, 0f), 0.08f, 0.08f, 8, WoodLight, WoodLight);
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 5; i++) m.Slab(new Vector3(-0.9f + i * 0.45f, 2.24f, s * 0.4f), new Vector3(0.43f, 0.07f, 0.95f), 0f, Shade(Hex("7C4B3A"), 0.9f + i % 2 * 0.15f), i, 0.02f, 0.01f, Quaternion.Euler(s * 32f, 0f, 0f));
        }

        public static void Cart(LowPolyMesh m)
        {
            m.Slab(new Vector3(0f, 0.75f, 0f), new Vector3(2.2f, 0.14f, 1.2f), 0f, WoodLight, 1);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Slab(new Vector3(0f, 1f, s * 0.58f), new Vector3(2.2f, 0.42f, 0.09f), 0f, Wood, 2 + s, 0.02f);
                Wheel(m, new Vector3(-0.3f, 0.55f, s * 0.75f), 0.55f, 8);
                m.Tube(new Vector3(1f, 0.72f, s * 0.35f), new Vector3(2.4f, 0.2f, s * 0.3f), 0.06f, 0.05f, 6, Wood, WoodLight);
            }

            m.Blob(new Vector3(-0.2f, 1.02f, 0f), new Vector3(0.9f, 0.42f, 0.5f), Hex("9C8140"), Hex("D2B768"), 5, 0.12f);
        }

        // z축을 축으로 도는 바퀴
        private static void Wheel(LowPolyMesh m, Vector3 center, float radius, int spokes)
        {
            const int rim = 16;
            for (int i = 0; i < rim; i++)
            {
                float a = i * Mathf.PI * 2f / rim, b = (i + 1) * Mathf.PI * 2f / rim;
                m.Tube(center + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * radius, center + new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f) * radius, radius * 0.11f, radius * 0.11f, 5, Wood, WoodLight);
            }

            for (int i = 0; i < spokes; i++)
            {
                float a = i * Mathf.PI * 2f / spokes;
                m.Tube(center, center + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * radius, radius * 0.06f, radius * 0.06f, 5, WoodLight, Wood);
            }

            m.Tube(center - Vector3.forward * 0.12f, center + Vector3.forward * 0.12f, radius * 0.18f, radius * 0.18f, 8, Iron, Iron);
        }

        public static void WindmillTower(LowPolyMesh m)
        {
            const int rows = 15;
            for (int r = 0; r < rows; r++)
            {
                float radius = Mathf.Lerp(2.3f, 1.45f, r / (float)rows), y = r * 0.42f + 0.2f;
                int count = Mathf.RoundToInt(radius * 6.6f);
                for (int i = 0; i < count; i++)
                {
                    float angle = (i + r % 2 * 0.5f) * 360f / count;
                    if (r < 5 && Mathf.Abs(Mathf.DeltaAngle(angle, 205f)) < 13f) continue;
                    m.Slab(Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, y, radius), new Vector3(0.97f, 0.41f, 0.42f), angle, Shade(Hex("B7AD9C"), 0.82f + (i * 7 + r * 5) % 6 * 0.055f), i + r * 40, 0.045f, 0.025f);
                }
            }

            m.Tube(Vector3.up * 0.1f, Vector3.up * 6f, 1.95f, 1.2f, 14, Hex("3A332F"), Hex("3A332F"));
            m.Tube(Vector3.up * 6.35f, Vector3.up * 6.6f, 1.95f, 1.85f, 14, Wood, WoodLight);
            for (int i = 0; i < 4; i++) m.Tube(Vector3.up * (6.55f + i * 0.5f), Vector3.up * (7.1f + i * 0.5f), 1.85f - i * 0.46f, 1.36f - i * 0.45f, 14, Shade(Hex("7C4B3A"), 0.8f), Hex("9A6249"));
            m.Tube(new Vector3(0f, 6f, -1.2f), new Vector3(0f, 6f, -2.6f), 0.22f, 0.18f, 8, Wood, WoodLight);
        }

        /// <summary>원점이 축인 풍차 날개. 천이 군데군데 찢겨 있다.</summary>
        public static void WindmillBlades(LowPolyMesh m)
        {
            m.Tube(new Vector3(0f, 0f, 0.15f), new Vector3(0f, 0f, -0.25f), 0.35f, 0.24f, 10, Iron, Hex("6A6672"));
            for (int b = 0; b < 4; b++)
            {
                Quaternion turn = Quaternion.Euler(0f, 0f, b * 90f + 22f);
                m.Tube(Vector3.zero, turn * new Vector3(0f, 4.7f, 0f), 0.1f, 0.06f, 6, Wood, WoodLight);
                for (int i = 0; i < 6; i++)
                {
                    float y = 1.05f + i * 0.62f;
                    m.Tube(turn * new Vector3(0f, y, 0f), turn * new Vector3(1.05f, y, 0f), 0.035f, 0.03f, 5, WoodLight, Wood);
                    if ((b * 5 + i) % 7 == 3 || i == 5) continue;
                    Color cloth = Shade(Hex("D8CBB0"), 0.85f + (b + i) % 3 * 0.08f);
                    Vector3 a = turn * new Vector3(0.05f, y, 0.03f), c = turn * new Vector3(1f, y, 0.12f), d = turn * new Vector3(1f, y + 0.6f, 0.12f), e = turn * new Vector3(0.05f, y + 0.6f, 0.03f);
                    m.Quad(a, c, d, e, cloth);
                    m.Quad(a, e, d, c, Shade(cloth, 0.85f));
                }

                m.Tube(turn * new Vector3(1.03f, 1f, 0.05f), turn * new Vector3(1.03f, 4.2f, 0.05f), 0.035f, 0.035f, 5, WoodLight, Wood);
            }
        }

        // ---------------------------------------------------------------- 사막

        /// <summary>모래에 어깨까지 묻힌 거대 석상.</summary>
        public static void Colossus(LowPolyMesh m)
        {
            Color c = Sandstone, d = SandstoneDark;
            m.Slab(new Vector3(0f, 0.5f, 0.3f), new Vector3(7.2f, 2.4f, 2.8f), 0f, Shade(c, 0.86f), 1, 0.3f, 0.12f);
            m.Slab(new Vector3(0f, 2f, 0.1f), new Vector3(2f, 1.2f, 1.9f), 0f, Shade(c, 0.8f), 2, 0.15f);
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 8; i++)
                    m.Slab(new Vector3(s * (1.75f + 0.07f * (8 - i)), 1.75f + i * 0.44f, 0.35f), new Vector3(1.25f, 0.42f, 2.3f), 0f, i % 2 == 0 ? Shade(c, 1.05f) : Shade(Hex("5F7C80"), 0.95f), 20 + i, 0.06f, 0.02f);
            m.Slab(new Vector3(0f, 3.7f, -0.1f), new Vector3(2.7f, 3.1f, 2.4f), 0f, c, 3, 0.32f, 0.03f);
            m.Slab(new Vector3(0f, 5.35f, 0.15f), new Vector3(3.7f, 0.62f, 2.9f), 0f, Shade(c, 1.05f), 4, 0.12f, 0.02f);
            m.Slab(new Vector3(0f, 5.95f, 0.4f), new Vector3(2.8f, 0.75f, 2.3f), 0f, Shade(Hex("5F7C80"), 1f), 5, 0.25f, 0.02f);
            m.Slab(new Vector3(0f, 4.72f, -1.36f), new Vector3(2.3f, 0.26f, 0.3f), 0f, Shade(d, 1.05f), 6, 0.06f, 0f);
            m.Slab(new Vector3(0f, 3.95f, -1.42f), new Vector3(0.46f, 1.15f, 0.5f), 0f, Shade(c, 1.03f), 7, 0.13f, 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Blob(new Vector3(s * 0.66f, 4.28f, -1.24f), new Vector3(0.36f, 0.17f, 0.15f), Shade(d, 0.55f), Shade(d, 0.7f), 8, 0f, 2);
                m.Blob(new Vector3(s * 0.66f, 4.28f, -1.34f), new Vector3(0.13f, 0.12f, 0.08f), Hex("2F4A50"), Hex("5F7C80"), 9, 0f, 2);
            }

            m.Slab(new Vector3(0f, 2.98f, -1.33f), new Vector3(1.05f, 0.17f, 0.22f), 0f, Shade(d, 0.75f), 10, 0.04f, 0f);
            m.Slab(new Vector3(0f, 1.95f, -1.35f), new Vector3(0.62f, 1.5f, 0.55f), 0f, Shade(Hex("5F7C80"), 0.9f), 11, 0.1f, 0.02f);
            m.Rock(new Vector3(-3.6f, 0.3f, -1.4f), new Vector3(1.3f, 0.9f, 1f), c, 12);
        }

        public static void Obelisk(LowPolyMesh m, float height, Color color, int seed)
        {
            m.Slab(Vector3.up * 0.25f, new Vector3(1.7f, 0.6f, 1.7f), 0f, Shade(color, 0.9f), seed, 0.08f);
            m.Tube(Vector3.up * 0.5f, Vector3.up * height, 0.72f, 0.46f, 4, Shade(color, 0.85f), Shade(color, 1.05f), 0f);
            m.Tube(Vector3.up * height, Vector3.up * (height + 0.75f), 0.46f, 0f, 4, Gold, Shade(Gold, 1.2f));
            for (int i = 0; i < 5; i++) m.Slab(new Vector3(0f, 1.2f + i * height * 0.14f, -0.53f + i * 0.025f), new Vector3(0.36f - i * 0.03f, 0.1f, 0.12f), 0f, Shade(color, 0.6f), i, 0.02f, 0f, Quaternion.Euler(0f, 45f, 0f) * Quaternion.Euler(0f, -45f, 0f));
        }

        /// <summary>피라미드 안쪽 벽보다 위에 얹히는 계단식 지붕. half = 바닥 절반 크기, y = 시작 높이.</summary>
        public static void PyramidRoof(LowPolyMesh m, Vector2 half, float y)
        {
            const int tiers = 13;
            const float rise = 0.78f;
            for (int t = 0; t < tiers; t++)
            {
                float k = 1f - t / (float)tiers;
                float hx = half.x * k, hz = half.y * k, bottom = y + t * rise;
                for (int side = 0; side < 4; side++)
                {
                    bool alongX = side < 2;
                    float length = alongX ? hx * 2f : hz * 2f;
                    int count = Mathf.Max(1, Mathf.RoundToInt(length / 1.7f));
                    for (int i = 0; i < count; i++)
                    {
                        float at = -length * 0.5f + (i + 0.5f) * length / count, sign = side % 2 == 0 ? -1f : 1f;
                        Vector3 center = alongX ? new Vector3(at, bottom + rise * 0.5f, sign * (hz - 0.55f)) : new Vector3(sign * (hx - 0.55f), bottom + rise * 0.5f, at);
                        var size = alongX ? new Vector3(length / count * 0.985f, rise * 0.985f, 1.15f) : new Vector3(1.15f, rise * 0.985f, length / count * 0.985f);
                        m.Slab(center, size, 0f, Shade(Sandstone, 0.86f + (i * 5 + t * 3 + side) % 6 * 0.045f), i + t * 50 + side * 700, 0.06f, 0.035f);
                    }
                }

                m.Slab(new Vector3(0f, bottom + rise * 0.4f, 0f), new Vector3(Mathf.Max(0.2f, hx * 2f - 1f), rise * 0.8f, Mathf.Max(0.2f, hz * 2f - 1f)), 0f, Shade(Sandstone, 0.8f), t, 0.02f, 0f);
            }

            m.Tube(Vector3.up * (y + tiers * rise - 0.6f), Vector3.up * (y + tiers * rise + 1.1f), 1.25f, 0f, 4, Gold, Shade(Gold, 1.25f), 0f);
        }

        /// <summary>양 끝이 비스듬한 돌 수로. z축을 따라 length만큼.</summary>
        public static void Aqueduct(LowPolyMesh m, float length, float drop)
        {
            int count = Mathf.RoundToInt(length / 0.9f);
            for (int i = 0; i < count; i++)
            {
                float z = -length * 0.5f + (i + 0.5f) * length / count;
                m.Slab(new Vector3(0f, -0.22f, z), new Vector3(3.3f, 0.4f, length / count * 0.99f), 0f, Shade(Stone, 0.85f + i % 4 * 0.05f), i, 0.05f, 0.03f);
                for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 1.6f, 0.3f, z), new Vector3(0.42f, 0.95f, length / count * 0.99f), 0f, Shade(Stone, 0.92f + (i + s) % 3 * 0.06f), i + 30 * s, 0.06f, 0.03f);
            }

            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 4; i++) m.Slab(new Vector3(0f, -0.6f - i * drop * 0.25f, s * length * 0.34f), new Vector3(2.6f + i * 0.15f, drop * 0.26f, 1.1f + i * 0.12f), 0f, Shade(StoneDark, 1.1f - i * 0.05f), 60 + i, 0.08f, 0.05f);
        }

        /// <summary>빙하에 갇혀 있던 거대한 거북.</summary>
        public static void GiantTurtle(LowPolyMesh m)
        {
            Color c = Hex("8E9A86"), d = Hex("66705F");
            m.Blob(new Vector3(0f, 1.7f, 0.2f), new Vector3(2f, 1.35f, 2.3f), d, c, 2, 0.02f, 4);
            for (int i = 0; i < 7; i++)
            {
                float a = i * 1.047f, r = i == 6 ? 0f : 1f;
                Vector3 unit = new Vector3(Mathf.Cos(a) * 0.62f * r, 0.78f + (1f - r) * 0.22f, Mathf.Sin(a) * 0.62f * r);
                Vector3 at = new Vector3(0f, 1.7f, 0.2f) + Vector3.Scale(unit, new Vector3(2f, 1.35f, 2.3f));
                m.Tube(at - unit * 0.1f, at + unit * 0.16f, 0.72f, 0.52f, 6, Shade(d, 1.05f), Shade(c, 1.12f));
            }

            m.Tube(new Vector3(0f, 1.5f, -1.8f), new Vector3(0f, 3f, -2.9f), 0.62f, 0.5f, 10, d, c);
            m.Blob(new Vector3(0f, 3.35f, -3.15f), new Vector3(0.72f, 0.66f, 0.85f), d, c, 3, 0.03f, 3);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Blob(new Vector3(s * 0.55f, 3.5f, -3.55f), Vector3.one * 0.15f, Glow(Hex("5FC9C4"), 0.5f), Glow(Hex("A9F0E6"), 0.7f), 4, 0f, 2);
                m.Tube(new Vector3(s * 1.4f, 1.2f, -1.3f), new Vector3(s * 2f, 0.7f, -1.9f), 0.5f, 0.6f, 9, d, c);
                m.Tube(new Vector3(s * 1.4f, 1.2f, 1.7f), new Vector3(s * 1.9f, 0.7f, 2.1f), 0.45f, 0.55f, 9, d, c);
            }
        }

        // ---------------------------------------------------------------- 강

        public static void WheelHouse(LowPolyMesh m)
        {
            Masonry(m, new Vector3(0f, 0f, 1.6f), 4f, 2.8f, 0.5f, Stone, 3, 0.02f);
            Masonry(m, new Vector3(0f, 0f, -1.6f), 4f, 2.8f, 0.5f, Stone, 4, 0.02f);
            Masonry(m, new Vector3(1.9f, 0f, 0f), 3f, 2.8f, 0.5f, Stone, 5, 0.02f, 90f);
            Masonry(m, new Vector3(-1.9f, 0f, 0f), 3f, 2.8f, 0.5f, Stone, 6, 0.02f, 90f);
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 7; i++)
                    for (int r = 0; r < 4; r++)
                        m.Slab(new Vector3(-2.2f + i * 0.73f, 4.25f - r * 0.42f, s * (0.3f + r * 0.6f)), new Vector3(0.72f, 0.1f, 0.78f), 0f, Shade(Hex("5E6B72"), 0.85f + (i * 3 + r) % 4 * 0.08f), i + r * 9, 0.02f, 0.02f, Quaternion.Euler(s * 35f, 0f, 0f));
        }

        /// <summary>원점이 축이고 z축으로 도는 물레방아 바퀴.</summary>
        public static void WaterWheel(LowPolyMesh m)
        {
            Wheel(m, new Vector3(0f, 0f, -0.5f), 2f, 8);
            Wheel(m, new Vector3(0f, 0f, 0.5f), 2f, 8);
            for (int i = 0; i < 12; i++)
            {
                float a = i * 30f;
                m.Slab(Quaternion.Euler(0f, 0f, a) * new Vector3(0f, 2.05f, 0f), new Vector3(0.08f, 0.6f, 1.15f), 0f, WoodLight, i, 0.015f, 0.01f, Quaternion.Euler(0f, 0f, a));
            }

            m.Tube(new Vector3(0f, 0f, -1.1f), new Vector3(0f, 0f, 1.5f), 0.16f, 0.16f, 8, Wood, Wood);
        }

        // ---------------------------------------------------------------- 얼음

        /// <summary>얼음에 반쯤 박힌 난파선. x축을 따라 누워 있다.</summary>
        public static void Shipwreck(LowPolyMesh m)
        {
            Color hull = Hex("5A4A44"), light = Hex("8A7466"), ice = Hex("BFDCEB");
            Quaternion tilt = Quaternion.Euler(16f, 0f, 9f);
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 13; i++)
                    for (int r = 0; r < 6; r++)
                    {
                        float x = -5.6f + i * 0.92f, t = Mathf.Clamp01(Mathf.Abs(x + 0.4f) / 6.4f);
                        float width = Mathf.Sqrt(Mathf.Max(0f, 1f - t * t)) * (1.05f + r * 0.27f);
                        if ((i * 7 + r * 5 + s) % 11 == 0 || (s < 0 && i > 5 && i < 9 && r > 1)) continue;
                        float next = Mathf.Clamp01(Mathf.Abs(x + 1.3f) / 6.4f);
                        float yaw = Mathf.Atan2((Mathf.Sqrt(Mathf.Max(0f, 1f - next * next)) - Mathf.Sqrt(Mathf.Max(0f, 1f - t * t))) * (1.05f + r * 0.27f), 0.92f) * Mathf.Rad2Deg * -s;
                        m.Slab(tilt * new Vector3(x, 0.2f + r * 0.46f + t * t * 0.9f, s * width), new Vector3(0.96f, 0.44f, 0.13f), yaw, Color.Lerp(hull, light, (i * 3 + r * 2) % 5 * 0.2f), i + r * 20, 0.02f, 0.03f, tilt);
                    }

            for (int i = 0; i < 9; i++) m.Slab(tilt * new Vector3(-4f + i * 0.95f, 2.1f, 0f), new Vector3(0.9f, 0.12f, 3.1f - Mathf.Abs(i - 4) * 0.35f), 0f, Shade(light, 0.85f + i % 3 * 0.08f), i, 0.02f, 0.03f, tilt);
            Vector3 mast = tilt * new Vector3(0.6f, 7.4f, 0f);
            m.Tube(tilt * new Vector3(0.6f, 1.5f, 0f), mast, 0.2f, 0.11f, 8, hull, light);
            m.Tube(tilt * new Vector3(0.6f, 5.7f, -2.2f), tilt * new Vector3(0.6f, 5.9f, 2.1f), 0.09f, 0.07f, 6, hull, light);
            m.Tube(tilt * new Vector3(-3.4f, 1.9f, 0f), tilt * new Vector3(-3.8f, 4.1f, 0.3f), 0.17f, 0.13f, 8, hull, light);
            m.Tube(tilt * new Vector3(5.2f, 2.9f, 0f), tilt * new Vector3(8f, 4.3f, 0f), 0.13f, 0.05f, 7, hull, light);
            for (int i = 0; i < 7; i++)
            {
                Vector3 a = tilt * new Vector3(0.62f, 5.7f, -1.9f + i * 0.6f);
                if (i % 3 == 1) continue;
                m.Quad(a, a + tilt * new Vector3(0.15f, -2.1f - i % 2 * 0.5f, 0f), a + tilt * new Vector3(0.15f, -2f, 0.56f), a + tilt * new Vector3(0f, 0f, 0.58f), Hex("A9A79F"));
                m.Quad(a, a + tilt * new Vector3(0f, 0f, 0.58f), a + tilt * new Vector3(0.15f, -2f, 0.56f), a + tilt * new Vector3(0.15f, -2.1f - i % 2 * 0.5f, 0f), Hex("8F8E8A"));
            }

            for (int i = 0; i < 10; i++)
            {
                float a = i * 0.63f;
                m.Rock(new Vector3(Mathf.Cos(a) * 5.4f, 0f, Mathf.Sin(a) * 1.9f), new Vector3(1.1f, 0.75f + i % 3 * 0.3f, 0.8f), ice, 40 + i, 13, a * 57f, 2);
            }
        }

        public static void IcePillar(LowPolyMesh m, float height, int seed)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 1.3f, reach = i == 0 ? 0f : Range(random, 0.5f, 0.95f), h = i == 0 ? height : height * Range(random, 0.3f, 0.68f);
                var root = new Vector3(Mathf.Cos(angle) * reach, -0.2f, Mathf.Sin(angle) * reach);
                Vector3 lean = new Vector3(root.x * 0.12f, 1f, root.z * 0.12f).normalized;
                float radius = 0.34f + h * 0.085f;
                Color deep = Hex("5E93B8"), pale = Hex("CFE6F2");
                m.Tube(root, root + lean * h * 0.72f, radius, radius * 0.8f, 6, deep, Color.Lerp(deep, pale, 0.6f), 0.1f);
                m.Tube(root + lean * h * 0.72f, root + lean * h, radius * 0.8f, 0f, 6, Color.Lerp(deep, pale, 0.6f), pale, 0.1f);
            }
        }

        public static void IceArch(LowPolyMesh m, float width, float height, int seed)
        {
            const int steps = 11;
            for (int i = 0; i < steps; i++)
            {
                float a = Mathf.PI * i / (steps - 1);
                float size = 0.75f + 0.3f * Mathf.Abs(Mathf.Cos(a));
                m.Rock(new Vector3(-Mathf.Cos(a) * width * 0.5f, Mathf.Sin(a) * height, 0f), new Vector3(size, size * 0.95f, size * 0.9f), Hex("A3C8DF"), seed + i, 13, i * 30f, 2);
            }
        }

        // ---------------------------------------------------------------- 화산

        public static void Forge(LowPolyMesh m)
        {
            Color c = Hex("4C4650");
            Masonry(m, new Vector3(0f, 0f, 1.4f), 4.6f, 3.1f, 0.6f, c, 5, 0.2f);
            Masonry(m, new Vector3(-1.5f, 0f, 0.3f), 1f, 2.2f, 1.7f, c, 6, 0f);
            Masonry(m, new Vector3(1.5f, 0f, 0.3f), 1f, 2.2f, 1.7f, c, 7, 0f);
            m.Slab(new Vector3(0f, 2.45f, 0.3f), new Vector3(4.3f, 0.55f, 2f), 0f, Shade(c, 1.15f), 8, 0.09f);
            m.Tube(new Vector3(0f, 2.7f, 0.9f), new Vector3(0f, 6.2f, 0.9f), 0.95f, 0.6f, 8, Shade(c, 0.85f), Shade(c, 1.1f));
            m.Slab(new Vector3(2.9f, 0.35f, -1.5f), new Vector3(0.7f, 0.7f, 0.6f), 0f, Wood, 10);
            m.Slab(new Vector3(2.9f, 0.85f, -1.5f), new Vector3(1.15f, 0.32f, 0.5f), 0f, Iron, 11, 0.05f);
            m.Tube(new Vector3(3.4f, 0.88f, -1.5f), new Vector3(3.95f, 0.95f, -1.5f), 0.17f, 0.02f, 7, Iron, Hex("6A6672"));
        }

        public static void BasaltSpire(LowPolyMesh m, float height, int seed)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < 19; i++)
            {
                float angle = i * 2.4f, distance = 0.36f * Mathf.Sqrt(i);
                float h = height * (1f - distance / 2.1f) * Range(random, 0.75f, 1.08f);
                var root = new Vector3(Mathf.Cos(angle) * distance, -0.3f, Mathf.Sin(angle) * distance);
                m.Tube(root, root + Vector3.up * Mathf.Max(0.5f, h), 0.37f, 0.35f, 6, Hex("2E2A35"), Shade(Hex("6A606B"), Range(random, 0.85f, 1.1f)));
            }
        }

        /// <summary>네 개의 봉화 아래 잠든 거대 거북을 새긴 벽화. 앞은 -z.</summary>
        public static void Mural(LowPolyMesh m, float width, float height, Color stone)
        {
            m.Slab(Vector3.up * height * 0.5f, new Vector3(width, height, 0.3f), 0f, Shade(stone, 0.72f), 1, 0.05f, 0.02f);
            for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * width * 0.5f, height * 0.5f, 0f), new Vector3(0.4f, height + 0.3f, 0.5f), 0f, stone, 3 + s, 0.06f, 0.03f);
            Quaternion face = Quaternion.identity;
            for (int i = 0; i < 4; i++) Symbol(m, 0, new Vector3((i - 1.5f) * width * 0.22f, height * 0.8f, -0.19f), height * 0.13f, face);

            // 거북이: 섬 다섯을 얹은 등딱지, 감은 눈, 지느러미
            Color ink = Shade(stone, 0.36f), isle = Hex("8FA65A");
            Vector3 middle = new Vector3(0f, height * 0.34f, -0.18f);
            float size = height * 0.3f;
            Flat(m, middle, face, size, ink, new Vector2(-1.5f, -0.35f), new Vector2(-1.3f, 0.35f), new Vector2(-0.7f, 0.78f), new Vector2(0f, 0.9f), new Vector2(0.7f, 0.78f), new Vector2(1.3f, 0.35f), new Vector2(1.5f, -0.35f));
            Flat(m, middle, face, size, ink, new Vector2(1.45f, -0.3f), new Vector2(1.75f, 0.15f), new Vector2(2.2f, 0.2f), new Vector2(2.45f, -0.1f), new Vector2(2.2f, -0.4f));
            for (int s = -1; s <= 1; s += 2) Flat(m, middle, face, size, ink, new Vector2(s * 0.7f, -0.3f), new Vector2(s * 1.2f, -0.35f), new Vector2(s * 1.7f, -0.95f), new Vector2(s * 1.15f, -0.85f));
            Bar(m, middle + Vector3.back * 0.02f, face, new Vector3(2.02f, -0.02f, 0f) * size, new Vector3(2.28f, -0.06f, 0f) * size, 0.035f * size, stone);
            for (int i = 0; i < 5; i++)
            {
                Vector3 at = middle + new Vector3((i - 2) * 0.46f, 0.12f + (2 - Mathf.Abs(i - 2)) * 0.2f, -0.02f) * size;
                Flat(m, new Vector3(at.x, at.y, middle.z - 0.02f), face, size * 0.18f, isle, new Vector2(-1f, -0.4f), new Vector2(-0.4f, 0.5f), new Vector2(0.4f, 0.6f), new Vector2(1f, -0.4f));
            }
        }

        // ---------------------------------------------------------------- 문양 (불, 얼음, 나무, 물방울, 바람개비). 앞은 -z

        public static void Symbol(LowPolyMesh m, int kind, Vector3 at, float size, Quaternion turn)
        {
            if (kind == 0)
            {
                Color deep = Glow(Hex("D9491E"), 0.55f), bright = Glow(Hex("FFC04D"), 0.8f);
                Flat(m, at, turn, size, deep, new Vector2(0f, 1f), new Vector2(-0.42f, 0.18f), new Vector2(-0.56f, -0.34f), new Vector2(-0.3f, -0.8f), new Vector2(0.3f, -0.8f), new Vector2(0.56f, -0.34f), new Vector2(0.46f, 0.3f), new Vector2(0.24f, 0.05f));
                Flat(m, at + turn * Vector3.back * 0.02f, turn, size * 0.5f, bright, new Vector2(0f, 0.62f), new Vector2(-0.45f, -0.5f), new Vector2(-0.25f, -1.3f), new Vector2(0.25f, -1.3f), new Vector2(0.45f, -0.5f));
            }
            else if (kind == 1)
            {
                Color ice = Glow(Hex("8FD4F2"), 0.6f);
                for (int i = 0; i < 6; i++)
                {
                    Quaternion arm = Quaternion.Euler(0f, 0f, i * 60f);
                    Bar(m, at, turn, arm * Vector3.zero, arm * Vector3.up * size * 0.92f, 0.075f * size, ice);
                    for (int s = -1; s <= 1; s += 2) Bar(m, at, turn, arm * new Vector3(0f, 0.52f, 0f) * size, arm * new Vector3(s * 0.27f, 0.8f, 0f) * size, 0.06f * size, ice);
                }
            }
            else if (kind == 4)
            {
                for (int i = 0; i < 4; i++)
                    Flat(m, at, turn * Quaternion.Euler(0f, 0f, i * 90f), size, i % 2 == 0 ? Hex("C2543A") : Hex("EADBB4"), new Vector2(0f, 0.06f), new Vector2(0f, 0.95f), new Vector2(0.52f, 0.62f), new Vector2(0.26f, 0.2f));
            }
            else if (kind == 3)
            {
                Color drop = Glow(Hex("3FA9D8"), 0.6f), light = Glow(Hex("B9EAF7"), 0.7f);
                Flat(m, at, turn, size, drop, new Vector2(0f, 1f), new Vector2(-0.3f, 0.34f), new Vector2(-0.56f, -0.14f), new Vector2(-0.5f, -0.56f), new Vector2(-0.2f, -0.82f), new Vector2(0.2f, -0.82f), new Vector2(0.5f, -0.56f), new Vector2(0.56f, -0.14f), new Vector2(0.3f, 0.34f));
                Flat(m, at + turn * new Vector3(-0.2f * size, -0.3f * size, -0.02f), turn, size * 0.3f, light, new Vector2(0.1f, 0.8f), new Vector2(-0.35f, 0.1f), new Vector2(-0.1f, -0.7f), new Vector2(0.3f, -0.5f));
            }
            else
            {
                Color leaf = Glow(Hex("6FA84C"), 0.5f), trunk = Glow(Hex("A8743F"), 0.4f);
                Flat(m, at, turn, size, trunk, new Vector2(-0.12f, -0.2f), new Vector2(-0.16f, -0.92f), new Vector2(0.16f, -0.92f), new Vector2(0.12f, -0.2f));
                for (int i = 0; i < 3; i++)
                {
                    float y = -0.42f + i * 0.42f, w = 0.62f - i * 0.14f;
                    Flat(m, at + turn * Vector3.back * (0.008f * (i + 1)), turn, size, Shade(leaf, 0.85f + i * 0.12f), new Vector2(0f, y + 0.6f), new Vector2(-w, y), new Vector2(w, y));
                }
            }
        }

        internal static void Bar(LowPolyMesh m, Vector3 at, Quaternion turn, Vector3 a, Vector3 b, float half, Color color)
        {
            Vector3 side = Vector3.Cross((b - a).normalized, Vector3.forward) * half;
            m.Quad(at + turn * (a - side), at + turn * (a + side), at + turn * (b + side), at + turn * (b - side), color);
            m.Quad(at + turn * (a - side), at + turn * (b - side), at + turn * (b + side), at + turn * (a + side), color);
        }

        // 볼록하지 않아도 되는 납작한 도형. 가운데에서 부채꼴로 채우고 양면으로 그린다
        internal static void Flat(LowPolyMesh m, Vector3 at, Quaternion turn, float size, Color color, params Vector2[] outline)
        {
            Vector2 middle = Vector2.zero;
            foreach (Vector2 p in outline) middle += p / outline.Length;
            for (int i = 0; i < outline.Length; i++)
            {
                Vector3 a = at + turn * ((Vector3)outline[i] * size), b = at + turn * ((Vector3)outline[(i + 1) % outline.Length] * size), c = at + turn * ((Vector3)middle * size);
                m.Tri(c, a, b, color);
                m.Tri(c, b, a, color);
            }
        }
    }
}
