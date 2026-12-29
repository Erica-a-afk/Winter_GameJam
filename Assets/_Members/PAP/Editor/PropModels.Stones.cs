using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    // 돌과 통나무. 돌은 깨진 면이 보이고, 눈과 이끼는 위를 보는 면에만 있다
    public static partial class PropModels
    {
        private static readonly Color Moss = Shade(Hex("6F8440"), 0.66f),Drift = Hex("DDE7EF");

        private static void Boulder(LowPolyMesh m, Color color, int seed, bool isMossy)
        {
            var main = new Chunk(new Vector3(-0.04f, 0.2f, 0.02f), new Vector3(0.54f, 0.5f, 0.48f), Quaternion.Euler(6f, seed * 40f, -8f), seed, 13, 34);
            main.Draw(m, color, seed);
            var side = new Chunk(new Vector3(0.48f, 0.08f, -0.26f), new Vector3(0.24f, 0.2f, 0.21f), Quaternion.Euler(-10f, seed * 70f, 12f), seed + 1, 6, 18);
            side.Draw(m, Shade(color, 0.94f), seed + 1);
            Rubble(m, color, 0.62f, 4, seed);
            if (!isMossy) return;
            main.Cover(m, Moss, 0.55f, 0.016f, 0.8f, seed);
            side.Cover(m, Moss, 0.7f, 0.012f, 0.7f, seed);
        }

        // 바위에서 떨어진 작은 조각
        private static void Rubble(LowPolyMesh m, Color color, float away, int count, int seed, float largest = 0.1f)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < count; i++)
            {
                float a = i * 2.4f + seed, size = Range(random, largest * 0.5f, largest);
                new Chunk(new Vector3(Mathf.Cos(a) * away, size * 0.4f, Mathf.Sin(a) * away), new Vector3(size * 1.2f, size * 0.8f, size), Quaternion.Euler(Range(random, -20f, 20f), Range(random, 0f, 360f), 0f), seed + i, 5, 4).Draw(m, Shade(color, Range(random, 0.85f, 1.05f)), seed + i);
            }
        }

        // 비스듬히 솟은 바위 무리
        private static void Crag(LowPolyMesh m, Color color, int seed, bool isMossy)
        {
            var chunks = new[]
            {
                new Chunk(new Vector3(-0.02f, 0.48f, 0.04f), new Vector3(0.62f, 1.22f, 0.56f), Quaternion.Euler(5f, 25f, -7f), seed, 14, 40),
                new Chunk(new Vector3(0.58f, 0.24f, -0.16f), new Vector3(0.46f, 0.8f, 0.42f), Quaternion.Euler(-6f, 70f, -13f), seed + 1, 11, 26),
                new Chunk(new Vector3(-0.56f, 0.14f, -0.28f), new Vector3(0.42f, 0.56f, 0.38f), Quaternion.Euler(8f, 130f, 14f), seed + 2, 7, 26)
            };
            for (int i = 0; i < chunks.Length; i++)
            {
                chunks[i].Draw(m, Shade(color, 1f - i * 0.05f), seed + i);
                if (isMossy) chunks[i].Cover(m, Moss, 0.6f, 0.02f, 0.78f, seed + i);
            }

            Rubble(m, color, 0.95f, 5, seed);
        }

        private static void SnowBoulder(LowPolyMesh m)
        {
            var main = new Chunk(new Vector3(0f, 0.2f, 0f), new Vector3(0.54f, 0.5f, 0.48f), Quaternion.Euler(4f, 40f, -6f), 37, 12, 12);
            main.Draw(m, Hex("6F7F93"), 37);
            main.Cover(m, Drift, 0.5f, 0.06f, 1f, 37);
            var side = new Chunk(new Vector3(0.42f, 0.06f, 0.22f), new Vector3(0.2f, 0.18f, 0.18f), Quaternion.Euler(0f, 80f, 10f), 39, 6, 8);
            side.Draw(m, Hex("6F7F93"), 39);
            side.Cover(m, Drift, 0.5f, 0.045f, 1f, 39);
        }

        // 바람에 갈려 속이 비치는 얼음 덩이
        private static void IceBoulder(LowPolyMesh m)
        {
            var main = new Chunk(new Vector3(0f, 0.24f, 0f), new Vector3(0.5f, 0.52f, 0.42f), Quaternion.Euler(8f, 20f, 12f), 83, 10, 14);
            main.Draw(m, Hex("9CC3D6"), 83);
            main.Cover(m, Drift, 0.75f, 0.03f, 1f, 83);
            new Chunk(new Vector3(-0.42f, 0.1f, 0.24f), new Vector3(0.24f, 0.26f, 0.18f), Quaternion.Euler(-14f, 60f, 20f), 85, 8, 10).Draw(m, Hex("8AB4CA"), 85);
            Rubble(m, Hex("A9CCDC"), 0.6f, 5, 87);
        }

        // ---------------------------------------------------------------- 사암

        private static void Layered(LowPolyMesh m, int seed)
        {
            Strata(m, Vector3.zero, new Vector2(0.88f, 0.76f), 1.86f, 0.66f, seed);
            Strata(m, new Vector3(0.74f, 0f, -0.36f), new Vector2(0.44f, 0.38f), 0.74f, 0.8f, seed + 1);
            Rubble(m, Sandstone, 1.02f, 4, seed);
        }

        // 납작하게 갈라진 사암 판
        private static void SlabBoulder(LowPolyMesh m)
        {
            Strata(m, Vector3.zero, new Vector2(0.56f, 0.46f), 0.5f, 0.86f, 91);
            new Chunk(new Vector3(0.5f, 0.1f, 0.18f), new Vector3(0.3f, 0.09f, 0.24f), Quaternion.Euler(10f, 30f, -24f), 93, 5, 16).Draw(m, Shade(Sandstone, 1.05f), 93);
            Rubble(m, Sandstone, 0.62f, 3, 95);
        }

        // 단단한 층은 튀어나오고 무른 층은 파인 바위. 둘레의 골이 위아래로 이어진다
        internal static void Strata(LowPolyMesh m, Vector3 foot, Vector2 half, float height, float taper, int seed)
        {
            const int sides = 12;
            const float square = 2.8f;
            string[] bands = { "A06A4A", "B98359", "AC7550", "C2906A", "B47C55", "BE8A62" };
            var random = new System.Random(seed);
            var outline = new Vector2[sides];
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides + Range(random, -0.1f, 0.1f);
                // 둥근 통이 아니라 모가 뭉툭한 바위 둘레
                float blunt = Mathf.Pow(Mathf.Pow(Mathf.Abs(Mathf.Cos(a)), square) + Mathf.Pow(Mathf.Abs(Mathf.Sin(a)), square), -1f / square);
                outline[i] = new Vector2(Mathf.Cos(a) * half.x, Mathf.Sin(a) * half.y) * (blunt * Range(random, 0.76f, 1f) * (random.NextDouble() < 0.25 ? 0.84f : 1f));
            }

            float y = -0.12f;
            for (int i = 0; y < height; i++)
            {
                bool isHard = i % 2 == 0;
                float next = Mathf.Min(height, y + (isHard ? Range(random, 0.26f, 0.56f) : Range(random, 0.1f, 0.26f)));
                if (height - next < 0.1f) next = height;
                float size = Mathf.Lerp(1f, taper, Mathf.Max(0f, y) / height) * (isHard ? Range(random, 0.97f, 1.03f) : Range(random, 0.92f, 0.97f)), worn = Mathf.Min(0.035f, (next - y) * 0.25f);
                var rings = new List<Vector3[]> { Ring(y - 0.01f, size, worn), Ring(y + worn, size, 0f), Ring(next - worn, size, 0f), Ring(next, size, worn) };
                m.Loft(rings, Shade(Hex(bands[i % bands.Length]), Range(random, 0.92f, 1.06f)), false);
                y = next;
            }

            Vector3[] Ring(float at, float size, float inset)
            {
                var ring = new Vector3[sides];
                for (int i = 0; i < sides; i++)
                {
                    Vector2 p = outline[i] * size - outline[i].normalized * inset;
                    ring[i] = foot + new Vector3(p.x, at, p.y);
                }

                return ring;
            }
        }

        // ---------------------------------------------------------------- 화산 돌

        // 부러진 높이가 제각각인 육각 기둥 다발
        private static void Columns(LowPolyMesh m)
        {
            const float side = 0.165f;
            var random = new System.Random(43);
            for (int row = -2; row <= 2; row++)
                for (int column = -2; column <= 2; column++)
                {
                    Vector3 root = new Vector3((column + (row & 1) * 0.5f) * side * Mathf.Sqrt(3f), -0.1f, row * side * 1.5f);
                    float away = new Vector2(root.x, root.z).magnitude;
                    if (away > 0.56f) continue;
                    float height = Mathf.Max(0.2f, 1.18f - away * 1.15f + Range(random, -0.24f, 0.16f));
                    Color color = Shade(Basalt, Range(random, 0.85f, 1.2f));
                    m.Tube(root, root + Vector3.up * height, side, side * 0.96f, 6, Shade(color, 0.7f), Shade(color, 1.15f));
                }
        }

        // 겉은 식어 굳고 갈라진 틈으로만 붉은 속이 비치는 돌
        private static void EmberRock(LowPolyMesh m)
        {
            Color core = Glow(Hex("B5330F"), 0.22f);
            new Chunk(new Vector3(0f, 0.18f, 0f), new Vector3(0.4f, 0.38f, 0.36f), Quaternion.Euler(6f, 30f, -5f), 47, 9, 16).Draw(m, core, 47);
            new Chunk(new Vector3(0f, 0.18f, 0f), new Vector3(0.46f, 0.44f, 0.42f), Quaternion.Euler(6f, 30f, -5f), 47, 9, 16).DrawCracked(m, Shade(Basalt, 0.8f), core, 0.03f, 49);
            Rubble(m, Shade(Basalt, 0.8f), 0.5f, 4, 51);
        }

        // 구멍이 숭숭한 검붉은 화산 자갈 더미
        private static void Scoria(LowPolyMesh m)
        {
            var random = new System.Random(97);
            for (int i = 0; i < 11; i++)
            {
                float a = i * 2.4f, away = 0.13f * Mathf.Sqrt(i) * 1.05f, size = Range(random, 0.13f, 0.24f) * (1f - away * 0.5f);
                new Chunk(new Vector3(Mathf.Cos(a) * away, 0.3f - away * 0.55f, Mathf.Sin(a) * away), new Vector3(size * 1.15f, size, size), Quaternion.Euler(Range(random, -30f, 30f), Range(random, 0f, 360f), Range(random, -30f, 30f)), 97 + i, 7, 14).Draw(m, Shade(i % 3 == 0 ? Hex("5C3F3B") : Hex("45393B"), Range(random, 0.85f, 1.15f)), i);
            }
        }

        // ---------------------------------------------------------------- 바닷가

        // 밑동은 젖어 어둡고 물이 드나든 자리에 따개비가 희끗하다
        private static void SeaRock(LowPolyMesh m)
        {
            var main = new Chunk(new Vector3(0f, -0.1f, 0f), new Vector3(0.74f, 0.74f, 0.6f), Quaternion.Euler(6f, 20f, -9f), 59, 9, 44);
            main.Draw(m, Shade(Slate, 0.86f), 59);
            main.Cover(m, Moss, 0.8f, 0.014f, 0.6f, 59);
            new Chunk(new Vector3(0.66f, -0.14f, 0.2f), new Vector3(0.42f, 0.46f, 0.38f), Quaternion.Euler(-8f, 60f, 10f), 61, 8, 28).Draw(m, Shade(Slate, 0.78f), 61);
            var random = new System.Random(63);
            for (int i = 0; i < 12; i++)
            {
                float a = Range(random, 0f, 6.28f);
                Vector3 at = new Vector3(Mathf.Cos(a) * 0.62f, Range(random, 0.02f, 0.16f), Mathf.Sin(a) * 0.5f);
                m.Tube(at, at + new Vector3(Mathf.Cos(a), 0.5f, Mathf.Sin(a)) * 0.03f, 0.024f, 0.01f, 5, Hex("9A978C"), Hex("C4C0B2"));
            }
        }

        // ---------------------------------------------------------------- 통나무와 그루터기

        // 쓰러진 통나무. 살짝 휘고, 윗면을 따라 이끼나 눈이 들쭉날쭉 덮인다
        private static void Log(LowPolyMesh m, string dark, string light, string cover)
        {
            Vector3 a = new Vector3(-0.85f, 0.2f, 0.08f), b = new Vector3(0.05f, 0.19f, -0.02f), c = new Vector3(0.85f, 0.24f, 0.05f);
            Color d = Hex(dark), l = Hex(light), wood = Shade(l, 1.35f);
            Limb(m, new[] { a, b, c }, new[] { 0.24f, 0.225f, 0.19f }, 11, Shade(l, 0.85f), true);
            Heart(a, Vector3.left, 0.2f);
            Heart(c, Vector3.right, 0.155f);
            m.Tube(new Vector3(0.2f, 0.28f, 0f), new Vector3(0.36f, 0.56f, 0.12f), 0.065f, 0.04f, 6, d, l);
            m.Tube(new Vector3(-0.42f, 0.24f, 0.08f), new Vector3(-0.5f, 0.36f, 0.34f), 0.05f, 0.03f, 5, d, l);
            if (cover == null) return;

            const int steps = 9, cells = 4;
            bool isSnow = Hex(cover).r > 0.8f;
            var random = new System.Random(isSnow ? 67 : 65);
            float depth = isSnow ? 0.055f : 0.022f;
            var grid = new Vector3[steps + 1, cells + 1];
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps, wide = Mathf.Sin(t * Mathf.PI) * (isSnow ? 0.9f : 0.75f) * (0.55f + 0.45f * Mathf.PerlinNoise(t * 5f, cells + depth * 90f)) + 0.05f;
                Vector3 axis = t < 0.5f ? Vector3.Lerp(a, b, t * 2f) : Vector3.Lerp(b, c, t * 2f - 1f);
                float radius = Mathf.Lerp(0.242f, 0.192f, t);
                for (int k = 0; k <= cells; k++)
                {
                    float s = k * 2f / cells - 1f, angle = s * wide + 0.12f, lift = (1f - s * s) * depth * Range(random, 0.7f, 1.1f) - 0.004f;
                    grid[i, k] = axis + new Vector3(0f, Mathf.Cos(angle), Mathf.Sin(angle)) * (radius + lift);
                }
            }

            for (int i = 0; i < steps; i++)
                for (int k = 0; k < cells; k++) m.Quad(grid[i, k], grid[i, k + 1], grid[i + 1, k + 1], grid[i + 1, k], Shade(Hex(cover), Range(random, 0.88f, 1.02f)));

            void Heart(Vector3 end, Vector3 way, float radius)
            {
                m.Tube(end + way * 0.002f, end + way * 0.012f, radius, radius * 0.97f, 9, wood, wood);
                m.Tube(end + way * 0.012f, end + way * 0.016f, radius * 0.45f, radius * 0.4f, 7, Shade(wood, 0.8f), Shade(wood, 0.8f));
            }
        }

        private static void Stump(LowPolyMesh m)
        {
            var random = new System.Random(55);
            Limb(m, new[] { Vector3.down * 0.1f, new Vector3(0.01f, 0.2f, 0f), new Vector3(0.02f, 0.4f, 0.01f) }, new[] { 0.36f, 0.285f, 0.265f }, 12, Shade(BarkLight, 0.9f), true);
            m.Tube(new Vector3(0.02f, 0.4f, 0.01f), new Vector3(0.02f, 0.412f, 0.01f), 0.245f, 0.24f, 11, Hex("94764A"), Hex("A07B58"));
            m.Tube(new Vector3(0.04f, 0.412f, 0f), new Vector3(0.04f, 0.416f, 0f), 0.12f, 0.115f, 9, Hex("765640"), Hex("765640"));
            // 톱이 다 지나기 전에 꺾여 한쪽에 뜯긴 결이 남았다
            for (int i = 0; i < 6; i++)
            {
                float a = 2.2f + i * 0.2f;
                Vector3 root = new Vector3(Mathf.Cos(a) * 0.235f, 0.38f, Mathf.Sin(a) * 0.235f);
                m.Tube(root, root + Vector3.up * Range(random, 0.05f, 0.14f), 0.034f, 0.004f, 4, Hex("765640"), Hex("A07B58"));
            }

            for (int i = 0; i < 6; i++)
            {
                float a = i * 1.047f + Range(random, -0.3f, 0.3f), reach = Range(random, 0.44f, 0.62f);
                m.Tube(new Vector3(Mathf.Cos(a) * reach, -0.07f, Mathf.Sin(a) * reach), Vector3.up * Range(random, 0.1f, 0.24f), 0.025f, 0.12f, 6, Bark, Bark);
            }
        }
    }
}
