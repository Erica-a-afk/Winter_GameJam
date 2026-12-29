using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>상자를 여러 평면으로 쳐 내어 만든 돌덩이. 면이 정말로 평평해서 깨진 돌처럼 보이고, 위를 보는 면에만 눈이나 이끼를 얹을 수 있다.</summary>
    public class Chunk
    {
        private const float Same = 1e-4f;

        private readonly List<List<Vector3>> faces = new List<List<Vector3>>();
        private Vector3 center;

        /// <summary>큰 면 몇 개로 깨뜨린 뒤 모서리를 잘게 쳐 낸다. chips가 많을수록 닳은 돌이 된다.</summary>
        public Chunk(Vector3 center, Vector3 half, Quaternion rotation, int seed, int breaks = 7, int chips = 34)
        {
            this.center = center;
            for (int axis = 0; axis < 3; axis++)
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector3 n = Vector3.zero, u = Vector3.zero, v = Vector3.zero;
                    n[axis] = s;
                    u[(axis + 1) % 3] = 1f;
                    v[(axis + 2) % 3] = 1f;
                    faces.Add(new List<Vector3> { n - u - v, n + u - v, n + u + v, n - u + v });
                }

            var random = new System.Random(seed);
            for (int i = 0; i < breaks; i++) Cut(Way(i, breaks, random, 0.5f), Range(random, 0.66f, 0.84f));
            for (int i = 0; i < chips; i++) Cut(Way(i, chips, random, 0.25f), Range(random, 0.9f, 0.97f));
            foreach (List<Vector3> face in faces)
                for (int i = 0; i < face.Count; i++) face[i] = center + rotation * Vector3.Scale(face[i], half);
        }

        // 고르게 퍼진 방향에 흔들림을 준다
        private static Vector3 Way(int i, int count, System.Random random, float shake)
        {
            float y = 1f - 2f * (i + 0.5f) / count, ring = Mathf.Sqrt(1f - y * y), angle = i * 2.39996f;
            return (new Vector3(Mathf.Cos(angle) * ring, y, Mathf.Sin(angle) * ring) + new Vector3(Range(random, -shake, shake), Range(random, -shake, shake), Range(random, -shake, shake))).normalized;
        }

        // 그 방향으로 가장 튀어나온 곳의 keep배 되는 자리에서 잘라 낸다
        private void Cut(Vector3 normal, float keep)
        {
            float limit = faces.Max(face => face.Max(p => Vector3.Dot(p, normal))) * keep;
            var rim = new List<Vector3>();
            for (int f = faces.Count - 1; f >= 0; f--)
            {
                List<Vector3> face = faces[f];
                var left = new List<Vector3>();
                for (int i = 0; i < face.Count; i++)
                {
                    Vector3 a = face[i], b = face[(i + 1) % face.Count];
                    float da = Vector3.Dot(a, normal) - limit, db = Vector3.Dot(b, normal) - limit;
                    if (da <= Same) left.Add(a);
                    if (Mathf.Abs(da) <= Same) AddOnce(rim, a);
                    if (!(da > Same && db < -Same) && !(da < -Same && db > Same)) continue;
                    Vector3 at = Vector3.Lerp(a, b, da / (da - db));
                    left.Add(at);
                    AddOnce(rim, at);
                }

                if (left.Count < 3) faces.RemoveAt(f);
                else faces[f] = left;
            }

            if (rim.Count < 3) return;
            Vector3 middle = Middle(rim), right = (rim[0] - middle).normalized, up = Vector3.Cross(normal, right);
            faces.Add(rim.OrderBy(p => Mathf.Atan2(Vector3.Dot(p - middle, up), Vector3.Dot(p - middle, right))).ToList());
        }

        private static void AddOnce(List<Vector3> points, Vector3 at)
        {
            if (!points.Any(p => (p - at).sqrMagnitude < Same * Same * 4f)) points.Add(at);
        }

        private static Vector3 Middle(List<Vector3> points) => points.Aggregate(Vector3.zero, (sum, p) => sum + p) / points.Count;

        private Vector3 Normal(List<Vector3> face)
        {
            Vector3 middle = Middle(face), sum = Vector3.zero;
            for (int i = 0; i < face.Count; i++) sum += Vector3.Cross((face[i] - middle) * 100f, (face[(i + 1) % face.Count] - middle) * 100f);
            return Vector3.Dot(sum, middle - center) < 0f ? -sum.normalized : sum.normalized;
        }

        private static void Facing(LowPolyMesh m, Vector3 a, Vector3 b, Vector3 c, Vector3 normal, Color ca, Color cb, Color cc)
        {
            if (Vector3.Dot(Vector3.Cross((b - a) * 100f, (c - a) * 100f), normal) >= 0f) m.Tri(a, b, c, ca, cb, cc);
            else m.Tri(a, c, b, ca, cc, cb);
        }

        /// <summary>돌을 그린다. 면마다 밝기가 조금씩 다르고 땅에 가까울수록 어둡다.</summary>
        public void Draw(LowPolyMesh m, Color color, int seed)
        {
            var random = new System.Random(seed);
            float low = faces.Min(face => face.Min(p => p.y)), high = faces.Max(face => face.Max(p => p.y));
            foreach (List<Vector3> face in faces)
            {
                Vector3 normal = Normal(face);
                float shade = Range(random, 0.9f, 1.1f);
                for (int i = 1; i < face.Count - 1; i++) Facing(m, face[0], face[i], face[i + 1], normal, Tone(face[0]), Tone(face[i]), Tone(face[i + 1]));

                Color Tone(Vector3 p) => Shade(color, shade * Mathf.Lerp(0.68f, 1.08f, Mathf.InverseLerp(low, high, p.y)));
            }
        }

        /// <summary>면마다 틈을 벌려 굳은 껍질처럼 그린다. 틈으로 속이 보인다.</summary>
        public void DrawCracked(LowPolyMesh m, Color shell, Color core, float gap, int seed)
        {
            var random = new System.Random(seed);
            foreach (List<Vector3> face in faces)
            {
                Vector3 normal = Normal(face), middle = Middle(face);
                // 위쪽은 식어서 틈이 좁다
                float open = gap * Mathf.Lerp(1.3f, 0.35f, normal.y * 0.5f + 0.5f) * Range(random, 0.6f, 1.3f);
                Color tone = Shade(shell, Range(random, 0.85f, 1.15f));
                List<Vector3> plate = face.Select(p => p + (middle - p).normalized * Mathf.Min(open, (middle - p).magnitude * 0.6f)).ToList();
                for (int i = 1; i < plate.Count - 1; i++) Facing(m, plate[0], plate[i], plate[i + 1], normal, tone, tone, tone);
                for (int i = 0; i < face.Count; i++)
                {
                    int next = (i + 1) % face.Count;
                    Vector3 a = plate[i], b = plate[next], c = Sink(face[next]), d = Sink(face[i]), side = (a + b) * 0.5f - middle;
                    Facing(m, a, b, c, side, Shade(tone, 0.7f), Shade(tone, 0.7f), core);
                    Facing(m, a, c, d, side, Shade(tone, 0.7f), core, core);
                }
            }

            Vector3 Sink(Vector3 p) => Vector3.Lerp(p, center, 0.09f);
        }

        /// <summary>위를 보는 면에 눈이나 이끼를 얹는다. fill이 1이면 면 전체를, 작으면 가운데에 얼룩으로 덮는다.</summary>
        public void Cover(LowPolyMesh m, Color color, float minUp, float depth, float fill, int seed)
        {
            var random = new System.Random(seed);
            foreach (List<Vector3> face in faces)
            {
                Vector3 normal = Normal(face), middle = Middle(face);
                if (normal.y < minUp) continue;
                var rim = new List<Vector3>();
                for (int i = 0; i < face.Count; i++)
                    for (int k = 0; k < 2; k++)
                    {
                        Vector3 p = Vector3.Lerp(face[i], face[(i + 1) % face.Count], k * 0.5f);
                        rim.Add(Vector3.Lerp(middle, p, fill >= 1f ? 1f : fill * Range(random, 0.7f, 1.15f)) - normal * 0.004f);
                    }

                Vector3 top = middle + normal * depth;
                List<Vector3> crest = rim.Select(p => Vector3.Lerp(p, middle, fill >= 1f ? 0.04f : 0.16f) + normal * (depth * Range(random, 0.7f, 0.9f))).ToList();
                Color edge = Shade(color, 0.86f);
                for (int i = 0; i < rim.Count; i++)
                {
                    int next = (i + 1) % rim.Count;
                    Facing(m, rim[i], rim[next], crest[next], normal, edge, edge, color);
                    Facing(m, rim[i], crest[next], crest[i], normal, edge, color, color);
                    Facing(m, crest[i], crest[next], top, normal, color, color, color);
                }
            }
        }
    }
}
