using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 던지는 자리 한가운데에 돌로 새긴 작은 구슬. 바다와 봉우리와 나무가 있는 섬이 안에 돋을새김되어 있어 구슬을 던지는 곳임을 글자 없이 알린다.
    /// 색은 칠하지 않는다. 둘레의 돌판과 같은 돌이고, 깊이로만 읽힌다. 화면에서 늘 바로 서 보이도록 북쪽을 위로 둔다.
    /// </summary>
    public static class OrbEmblem
    {
        // 돌테 바깥과 안쪽의 반지름, 안을 나누는 칸 수
        private const float Radius = 1.02f, Inner = 0.88f;
        private const int Cells = 100;
        // 돌판 위로 솟는 높이. 가운데가 볼록해 구슬처럼 빛을 받는다
        private const float Floor = 0.07f, Dome = 0.1f;
        private const float WaterLine = -0.2f, IslandHalf = 0.7f;
        // 깊이 팬 곳일수록 그늘이 져 어둡다
        private const float Hollow = 0.52f, Raised = 1.14f, FullHeight = 0.1f;

        public static void Carve(Transform floor, string meshName, Color stone)
        {
            Material carved = BuildKit.GetSurface("Orb_Emblem");
            carved.SetFloat("_Moss", 0f);
            carved.SetFloat("_Cover", 0.08f);
            carved.SetFloat("_Detail", 0.6f);
            var mesh = new LowPolyMesh();
            mesh.Turned(Vector3.zero, Vector3.up, stone, 64, new Vector2(Radius, -0.05f), new Vector2(Radius, 0.12f), new Vector2(Radius - 0.04f, 0.18f), new Vector2(Inner + 0.04f, 0.2f), new Vector2(Inner, 0.16f), new Vector2(Inner - 0.02f, 0f));
            Relief(mesh, stone);
            GameObject emblem = BuildKit.Part(floor, "OrbEmblem", BuildKit.SaveMesh(meshName, mesh.ToMesh(true)), carved);
            emblem.transform.rotation = Quaternion.identity;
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
                    places[x, z] = new Vector3(p.x * Inner, Floor + Dome * Mathf.Clamp01(1f - p.sqrMagnitude) + carved, p.y * Inner);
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
            if (p.y < WaterLine + Mathf.Sin(p.x * 16f) * 0.014f)
            {
                // 굽이치는 물결 세 줄
                float line = Mathf.Repeat(WaterLine - p.y + Mathf.Sin(p.x * 13f + Mathf.Floor((WaterLine - p.y) / 0.21f) * 2f) * 0.028f, 0.21f);
                return line < 0.1f ? 0.03f + 0.045f * Mathf.Sin(line / 0.1f * Mathf.PI) : 0.018f;
            }

            // 나무는 봉우리 앞에 선다
            float crown = Mathf.Max(Leaf(0.42f, 0.34f, 0.12f), Mathf.Max(Leaf(0.31f, 0.24f, 0.11f), Leaf(0.54f, 0.23f, 0.11f)));
            if (crown > 0f) return 0.08f + 0.06f * Mathf.Sqrt(crown);
            if (Mathf.Abs(p.x - 0.42f) < 0.035f && p.y > -0.02f && p.y < 0.28f) return 0.12f;
            float Leaf(float x, float y, float size) => 1f - (p - new Vector2(x, y)).magnitude / size;

            float round = 1f - p.x * p.x / (IslandHalf * IslandHalf), land = round < 0f ? -1f : WaterLine + 0.25f * Mathf.Sqrt(round);
            if (p.y < land) return p.y < WaterLine + 0.07f ? 0.06f : 0.1f;

            float peak = Mathf.Max(Peak(p, new Vector2(-0.22f, 0.68f), 0.6f), Peak(p, new Vector2(0.1f, 0.38f), 0.62f));
            if (peak > 0f) return peak;

            // 유리에 맺힌 빛
            float angle = Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg;
            return Mathf.Abs(p.magnitude - 0.83f) < 0.05f && angle > 118f && angle < 156f ? 0.06f : 0f;
        }

        // 등성이에서 양쪽으로 비탈진 봉우리. 눈이 덮인 꼭대기는 한 턱 높다
        private static float Peak(Vector2 p, Vector2 top, float slope)
        {
            float down = top.y - p.y, side = Mathf.Abs(p.x - top.x - Mathf.Sin(down * 15f) * 0.02f);
            if (down < 0f || side > down * slope) return 0f;
            bool isSnow = down < 0.2f + Mathf.Abs(Mathf.Repeat(side * 8f, 1f) - 0.5f) * 0.1f;
            return 0.1f - 0.055f * side / (down * slope) + (isSnow ? 0.03f : 0f);
        }
    }
}
