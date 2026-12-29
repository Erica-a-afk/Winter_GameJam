using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>길가에서 만나는 작은 볼거리들. 앞은 화면 쪽(-z)이다.</summary>
    public static class Landmarks
    {
        private static readonly Color Cloth = Hex("C9A777"), ClothRed = Hex("A6523A"), Rope = Hex("B59A6A"), Straw = Hex("D0AE5C"), Snow = Hex("EDF3F7"), Moss = Hex("6F8440");

        // ---------------------------------------------------------------- 평지

        public static void Signpost(LowPolyMesh m, int seed)
        {
            m.Tube(Vector3.down * 0.2f, new Vector3(0.03f, 1.75f, 0f), 0.08f, 0.065f, 7, Structures.Wood, Structures.WoodLight);
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? 1f : -1f, y = 1.45f - i * 0.36f;
                m.Slab(new Vector3(side * 0.34f, y, -0.07f), new Vector3(0.85f, 0.26f, 0.07f), side * 7f, Structures.WoodLight, seed + i, 0.03f, 0.03f);
                m.Tube(new Vector3(side * 0.74f, y, -0.07f), new Vector3(side * 0.98f, y, -0.07f), 0.15f, 0.01f, 4, Structures.WoodLight, Structures.WoodLight, 0.785f);
            }
        }

        public static void Scarecrow(LowPolyMesh m)
        {
            m.Tube(Vector3.down * 0.2f, Vector3.up * 1.7f, 0.06f, 0.05f, 6, Structures.Wood, Structures.WoodLight);
            m.Tube(new Vector3(-0.75f, 1.25f, 0f), new Vector3(0.75f, 1.32f, 0f), 0.045f, 0.045f, 6, Structures.Wood, Structures.WoodLight);
            m.Tube(new Vector3(0f, 0.65f, 0f), new Vector3(0f, 1.4f, 0f), 0.34f, 0.2f, 9, Shade(ClothRed, 0.8f), ClothRed);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Tube(new Vector3(s * 0.12f, 1.32f, 0f), new Vector3(s * 0.6f, 1.27f, 0f), 0.15f, 0.12f, 7, ClothRed, Shade(ClothRed, 0.85f));
                for (int i = 0; i < 4; i++) m.Tube(new Vector3(s * 0.6f, 1.27f, 0f), new Vector3(s * 0.86f, 1.12f + i * 0.09f, (i - 1.5f) * 0.09f), 0.03f, 0.005f, 4, Straw, Straw);
            }

            m.Blob(Vector3.up * 1.68f, new Vector3(0.21f, 0.23f, 0.2f), Shade(Cloth, 0.85f), Cloth, 3, 0.06f, 2);
            m.Tube(Vector3.up * 1.78f, Vector3.up * 1.82f, 0.4f, 0.38f, 11, Shade(Straw, 0.75f), Straw);
            m.Tube(Vector3.up * 1.82f, Vector3.up * 2.12f, 0.22f, 0.07f, 9, Straw, Shade(Straw, 0.9f));
        }

        public static void Beehives(LowPolyMesh m)
        {
            for (int i = 0; i < 3; i++)
            {
                float x = (i - 1) * 0.95f, z = i % 2 * 0.25f;
                m.Slab(new Vector3(x, 0.24f, z), new Vector3(0.7f, 0.1f, 0.7f), i * 6f, Structures.Wood, i, 0.02f);
                for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(x + s * 0.24f, 0.08f, z), new Vector3(0.12f, 0.3f, 0.5f), i * 6f, Shade(Structures.Wood, 0.8f), i + 3, 0.02f);
                for (int r = 0; r < 5; r++)
                    m.Tube(new Vector3(x, 0.3f + r * 0.15f, z), new Vector3(x, 0.45f + r * 0.15f, z), 0.3f - r * r * 0.012f, 0.3f - (r + 1) * (r + 1) * 0.0115f, 10, Shade(Straw, 0.7f), Straw);
                m.Blob(new Vector3(x, 0.44f, z - 0.29f), new Vector3(0.07f, 0.06f, 0.03f), Hex("2F2320"), Hex("2F2320"), 2, 0f, 1);
            }
        }

        /// <summary>한쪽이 무너진 둥근 망루.</summary>
        public static void Watchtower(LowPolyMesh m, float height, Color stone, int seed)
        {
            const float radius = 1.7f, row = 0.42f;
            var random = new System.Random(seed);
            int rows = Mathf.RoundToInt(height / row);
            for (int r = 0; r < rows; r++)
            {
                for (int i = 0; i < 14; i++)
                {
                    float angle = (i + r % 2 * 0.5f) * Mathf.PI * 2f / 14f, broken = height * (0.62f + 0.38f * Mathf.Sin(angle * 0.5f + 0.4f));
                    bool isDoor = r < 5 && Mathf.Abs(Mathf.DeltaAngle(angle * Mathf.Rad2Deg, 270f)) < 26f;
                    if (isDoor || (r + 1) * row > broken + Range(random, -0.3f, 0.3f)) continue;
                    m.Slab(new Vector3(Mathf.Cos(angle) * radius, (r + 0.5f) * row, Mathf.Sin(angle) * radius), new Vector3(0.78f, row * 0.97f, 0.5f), 90f - angle * Mathf.Rad2Deg, Shade(stone, Range(random, 0.82f, 1.1f)), random.Next(), 0.05f, 0.03f);
                }
            }

            m.Slab(new Vector3(0f, 2.2f, -1.72f), new Vector3(1.9f, 0.4f, 0.62f), 0f, Shade(stone, 1.1f), seed, 0.06f);
            for (int i = 0; i < 4; i++) m.Slab(new Vector3(-0.9f + i * 0.6f, height * 0.55f, 0.2f), new Vector3(0.5f, 0.12f, 2.6f), i * 3f, Structures.Wood, i, 0.03f);
        }

        // ---------------------------------------------------------------- 사막

        public static void Tent(LowPolyMesh m, float width, float depth, bool isRed)
        {
            Color cloth = isRed ? ClothRed : Cloth, stripe = isRed ? Cloth : ClothRed;
            const float height = 1.9f;
            const int strips = 6;
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < strips; i++)
                {
                    float z0 = depth * (i / (float)strips - 0.5f), z1 = depth * ((i + 1f) / strips - 0.5f);
                    float sag0 = 0.12f * Mathf.Sin(i * Mathf.PI / strips), sag1 = 0.12f * Mathf.Sin((i + 1f) * Mathf.PI / strips);
                    Vector3 a = new Vector3(0f, height - sag0, z0), b = new Vector3(0f, height - sag1, z1), c = new Vector3(s * width * 0.5f, 0.12f, z1), d = new Vector3(s * width * 0.5f, 0.12f, z0);
                    Vector3 fold = new Vector3(s * width * 0.24f, height * 0.44f, 0f);
                    Color color = i % 2 == 0 ? cloth : stripe;
                    Vector3 ma = fold + Vector3.forward * z0, mb = fold + Vector3.forward * z1;
                    DoubleQuad(m, a, b, mb, ma, color);
                    DoubleQuad(m, ma, mb, c, d, Shade(color, 0.9f));
                }
            }

            for (int e = -1; e <= 1; e += 2)
            {
                m.Tube(new Vector3(0f, -0.1f, e * depth * 0.5f), new Vector3(0f, height + 0.25f, e * depth * 0.5f), 0.055f, 0.045f, 6, Structures.Wood, Structures.WoodLight);
                for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(s * width * 0.5f, 0.12f, e * depth * 0.46f), new Vector3(s * (width * 0.5f + 0.5f), -0.05f, e * (depth * 0.5f + 0.15f)), 0.018f, 0.018f, 4, Rope, Rope);
            }

            m.Slab(new Vector3(0f, 0.03f, 0f), new Vector3(width * 0.6f, 0.07f, depth * 0.85f), 0f, stripe, 4, 0.02f, 0.02f);
        }

        private static void DoubleQuad(LowPolyMesh m, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color color)
        {
            m.Quad(a, b, c, d, color);
            m.Quad(a, d, c, b, Shade(color, 0.6f));
        }

        public static void Campfire(LowPolyMesh m)
        {
            for (int i = 0; i < 8; i++)
            {
                float a = i * 0.785f;
                m.Rock(new Vector3(Mathf.Cos(a) * 0.55f, 0.07f, Mathf.Sin(a) * 0.55f), new Vector3(0.17f, 0.13f, 0.16f), Structures.StoneDark, i, 9, i * 30f, 1);
            }

            for (int i = 0; i < 4; i++)
            {
                float a = i * 1.57f + 0.4f;
                m.Tube(new Vector3(Mathf.Cos(a) * 0.36f, 0.04f, Mathf.Sin(a) * 0.36f), new Vector3(-Mathf.Cos(a) * 0.08f, 0.34f, -Mathf.Sin(a) * 0.08f), 0.07f, 0.055f, 6, Hex("2A2224"), Structures.Wood);
            }
        }

        public static void Pots(LowPolyMesh m, int seed)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < 4; i++)
            {
                float a = i * 1.7f + seed, size = Range(random, 0.65f, 1.1f);
                var at = new Vector3(Mathf.Cos(a) * 0.38f, 0f, Mathf.Sin(a) * 0.34f);
                Color clay = Shade(Hex("A9643F"), Range(random, 0.85f, 1.12f));
                m.Tube(at, at + Vector3.up * 0.26f * size, 0.13f * size, 0.27f * size, 10, Shade(clay, 0.8f), clay);
                m.Tube(at + Vector3.up * 0.26f * size, at + Vector3.up * 0.52f * size, 0.27f * size, 0.13f * size, 10, clay, clay);
                m.Tube(at + Vector3.up * 0.52f * size, at + Vector3.up * 0.62f * size, 0.13f * size, 0.18f * size, 10, clay, Shade(clay, 1.15f));
                m.Tube(at + Vector3.up * 0.6f * size, at + Vector3.up * 0.625f * size, 0.12f * size, 0.12f * size, 8, Hex("2F1D18"), Hex("2F1D18"));
                m.Tube(at + Vector3.up * 0.3f * size, at + Vector3.up * 0.36f * size, 0.272f * size, 0.24f * size, 10, Hex("E3C692"), Hex("E3C692"));
            }
        }

        /// <summary>물이 마르며 강바닥에 주저앉은 배.</summary>
        public static void RowBoat(LowPolyMesh m, Color wood, bool isWhole = false)
        {
            const int ribs = 9;
            const float length = 3.6f;
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < ribs; i++)
                {
                    if (s > 0 && i == 5 && !isWhole) continue; // 구멍 난 자리
                    Vector3 a = Hull(i / (float)ribs, s, length), b = Hull((i + 1f) / ribs, s, length);
                    Vector3 keelA = new Vector3(a.x * 0.35f, 0.02f, a.z), keelB = new Vector3(b.x * 0.35f, 0.02f, b.z);
                    Color color = Shade(wood, 0.82f + (i * 3 + s) % 4 * 0.09f);
                    DoubleQuad(m, keelA, keelB, b, a, color);
                    m.Tube(a, b, 0.05f, 0.05f, 5, Shade(wood, 1.2f), Shade(wood, 1.2f));
                }
            }

            for (int i = 0; i < 3; i++)
            {
                float z = (i - 1) * 0.85f, half = Hull(0.5f + z / length, 1, length).x;
                m.Slab(new Vector3(0f, 0.36f, z), new Vector3(half * 1.8f, 0.07f, 0.26f), i * 2f, Shade(wood, 1.05f), i, 0.02f, 0.02f);
            }

            if (isWhole) return;
            m.Tube(new Vector3(0.5f, 0.45f, -1.1f), new Vector3(1.3f, 0.06f, 0.9f), 0.035f, 0.035f, 5, Structures.WoodLight, Structures.WoodLight);
            m.Slab(new Vector3(1.38f, 0.05f, 1.1f), new Vector3(0.2f, 0.05f, 0.5f), 22f, Structures.WoodLight, 3, 0.02f);
        }

        private static Vector3 Hull(float t, int side, float length)
        {
            // 끝에서 sin이 아주 작은 음수가 되면 Pow가 NaN을 낸다
            float bulge = Mathf.Max(0f, Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI));
            return new Vector3(side * 0.72f * Mathf.Pow(bulge, 0.6f), 0.52f + (1f - bulge) * 0.24f, (t - 0.5f) * length);
        }

        /// <summary>모래에 반쯤 묻힌 거대한 돌 손.</summary>
        public static void BuriedHand(LowPolyMesh m, Color stone)
        {
            m.Slab(new Vector3(0f, 0.5f, 0f), new Vector3(1.7f, 1.4f, 0.75f), 0f, stone, 1, 0.16f, 0.06f);
            float[] heights = { 1.15f, 1.5f, 1.35f, 0.95f };
            for (int i = 0; i < 4; i++)
            {
                float x = -0.62f + i * 0.42f;
                m.Slab(new Vector3(x, 1.2f + heights[i] * 0.3f, -0.05f), new Vector3(0.36f, heights[i] * 0.68f, 0.44f), 0f, Shade(stone, 0.95f + i * 0.04f), i + 3, 0.08f, 0.03f);
                m.Slab(new Vector3(x, 1.2f + heights[i] * 0.82f, -0.2f), new Vector3(0.34f, heights[i] * 0.42f, 0.4f), 0f, Shade(stone, 1.05f), i + 8, 0.08f, 0.03f, Quaternion.Euler(-26f, 0f, 0f));
            }

            m.Slab(new Vector3(1.05f, 0.95f, -0.1f), new Vector3(0.38f, 1.05f, 0.46f), 0f, Shade(stone, 0.92f), 14, 0.09f, 0.03f, Quaternion.Euler(0f, 0f, -34f));
        }

        // ---------------------------------------------------------------- 강

        /// <summary>이끼 낀 거북 장승.</summary>
        public static void Totem(LowPolyMesh m, float height, int seed)
        {
            Color stone = Hex("7E8478");
            m.Slab(Vector3.up * 0.14f, new Vector3(1.15f, 0.34f, 1.15f), 0f, Shade(stone, 0.8f), seed, 0.06f);
            int parts = Mathf.RoundToInt(height / 0.85f);
            for (int i = 0; i < parts; i++)
            {
                float y = 0.72f + i * 0.85f, wide = 0.86f - i * 0.07f;
                m.Slab(new Vector3(0f, y, 0f), new Vector3(wide, 0.82f, wide * 0.9f), (i % 2 * 2 - 1) * 4f, Shade(stone, 0.92f + i * 0.06f), seed + i, 0.11f, 0.03f);
                for (int s = -1; s <= 1; s += 2)
                {
                    m.Blob(new Vector3(s * wide * 0.24f, y + 0.12f, -wide * 0.46f), new Vector3(0.11f, 0.12f, 0.06f), Hex("2E3532"), Hex("2E3532"), i, 0f, 2);
                    m.Blob(new Vector3(s * wide * 0.24f, y + 0.12f, -wide * 0.5f), Vector3.one * 0.045f, Glow(Hex("8FE0B8"), 0.6f), Glow(Hex("C5F7DC"), 0.8f), i, 0f, 1);
                }

                m.Slab(new Vector3(0f, y - 0.16f, -wide * 0.47f), new Vector3(wide * 0.5f, 0.07f, 0.08f), 0f, Hex("2E3532"), i, 0.01f);
            }

            m.Blob(new Vector3(0f, 0.72f + parts * 0.85f - 0.42f, 0f), new Vector3(0.52f, 0.2f, 0.48f), Shade(Moss, 0.7f), Moss, seed, 0.18f, 2);
        }

        /// <summary>물 위로 난 짧은 나무 선착장. z 앞쪽으로 뻗는다.</summary>
        public static void Dock(LowPolyMesh m, float length)
        {
            int planks = Mathf.RoundToInt(length / 0.36f);
            for (int i = 0; i < planks; i++) m.Slab(new Vector3(0f, 0.06f, -(i + 0.5f) * length / planks), new Vector3(1.5f, 0.1f, 0.32f), (i % 3 - 1) * 1.6f, Shade(Structures.WoodLight, 0.8f + i % 4 * 0.09f), i, 0.02f, 0.02f);
            for (int i = 0; i < 2; i++)
                for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(s * 0.72f, -1.6f, -length * (0.42f + i * 0.5f)), new Vector3(s * 0.72f, 0.5f, -length * (0.42f + i * 0.5f)), 0.09f, 0.08f, 7, Shade(Structures.Wood, 0.7f), Structures.WoodLight);
        }

        // ---------------------------------------------------------------- 얼음

        public static void Igloo(LowPolyMesh m)
        {
            const float radius = 1.7f;
            for (int r = 0; r < 6; r++)
            {
                float low = r / 6f * 1.45f, ring = Mathf.Cos(low) * radius, y = Mathf.Sin(low) * radius * 0.92f;
                int count = Mathf.Max(5, Mathf.RoundToInt(ring * 7f));
                for (int i = 0; i < count; i++)
                {
                    float angle = (i + r % 2 * 0.5f) * Mathf.PI * 2f / count;
                    if (r < 3 && Mathf.Abs(Mathf.DeltaAngle(angle * Mathf.Rad2Deg, 270f)) < 24f) continue;
                    Quaternion turn = Quaternion.Euler(0f, 90f - angle * Mathf.Rad2Deg, 0f);
                    m.Slab(new Vector3(Mathf.Cos(angle) * ring, y + 0.2f, Mathf.Sin(angle) * ring), new Vector3(ring * Mathf.PI * 2f / count * 0.97f, 0.46f, 0.34f), 90f - angle * Mathf.Rad2Deg, Shade(Color.Lerp(Hex("B7CFDF"), Snow, (i * 5 + r * 3) % 7 / 7f), 0.97f), i + r * 20, 0.06f, 0.02f,
                        turn * Quaternion.Euler(-low * 46f, 0f, 0f) * Quaternion.Inverse(turn));
                }
            }

            // 벽돌 틈으로 속이 비치지 않게 받치는 안쪽 돔
            m.Blob(new Vector3(0f, 0.15f, 0.08f), new Vector3(radius * 0.94f, radius * 1.02f, radius * 0.94f), Hex("9DB8CC"), Snow, 3, 0.02f, 3);
            for (int i = 0; i < 7; i++)
            {
                float a = i / 6f * Mathf.PI;
                m.Slab(new Vector3(Mathf.Cos(a) * 0.72f, Mathf.Sin(a) * 0.86f + 0.12f, -1.95f), new Vector3(0.36f, 0.38f, 0.85f), 0f, Shade(Snow, 0.9f + i % 2 * 0.06f), i + 50, 0.06f, 0.02f, Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg - 90f));
            }

            m.Blob(new Vector3(0f, 0.45f, -1.68f), new Vector3(0.6f, 0.66f, 0.2f), Hex("17263A"), Hex("17263A"), 4, 0f, 2);
        }

        /// <summary>누군가 만들어 둔 눈 거북이.</summary>
        public static void SnowTurtle(LowPolyMesh m)
        {
            Color shade = Hex("BFD2E0");
            m.Blob(new Vector3(0f, 0.42f, 0f), new Vector3(0.75f, 0.52f, 0.85f), shade, Snow, 1, 0.04f, 3);
            m.Blob(new Vector3(0f, 0.6f, -0.95f), new Vector3(0.34f, 0.32f, 0.34f), shade, Snow, 2, 0.04f, 3);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Blob(new Vector3(s * 0.13f, 0.68f, -1.24f), Vector3.one * 0.05f, Hex("1E2430"), Hex("1E2430"), 3, 0f, 1);
                for (int z = -1; z <= 1; z += 2) m.Blob(new Vector3(s * 0.62f, 0.15f, z * 0.52f), new Vector3(0.22f, 0.2f, 0.26f), shade, Snow, 4, 0.05f, 2);
                m.Tube(new Vector3(s * 0.5f, 0.9f, 0.2f), new Vector3(s * 0.95f, 1.35f, 0.3f), 0.035f, 0.015f, 5, Structures.Wood, Structures.Wood);
            }

            m.Tube(new Vector3(0f, 0.52f, -0.7f), new Vector3(0f, 0.56f, -0.88f), 0.36f, 0.33f, 10, ClothRed, Shade(ClothRed, 1.15f));
            m.Slab(new Vector3(0.25f, 0.3f, -0.92f), new Vector3(0.14f, 0.45f, 0.07f), 0f, ClothRed, 5, 0.02f);
        }

        /// <summary>얼음 구멍과 낚싯대, 나무 의자.</summary>
        public static void FishingSpot(LowPolyMesh m)
        {
            m.Tube(Vector3.up * 0.005f, Vector3.up * 0.02f, 0.55f, 0.55f, 14, Hex("12344C"), Hex("12344C"));
            for (int i = 0; i < 9; i++)
            {
                float a = i * 0.698f;
                m.Rock(new Vector3(Mathf.Cos(a) * 0.64f, 0.05f, Mathf.Sin(a) * 0.64f), new Vector3(0.17f, 0.1f, 0.15f), Hex("CFE1EC"), i, 8, i * 40f, 1);
            }

            m.Slab(new Vector3(0f, 0.38f, 1.35f), new Vector3(0.66f, 0.08f, 0.46f), 5f, Structures.WoodLight, 2, 0.02f);
            for (int i = 0; i < 4; i++) m.Tube(new Vector3(i % 2 * 0.44f - 0.22f, 0f, 1.2f + i / 2 * 0.3f), new Vector3(i % 2 * 0.4f - 0.2f, 0.36f, 1.2f + i / 2 * 0.3f), 0.035f, 0.035f, 5, Structures.Wood, Structures.Wood);
            m.Tube(new Vector3(0.55f, 0.1f, 1f), new Vector3(0.12f, 1.15f, 0.12f), 0.03f, 0.012f, 5, Structures.Wood, Structures.WoodLight);
            m.Tube(new Vector3(0.12f, 1.15f, 0.12f), new Vector3(0f, 0.02f, 0f), 0.006f, 0.006f, 3, Snow, Snow);
        }

        // ---------------------------------------------------------------- 화산

        public static void MineCart(LowPolyMesh m)
        {
            Color rust = Hex("6B4436");
            for (int i = 0; i < 9; i++) m.Slab(new Vector3(-2.4f + i * 0.6f, 0.04f, 0f), new Vector3(0.22f, 0.1f, 1.25f), (i % 3 - 1) * 3f, Shade(Structures.Wood, 0.6f + i % 3 * 0.1f), i, 0.02f, 0.03f);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Slab(new Vector3(0f, 0.13f, s * 0.42f), new Vector3(5.2f, 0.09f, 0.08f), 0f, rust, 20 + s, 0.01f, 0.01f);
                m.Slab(new Vector3(0.2f, 0.78f, s * 0.46f), new Vector3(1.5f, 0.68f, 0.09f), 0f, Structures.Iron, 30 + s, 0.03f, 0.02f, Quaternion.Euler(s * 12f, 0f, 0f));
                m.Slab(new Vector3(0.2f + s * 0.76f, 0.78f, 0f), new Vector3(0.09f, 0.68f, 0.92f), 0f, Shade(Structures.Iron, 1.15f), 33 + s, 0.03f, 0.02f, Quaternion.Euler(0f, 0f, -s * 10f));
                for (int e = -1; e <= 1; e += 2) m.Tube(new Vector3(0.2f + e * 0.48f, 0.32f, s * 0.36f), new Vector3(0.2f + e * 0.48f, 0.32f, s * 0.46f), 0.19f, 0.19f, 12, rust, Shade(rust, 1.3f));
            }

            m.Slab(new Vector3(0.2f, 0.5f, 0f), new Vector3(1.4f, 0.08f, 0.8f), 0f, rust, 41, 0.02f);
            for (int i = 0; i < 6; i++) m.Rock(new Vector3(-0.25f + i % 3 * 0.42f, 0.98f + i / 3 * 0.08f, (i / 3 - 0.5f) * 0.44f), Vector3.one * 0.23f, i % 2 == 0 ? Hex("38323E") : Glow(Hex("E4531C"), 0.45f), i + 3, 10, i * 50f, 1);
        }

        /// <summary>둥근 단 위에 검은 돌기둥이 둘러선 불의 제단.</summary>
        public static void FireAltar(LowPolyMesh m)
        {
            Color basalt = Hex("4A444E");
            m.Tube(Vector3.down * 0.1f, Vector3.up * 0.28f, 2.4f, 2.25f, 12, Shade(basalt, 0.8f), basalt);
            m.Tube(Vector3.up * 0.28f, Vector3.up * 0.52f, 1.7f, 1.6f, 12, Shade(basalt, 0.9f), Shade(basalt, 1.2f));
            m.Tube(Vector3.up * 0.52f, Vector3.up * 1f, 0.45f, 0.78f, 8, Structures.Iron, Structures.Gold);
            m.Blob(Vector3.up * 1f, new Vector3(0.66f, 0.16f, 0.66f), Glow(Hex("D9461B"), 0.7f), Glow(Hex("FFB040"), 0.9f), 2, 0.15f, 2);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f + 0.52f, height = 1.4f + i % 3 * 0.45f;
                var at = new Vector3(Mathf.Cos(a) * 2f, 0.2f, Mathf.Sin(a) * 2f);
                m.Tube(at, at + Vector3.up * height, 0.24f, 0.2f, 6, Shade(basalt, 0.9f), Shade(basalt, 1.35f));
                m.Tube(at + Vector3.up * height * 0.45f, at + Vector3.up * height * 0.52f, 0.245f, 0.24f, 6, Glow(Hex("E4531C"), 0.6f), Glow(Hex("FF8A34"), 0.7f));
            }
        }

        /// <summary>땅에서 솟은 거대한 갈비뼈. x축을 따라 늘어선다.</summary>
        public static void GiantRibs(LowPolyMesh m, Color bone, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float x = (i - (count - 1) * 0.5f) * 1.25f, size = 1.9f - Mathf.Abs(i - (count - 1) * 0.45f) * 0.24f;
                for (int s = -1; s <= 1; s += 2)
                {
                    if (i == 1 && s < 0) continue; // 부러져 나간 자리
                    Vector3 last = new Vector3(x, -0.2f, s * size * 0.8f);
                    for (int k = 1; k <= 7; k++)
                    {
                        float a = k / 7f * 1.4f;
                        Vector3 next = new Vector3(x + k * 0.05f, Mathf.Sin(a) * size * 1.35f, s * size * Mathf.Cos(a) * 0.92f);
                        m.Tube(last, next, 0.19f - k * 0.02f, 0.17f - k * 0.02f, 7, Shade(bone, 0.8f), bone);
                        last = next;
                    }
                }
            }

            for (int i = 0; i < count + 1; i++) m.Blob(new Vector3((i - count * 0.5f) * 1.2f, 0.08f, 0f), new Vector3(0.36f, 0.24f, 0.3f), Shade(bone, 0.75f), bone, i, 0.1f, 2);
        }
    }
}
