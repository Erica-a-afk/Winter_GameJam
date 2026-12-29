using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 던지는 자리 한가운데에 돌로 새긴 작은 구슬. 산 하나인 섬과 바다가 안에 돋을새김되어 있어 구슬을 던지는 곳임을 글자 없이 알린다.
    /// 색은 칠하지 않는다. 둘레의 돌판과 같은 돌이고, 깊이로만 읽힌다. 화면에서 늘 바로 서 보이도록 북쪽을 위로 둔다.
    /// </summary>
    public static class OrbEmblem
    {
        // 구슬이 앉는 무늬 없는 돌판, 진짜 구슬과 같은 구슬, 그 둘레에 팬 홈의 반지름과, 구슬을 나누는 칸 수
        private const float Radius = 1.02f, Inner = 0.5f, Socket = 0.535f;
        private const int Cells = 130;
        // 돌판의 높이와, 거기서 파낸 바닥, 새긴 깊이. 문양은 땅에 박혀 있어 가장 높은 곳도 돌판 위로 나오지 않는다
        private const float Top = 0.1f, Floor = Top - 0.055f, Depth = 0.5f;
        private const float WaterLine = -0.08f, Bow = 0.12f, Glass = 0.93f, GlassHalf = 0.065f;
        // 깊이 팬 곳일수록 그늘이 져 어둡다
        private const float Hollow = 0.58f, Raised = 1.12f, FullHeight = 0.09f;

        public static void Carve(Transform floor, string meshName, Color stone)
        {
            Material carved = BuildKit.GetSurface("Orb_Emblem");
            carved.SetFloat("_Moss", 0f);
            carved.SetFloat("_Cover", 0.08f);
            carved.SetFloat("_Detail", 0.6f);
            var mesh = new LowPolyMesh();
            Slab(mesh, Shade(stone, 0.94f), new Vector2(Radius, -0.05f), new Vector2(Radius, Top - 0.03f), new Vector2(Radius - 0.03f, Top), new Vector2(Socket, Top));
            Slab(mesh, Shade(stone, 0.5f), new Vector2(Socket, Top), new Vector2(Socket - 0.01f, Floor - 0.02f), new Vector2(Inner - 0.03f, Floor - 0.02f));
            Relief(mesh, stone);
            GameObject emblem = BuildKit.Part(floor, "OrbEmblem", BuildKit.SaveMesh(meshName, mesh.ToMesh(true)), carved);
            emblem.transform.rotation = Quaternion.identity;
        }

        // 바깥에서 안으로 이어지는 둥근 띠. Turned와 달리 가운데를 막지 않는다
        private static void Slab(LowPolyMesh mesh, Color color, params Vector2[] profile)
        {
            const int sides = 72;
            for (int i = 0; i < sides; i++)
                for (int k = 1; k < profile.Length; k++) mesh.Quad(On(profile[k], i), On(profile[k], i + 1), On(profile[k - 1], i + 1), On(profile[k - 1], i), color);

            Vector3 On(Vector2 point, int side) => Quaternion.Euler(0f, -side * 360f / sides, 0f) * new Vector3(point.x, point.y, 0f);
        }

        private static void Relief(LowPolyMesh mesh, Color stone)
        {
            var places = new Vector3[Cells + 1, Cells + 1];
            var normals = new Vector3[Cells + 1, Cells + 1];
            var tones = new Color[Cells + 1, Cells + 1];
            const float step = 2f * Inner / Cells;
            for (int x = 0; x <= Cells; x++)
                for (int z = 0; z <= Cells; z++)
                {
                    Vector2 p = At(x, z);
                    float carved = Soften(p);
                    places[x, z] = new Vector3(p.x * Inner, Mathf.Min(Top, Floor + carved * Depth), p.y * Inner);
                    tones[x, z] = Shade(stone, Mathf.Lerp(Hollow, Raised, carved / FullHeight));
                }

            for (int x = 0; x <= Cells; x++)
                for (int z = 0; z <= Cells; z++)
                {
                    float east = places[Mathf.Min(x + 1, Cells), z].y - places[Mathf.Max(x - 1, 0), z].y, north = places[x, Mathf.Min(z + 1, Cells)].y - places[x, Mathf.Max(z - 1, 0)].y;
                    normals[x, z] = new Vector3(-east, 2f * step, -north).normalized;
                }

            for (int x = 0; x < Cells; x++)
                for (int z = 0; z < Cells; z++)
                {
                    if (((At(x, z) + At(x + 1, z + 1)) * 0.5f).magnitude > 1f) continue;
                    mesh.SmoothTri(places[x, z], places[x, z + 1], places[x + 1, z + 1], normals[x, z], normals[x, z + 1], normals[x + 1, z + 1], tones[x, z], tones[x, z + 1], tones[x + 1, z + 1]);
                    mesh.SmoothTri(places[x, z], places[x + 1, z + 1], places[x + 1, z], normals[x, z], normals[x + 1, z + 1], normals[x + 1, z], tones[x, z], tones[x + 1, z + 1], tones[x + 1, z]);
                }
        }

        private static Vector2 At(int x, int z) => new Vector2(x, z) / Cells * 2f - Vector2.one;

        // 끌로 깎은 턱이 살짝 둥글도록 둘레를 고르게 섞는다
        private static float Soften(Vector2 p)
        {
            const float soft = 0.013f;
            float sum = 0f;
            for (int i = -1; i <= 1; i++)
                for (int k = -1; k <= 1; k++) sum += Height(p + new Vector2(i, k) * soft);
            return sum / 9f;
        }

        // 구슬 안의 한 점이 바탕에서 솟은 높이. 바깥 둘레가 반지름 1이다
        private static float Height(Vector2 p)
        {
            // 유리의 둥근 테두리. 안쪽의 바다와 하늘은 테두리에 닿기 전에 한 줄 패여 끊긴다
            float reach = p.magnitude;
            if (reach > Glass - GlassHalf) return 0.115f * Mathf.Sqrt(Mathf.Clamp01(1f - Mathf.Pow((reach - Glass) / GlassHalf, 2f)));
            if (reach > Glass - GlassHalf - 0.035f) return 0f;

            // 둥근 유리에 담긴 물이라 수면과 물결이 아래로 휘어 보인다
            float below = WaterLine - Bow * (1f - p.x * p.x) - p.y;
            if (below + Mathf.Sin(p.x * 14f) * 0.012f > 0f)
            {
                float line = Mathf.Repeat(below + Mathf.Sin(p.x * 12f + Mathf.Floor(below / 0.21f) * 2f) * 0.026f, 0.21f);
                return line < 0.1f ? 0.03f + 0.04f * Mathf.Sin(line / 0.1f * Mathf.PI) : 0.018f;
            }

            float land = Mountain(p);
            if (land > 0f) return land;

            // 유리에 맺힌 빛. 왼쪽 위에 길게 하나, 그 끝에 작게 하나
            float angle = Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg, wide = 0.055f * Mathf.Sqrt(Mathf.Clamp01(1f - Mathf.Pow((angle - 132f) / 24f, 2f)));
            bool isGlint = Mathf.Abs(reach - 0.7f) < wide || (p - new Vector2(Mathf.Cos(166f * Mathf.Deg2Rad), Mathf.Sin(166f * Mathf.Deg2Rad)) * 0.7f).magnitude < 0.045f;
            return isGlint ? 0.07f : 0f;
        }

        // 산 하나가 곧 섬이다. 기슭으로 갈수록 완만하고, 굽은 등성이에서 양쪽으로 비탈진다
        private static float Mountain(Vector2 p)
        {
            const float top = 0.46f, foot = WaterLine - Bow;
            float down = Mathf.InverseLerp(top, foot, p.y);
            if (p.y > top) return 0f;
            float left = Mathf.Lerp(0.03f, 0.72f, Mathf.Pow(down, 1.35f)), right = Mathf.Lerp(0.03f, 0.66f, Mathf.Pow(down, 1.15f));
            float side = p.x + 0.02f - Mathf.Sin(down * 9f) * 0.045f * down, across = side < 0f ? -side / left : side / right;
            if (across > 1f) return 0f;
            // 등성이에서 갈라져 내려오는 골
            float gully = Mathf.Max(0f, Mathf.Sin(across * 9f + down * 5f)) * 0.016f * down;
            return 0.105f - 0.06f * across - gully;
        }
    }
}
