using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace PAP.EditorTools
{
    /// <summary>정점 색 로우폴리 메시를 쌓아 만드는 도구.</summary>
    public class LowPolyMesh
    {
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Vector3> normals = new List<Vector3>();
        private readonly List<Color> colors = new List<Color>();
        private readonly List<Vector2> uvs = new List<Vector2>();
        // 재질 번호와, 결을 입히는 좌표. 뜻은 PAPSurface 셰이더에 적혀 있다
        private readonly List<Vector4> surfaces = new List<Vector4>();
        private readonly List<int> triangles = new List<int>();

        private LowPolyMesh leaves;

        // 지금 만드는 모양의 재질과 결의 방향. 결이 없으면(zero) 세 방향에서 입힌다
        private Surface usual = Surface.Stone;
        private Vector3 grain;
        private Vector3 grainOrigin;
        private Vector2 grainShift;

        public void BeginGrain(Vector3 along, Vector3 origin, int seed)
        {
            grain = along;
            grainOrigin = origin;
            // 돌과 판자마다 무늬가 다르게 보이도록 사진의 다른 자리를 쓴다
            grainShift = new Vector2(seed * 0.377f % 7f, seed * 0.619f % 7f);
        }

        public void EndGrain() => grain = Vector3.zero;

        private Vector4 SurfaceAt(Vector3 position, Vector3 normal, Color color)
        {
            float id = (float)Surfaces.Of(color, usual);
            if (grain == Vector3.zero) return new Vector4(id, 0f, 0f, 0f);
            Vector3 offset = position - grainOrigin;
            // 잘린 단면에서는 결이 아니라 아무 가로 방향이나 쓴다
            bool isEnd = Mathf.Abs(Vector3.Dot(normal, grain)) > 0.8f;
            Vector3 along = isEnd ? Vector3.Cross(grain, Mathf.Abs(grain.y) > 0.9f ? Vector3.right : Vector3.up).normalized : grain;
            return new Vector4(id, 1f, Vector3.Dot(offset, Vector3.Cross(normal, along)) + grainShift.x, Vector3.Dot(offset, along) + grainShift.y);
        }

        /// <summary>바람에 흔들리는 잎 부분. 다른 재질로 그린다.</summary>
        public LowPolyMesh Leaves => leaves ??= new LowPolyMesh();
        public bool HasLeaves => leaves != null;

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color color);
            color.a = 0f; // 알파는 발광 세기
            return color;
        }

        public static Color Shade(Color color, float amount)
        {
            return new Color(color.r * amount, color.g * amount, color.b * amount, color.a);
        }

        public static Color Glow(Color color, float glow) => new Color(color.r, color.g, color.b, glow);

        public Mesh ToMesh(bool weld = false)
        {
            if (weld) Weld();
            var mesh = new Mesh { indexFormat = vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetColors(colors.ConvertAll(color => (Color32)color)); // 큰 지형 파일 용량을 줄인다
            if (uvs.Exists(uv => uv != Vector2.zero)) mesh.SetUVs(0, uvs);
            if (surfaces.Exists(surface => surface != Vector4.zero)) mesh.SetUVs(1, surfaces);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        // 똑같은 꼭짓점을 하나로 합쳐 파일 용량을 줄인다
        private void Weld()
        {
            var known = new Dictionary<(Vector3, Vector3, Color32), int>();
            int kept = 0;
            var moved = new int[vertices.Count];
            for (int i = 0; i < vertices.Count; i++)
            {
                var key = (vertices[i], normals[i], (Color32)colors[i]);
                if (!known.TryGetValue(key, out int index))
                {
                    index = kept++;
                    known.Add(key, index);
                    (vertices[index], normals[index], colors[index], uvs[index], surfaces[index]) = (vertices[i], normals[i], colors[i], uvs[i], surfaces[i]);
                }

                moved[i] = index;
            }

            int extra = vertices.Count - kept;
            vertices.RemoveRange(kept, extra);
            normals.RemoveRange(kept, extra);
            colors.RemoveRange(kept, extra);
            uvs.RemoveRange(kept, extra);
            surfaces.RemoveRange(kept, extra);
            for (int i = 0; i < triangles.Count; i++) triangles[i] = moved[triangles[i]];
        }

        /// <summary>따로 만든 모양을 옮기고 돌려서 덧붙인다.</summary>
        public void Append(LowPolyMesh other, Vector3 position, Quaternion rotation)
        {
            int first = vertices.Count;
            for (int i = 0; i < other.vertices.Count; i++) Vertex(position + rotation * other.vertices[i], rotation * other.normals[i], other.colors[i], other.uvs[i], other.surfaces[i]);
            foreach (int index in other.triangles) triangles.Add(first + index);
        }

        // 면 하나. 법선은 면 방향 그대로라 각진 느낌이 난다.
        public void Tri(Vector3 a, Vector3 b, Vector3 c, Color color) => Tri(a, b, c, color, color, color);

        public void Tri(Vector3 a, Vector3 b, Vector3 c, Color ca, Color cb, Color cc)
        {
            // 아주 작은 면은 외적이 너무 작아 normalized가 0을 준다. 법선이 0이면 화면에 깨진 픽셀이 생기므로 먼저 키워서 구한다
            Vector3 normal = Vector3.Cross((b - a) * 1000f, (c - a) * 1000f).normalized;
            if (normal == Vector3.zero) return;
            // 재질은 면마다 하나여야 하므로 첫 꼭짓점의 색으로 정한다
            Vertex(a, normal, ca, Vector2.zero, SurfaceAt(a, normal, ca));
            Vertex(b, normal, cb, Vector2.zero, SurfaceAt(b, normal, ca));
            Vertex(c, normal, cc, Vector2.zero, SurfaceAt(c, normal, ca));
            AddLastTriangle();
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color color)
        {
            Tri(a, b, c, color);
            Tri(a, c, d, color);
        }

        public void SmoothTri(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc, Color ca, Color cb, Color cc)
        {
            Vector3 facing = (na + nb + nc).normalized;
            Vertex(a, na, ca, Vector2.zero, SurfaceAt(a, facing, ca));
            Vertex(b, nb, cb, Vector2.zero, SurfaceAt(b, facing, ca));
            Vertex(c, nc, cc, Vector2.zero, SurfaceAt(c, facing, ca));
            AddLastTriangle();
        }

        /// <summary>지형의 면. cover는 (흙길, 모래)의 양.</summary>
        public void GroundTri(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc, Color ca, Color cb, Color cc, float greenA, float greenB, float greenC, Vector2 coverA, Vector2 coverB, Vector2 coverC)
        {
            Vertex(a, na, ca, new Vector2(greenA, 0f), coverA);
            Vertex(b, nb, cb, new Vector2(greenB, 0f), coverB);
            Vertex(c, nc, cc, new Vector2(greenC, 0f), coverC);
            AddLastTriangle();
        }

        public void SmoothTri(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc, Color ca, Color cb, Color cc, Vector2 ua, Vector2 ub, Vector2 uc)
        {
            Vertex(a, na, ca, ua);
            Vertex(b, nb, cb, ub);
            Vertex(c, nc, cc, uc);
            AddLastTriangle();
        }

        /// <summary>물길을 따라가는 띠. UV.x = 폭(-1~1), UV.y = 흐른 거리. 물결이 출렁이도록 폭도 잘게 나눈다.</summary>
        public void Ribbon(IReadOnlyList<Vector3> points, IReadOnlyList<float> halfWidths)
        {
            const int cells = 8;
            float length = 0f;
            Vector3 left = default, right = default, normal = default;
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 way = points[Mathf.Min(i + 1, points.Count - 1)] - points[Mathf.Max(i - 1, 0)];
                Vector3 side = Vector3.Cross(Vector3.up, new Vector3(way.x, 0f, way.z).normalized);
                Vector3 l = points[i] - side * halfWidths[i], r = points[i] + side * halfWidths[i], n = Vector3.Cross(way, side).normalized;
                float next = i == 0 ? 0f : length + Vector3.Distance(points[i - 1], points[i]);
                if (i > 0)
                {
                    var white = Color.white;
                    for (int c = 0; c < cells; c++)
                    {
                        float s = c / (float)cells, t = (c + 1f) / cells, us = s * 2f - 1f, ut = t * 2f - 1f;
                        Vector3 oldS = Vector3.Lerp(left, right, s), oldT = Vector3.Lerp(left, right, t), newS = Vector3.Lerp(l, r, s), newT = Vector3.Lerp(l, r, t);
                        SmoothTri(oldS, newS, newT, normal, n, n, white, white, white, new Vector2(us, length), new Vector2(us, next), new Vector2(ut, next));
                        SmoothTri(oldS, newT, oldT, normal, n, normal, white, white, white, new Vector2(us, length), new Vector2(ut, next), new Vector2(ut, length));
                    }
                }

                (left, right, normal, length) = (l, r, n, next);
            }
        }

        /// <summary>잎 한 장. 면은 제멋대로 향해도 법선은 덩어리 모양을 따라가서 부드럽게 보인다.</summary>
        public void Leaf(Vector3 at, Vector3 along, Vector3 across, Vector3 normal, Color root, Color tip)
        {
            // 잎 여러 장이 달린 잔가지 그림을 붙일 네모. UV에 2를 더해 풀잎과 구별한다
            along *= SprigScale;
            across *= SprigScale * 1.5f;
            Vector3 a = at - along - across, b = at - along + across, c = at + along + across, d = at + along - across;
            SmoothTri(a, c, b, normal, normal, normal, root, tip, root, new Vector2(2f, 2f), new Vector2(3f, 3f), new Vector2(3f, 2f));
            SmoothTri(a, d, c, normal, normal, normal, root, tip, tip, new Vector2(2f, 2f), new Vector2(2f, 3f), new Vector2(3f, 3f));
        }

        private const float SprigScale = 1.35f;

        /// <summary>잎 수백 장으로 채운 덩어리.</summary>
        public void LeafCluster(Vector3 center, Vector3 radius, Color dark, Color light, int count, float size, int seed, float sway)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < count; i++)
            {
                float y = 1f - 2f * (i + 0.5f) / count, ring = Mathf.Sqrt(1f - y * y), angle = i * 2.39996f;
                var dir = new Vector3(Mathf.Cos(angle) * ring, y, Mathf.Sin(angle) * ring);
                float lump = 1f + 0.28f * (Mathf.PerlinNoise(dir.x * 2.1f + seed * 1.7f + 30f, dir.z * 2.1f + dir.y * 1.6f + 30f) - 0.5f) * 2f;
                Vector3 at = center + Vector3.Scale(dir, radius) * (lump * Range(random, 0.8f, 1.03f));
                Vector3 normal = (dir + Vector3.up * 0.35f + Jitter(random) * 0.35f).normalized;
                Vector3 along = (Jitter(random) + Vector3.down * 0.35f).normalized;
                along = (along - normal * (Vector3.Dot(along, normal) * 0.55f)).normalized;
                Vector3 across = Vector3.Cross(normal, along).normalized;
                float scale = size * Range(random, 0.7f, 1.25f);
                float tone = Mathf.Clamp01(dir.y * 0.5f + 0.5f + (lump - 1f) * 1.3f + Range(random, -0.22f, 0.22f));
                Color color = Color.Lerp(dark, light, tone);
                color.a = sway;
                leaves ??= new LowPolyMesh();
                leaves.Leaf(at, along * scale, across * (scale * 0.55f), normal, Shade(color, 0.82f), color);
            }
        }

        /// <summary>잎 뭉텅이의 어두운 속. 잎이 질 때 함께 사라지도록 잎 메시에 넣고, UV를 음수로 두어 잎과 구별한다.</summary>
        public void LeafCore(Vector3 center, Vector3 radius, Color dark, Color light, int seed, float sway)
        {
            leaves ??= new LowPolyMesh();
            int first = leaves.uvs.Count;
            dark.a = light.a = sway;
            leaves.Blob(center, radius, dark, light, seed, 0.2f, 2);
            for (int i = first; i < leaves.uvs.Count; i++) leaves.uvs[i] = new Vector2(-2f, 0f);
        }

        private static Vector3 Jitter(System.Random random) =>
            new Vector3(Range(random, -1f, 1f), Range(random, -1f, 1f), Range(random, -1f, 1f));

        /// <summary>한 면짜리 풀잎. 바람에 흔들리는 재질용.</summary>
        public void GrassBlade(Vector3 root, Vector3 tip, Vector3 side, Color dark, Color light)
        {
            dark.a = 0f;
            light.a = 1f;
            Vector3 normal = Vector3.up;
            SmoothTri(root - side, tip, root + side, normal, normal, normal, dark, light, dark);
        }
        public void FlowQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud)
        {
            Vertex(a, Vector3.up, Color.white, ua);
            Vertex(b, Vector3.up, Color.white, ub);
            Vertex(c, Vector3.up, Color.white, uc);
            AddLastTriangle();
            Vertex(a, Vector3.up, Color.white, ua);
            Vertex(c, Vector3.up, Color.white, uc);
            Vertex(d, Vector3.up, Color.white, ud);
            AddLastTriangle();
        }

        private void Vertex(Vector3 position, Vector3 normal, Color color, Vector2 uv, Vector4 surface = default)
        {
            surfaces.Add(surface);
            vertices.Add(position);
            normals.Add(normal);
            colors.Add(color);
            uvs.Add(uv);
        }

        private void AddLastTriangle()
        {
            int count = vertices.Count;
            triangles.Add(count - 3);
            triangles.Add(count - 2);
            triangles.Add(count - 1);
        }

        /// <summary>구를 여러 평면으로 깎아 만든 바위.</summary>
        public void Rock(Vector3 center, Vector3 radius, Color color, int seed, int cuts = 15, float yaw = 0f, int detail = 3)
        {
            var random = new System.Random(seed);
            var planes = new Vector3[cuts];
            var offsets = new float[cuts];
            var shades = new float[cuts];
            usual = Surface.Rock;
            for (int i = 0; i < cuts; i++)
            {
                // 고르게 퍼진 방향에 흔들림을 준다
                float y = 1f - 2f * (i + 0.5f) / cuts;
                float ring = Mathf.Sqrt(1f - y * y);
                float angle = i * 2.39996f + Range(random, -0.35f, 0.35f);
                planes[i] = new Vector3(Mathf.Cos(angle) * ring, y + Range(random, -0.18f, 0.18f), Mathf.Sin(angle) * ring).normalized;
                offsets[i] = Range(random, 0.74f, 0.92f);
                shades[i] = Range(random, 0.9f, 1.1f);
            }

            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            foreach (Vector3[] face in Icosphere(detail))
            {
                var points = new Vector3[3];
                var plane = new int[3];
                for (int i = 0; i < 3; i++)
                {
                    float distance = 1f;
                    plane[i] = -1;
                    for (int p = 0; p < cuts; p++)
                    {
                        float dot = Vector3.Dot(face[i], planes[p]);
                        if (dot <= 0.01f || offsets[p] / dot >= distance) continue;
                        distance = offsets[p] / dot;
                        plane[i] = p;
                    }

                    points[i] = center + rotation * Vector3.Scale(face[i] * distance, radius);
                }

                bool isFlat = plane[0] == plane[1] && plane[1] == plane[2];
                float shade = isFlat && plane[0] >= 0 ? shades[plane[0]] : 1.12f; // 모서리는 밝게
                float height = ((points[0].y + points[1].y + points[2].y) / 3f - center.y) / radius.y;
                shade *= Mathf.Lerp(0.72f, 1.08f, height * 0.5f + 0.5f);
                Tri(points[0], points[1], points[2], Shade(color, shade));
            }

            usual = Surface.Stone;
        }

        /// <summary>나뭇잎 뭉치. 부드러운 법선에 아래는 어둡고 위는 밝다.</summary>
        public void Blob(Vector3 center, Vector3 radius, Color dark, Color light, int seed, float bump = 0.13f, int detail = 2, Surface unknown = Surface.Plain)
        {
            // 여러 색이 섞이는 덩어리는 어두운 쪽 색으로 재질을 정한다
            usual = Surfaces.Of(dark, unknown);
            foreach (Vector3[] face in Icosphere(detail))
            {
                var p = new Vector3[3];
                var n = new Vector3[3];
                var c = new Color[3];
                for (int i = 0; i < 3; i++)
                {
                    Vector3 dir = face[i];
                    float noise = Mathf.PerlinNoise(dir.x * 2.3f + seed * 3.17f + 50f, dir.y * 2.3f + dir.z * 1.9f + seed * 1.31f + 50f) - 0.5f;
                    p[i] = center + Vector3.Scale(dir, radius) * (1f + noise * 2f * bump);
                    n[i] = new Vector3(dir.x / radius.x, dir.y / radius.y, dir.z / radius.z).normalized;
                    c[i] = Color.Lerp(dark, light, Mathf.Clamp01(dir.y * 0.55f + 0.5f + noise * 0.9f));
                }

                SmoothTri(p[0], p[1], p[2], n[0], n[1], n[2], c[0], c[1], c[2]);
            }

            usual = Surface.Stone;
        }

        /// <summary>양끝 굵기가 다른 기둥. 끝 굵기가 0이면 뿔이 된다.</summary>
        public void Tube(Vector3 from, Vector3 to, float radiusFrom, float radiusTo, int sides, Color colorFrom, Color colorTo, float twist = 0f)
        {
            Vector3 axis = (to - from).normalized;
            Vector3 right = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            Vector3 forward = Vector3.Cross(right, axis);
            // 이웃한 면끼리 무늬가 이어지도록 둘레를 따라 한 변씩 밀어 입힌다
            float side = 2f * Mathf.Max(radiusFrom, radiusTo) * Mathf.Sin(Mathf.PI / sides), start = Mathf.Abs(from.x * 1.7f + from.z * 2.9f);
            BeginGrain(axis, from, sides);
            for (int i = 0; i < sides; i++)
            {
                grainShift = new Vector2(start + i * side, start);
                Vector3 d0 = Direction(i, 0f), d1 = Direction(i + 1, 0f);
                Vector3 e0 = Direction(i, twist), e1 = Direction(i + 1, twist);
                Vector3 a = from + d0 * radiusFrom, b = from + d1 * radiusFrom;
                Vector3 c = to + e1 * radiusTo, d = to + e0 * radiusTo;
                // 가는 봉과 줄기는 둥글게, 육각기둥과 넓은 판은 각지게
                bool isRound = sides != 6 && Mathf.Max(radiusFrom, radiusTo) < 0.9f;
                float shade = isRound ? 1f : 0.95f + 0.1f * (i % 2);
                OutwardTri(a, b, c, from, axis, Shade(colorFrom, shade), Shade(colorFrom, shade), Shade(colorTo, shade), isRound);
                if (radiusTo > 0.001f)
                {
                    OutwardTri(a, c, d, from, axis, Shade(colorFrom, shade), Shade(colorTo, shade), Shade(colorTo, shade), isRound);
                    CapTri(to, d, c, axis, colorTo);
                }

                if (radiusFrom > 0.001f) CapTri(from, a, b, -axis, colorFrom);
            }

            EndGrain();

            Vector3 Direction(int i, float offset)
            {
                float angle = i * Mathf.PI * 2f / sides + offset;
                return right * Mathf.Cos(angle) + forward * Mathf.Sin(angle);
            }
        }

        private void OutwardTri(Vector3 a, Vector3 b, Vector3 c, Vector3 origin, Vector3 axis, Color ca, Color cb, Color cc, bool isRound)
        {
            Vector3 middle = (a + b + c) / 3f - origin;
            Vector3 outward = middle - axis * Vector3.Dot(middle, axis);
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward) < 0f) (b, c, cb, cc) = (c, b, cc, cb);
            if (isRound && Vector3.Cross((b - a) * 1000f, (c - a) * 1000f).sqrMagnitude > 1e-6f) SmoothTri(a, b, c, Out(a), Out(b), Out(c), ca, cb, cc);
            else Tri(a, b, c, ca, cb, cc);

            // 축 위의 점(뿔의 끝)은 면의 방향을 쓴다
            Vector3 Out(Vector3 p)
            {
                Vector3 offset = p - origin;
                offset -= axis * Vector3.Dot(offset, axis);
                return (offset.sqrMagnitude > 1e-8f ? offset : outward).normalized;
            }
        }

        private void CapTri(Vector3 a, Vector3 b, Vector3 c, Vector3 facing, Color color)
        {
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), facing) >= 0f) Tri(a, b, c, color);
            else Tri(a, c, b, color);
        }

        /// <summary>모서리를 깎고 살짝 비뚤게 만든 돌판·널빤지.</summary>
        public void Slab(Vector3 center, Vector3 size, float yaw, Color color, int seed, float bevel = 0.05f, float jitter = 0.03f, Quaternion? tilt = null)
        {
            var random = new System.Random(seed);
            Quaternion rotation = (tilt ?? Quaternion.identity) * Quaternion.Euler(0f, yaw, 0f);
            float hx = size.x * 0.5f, hz = size.z * 0.5f;
            float cut = Mathf.Min(hx, hz) * 0.22f;
            Vector2[] outline =
            {
                new Vector2(-hx + cut, -hz), new Vector2(-hx, -hz + cut), new Vector2(-hx, hz - cut), new Vector2(-hx + cut, hz),
                new Vector2(hx - cut, hz), new Vector2(hx, hz - cut), new Vector2(hx, -hz + cut), new Vector2(hx - cut, -hz)
            };
            for (int i = 0; i < outline.Length; i++)
                outline[i] += new Vector2(Range(random, -jitter, jitter), Range(random, -jitter, jitter));

            float shade = Range(random, 0.93f, 1.07f);
            Color topColor = Shade(color, shade);
            Color edgeColor = Shade(color, shade * 1.1f);
            Color sideColor = Shade(color, shade * 0.72f);
            float top = size.y * 0.5f;
            Vector3 middle = Point(Vector2.zero, top);
            // 결은 가장 긴 쪽을 따라간다
            Vector3 longest = size.x >= size.y && size.x >= size.z ? Vector3.right : size.y >= size.z ? Vector3.up : Vector3.forward;
            BeginGrain(rotation * longest, center, Mathf.Abs(seed % 997));
            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 a = outline[i], b = outline[(i + 1) % outline.Length];
                Vector2 ia = a - a.normalized * bevel, ib = b - b.normalized * bevel;
                Tri(middle, Point(ia, top), Point(ib, top), topColor);
                Quad(Point(a, top - bevel), Point(b, top - bevel), Point(ib, top), Point(ia, top), edgeColor);
                Quad(Point(a, -top), Point(b, -top), Point(b, top - bevel), Point(a, top - bevel), sideColor);
                // 기울여 세운 돌은 밑면도 보인다. 비워 두면 속이 뚫려 보인다
                if (tilt != null) Tri(Point(Vector2.zero, -top), Point(b, -top), Point(a, -top), sideColor);
            }

            EndGrain();

            Vector3 Point(Vector2 p, float y) => center + rotation * new Vector3(p.x, y, p.y);
        }

        /// <summary>풀잎·선인장 가시처럼 양면으로 보이는 뾰족한 잎.</summary>
        public void Blade(Vector3 root, Vector3 tip, Vector3 side, Color dark, Color light)
        {
            Vector3 middle = Vector3.Lerp(root, tip, 0.45f);
            Tri(root - side * 0.6f, middle, tip, dark, Color.Lerp(dark, light, 0.5f), light);
            Tri(root + side * 0.6f, tip, middle, dark, light, Color.Lerp(dark, light, 0.5f));
            Tri(root - side * 0.6f, tip, middle, dark, light, Color.Lerp(dark, light, 0.5f));
            Tri(root + side * 0.6f, middle, tip, dark, Color.Lerp(dark, light, 0.5f), light);
        }

        public static float Range(System.Random random, float min, float max) => min + (float)random.NextDouble() * (max - min);

        private static readonly Dictionary<int, List<Vector3[]>> SphereCache = new Dictionary<int, List<Vector3[]>>();

        private static List<Vector3[]> Icosphere(int detail)
        {
            if (SphereCache.TryGetValue(detail, out List<Vector3[]> cached)) return cached;
            float t = (1f + Mathf.Sqrt(5f)) / 2f;
            Vector3[] v =
            {
                new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
                new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
                new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1)
            };
            int[] f =
            {
                0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
                3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1
            };
            var faces = new List<Vector3[]>();
            for (int i = 0; i < f.Length; i += 3)
                faces.Add(Outward(v[f[i]].normalized, v[f[i + 1]].normalized, v[f[i + 2]].normalized));

            for (int d = 1; d < detail; d++)
            {
                var next = new List<Vector3[]>();
                foreach (Vector3[] face in faces)
                {
                    Vector3 ab = (face[0] + face[1]).normalized, bc = (face[1] + face[2]).normalized, ca = (face[2] + face[0]).normalized;
                    next.Add(new[] { face[0], ab, ca });
                    next.Add(new[] { ab, face[1], bc });
                    next.Add(new[] { ca, bc, face[2] });
                    next.Add(new[] { ab, bc, ca });
                }

                faces = next;
            }

            SphereCache[detail] = faces;
            return faces;
        }

        private static Vector3[] Outward(Vector3 a, Vector3 b, Vector3 c)
        {
            return Vector3.Dot(Vector3.Cross(b - a, c - a), a + b + c) >= 0f ? new[] { a, b, c } : new[] { a, c, b };
        }
    }
}
