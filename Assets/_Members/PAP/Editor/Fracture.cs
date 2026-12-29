using System;
using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>
    /// 돌벽을 실제로 깨진 것처럼 나눈다. 한 점을 맞은 돌은 그 둘레가 잘게, 멀수록 크게 쪼개지므로
    /// 조각의 씨앗을 과녁처럼 둘러 뿌리고, 씨앗마다 가까운 땅을 나눠 가진다. 이웃한 조각은 같은 금을 톱니까지 똑같이 나눠 쓴다.
    /// 앞은 -z, 바닥은 y = 0.
    /// </summary>
    public class Fracture
    {
        private const float FirstRing = 0.34f;
        private const float RingGrowth = 1.34f;
        private const float LargestRing = 1.25f;
        // 금 한 변을 이 길이마다 꺾는다
        private const float JagStep = 0.17f;
        private const float JagSize = 0.055f;
        private const float WideGap = 0.034f;
        private const float ThinGap = 0.009f;
        private const float GapReach = 3.2f;
        private const float TopWear = 0.34f;
        private const float SmallestShard = 0.02f;

        public class Shard
        {
            public Vector2 Center;
            public float Radius;
            public List<Vector2> Outline;
        }

        public readonly List<Shard> Shards = new List<Shard>();
        private readonly float width, height, thickness;
        private readonly Vector2 impact;
        private readonly int seed;
        // 맞은 자리 위쪽이 이만큼 깨져 나가 움푹하다
        private readonly float bite;

        // 윗선이 닳은 정도. 바닥에 까는 판이면 0으로 반듯하게 한다
        private readonly float wear;

        public Fracture(float width, float height, float thickness, Vector2 impact, int seed, float bite = 0f, float wear = 1f)
        {
            (this.width, this.height, this.thickness, this.impact, this.seed, this.bite, this.wear) = (width, height, thickness, impact, seed, bite, wear);
            var random = new System.Random(seed);
            List<Vector2> seeds = Scatter(random);
            for (int i = 0; i < seeds.Count; i++)
            {
                List<Vector2> cell = Cell(seeds, i);
                if (cell.Count < 3) continue;
                // 가운데는 떨어져 나간 윗부분을 빼고 잡는다
                Vector2 middle = Vector2.zero;
                foreach (Vector2 p in cell) middle += new Vector2(p.x, Mathf.Min(p.y, Top(p.x))) / cell.Count;
                var shard = new Shard { Center = middle, Outline = Fray(cell, middle) };
                if (Area(shard.Outline) < SmallestShard) continue;
                foreach (Vector2 p in shard.Outline) shard.Radius = Mathf.Max(shard.Radius, Vector2.Distance(p, middle));
                Shards.Add(shard);
            }
        }

        // 맞은 점에서 고리를 넓혀 가며 씨앗을 뿌린다. 바깥 고리일수록 간격이 커진다
        private List<Vector2> Scatter(System.Random random)
        {
            var seeds = new List<Vector2> { impact };
            float reach = 0f, ring = FirstRing, limit = width + height;
            while (reach < limit)
            {
                reach += ring;
                int count = Mathf.Max(5, Mathf.RoundToInt(reach * Mathf.PI * 2f / (ring * 1.15f)));
                float turn = Range(random, 0f, 6.28f);
                for (int i = 0; i < count; i++)
                {
                    float angle = turn + (i + Range(random, -0.34f, 0.34f)) * Mathf.PI * 2f / count, distance = reach + Range(random, -0.36f, 0.36f) * ring;
                    Vector2 p = impact + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
                    if (Mathf.Abs(p.x) < width * 0.5f - 0.08f && p.y > 0.08f && p.y < height - 0.08f) seeds.Add(p);
                }

                ring = Mathf.Min(LargestRing, ring * RingGrowth);
            }

            return seeds;
        }

        // 네모난 벽에서 이웃 씨앗과의 한가운데 선 너머를 차례로 잘라 낸다
        private List<Vector2> Cell(List<Vector2> seeds, int index)
        {
            float half = width * 0.5f;
            var cell = new List<Vector2> { new Vector2(-half, 0f), new Vector2(-half, height), new Vector2(half, height), new Vector2(half, 0f) };
            Vector2 own = seeds[index];
            for (int k = 0; k < seeds.Count && cell.Count > 2; k++)
            {
                if (k == index) continue;
                Vector2 middle = (own + seeds[k]) * 0.5f, away = seeds[k] - own;
                var kept = new List<Vector2>();
                for (int i = 0; i < cell.Count; i++)
                {
                    Vector2 a = cell[i], b = cell[(i + 1) % cell.Count];
                    float da = Vector2.Dot(a - middle, away), db = Vector2.Dot(b - middle, away);
                    if (da <= 0f) kept.Add(a);
                    if (da < 0f != db < 0f && Mathf.Abs(da - db) > 1e-7f) kept.Add(Vector2.Lerp(a, b, da / (da - db)));
                }

                cell = kept;
            }

            return cell;
        }

        // 곧은 변을 톱니처럼 꺾고, 금이 벌어진 만큼 안으로 물린다
        private List<Vector2> Fray(List<Vector2> cell, Vector2 middle)
        {
            var outline = new List<Vector2>();
            for (int i = 0; i < cell.Count; i++)
            {
                Vector2 a = cell[i], b = cell[(i + 1) % cell.Count];
                float length = Vector2.Distance(a, b);
                if (length < 0.01f) continue;
                int steps = IsRim(a, b) && !IsTop(a, b) ? 1 : Mathf.Max(1, Mathf.RoundToInt(length / JagStep));
                Vector2 side = Vector2.Perpendicular((b - a) / length);
                // 어느 쪽 조각에서 그려도 같은 모양이 되도록 자리로만 흔들림을 정한다
                if (side.x < 0f || (Mathf.Abs(side.x) < 1e-4f && side.y < 0f)) side = -side;
                for (int k = 0; k < steps; k++)
                {
                    Vector2 p = Vector2.Lerp(a, b, k / (float)steps);
                    if (k > 0 && !IsRim(a, b)) p += side * ((Noise(p * 5.3f) - 0.5f) * 2f * Mathf.Min(JagSize, length * 0.16f));
                    p.y = Mathf.Min(p.y, Top(p.x));
                    float gap = Mathf.Lerp(WideGap, ThinGap, Vector2.Distance(p, impact) / GapReach) * Mathf.Lerp(0.5f, 1.5f, Noise(p * 1.7f + Vector2.one * 5f));
                    outline.Add(p + (middle - p).normalized * Mathf.Min(gap, Vector2.Distance(p, middle) * 0.3f));
                }
            }

            return outline;
        }

        // 닳고 깨진 윗선. 이보다 위는 이미 떨어져 나갔다
        private float Top(float x) =>
            height - wear * (TopWear * Noise(new Vector2(x * 1.1f, 3f)) + 0.08f * Noise(new Vector2(x * 3f, 9f))) - bite * Mathf.Exp(-Mathf.Pow((x - impact.x) / 1.25f, 2f)) * Mathf.Lerp(0.8f, 1.1f, Noise(new Vector2(x * 1.6f, 14f)));

        private bool IsWorn(Vector2 p) => p.y > Top(p.x) - 0.08f;

        private static float Area(List<Vector2> outline)
        {
            float sum = 0f;
            for (int i = 0; i < outline.Count; i++)
            {
                Vector2 a = outline[i], b = outline[(i + 1) % outline.Count];
                sum += a.x * b.y - a.y * b.x;
            }

            return Mathf.Abs(sum) * 0.5f;
        }

        private bool IsTop(Vector2 a, Vector2 b) => a.y > height - 0.01f && b.y > height - 0.01f;

        private bool IsRim(Vector2 a, Vector2 b) =>
            IsTop(a, b) || (a.y < 0.01f && b.y < 0.01f) || (Mathf.Abs(a.x) > width * 0.5f - 0.01f && Mathf.Abs(b.x) > width * 0.5f - 0.01f && a.x * b.x > 0f);

        private float Noise(Vector2 p) => Mathf.Clamp01(Mathf.PerlinNoise(p.x + seed * 3.7f + 50f, p.y + seed * 1.9f + 50f));

        /// <summary>조각 하나의 모양. 원점은 조각의 한가운데.</summary>
        public void Build(LowPolyMesh m, int index, Color stone, bool hasHairs = true)
        {
            Shard shard = Shards[index];
            var random = new System.Random(seed * 31 + index);
            List<Vector2> rim = shard.Outline;
            // 이끼와 먼지로 얼룩진 돌빛. 이웃한 조각은 원래 한 덩어리였으므로 자리에 따라 이어지게 물들인다
            float stain = 0.86f + 0.26f * Noise(shard.Center * 0.6f + Vector2.one * 20f) + Range(random, -0.03f, 0.03f);
            Color face = Shade(stone, stain), inside = Shade(stone, 0.30f), worn = Shade(stone, stain * 1.16f);
            float half = thickness * 0.5f;
            const float bevel = 0.028f;
            for (int s = -1; s <= 1; s += 2)
            {
                // 겉면은 살짝 울퉁불퉁하고, 금 쪽 모서리는 이가 빠져 있다
                Vector3 hub = new Vector3(0f, 0f, s * (half + Range(random, 0f, 0.03f)));
                for (int i = 0; i < rim.Count; i++)
                {
                    Vector2 a = rim[i] - shard.Center, b = rim[(i + 1) % rim.Count] - shard.Center;
                    Vector3 a1 = Lip(a, s), b1 = Lip(b, s), a2 = new Vector3(a.x, a.y, s * (half - bevel)), b2 = new Vector3(b.x, b.y, s * (half - bevel));
                    Face(m, hub, a1, b1, Vector3.forward * s, face);
                    Vector3 outward = new Vector3((a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f, s * 0.6f);
                    Face(m, a1, a2, b2, outward, worn);
                    Face(m, a1, b2, b1, outward, worn);
                }
            }

            for (int i = 0; i < rim.Count; i++)
            {
                Vector2 a = rim[i] - shard.Center, b = rim[(i + 1) % rim.Count] - shard.Center;
                bool isOutside = IsWorn(rim[i]) && IsWorn(rim[(i + 1) % rim.Count]) && a.y + b.y > 0f || Mathf.Abs(rim[i].x) > width * 0.5f - 0.06f;
                Vector3 outward = new Vector3(a.x + b.x, a.y + b.y, 0f), front = Vector3.back * (half - bevel);
                Face(m, (Vector3)a + front, (Vector3)b + front, (Vector3)b - front, outward, isOutside ? worn : inside);
                Face(m, (Vector3)a + front, (Vector3)b - front, (Vector3)a - front, outward, isOutside ? worn : inside);
            }

            // 큰 조각에는 아직 갈라지지 않은 잔금이 뻗어 있다
            if (!hasHairs || shard.Radius < 0.42f) return;
            int hairs = shard.Radius > 0.75f ? 3 : 2;
            for (int i = 0; i < hairs; i++)
            {
                Vector2 start = rim[random.Next(rim.Count)] - shard.Center;
                float z = -half - 0.031f;
                Hairline(m, new Vector3(start.x, start.y, z), Quaternion.identity, Mathf.Atan2(-start.y, -start.x) + Range(random, -0.5f, 0.5f), start.magnitude * Range(random, 0.7f, 1.2f), 0.017f, Shade(stone, 0.24f), random.Next());
            }

            Vector3 Lip(Vector2 p, int s)
            {
                float pull = Mathf.Max(0f, 1f - bevel * 0.9f / Mathf.Max(0.05f, p.magnitude));
                return new Vector3(p.x * pull, p.y * pull, s * half);
            }
        }

        private static void Face(LowPolyMesh m, Vector3 a, Vector3 b, Vector3 c, Vector3 outward, Color color)
        {
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward) >= 0f) m.Tri(a, b, c, color);
            else m.Tri(a, c, b, color);
        }

        /// <summary>
        /// 면 위를 기어가는 실금. 갈수록 가늘어지고, 꺾일 때마다 더러 곁가지를 친다.
        /// turn을 돌리지 않으면 xy면에 그리고 -z를 본다.
        /// </summary>
        public static void Hairline(LowPolyMesh m, Vector3 start, Quaternion turn, float heading, float length, float width, Color color, int seed, int depth = 0)
        {
            var random = new System.Random(seed);
            int steps = Mathf.Max(3, Mathf.RoundToInt(length / 0.13f));
            Vector2 at = Vector2.zero, side = new Vector2(-Mathf.Sin(heading), Mathf.Cos(heading)) * width;
            float course = heading;
            for (int i = 0; i < steps; i++)
            {
                heading = course + Range(random, -0.75f, 0.75f);
                course += Range(random, -0.14f, 0.14f);
                Vector2 way = new Vector2(Mathf.Cos(heading), Mathf.Sin(heading)), next = at + way * (length / steps * Range(random, 0.7f, 1.3f));
                Vector2 end = new Vector2(-way.y, way.x) * (width * (1f - (i + 1f) / steps) * Range(random, 0.7f, 1.3f));
                m.Quad(P(at - side), P(at + side), P(next + end), P(next - end), color);
                m.Quad(P(at - side), P(next - end), P(next + end), P(at + side), color);
                if (depth < 2 && random.NextDouble() < 0.3) Hairline(m, P(next), turn, heading + (random.Next(2) == 0 ? -1f : 1f) * Range(random, 0.5f, 1.1f), length * (1f - (i + 1f) / steps) * 0.7f + 0.08f, width * 0.6f, color, random.Next(), depth + 1);
                (at, side) = (next, end);
            }

            Vector3 P(Vector2 p) => start + turn * (Vector3)p;
        }
    }
}
