using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>
    /// 큰 균열 하나가 끝에서 끝까지 지나가는 얼음 한 장. 균열은 조각 사이의 실제 틈이고, 나머지 조각들은 이음매가 보이지 않게 맞붙어 있다.
    /// 길이는 z축. 색과 결은 옆의 얼음 절벽과 눈밭에서 가져온다.
    /// </summary>
    public class IceSheet
    {
        // 눈 재질로 알아보는 색. 섬의 눈밭과 거의 같다
        private static readonly Color Snow = Hex("C3D5E4");
        private const float GridSize = 0.17f;
        // 절벽의 돌덩이처럼 모서리를 쳐낸 깊이. 균열 쪽은 얕다
        private const float Bevel = 0.11f, CrackBevel = 0.035f;
        private const float SnowHeight = 0.05f;

        public float Width, Length;
        /// <summary>균열의 너비. 0이면 금이 가지 않은 한 장이다.</summary>
        public float Crack;
        public int Rows = 1, Columns = 1, Seed;
        /// <summary>가장자리가 들쭉날쭉한 정도와 두께</summary>
        public float Ragged = 0.26f, Thickness = 0.62f;
        /// <summary>양 끝이 눈 덮인 땅으로 스며드는지. 아니면 물이나 허공에서 끊긴다.</summary>
        public bool IsBuriedNear, IsBuriedFar;
        /// <summary>양 끝에 눈이 쌓였는지</summary>
        public bool IsSnowyNear = true, IsSnowyFar = true;
        /// <summary>온통 눈으로 덮인 정도</summary>
        public float Cover;
        /// <summary>곁가지 금이 갈라지는 줄의 간격. 0이면 없다.</summary>
        public int BranchEvery;

        private readonly Color ice, deep;

        public IceSheet(IslandPlan plan)
        {
            ice = Color.Lerp(plan.Colors.Rock, plan.Colors.RockLight, 0.86f);
            deep = Shade(Color.Lerp(plan.Colors.Rock, plan.Colors.RockLight, 0.25f), 0.8f);
        }

        private bool IsWhole => Crack <= 0f;

        private float Noise(float a, float b) => Mathf.PerlinNoise(a + Seed * 3.17f + 40f, b + Seed * 1.31f + 70f) * 2f - 1f;

        // 간격이 고르지 않은 꺾인 선. 둥근 물결이 아니라 깨진 바위처럼 각이 진다
        private float Facet(float a, float knot, float salt)
        {
            float k = a / knot;
            int i = Mathf.FloorToInt(k);
            if (k < Knot(i)) i--;
            else if (k >= Knot(i + 1)) i++;
            return Mathf.Lerp(Value(i), Value(i + 1), Mathf.InverseLerp(Knot(i), Knot(i + 1), k));

            float Knot(int n) => n + 0.6f * Mathf.Repeat(Mathf.Sin(n * 12.9f + salt * 7.7f + Seed) * 437.5f, 1f);
            float Value(int n) => Mathf.Repeat(Mathf.Sin(n * 78.2f + salt * 3.1f + Seed * 1.7f) * 919.3f, 1f) * 2f - 1f;
        }

        // 곧은 자리 (폭 u, 길이 v)를 꺾인 선으로 휘어 이음매와 끝선이 자로 자른 듯 보이지 않게 한다
        private Vector2 Warp(float u, float v) => new Vector2(u, v - Length * 0.5f + Mathf.Lerp(Facet(u, 0.62f, Mathf.Floor(v / 1.7f)), Facet(u, 0.62f, Mathf.Floor(v / 1.7f) + 1f), Mathf.Repeat(v / 1.7f, 1f)) * 0.24f);

        private float Outer(int side, float v) => side * (Width * 0.5f + (Facet(v, 0.95f, side * 9f) - 0.15f) * Ragged);

        private float Middle(float v) => (Facet(v, 1.5f, 3f) * 0.36f + Facet(v, 0.5f, 5f) * 0.1f) * Width * 0.5f;

        // 균열은 땅에 닿는 끝에서 가늘어져 사라진다
        private float Gap(float v)
        {
            float near = IsSnowyNear ? Mathf.Clamp01(v / 0.8f) : 1f, far = IsSnowyFar ? Mathf.Clamp01((Length - v) / 0.8f) : 1f;
            return Crack * Mathf.Min(near, far) * (0.85f + 0.4f * Noise(v * 1.9f, 11f));
        }

        private Vector2 At(int side, float s, float v, float branch)
        {
            float inner = IsWhole ? Outer(-1, v) : Middle(v) + side * Gap(v) * 0.5f, outer = IsWhole ? Outer(1, v) : Outer(side, v);
            return Warp(Mathf.Lerp(inner, outer, s), v + branch * Mathf.Pow(1f - s, 1.6f));
        }

        private bool IsBranch(int side, int row) => !IsWhole && BranchEvery > 0 && row > 0 && row < Rows && (row + (side > 0 ? BranchEvery / 2 : 0)) % BranchEvery == 0;

        /// <summary>조각의 가운데 자리. side는 균열의 왼쪽(-1)과 오른쪽(1)이고, 금이 없으면 1만 쓴다.</summary>
        public Vector3 Center(int side, int column, int row)
        {
            Vector2 p = At(side, (column + 0.5f) / Columns, (row + 0.5f) * Length / Rows, 0f);
            return new Vector3(p.x, 0f, p.y);
        }

        public void Build(LowPolyMesh m, int side, int column, int row)
        {
            Vector3 center = Center(side, column, row);
            float along = Length / Rows, across = Width / (IsWhole ? 1f : 2f) / Columns, half = Crack * 0.32f;
            int ns = Mathf.Max(2, Mathf.CeilToInt(across / GridSize)), nt = Mathf.Max(2, Mathf.CeilToInt(along / GridSize));
            var flat = new Vector2[ns + 1, nt + 1];
            for (int i = 0; i <= ns; i++)
                for (int k = 0; k <= nt; k++)
                {
                    float branch = k == 0 && IsBranch(side, row) ? half : k == nt && IsBranch(side, row + 1) ? -half : 0f;
                    flat[i, k] = At(side, (column + i / (float)ns) / Columns, (row + k / (float)nt) * along, branch);
                }

            bool isFlipped = !IsWhole && side < 0;
            bool IsOuter(int i) => (i == ns && column == Columns - 1) || (IsWhole && i == 0 && column == 0);
            bool IsEnd(int k) => (k == 0 && row == 0 && !IsBuriedNear && !IsSnowyNear) || (k == nt && row == Rows - 1 && !IsBuriedFar && !IsSnowyFar);
            float Cut(int i, int k) => IsOuter(i) || IsEnd(k) ? Bevel : !IsWhole && i == 0 && column == 0 ? CrackBevel : 0f;
            Vector3 Spot(int i, int k) => Lift(flat[i, k]) + Vector3.down * Cut(i, k);
            // 조각이 나뉘어도 무늬가 이어지게 한 장 전체를 기준으로 입힌다
            m.BeginGrain(Vector3.forward, -center, Seed);
            for (int i = 0; i < ns; i++)
                for (int k = 0; k < nt; k++)
                {
                    Vector2Int a = new Vector2Int(i, k), b = new Vector2Int(i, k + 1), c = new Vector2Int(i + 1, k + 1), d = new Vector2Int(i + 1, k);
                    if (isFlipped) (b, d) = (d, b);
                    bool isBevel = Cut(i, k) + Cut(i, k + 1) + Cut(i + 1, k + 1) + Cut(i + 1, k) > 0f;
                    Top(a, b, c, isBevel);
                    Top(a, c, d, isBevel);
                }

            for (int k = 0; k < nt; k++)
            {
                Wall(0, k + 1, 0, k, !IsWhole && column == 0);
                Wall(ns, k, ns, k + 1, false);
            }

            for (int i = 0; i < ns; i++)
            {
                Wall(i, 0, i + 1, 0, IsBranch(side, row));
                Wall(i + 1, nt, i, nt, IsBranch(side, row + 1));
            }

            m.EndGrain();

            void Top(Vector2Int a, Vector2Int b, Vector2Int c, bool isBevel)
            {
                Vector2 pa = flat[a.x, a.y], pb = flat[b.x, b.y], pc = flat[c.x, c.y];
                Vector3 va = Spot(a.x, a.y) - center, vb = Spot(b.x, b.y) - center, vc = Spot(c.x, c.y) - center;
                // 쳐낸 모서리에는 눈이 앉지 못해 얼음이 드러난다
                if (isBevel) m.Tri(va, vb, vc, Shade(ice, 1.1f));
                else m.SmoothTri(va, vb, vc, Normal(pa), Normal(pb), Normal(pc), Tone(pa), Tone(pb), Tone(pc));
            }

            // 아래로 갈수록 안쪽으로 깎인 옆면. 균열 속은 깊은 얼음색이다
            void Wall(int ai, int ak, int bi, int bk, bool isCrack)
            {
                if (isFlipped) (ai, ak, bi, bk) = (bi, bk, ai, ak);
                Vector2 a = flat[ai, ak], b = flat[bi, bk];
                Vector3 a0 = Spot(ai, ak) - center, b0 = Spot(bi, bk) - center, a1 = Under(a) - center, b1 = Under(b) - center;
                Color low = Shade(deep, isCrack ? 0.55f : 0.8f), high = isCrack ? deep : Shade(ice, 0.8f);
                m.Tri(a0, b0, b1, high, high, low);
                m.Tri(a0, b1, a1, high, low, low);
            }
        }

        private Vector3 Under(Vector2 p) => new Vector3(p.x * 0.86f, -Thickness * (0.75f + 0.4f * Facet(p.y, 0.7f, Mathf.Sign(p.x) * 21f)), p.y);

        private Vector3 Lift(Vector2 p)
        {
            float v = p.y + Length * 0.5f, height = SnowHeight * SnowAt(p);
            if (IsBuriedNear) height -= 0.16f * Mathf.Clamp01(1f - v / 0.7f);
            if (IsBuriedFar) height -= 0.16f * Mathf.Clamp01(1f - (Length - v) / 0.7f);
            return new Vector3(p.x, height, p.y);
        }

        private Vector3 Normal(Vector2 p)
        {
            const float step = 0.08f;
            float x = Lift(p + Vector2.right * step).y - Lift(p - Vector2.right * step).y, z = Lift(p + Vector2.up * step).y - Lift(p - Vector2.up * step).y;
            return new Vector3(-x, step * 2f, -z).normalized;
        }

        // 바람에 쓸려 가장자리와 땅 쪽에 남은 눈. 균열 둘레는 맨얼음이 드러난다
        private float SnowAt(Vector2 p)
        {
            float v = p.y + Length * 0.5f, edge = Width * 0.5f - Mathf.Abs(p.x);
            float amount = Cover + Noise(p.x * 0.9f, p.y * 0.55f) * 0.55f + Noise(p.x * 2.6f, p.y * 2.6f) * 0.2f - 0.15f + 0.55f * Mathf.Clamp01(1f - edge / 0.45f);
            if (IsSnowyNear) amount += 1.3f * Mathf.Clamp01(1f - v / 0.9f);
            if (IsSnowyFar) amount += 1.3f * Mathf.Clamp01(1f - (Length - v) / 0.9f);
            if (!IsWhole) amount -= 0.8f * Mathf.Clamp01(1f - Mathf.Abs(p.x - Middle(v)) / (Width * 0.2f));
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.12f, 0.42f, amount));
        }

        private Color Tone(Vector2 p)
        {
            float snow = SnowAt(p);
            return snow > 0.5f ? Snow : Shade(ice, 0.94f + 0.12f * Noise(p.x * 0.6f, p.y * 0.6f) + snow * 0.2f);
        }
    }
}
