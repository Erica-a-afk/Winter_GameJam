using System;
using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>둥근 면은 매끈하고 모서리는 또렷한 모양들. 가까이에서 보이는 쇠붙이, 목재, 밧줄, 항아리에 쓴다.</summary>
    public static class Shapes
    {
        private const float CreaseAngle = 38f;

        /// <summary>단면을 차례로 이어 겉면을 만든다. 단면마다 점의 수가 같아야 한다. 꺾임이 작은 곳만 매끈하게 잇는다.</summary>
        public static void Loft(this LowPolyMesh m, IReadOnlyList<Vector3[]> rings, Color color, bool hasStartCap = true, bool hasEndCap = true)
        {
            int sides = rings[0].Length;
            var triangles = new List<(Vector3 A, Vector3 B, Vector3 C)>();
            for (int r = 0; r < rings.Count - 1; r++)
            {
                for (int i = 0; i < sides; i++)
                {
                    Vector3 a = rings[r][i], b = rings[r][(i + 1) % sides], c = rings[r + 1][(i + 1) % sides], d = rings[r + 1][i];
                    triangles.Add((a, b, c));
                    triangles.Add((a, c, d));
                }
            }

            if (hasStartCap) Cap(rings[0], true);
            if (hasEndCap) Cap(rings[rings.Count - 1], false);

            // 안팎이 뒤집혔으면 부피가 음수다
            float volume = 0f;
            foreach ((Vector3 a, Vector3 b, Vector3 c) in triangles) volume += Vector3.Dot(a - rings[0][0], Vector3.Cross(b - rings[0][0], c - rings[0][0]));
            var normals = new Vector3[triangles.Count];
            var around = new Dictionary<Vector3Int, List<int>>();
            for (int i = 0; i < triangles.Count; i++)
            {
                (Vector3 a, Vector3 b, Vector3 c) = triangles[i];
                if (volume < 0f) triangles[i] = (a, b, c) = (a, c, b);
                normals[i] = Vector3.Cross((b - a) * 1000f, (c - a) * 1000f);
                foreach (Vector3 p in new[] { a, b, c })
                {
                    if (!around.TryGetValue(Key(p), out List<int> faces)) around.Add(Key(p), faces = new List<int>());
                    faces.Add(i);
                }
            }

            float crease = Mathf.Cos(CreaseAngle * Mathf.Deg2Rad);
            for (int i = 0; i < triangles.Count; i++)
            {
                Vector3 own = normals[i].normalized;
                if (own == Vector3.zero) continue;
                (Vector3 a, Vector3 b, Vector3 c) = triangles[i];
                m.SmoothTri(a, b, c, At(a), At(b), At(c), color, color, color);

                Vector3 At(Vector3 p)
                {
                    Vector3 sum = Vector3.zero;
                    foreach (int face in around[Key(p)])
                        if (Vector3.Dot(normals[face].normalized, own) > crease) sum += normals[face];
                    return sum.normalized;
                }
            }

            void Cap(Vector3[] ring, bool isStart)
            {
                Vector3 middle = Vector3.zero;
                foreach (Vector3 p in ring) middle += p / sides;
                for (int i = 0; i < sides; i++)
                {
                    Vector3 a = ring[i], b = ring[(i + 1) % sides];
                    triangles.Add(isStart ? (middle, b, a) : (middle, a, b));
                }
            }

            static Vector3Int Key(Vector3 p) => Vector3Int.RoundToInt(p * 2000f);
        }

        /// <summary>물레로 돌려 깎은 모양. profile의 x는 반지름, y는 축을 따라간 거리.</summary>
        public static void Turned(this LowPolyMesh m, Vector3 origin, Vector3 axis, Color color, int sides, params Vector2[] profile)
        {
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, axis);
            var rings = new List<Vector3[]>();
            foreach (Vector2 p in profile)
            {
                var ring = new Vector3[sides];
                for (int i = 0; i < sides; i++)
                {
                    float angle = i * Mathf.PI * 2f / sides, radius = Mathf.Max(0.0006f, p.x);
                    ring[i] = origin + turn * new Vector3(Mathf.Cos(angle) * radius, p.y, Mathf.Sin(angle) * radius);
                }

                rings.Add(ring);
            }

            m.Loft(rings, color);
        }

        /// <summary>휘어진 봉. 손잡이, 쇠다리, 갈고리, 뿌리에 쓴다.</summary>
        public static void Bar(this LowPolyMesh m, IReadOnlyList<Vector3> line, Func<float, float> radius, Color color, int sides = 8)
        {
            var rings = new List<Vector3[]>();
            Vector3 side = Vector3.zero;
            for (int i = 0; i < line.Count; i++)
            {
                Vector3 way = (line[Mathf.Min(i + 1, line.Count - 1)] - line[Mathf.Max(i - 1, 0)]).normalized;
                // 앞 단면의 옆 방향을 이어받아 봉이 꼬이지 않게 한다
                side = i == 0 ? Vector3.Cross(way, Mathf.Abs(way.y) > 0.9f ? Vector3.right : Vector3.up).normalized : (side - way * Vector3.Dot(side, way)).normalized;
                Vector3 up = Vector3.Cross(way, side);
                var ring = new Vector3[sides];
                float r = radius(i / (line.Count - 1f));
                for (int k = 0; k < sides; k++)
                {
                    float angle = k * Mathf.PI * 2f / sides;
                    ring[k] = line[i] + (side * Mathf.Cos(angle) + up * Mathf.Sin(angle)) * r;
                }

                rings.Add(ring);
            }

            m.Loft(rings, color);
        }

        /// <summary>모서리를 둥글린 네모 단면. right와 up은 반폭을 곱한 방향.</summary>
        public static Vector3[] Rounded(Vector3 center, Vector3 right, Vector3 up, float corner)
        {
            var points = new List<Vector3>();
            float width = right.magnitude, height = up.magnitude;
            corner = Mathf.Min(corner, Mathf.Min(width, height) * 0.95f);
            Vector3 x = right / width, y = up / height;
            for (int q = 0; q < 4; q++)
            {
                float sx = q == 0 || q == 3 ? 1f : -1f, sy = q < 2 ? 1f : -1f;
                for (int k = 0; k <= 2; k++)
                {
                    float angle = (q * 90f + k * 45f) * Mathf.Deg2Rad;
                    points.Add(center + x * (sx * (width - corner) + Mathf.Cos(angle) * corner) + y * (sy * (height - corner) + Mathf.Sin(angle) * corner));
                }
            }

            return points.ToArray();
        }

        /// <summary>도끼로 다듬은 각목. 결이 길이를 따라가고, 마구리는 톱으로 잘려 밝다.</summary>
        public static void Timber(this LowPolyMesh m, Vector3 from, Vector3 to, float width, float height, Color color, int seed)
        {
            var random = new System.Random(seed);
            Vector3 way = (to - from).normalized, right = Vector3.Cross(Mathf.Abs(way.y) > 0.9f ? Vector3.forward : Vector3.up, way).normalized, up = Vector3.Cross(way, right);
            int parts = Mathf.Max(2, Mathf.RoundToInt(Vector3.Distance(from, to) / 0.55f));
            var rings = new List<Vector3[]>();
            for (int i = 0; i <= parts; i++)
            {
                // 곧은 듯해도 손으로 깎아 조금씩 다르다
                float swell = i == 0 || i == parts ? 0.965f : Range(random, 0.97f, 1.03f);
                Vector3 at = Vector3.Lerp(from, to, i / (float)parts) + right * Range(random, -0.008f, 0.008f) + up * Range(random, -0.008f, 0.008f);
                rings.Add(Rounded(at, right * (width * 0.5f * swell), up * (height * 0.5f * swell), Mathf.Min(width, height) * 0.13f));
            }

            m.BeginGrain(way, from, seed * 13 + 5);
            m.Loft(rings, color, false, false);
            m.EndGrain();
            Color cut = Shade(color, 1.35f);
            m.Loft(new[] { rings[0], Array.ConvertAll(rings[0], p => p - way * 0.006f) }, cut);
            m.Loft(new[] { rings[parts], Array.ConvertAll(rings[parts], p => p + way * 0.006f) }, cut);
        }

        /// <summary>세 가닥을 꼬아 만든 밧줄.</summary>
        public static void Rope(this LowPolyMesh m, Vector3 from, Vector3 to, float radius, Color color)
        {
            float length = Vector3.Distance(from, to), pitch = radius * 9f;
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, to - from);
            int steps = Mathf.Max(4, Mathf.CeilToInt(length / pitch * 8f));
            for (int strand = 0; strand < 3; strand++)
            {
                var line = new Vector3[steps + 1];
                for (int i = 0; i <= steps; i++)
                {
                    float y = length * i / steps, angle = y / pitch * Mathf.PI * 2f + strand * Mathf.PI * 2f / 3f;
                    line[i] = from + turn * new Vector3(Mathf.Cos(angle) * radius * 0.5f, y, Mathf.Sin(angle) * radius * 0.5f);
                }

                m.Bar(line, _ => radius * 0.56f, Shade(color, 0.9f + strand * 0.08f), 5);
            }
        }

        /// <summary>둥근 봉에 여러 번 감아 묶은 밧줄.</summary>
        public static void Coil(this LowPolyMesh m, Vector3 center, Vector3 axis, float around, float radius, int turns, Color color)
        {
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, axis);
            int steps = turns * 14;
            var line = new Vector3[steps + 1];
            for (int i = 0; i <= steps; i++)
            {
                float angle = i / 14f * Mathf.PI * 2f, reach = around + radius * (0.8f + 0.12f * Mathf.Sin(i * 1.7f));
                line[i] = center + turn * new Vector3(Mathf.Cos(angle) * reach, (i / (float)steps - 0.5f) * turns * radius * 1.95f, Mathf.Sin(angle) * reach);
            }

            m.Bar(line, _ => radius, color, 6);
        }

        /// <summary>둥근 머리 못. axis는 박힌 면의 바깥쪽.</summary>
        public static void Rivet(this LowPolyMesh m, Vector3 at, Vector3 axis, float radius, Color color) =>
            m.Turned(at, axis, color, 8, new Vector2(radius, -radius * 0.3f), new Vector2(radius, radius * 0.12f), new Vector2(radius * 0.72f, radius * 0.5f), new Vector2(0f, radius * 0.66f));

        /// <summary>각목을 감싼 쇠띠와 못. half는 각목의 반폭.</summary>
        public static void Strap(this LowPolyMesh m, Vector3 center, Vector3 way, Vector3 right, Vector2 half, float width, Color color)
        {
            Vector3 up = Vector3.Cross(way, right).normalized;
            const float thick = 0.018f;
            Vector3[] Ring(float offset, float grow) => Rounded(center + way * offset, right * (half.x + grow), up * (half.y + grow), 0.03f);
            m.Loft(new[] { Ring(-width * 0.5f, 0f), Ring(-width * 0.5f, thick), Ring(width * 0.5f, thick), Ring(width * 0.5f, 0f) }, color, false, false);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Rivet(center + right * (s * (half.x + thick)), right * s, 0.032f, Shade(color, 1.3f));
                m.Rivet(center + up * (s * (half.y + thick)), up * s, 0.032f, Shade(color, 1.3f));
            }
        }

        /// <summary>홈이 파인 나무 도르래와 그것을 매단 쇠틀. 축은 z방향이고 center는 바퀴의 한가운데.</summary>
        public static void Pulley(this LowPolyMesh m, Vector3 center, float radius, float hang, Color wood, Color iron)
        {
            m.Turned(center, Vector3.forward, wood, 26, new Vector2(0f, -0.055f), new Vector2(radius * 0.96f, -0.055f), new Vector2(radius, -0.045f), new Vector2(radius * 0.97f, -0.032f), new Vector2(radius * 0.74f, 0f), new Vector2(radius * 0.97f, 0.032f), new Vector2(radius, 0.045f), new Vector2(radius * 0.96f, 0.055f), new Vector2(0f, 0.055f));
            m.Turned(center, Vector3.forward, iron, 12, new Vector2(0f, -0.125f), new Vector2(0.032f, -0.12f), new Vector2(0.032f, 0.12f), new Vector2(0f, 0.125f));
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 plate = center + Vector3.forward * (s * 0.085f);
                m.Turned(plate, Vector3.forward * s, iron, 14, new Vector2(0f, -0.012f), new Vector2(0.085f, -0.012f), new Vector2(0.08f, 0.014f), new Vector2(0f, 0.014f));
                m.Loft(new[] { Rounded(plate, Vector3.right * 0.06f, Vector3.forward * 0.013f, 0.008f), Rounded(plate + Vector3.up * hang, Vector3.right * 0.045f, Vector3.forward * 0.013f, 0.008f) }, iron);
                m.Rivet(plate + Vector3.forward * (s * 0.014f), Vector3.forward * s, 0.034f, Shade(iron, 1.35f));
            }

            m.Loft(new[] { Rounded(center + new Vector3(0f, hang, -0.11f), Vector3.right * 0.07f, Vector3.up * 0.022f, 0.01f), Rounded(center + new Vector3(0f, hang, 0.11f), Vector3.right * 0.07f, Vector3.up * 0.022f, 0.01f) }, iron);
        }
    }
}
