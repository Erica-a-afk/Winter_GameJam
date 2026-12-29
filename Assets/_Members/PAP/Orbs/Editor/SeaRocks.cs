using System.Collections.Generic;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>섬 둘레 바다에 홀로 선 바위기둥과 파도가 뚫은 바위 아치. 바위 결과 덮개와 나무는 섬마다 다르다.</summary>
    public static class SeaRocks
    {
        // 바위가 바다 밑으로 잠기는 깊이
        private const float Sunk = 2f;
        // 눈과 재와 모래가 바위 윗면에 쌓인 두께
        private const float SnowDepth = 0.3f, AshDepth = 0.1f, SandDepth = 0.12f;
        // 현무암 기둥에 가로로 금이 가는 간격
        private const float JointStep = 1.7f;
        private const float ArchDepth = 2.8f;

        private static readonly Color Snow = Hex("EDF3F7"), Ash = Hex("4E474A"), Ice = Hex("B9D8E6");

        /// <summary>위가 풀이나 눈, 재, 모래로 덮인 바위기둥 무리.</summary>
        public static void Stack(Transform root, string meshName, Vector2 at, float radius, float height, Palette colors, int seed)
        {
            string isle = IsleOf(root);
            Vector3 crown = Vector3.up * height;
            GameObject stack = BuildKit.Model(root, "SeaStack", meshName, new Vector3(at.x, 0f, at.y), seed * 37f, m =>
            {
                crown = isle switch
                {
                    "Desert" => SandstoneStack(m, radius, height, colors, seed),
                    "Volcano" => BasaltStack(m, radius, height, colors, seed),
                    _ => SlateStack(m, radius, height, colors, seed, isle == "Ice")
                };
            });
            GameObject plant = BuildKit.Spawn(OrbKit.Prop(PlantOf(isle, seed)), stack.transform);
            plant.transform.localPosition = crown;
        }

        /// <summary>두 다리가 바다에 선 큰 바위 아치.</summary>
        public static void Arch(Transform root, string meshName, Vector2 at, float yaw, float half, float height, Palette colors)
        {
            string isle = IsleOf(root);
            BuildKit.Model(root, "SeaArch", meshName, new Vector3(at.x, 0f, at.y), yaw, m =>
            {
                if (isle == "Desert") SandstoneArch(m, half, height, colors);
                else if (isle == "Volcano") BasaltArch(m, half, height, colors);
                else SlateArch(m, half, height, colors, isle == "Ice");
            });
        }

        // 섬의 뿌리 이름은 Isle_ 뒤에 섬 이름이 붙는다
        private static string IsleOf(Transform root) => root.name.Substring(root.name.LastIndexOf('_') + 1);

        private static string PlantOf(string isle, int seed)
        {
            bool isEven = seed % 2 == 0;
            return isle switch
            {
                "Ice" => isEven ? "Pine_Snow" : "Pine_Small",
                "Volcano" => "DeadTree",
                "Desert" => isEven ? "DryShrub" : "DryGrass",
                _ => isEven ? "Tree_A" : "Bush"
            };
        }

        // ---------------------------------------------------------------- 각진 바위 (강, 평야, 얼음)

        private static Vector3 SlateStack(LowPolyMesh m, float radius, float height, Palette colors, int seed, bool isSnowy)
        {
            var random = new System.Random(seed);
            Vector3 crown = Vector3.zero;
            for (int i = 0; i < 16; i++)
            {
                float angle = i * 2.399f, reach = radius * Mathf.Sqrt(i / 16f), tall = height * (1f - reach / radius * 0.55f) * Range(random, 0.85f, 1.1f);
                var foot = new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach);
                Vector3 middle = foot + Vector3.up * (tall * 0.5f - 1f), size = new Vector3(radius * 0.62f, tall + Sunk, radius * 0.56f);
                float yaw = Range(random, 0f, 90f);
                // 얼음 섬의 바위는 푸른 기가 드러나게 조금 밝다
                Color color = Color.Lerp(colors.Rock, colors.RockLight, Range(random, 0.1f, 0.8f) + (isSnowy ? 0.2f : 0f));
                Quaternion tilt = Quaternion.Euler(Range(random, -4f, 4f), 0f, Range(random, -4f, 4f));
                m.Slab(middle, size, yaw, color, i + seed, 0.2f, 0.14f, tilt);
                if (i == 0) crown = foot + Vector3.up * tall;
                // 눈은 바위마다 윗면에만, 바위가 기운 대로 쌓인다
                if (isSnowy) m.Slab(middle + tilt * Vector3.up * (size.y * 0.5f + SnowDepth * 0.3f), new Vector3(size.x * 0.98f, SnowDepth * Range(random, 0.8f, 1.5f), size.z * 0.98f), yaw, Snow, i + seed, 0.13f, 0.16f, tilt);
                else if (i < 9) m.Blob(foot + Vector3.up * (tall + 0.02f), new Vector3(radius * 0.36f, 0.22f, radius * 0.33f), Shade(colors.GrassDark, 0.8f), Shade(colors.GrassLight, 0.72f), i + seed, 0.2f, 3);
            }

            return crown;
        }

        private static void SlateArch(LowPolyMesh m, float half, float height, Palette colors, bool isSnowy)
        {
            const int count = 13;
            var random = new System.Random(count);
            for (int i = 0; i < count; i++)
            {
                float a = Mathf.PI * i / (count - 1f);
                var middle = new Vector3(-Mathf.Cos(a) * half, Mathf.Sin(a) * height - 0.4f, Mathf.Sin(i * 1.7f) * 0.3f);
                float thick = Mathf.Lerp(2.5f, 1.6f, Mathf.Sin(a));
                Quaternion tilt = Quaternion.Euler(0f, 0f, 90f - a * Mathf.Rad2Deg);
                m.Slab(middle, new Vector3(thick * 1.15f, thick * 1.2f, thick * 1.25f), i * 23f % 30f, Color.Lerp(colors.Rock, colors.RockLight, i * 5 % 7 / 7f), i, 0.32f, 0.16f, tilt);
                if (i is <= 3 or >= 9) continue;
                if (!isSnowy)
                {
                    m.Blob(middle + Vector3.up * (thick * 0.56f), new Vector3(1.1f, 0.2f, 0.95f), colors.GrassDark, colors.GrassLight, i, 0.2f, 3);
                    continue;
                }

                m.Slab(middle + tilt * Vector3.up * (thick * 0.6f + SnowDepth * 0.3f), new Vector3(thick * 1.1f, SnowDepth * 1.3f, thick * 1.2f), i * 23f % 30f, Snow, i, 0.14f, 0.16f, tilt);
                for (int k = 0; k < 4; k++)
                {
                    Vector3 hook = middle + new Vector3(Range(random, -0.7f, 0.7f), -thick * 0.45f, Range(random, -0.8f, 0.8f));
                    m.Tube(hook, hook + Vector3.down * Range(random, 0.5f, 1.4f), Range(random, 0.07f, 0.13f), 0f, 5, Shade(Snow, 0.95f), Ice);
                }
            }

            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 4; i++) m.Slab(new Vector3(s * (half + 0.4f) + (i % 2 - 0.5f) * 1.8f, -0.2f, (i / 2 - 0.5f) * 2f), new Vector3(1.9f, 2.4f + i * 0.5f, 1.8f), i * 31f, Shade(colors.Rock, 0.9f + i * 0.06f), i + 30, 0.24f, 0.14f);
        }

        // ---------------------------------------------------------------- 가로로 층진 사암 (사막)

        // 한 무리의 바위는 같은 높이에서 같은 층을 지난다. 단단한 층은 튀어나오고 무른 층은 파인다
        private static List<(float Low, float High, float Reach, Color Color)> Strata(System.Random random, float top, Palette colors)
        {
            var strata = new List<(float, float, float, Color)>();
            float low = -Sunk;
            for (int i = 0; low < top; i++)
            {
                bool isHard = i % 2 == 0;
                float high = low + (isHard ? Range(random, 0.45f, 1.3f) : Range(random, 0.18f, 0.5f));
                Color color = Shade(Color.Lerp(colors.Rock, colors.RockLight, isHard ? Range(random, 0.55f, 1f) : Range(random, 0.05f, 0.4f)), 1.12f);
                strata.Add((low, high, isHard ? Range(random, 0.96f, 1.05f) : Range(random, 0.87f, 0.94f), color));
                low = high;
            }

            return strata;
        }

        private static Vector3 SandstoneStack(LowPolyMesh m, float radius, float height, Palette colors, int seed)
        {
            var random = new System.Random(seed);
            List<(float Low, float High, float Reach, Color Color)> strata = Strata(random, height, colors);
            Vector3 crown = Vector3.zero;
            const int towers = 4;
            for (int t = 0; t < towers; t++)
            {
                float angle = t * 2.2f + seed, away = t == 0 ? 0f : radius * Range(random, 0.5f, 0.66f), top = t == 0 ? height : height * Range(random, 0.3f, 0.72f);
                float wide = radius * (t == 0 ? 0.68f : Range(random, 0.4f, 0.52f)), deep = wide * Range(random, 0.78f, 0.95f);
                var foot = new Vector3(Mathf.Cos(angle) * away, 0f, Mathf.Sin(angle) * away);
                Vector2[] outline = Outline(random);
                for (int i = 0; i < strata.Count && strata[i].Low < top - 0.2f; i++)
                {
                    (float low, float high, float reach, Color color) = strata[i];
                    float size = reach * Mathf.Lerp(1f, 0.72f, Mathf.Max(0f, low) / height);
                    bool isTop = i == strata.Count - 1 || strata[i + 1].Low >= top - 0.2f;
                    Layer(m, foot, new Vector2(wide, deep) * size, low, high, outline, color, random);
                    if (!isTop) continue;
                    m.Blob(foot + Vector3.up * high, new Vector3(wide * size * 0.8f, SandDepth, deep * size * 0.8f), Shade(colors.SandDry, 0.85f), colors.SandDry, seed + t, 0.2f, 3, Surface.Sand);
                    if (t == 0) crown = foot + Vector3.up * (high + SandDepth * 0.5f);
                }
            }

            // 떨어져 나와 발치에 쌓인 조각
            for (int i = 0; i < 6; i++)
            {
                float angle = i * 1.05f + seed, size = radius * Range(random, 0.2f, 0.34f);
                m.Slab(new Vector3(Mathf.Cos(angle) * radius * 0.98f, Range(random, -0.2f, 0.15f), Mathf.Sin(angle) * radius * 0.98f), new Vector3(size, size * 0.7f, size * 0.85f), Range(random, 0f, 90f), Color.Lerp(colors.Rock, colors.RockLight, Range(random, 0.3f, 0.9f)), seed + i + 90, 0.08f, 0.08f, Quaternion.Euler(Range(random, -20f, 20f), 0f, Range(random, -20f, 20f)));
            }

            return crown;
        }

        private static void SandstoneArch(LowPolyMesh m, float half, float height, Palette colors)
        {
            var random = new System.Random(Mathf.RoundToInt(half * 10f));
            float top = height + 0.7f, hole = height - 1.3f;
            List<(float Low, float High, float Reach, Color Color)> strata = Strata(random, top, colors);
            Vector2[] left = Outline(random), right = Outline(random), roof = Outline(random);
            foreach ((float low, float high, float reach, Color color) in strata)
            {
                float y = (low + high) * 0.5f, outer = (half + 1.5f) * Mathf.Lerp(1f, 0.7f, Mathf.Max(0f, y) / top) + (reach - 1f) * 2f, open = Opening(y, half - 1.2f, hole), deep = ArchDepth * 0.5f * reach;
                if (open <= 0f)
                {
                    Layer(m, Vector3.zero, new Vector2(outer, deep), low, high, roof, color, random);
                    continue;
                }

                var leg = new Vector2((outer - open) * 0.5f, deep);
                Layer(m, Vector3.left * ((outer + open) * 0.5f), leg, low, high, left, color, random);
                Layer(m, Vector3.right * ((outer + open) * 0.5f), leg, low, high, right, color, random);
            }

            m.Blob(new Vector3(0f, strata[strata.Count - 1].High, 0f), new Vector3(half * 0.72f, SandDepth, ArchDepth * 0.4f), Shade(colors.SandDry, 0.85f), colors.SandDry, 3, 0.2f, 3, Surface.Sand);
        }

        // 바위 한 덩어리의 둘레. 모가 뭉툭하고 세로 골이 군데군데 파였다. 층마다 같은 둘레를 써야 골이 위아래로 이어진다
        private static Vector2[] Outline(System.Random random)
        {
            const int sides = 22;
            const float square = 3.2f;
            float shift = Range(random, 0f, 6f);
            var outline = new Vector2[sides];
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides, x = Mathf.Cos(a), z = Mathf.Sin(a);
                float reach = Mathf.Pow(Mathf.Pow(Mathf.Abs(x), square) + Mathf.Pow(Mathf.Abs(z), square), -1f / square);
                reach *= 0.94f + 0.08f * Mathf.Sin(a * 2f + shift) + 0.06f * Mathf.Sin(a * 3f + shift * 2.3f) + Range(random, -0.03f, 0.03f);
                if (random.NextDouble() < 0.17) reach *= 0.87f;
                outline[i] = new Vector2(x, z) * reach;
            }

            return outline;
        }

        // 층 하나. 아래위 모서리가 닳아 안으로 물러난다
        private static void Layer(LowPolyMesh m, Vector3 foot, Vector2 half, float low, float high, Vector2[] outline, Color color, System.Random random)
        {
            float worn = Mathf.Min(0.12f, (high - low) * 0.3f);
            var wobble = new float[outline.Length];
            for (int i = 0; i < wobble.Length; i++) wobble[i] = Range(random, 0.975f, 1.025f);
            m.Loft(new[] { Ring(low - 0.03f, worn), Ring(low + worn, 0f), Ring(high - worn, 0f), Ring(high, worn) }, color);

            Vector3[] Ring(float y, float inset)
            {
                var ring = new Vector3[outline.Length];
                for (int i = 0; i < ring.Length; i++)
                {
                    Vector2 at = Vector2.Scale(outline[i], half) * wobble[i];
                    at -= at.normalized * inset;
                    ring[i] = foot + new Vector3(at.x, y, at.y);
                }

                return ring;
            }
        }

        // ---------------------------------------------------------------- 각진 현무암 기둥 (화산)

        private static Vector3 BasaltStack(LowPolyMesh m, float radius, float height, Palette colors, int seed)
        {
            var random = new System.Random(seed);
            float side = radius * 0.165f;
            Vector3 crown = Vector3.zero;
            for (int row = -5; row <= 5; row++)
                for (int column = -6; column <= 6; column++)
                {
                    Vector3 foot = Cell(row, column, side);
                    float away = foot.magnitude / radius;
                    if (away > Range(random, 0.86f, 1.05f)) continue;
                    // 바깥으로 갈수록 부러져 낮아진다. 가끔 뚝 끊긴 것이 섞인다
                    float tall = height * (1f - away * away * 0.62f) * Range(random, 0.86f, 1.04f) * (random.NextDouble() < 0.16 && away > 0.4f ? 0.6f : 1f);
                    BasaltColumn(m, foot, -Sunk, tall, side, colors, random, away < 0.75f);
                    if (row == 0 && column == 0) crown = Vector3.up * tall;
                }

            return crown;
        }

        // 물 위로 드러난 아치는 기둥의 아랫도리가 떨어져 나간 모양이다
        private static void BasaltArch(LowPolyMesh m, float half, float height, Palette colors)
        {
            const float side = 0.5f;
            var random = new System.Random(Mathf.RoundToInt(half * 10f));
            float outer = half + 1.5f, open = half - 1.2f, hole = height - 1.4f;
            for (int row = -2; row <= 2; row++)
                for (int column = -10; column <= 10; column++)
                {
                    Vector3 foot = Cell(row, column, side);
                    float away = Mathf.Abs(foot.x) / outer;
                    if (away > Range(random, 0.94f, 1.04f)) continue;
                    float low = Mathf.Abs(foot.x) >= open ? -Sunk : hole * Mathf.Sqrt(1f - foot.x * foot.x / (open * open)) + Range(random, -0.3f, 0.2f);
                    float top = (height + 0.8f) * (1f - away * away * 0.3f) - Mathf.Abs(row) * 0.3f + Range(random, -0.35f, 0.25f);
                    BasaltColumn(m, foot, low, Mathf.Max(top, low + 0.8f), side, colors, random, true);
                }
        }

        private static Vector3 Cell(int row, int column, float side) =>
            new Vector3((column + (row & 1) * 0.5f) * side * Mathf.Sqrt(3f), 0f, row * side * 1.5f);

        private static void BasaltColumn(LowPolyMesh m, Vector3 foot, float low, float high, float side, Palette colors, System.Random random, bool isAshy)
        {
            Color color = Color.Lerp(colors.Rock, colors.RockLight, Range(random, 0.15f, 0.75f));
            for (float y = low; y < high - 0.05f;)
            {
                // 짧은 토막이 남지 않게 끝에서는 한꺼번에 잇는다
                float next = high - y < JointStep * 1.4f ? high : y + JointStep * Range(random, 0.7f, 1.2f), wide = side * Range(random, 0.95f, 1.01f);
                m.Tube(foot + Vector3.up * y, foot + Vector3.up * next, wide, wide * 0.985f, 6, Shade(color, 0.82f), Shade(color, 1.08f));
                y = next;
            }

            if (isAshy) m.Tube(foot + Vector3.up * high, foot + Vector3.up * (high + AshDepth), side * 0.94f, side * 0.7f, 6, Ash, Shade(Ash, 1.15f));
        }

        // 아치에 뚫린 구멍의 반폭. 구멍보다 높으면 0
        private static float Opening(float y, float wide, float tall) =>
            y >= tall ? 0f : wide * Mathf.Sqrt(1f - Mathf.Pow(Mathf.Max(0f, y) / tall, 2f));
    }
}
