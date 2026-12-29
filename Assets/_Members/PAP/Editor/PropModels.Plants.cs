using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    // 나무와 풀. 가지는 높이와 길이가 제각각이고 잎은 가지 끝마다 뭉텅이로 달린다
    public static partial class PropModels
    {
        private static readonly Color CactusSkin = Hex("5E7A55"), PalmLeaf = Hex("5F7C45");

        // ---------------------------------------------------------------- 잎나무와 덤불

        private static void Tree(LowPolyMesh m, int seed, float scale, string dark = "31462D", string light = "88975A")
        {
            var random = new System.Random(seed);
            scale *= 1.55f;
            Color d = Hex(dark), l = Hex(light);
            var clumps = new List<(Vector3 At, float Size)>();

            // 줄기는 올라가며 이리저리 휜다
            Vector3[] trunk = { Vector3.down * 0.15f, Sway(0.5f, 0.07f), Sway(0.95f, 0.13f), Sway(1.4f, 0.17f), Sway(1.72f, 0.2f) };
            float[] thick = { 0.16f, 0.115f, 0.09f, 0.06f, 0.025f };
            Limb(m, trunk.Select(p => p * scale).ToArray(), thick.Select(t => t * scale).ToArray(), 10, Shade(BarkLight, 0.85f));
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.257f + Range(random, -0.4f, 0.4f), reach = Range(random, 0.24f, 0.4f);
                m.Tube(new Vector3(Mathf.Cos(a) * reach, -0.1f, Mathf.Sin(a) * reach) * scale, Vector3.up * (Range(random, 0.16f, 0.3f) * scale), 0.02f * scale, 0.075f * scale, 5, Bark, Bark);
            }

            // 큰 가지는 서로 다른 높이에서 갈라지고, 끝에서 한 번 더 갈라진다
            for (int i = 0; i < 5; i++)
            {
                float t = Mathf.Lerp(0.86f, 1.45f, i / 4f) + Range(random, -0.06f, 0.06f), a = i * 2.4f + seed + Range(random, -0.4f, 0.4f), reach = Mathf.Lerp(0.8f, 0.5f, i / 4f) * Range(random, 0.82f, 1.15f);
                Vector3 root = OnTrunk(t), way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = Vector3.Cross(Vector3.up, way);
                Vector3 elbow = root + way * (reach * 0.55f) + Vector3.up * Range(random, 0.08f, 0.2f), end = elbow + way * (reach * 0.45f) + Vector3.up * Range(random, 0.14f, 0.34f);
                Vector3 fork = elbow + side * (Range(random, 0.26f, 0.42f) * (i % 2 == 0 ? 1f : -1f)) + Vector3.up * Range(random, 0.06f, 0.26f);
                m.Tube(root * scale, elbow * scale, 0.05f * scale, 0.034f * scale, 5, Bark, BarkLight);
                m.Tube(elbow * scale, end * scale, 0.034f * scale, 0.012f * scale, 5, BarkLight, BarkLight);
                m.Tube(elbow * scale, fork * scale, 0.026f * scale, 0.01f * scale, 4, BarkLight, BarkLight);
                clumps.Add((end, Range(random, 0.32f, 0.42f)));
                clumps.Add((fork, Range(random, 0.24f, 0.33f)));
            }

            clumps.Add((trunk[4] + Vector3.up * 0.1f, 0.36f));
            clumps.Add((trunk[3] + new Vector3(Range(random, -0.2f, 0.2f), 0.14f, Range(random, -0.2f, 0.2f)), 0.34f));
            for (int i = 0; i < clumps.Count; i++)
            {
                (Vector3 at, float size) = clumps[i];
                Clump(m, at * scale, new Vector3(size * Range(random, 0.95f, 1.2f), size * Range(random, 0.62f, 0.78f), size * Range(random, 0.95f, 1.2f)) * scale, d, Color.Lerp(l, d, Range(random, 0f, 0.35f)), Mathf.RoundToInt(size * 270f), 0.08f * scale, seed * 13 + i, 0.55f);
            }

            Vector3 Sway(float y, float wide) => new Vector3(Range(random, -wide, wide), y, Range(random, -wide, wide));

            Vector3 OnTrunk(float y)
            {
                int i = 1;
                while (i < trunk.Length - 2 && trunk[i + 1].y < y) i++;
                return Vector3.Lerp(trunk[i], trunk[i + 1], Mathf.InverseLerp(trunk[i].y, trunk[i + 1].y, y));
            }
        }

        // 휘어 가는 줄기 하나. 토막이 이어진 자리가 보이지 않게 한 겉면으로 만들고, 껍질 무늬는 길이를 따라간다.
        // 색을 섞으면 Surfaces가 나무껍질로 알아보지 못하므로 아는 색의 밝기만 바꿔 넘긴다
        private static void Limb(LowPolyMesh m, Vector3[] path, float[] radii, int sides, Color color, bool hasCaps = false)
        {
            Vector3 along = (path[path.Length - 1] - path[0]).normalized, right = Vector3.Cross(along, Mathf.Abs(along.y) > 0.8f ? Vector3.forward : Vector3.up).normalized, forward = Vector3.Cross(right, along);
            var rings = new List<Vector3[]>();
            for (int i = 0; i < path.Length; i++)
            {
                var ring = new Vector3[sides];
                for (int k = 0; k < sides; k++)
                {
                    float a = k * Mathf.PI * 2f / sides;
                    ring[k] = path[i] + (right * Mathf.Cos(a) + forward * Mathf.Sin(a)) * (radii[i] * (k % 3 == 0 ? 0.93f : 1.03f));
                }

                rings.Add(ring);
            }

            m.BeginGrain(along, path[0], sides);
            m.Loft(rings, color, hasCaps, hasCaps);
            m.EndGrain();
        }

        // 잎 한 뭉텅이. 속은 어두운 덩어리로 채워 건너편이 휑하게 비치지 않게 한다
        private static void Clump(LowPolyMesh m, Vector3 at, Vector3 radius, Color dark, Color light, int leaves, float size, int seed, float sway)
        {
            m.LeafCore(at, radius * 0.6f, Shade(dark, 0.5f), Shade(dark, 0.8f), seed, sway);
            m.LeafCluster(at, radius, dark, light, leaves, size, seed, sway);
        }

        private static void Bush(LowPolyMesh m) =>
            Shrub(m, 5, 6, 0.36f, 0.27f, 105, 0.078f, Hex("33482E"), Hex("7F9055"));

        // 여러 덩어리가 엉킨 큰 수풀
        private static void Thicket(LowPolyMesh m)
        {
            Shrub(m, 21, 10, 0.86f, 0.44f, 125, 0.105f, Hex("2A412B"), Hex("788C4C"));
            for (int i = 0; i < 9; i++)
            {
                float a = i * 2.4f;
                m.Blob(new Vector3(Mathf.Cos(a) * (0.7f + i % 3 * 0.13f), 0.4f + i % 4 * 0.15f, Mathf.Sin(a) * (0.7f + i % 2 * 0.16f)), Vector3.one * 0.026f, Hex("7E3128"), Hex("A8493A"), i, 0f, 1);
            }
        }

        private static void Shrub(LowPolyMesh m, int seed, int count, float spread, float size, int leaves, float leaf, Color dark, Color light)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < count; i++)
            {
                float a = i * 2.4f + Range(random, -0.3f, 0.3f), away = spread * Mathf.Sqrt(i / (float)count), own = size * Range(random, 0.75f, 1.15f) * (1f - away / spread * 0.25f);
                Vector3 at = new Vector3(Mathf.Cos(a) * away, own * 0.75f + (1f - away / spread) * size * 0.75f, Mathf.Sin(a) * away);
                m.Tube(new Vector3(at.x * 0.2f, -0.05f, at.z * 0.2f), at + at.normalized * own * 0.7f, 0.022f, 0.006f, 4, Bark, BarkLight);
                Clump(m, at, new Vector3(own, own * Range(random, 0.7f, 0.9f), own), dark, Color.Lerp(light, dark, Range(random, 0f, 0.35f)), leaves, leaf, seed + i, 0.35f);
            }
        }

        // 서리를 뒤집어쓴 마른 덤불. 잎보다 가지가 많다
        private static void FrostBush(LowPolyMesh m)
        {
            var random = new System.Random(31);
            Color wood = Hex("4F4540"), frost = Hex("C8D6E1");
            for (int i = 0; i < 11; i++)
            {
                float a = i * 2.4f, lean = Range(random, 0.12f, 0.34f);
                Vector3 way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), elbow = way * lean + Vector3.up * Range(random, 0.2f, 0.34f), end = elbow + way * Range(random, 0.08f, 0.22f) + Vector3.up * Range(random, 0.12f, 0.28f);
                Vector3 twig = elbow + Vector3.Cross(way, Vector3.up) * Range(random, -0.2f, 0.2f) + Vector3.up * 0.17f;
                m.Tube(Vector3.down * 0.04f, elbow, 0.024f, 0.015f, 4, wood, wood);
                m.Tube(elbow, end, 0.015f, 0.004f, 4, wood, frost);
                m.Tube(elbow, twig, 0.012f, 0.003f, 4, wood, frost);
                m.LeafCluster(end, new Vector3(0.12f, 0.08f, 0.12f), Hex("8FA6B0"), Snow, 16, 0.045f, 40 + i, 0.15f);
                if (i % 2 == 0) m.LeafCluster(twig, new Vector3(0.1f, 0.07f, 0.1f), Hex("8FA6B0"), Snow, 12, 0.04f, 60 + i, 0.15f);
            }
        }

        // ---------------------------------------------------------------- 침엽수

        // 가지가 층층이 처지고 군데군데 비었다. 눈은 가지 윗면에만 있고 밑은 푸르다
        private static void Pine(LowPolyMesh m, float scale)
        {
            scale *= 1.5f;
            var random = new System.Random(Mathf.RoundToInt(scale * 100f));
            m.Tube(Vector3.down * 0.1f, new Vector3(0.03f, 1f, 0.02f) * scale, 0.11f * scale, 0.06f * scale, 8, Bark, BarkLight);
            m.Tube(new Vector3(0.03f, 1f, 0.02f) * scale, Vector3.up * (2.2f * scale), 0.06f * scale, 0.008f, 7, BarkLight, BarkLight);
            const int tiers = 11;
            for (int i = 0; i < tiers; i++)
            {
                float t = i / (tiers - 1f), y = Mathf.Lerp(0.36f, 2.08f, t), radius = Mathf.Lerp(0.8f, 0.12f, Mathf.Pow(t, 0.85f));
                int branches = Mathf.RoundToInt(Mathf.Lerp(12f, 5f, t));
                m.Tube(Vector3.up * ((y - 0.06f) * scale), Vector3.up * ((y + 0.24f) * scale), radius * 0.5f * scale, 0.01f, 7, Shade(Hex("22393A"), 0.55f), Shade(Hex("22393A"), 0.8f), i);
                for (int n = 0; n < branches; n++)
                {
                    if (random.NextDouble() < 0.1) continue;
                    float a = n * 6.2832f / branches + i * 0.9f + Range(random, -0.2f, 0.2f), reach = radius * Range(random, 0.68f, 1.14f);
                    Vector3 way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), across = Vector3.Cross(way, Vector3.up) * (radius * 0.17f + 0.03f);
                    Vector3 root = Vector3.up * (y + 0.12f) + way * (reach * 0.1f), tip = Vector3.up * (y - 0.12f - reach * Range(random, 0.08f, 0.24f)) + way * reach;
                    Color green = Shade(Hex("33504A"), Range(random, 0.8f, 1.2f)), snow = Color.Lerp(Hex("B9CEDF"), Snow, Range(random, 0.2f, 1f));
                    green.a = snow.a = 0.3f;
                    Needles(root, tip, across, Vector3.zero, 1f, green, Shade(green, 1.35f), way);
                    if (random.NextDouble() < 0.8) Needles(root, tip, across * 0.72f, Vector3.up * 0.045f, Range(random, 0.55f, 0.85f), Shade(snow, 0.88f), snow, way);
                }
            }

            void Needles(Vector3 root, Vector3 tip, Vector3 across, Vector3 lift, float length, Color from, Color to, Vector3 way)
            {
                Vector3 end = Vector3.Lerp(root, tip, length);
                m.Leaves.Leaf(((root + end) * 0.5f + lift) * scale, (end - root) * (0.5f * scale), across * scale, (way + Vector3.up * 1.4f).normalized, from, to);
            }
        }

        // ---------------------------------------------------------------- 마른 나무

        // 부러진 가지가 섞인 마른 나무. isSnowy면 가지 위에 눈이 얹힌다
        private static void DeadTree(LowPolyMesh m, int seed, string dark, string light, bool isSnowy = false)
        {
            var random = new System.Random(seed);
            Color d = Hex(dark), l = Hex(light);
            Vector3 low = new Vector3(Range(random, -0.05f, 0.05f), 0.42f, Range(random, -0.05f, 0.05f)), middle = new Vector3(Range(random, -0.12f, 0.12f), 0.85f, Range(random, -0.12f, 0.12f)), top = new Vector3(Range(random, -0.24f, 0.24f), 1.34f, Range(random, -0.2f, 0.2f));
            Vector3 tip = top + new Vector3(Range(random, -0.14f, 0.14f), 0.36f, Range(random, -0.1f, 0.1f));
            Limb(m, new[] { Vector3.down * 0.1f, low, middle, top, tip }, new[] { 0.15f, 0.1f, 0.075f, 0.036f, 0.005f }, 9, Shade(l, 0.9f));
            for (int i = 0; i < 5; i++)
            {
                float a = i * 2.4f + seed, t = i / 4f, reach = Mathf.Lerp(0.34f, 0.2f, t) * Range(random, 0.8f, 1.2f);
                Vector3 root = Vector3.Lerp(Vector3.Lerp(low, middle, 0.35f), top, t), way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), elbow = root + way * reach + Vector3.up * Range(random, 0.06f, 0.2f);
                // 셋째 가지는 부러져 뭉툭하게 끝난다
                bool isBroken = i == 2;
                m.Tube(root, elbow, 0.05f - t * 0.018f, 0.03f - t * 0.008f, 4, l, l);
                if (isSnowy) m.Blob((root + elbow) * 0.5f + Vector3.up * 0.045f, new Vector3(0.028f + Mathf.Abs(way.x) * reach * 0.36f, 0.022f, 0.028f + Mathf.Abs(way.z) * reach * 0.36f), Hex("C8D6E1"), Snow, i, 0.15f, 1);
                if (isBroken) continue;
                m.Tube(elbow, elbow + way * (reach * 0.55f) + Vector3.up * Range(random, 0.18f, 0.36f), 0.028f - t * 0.008f, 0f, 4, l, l);
                m.Tube(elbow, elbow + Vector3.Cross(way, Vector3.up) * Range(random, -0.24f, 0.24f) + way * 0.08f + Vector3.up * Range(random, 0.08f, 0.2f), 0.018f, 0f, 4, l, l);
            }
        }

        // ---------------------------------------------------------------- 더운 곳의 나무

        private static void Palm(LowPolyMesh m)
        {
            var random = new System.Random(12);
            Vector3 crown = Vector3.down * 0.1f;
            for (int i = 1; i <= 7; i++)
            {
                float t = i / 7f;
                Vector3 next = new Vector3(0.42f * t * t, 1.75f * t, 0.05f * Mathf.Sin(t * 5f));
                m.Tube(crown, next, 0.125f - 0.05f * t, 0.108f - 0.05f * t, 7, Hex("6E5846"), Hex("8C7660"));
                crown = next;
            }

            // 깃꼴 잎. 줄기 하나에 작은 잎이 두 줄로 달려 처진다. 아래쪽 셋은 말라 늘어졌다
            for (int i = 0; i < 10; i++)
            {
                bool isDry = i >= 7;
                float a = i * 2.4f + Range(random, -0.2f, 0.2f), reach = (isDry ? 0.6f : 0.98f) * Range(random, 0.88f, 1.1f), rise = isDry ? -0.05f : Range(random, 0.22f, 0.5f), fall = isDry ? 0.62f : Range(random, 0.42f, 0.66f);
                Vector3 way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), across = Vector3.Cross(Vector3.up, way);
                Color color = isDry ? Hex("94764A") : Shade(PalmLeaf, Range(random, 0.8f, 1.15f));
                const int steps = 9;
                for (int s = 0; s < steps; s++)
                {
                    float t0 = s / (float)steps, t1 = (s + 1f) / steps;
                    Vector3 from = Along(t0), to = Along(t1);
                    if (s % 3 == 0) m.Tube(from, Along(Mathf.Min(1f, t0 + 3f / steps)), 0.016f * (1f - t0) + 0.004f, 0.004f, 3, color, color);
                    float length = 0.27f * Mathf.Sin((0.2f + t1 * 0.72f) * Mathf.PI) * Range(random, 0.85f, 1.1f);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Vector3 tip = (from + to) * 0.5f + across * (side * length) + way * (length * 0.65f) + Vector3.down * (length * 0.55f);
                        m.Tri(from, to, tip, Shade(color, 0.75f), color, Shade(color, 1.2f));
                        m.Tri(from, tip, to, Shade(color, 0.6f), Shade(color, 0.9f), Shade(color, 0.75f));
                    }
                }

                Vector3 Along(float t) => crown + way * (reach * t) + Vector3.up * (rise * Mathf.Sin(t * 2.4f) - fall * t * t);
            }

            for (int i = 0; i < 3; i++)
                m.Blob(crown + new Vector3(Mathf.Cos(i * 2.1f), -0.7f, Mathf.Sin(i * 2.1f)) * 0.1f, Vector3.one * 0.07f, Hex("4F3B33"), Hex("7A6150"), i, 0.08f, 2);
        }

        // 세로로 골이 진 선인장
        private static void Cactus(LowPolyMesh m, bool isTall)
        {
            float height = isTall ? 1.3f : 0.82f;
            Ribbed(m, new[] { new Vector3(0f, -0.06f), new Vector3(0.01f, height * 0.35f), new Vector3(0f, height * 0.7f), new Vector3(-0.015f, height) }, new[] { 0.165f, 0.19f, 0.185f, 0.15f }, 10);
            Arm(1f, height * 0.42f, 0.33f, height * 0.4f, 0.105f);
            if (isTall) Arm(-1f, height * 0.58f, 0.29f, height * 0.24f, 0.09f);
            for (int i = 0; i < 3; i++)
            {
                float a = i * 2.3f + 0.6f;
                m.Blob(new Vector3(Mathf.Cos(a) * 0.055f - 0.015f, height + 0.075f, Mathf.Sin(a) * 0.055f), new Vector3(0.028f, 0.032f, 0.028f), Hex("9C4A5E"), Hex("C98494"), i, 0.1f, 1);
            }

            void Arm(float side, float y, float reach, float up, float thick) =>
                Ribbed(m, new[] { new Vector3(side * 0.1f, y), new Vector3(side * reach * 0.72f, y + 0.02f), new Vector3(side * reach * 0.97f, y + 0.1f), new Vector3(side * reach * 1.02f, y + 0.1f + up * 0.5f), new Vector3(side * reach, y + 0.1f + up) }, new[] { thick * 0.8f, thick * 0.95f, thick, thick, thick * 0.82f }, 7);
        }

        // XY 평면에서 휘는 길을 따라 골이 진 살을 붙인다. 끝은 둥글게 오므린다
        private static void Ribbed(LowPolyMesh m, Vector3[] path, float[] radii, int ribs)
        {
            Vector3 last = path[path.Length - 1], lead = (last - path[path.Length - 2]).normalized;
            float end = radii[radii.Length - 1];
            List<Vector3> points = path.Concat(new[] { last + lead * (end * 0.45f), last + lead * (end * 0.72f), last + lead * (end * 0.8f) }).ToList();
            List<float> wide = radii.Concat(new[] { end * 0.8f, end * 0.42f, end * 0.05f }).ToList();
            var rings = new List<Vector3[]>();
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 way = (points[Mathf.Min(i + 1, points.Count - 1)] - points[Mathf.Max(i - 1, 0)]).normalized, right = Vector3.Cross(way, Vector3.forward);
                var ring = new Vector3[ribs * 2];
                for (int k = 0; k < ring.Length; k++)
                {
                    float a = k * Mathf.PI / ribs, reach = wide[i] * (k % 2 == 0 ? 1.06f : 0.84f);
                    ring[k] = points[i] + (right * Mathf.Cos(a) + Vector3.forward * Mathf.Sin(a)) * reach;
                }

                rings.Add(ring);
            }

            m.Loft(rings, CactusSkin, false);
        }

        // ---------------------------------------------------------------- 작은 풀

        private static void Reed(LowPolyMesh m)
        {
            Grass(m, 41, "48613C", "93A05E", 0.7f);
            for (int i = 0; i < 4; i++)
            {
                float a = i * 2.1f;
                Vector3 at = new Vector3(Mathf.Cos(a) * 0.09f, 0f, Mathf.Sin(a) * 0.09f), head = at * (1.7f + i * 0.2f) + Vector3.up * (0.5f + i * 0.075f), way = (head - at).normalized;
                m.Tube(at, head, 0.009f, 0.007f, 4, Hex("6B7F4A"), Hex("8A9560"));
                m.Tube(head, head + way * 0.13f, 0.021f, 0.019f, 7, Hex("4F3B33"), Hex("6B4A2F"));
                m.Tube(head + way * 0.13f, head + way * 0.2f, 0.005f, 0f, 4, Hex("8A9560"), Hex("B7A184"));
            }
        }

        private static void Flowers(LowPolyMesh m, int seed, string petal, string heart)
        {
            var random = new System.Random(seed);
            Grass(m, seed, "4B6A36", "8A9A50", 0.22f);
            for (int i = 0; i < 9; i++)
            {
                float a = i * 2.4f + seed, away = Range(random, 0.05f, 0.3f), size = Range(random, 0.03f, 0.046f);
                Vector3 at = new Vector3(Mathf.Cos(a) * away, Range(random, 0.14f, 0.32f), Mathf.Sin(a) * away), up = new Vector3(Mathf.Cos(a) * 0.45f, 1f, Mathf.Sin(a) * 0.45f + Range(random, -0.3f, 0.1f)).normalized;
                Vector3 right = Vector3.Cross(up, Vector3.forward).normalized, forward = Vector3.Cross(right, up);
                m.Tube(new Vector3(at.x * 0.6f, 0f, at.z * 0.6f), at, 0.005f, 0.004f, 3, Hex("55713F"), Hex("6F8A4C"));
                Color color = Shade(Hex(petal), Range(random, 0.78f, 0.96f));
                for (int p = 0; p < 6; p++)
                {
                    float b = p * 1.047f + i;
                    Vector3 way = right * Mathf.Cos(b) + forward * Mathf.Sin(b), side = Vector3.Cross(up, way) * (size * 0.4f), tip = at + way * size + up * (size * Range(random, 0.05f, 0.35f)), root = at + way * (size * 0.12f);
                    m.Tri(root, tip - side, tip + side, Shade(color, 0.8f), color, color);
                    m.Tri(root, tip + side, tip - side, Shade(color, 0.65f), Shade(color, 0.8f), Shade(color, 0.8f));
                }

                m.Blob(at + up * 0.005f, Vector3.one * (size * 0.3f), Shade(Hex(heart), 0.7f), Shade(Hex(heart), 0.9f), i, 0f, 1);
            }
        }

        // 갓이 둥글게 덮인 갈색 버섯
        private static void Mushrooms(LowPolyMesh m, string cap, string stem)
        {
            Color c = Hex(cap), s = Hex(stem);
            for (int i = 0; i < 6; i++)
            {
                float a = i * 2.4f, size = 0.42f + (i * 3 % 5) * 0.12f;
                Vector3 at = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (0.07f + i * 0.045f), top = at + new Vector3(Mathf.Cos(a) * 0.03f, 0.2f * size, Mathf.Sin(a) * 0.03f), way = (top - at).normalized;
                m.Tube(at + Vector3.down * 0.03f, top, 0.034f * size, 0.026f * size, 5, Shade(s, 0.75f), s);
                m.Tube(top - way * (0.012f * size), top + way * (0.05f * size), 0.13f * size, 0.105f * size, 9, Shade(c, 0.6f), Shade(c, 0.85f));
                m.Tube(top + way * (0.05f * size), top + way * (0.09f * size), 0.105f * size, 0.035f * size, 9, Shade(c, 0.85f), Shade(c, 1.1f));
            }
        }
    }
}
