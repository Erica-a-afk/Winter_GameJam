using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 던지는 자리 한가운데에 돌로 새긴 작은 구슬. 나무와 돌고리와 바위가 놓인 낮은 섬과 바다가 안에 돋을새김되어 있어 구슬을 던지는 곳임을 글자 없이 알린다.
    /// 색은 칠하지 않는다. 둘레의 돌판과 같은 돌이고, 깊이로만 읽힌다. 화면에서 늘 바로 서 보이도록 북쪽을 위로 둔다.
    /// </summary>
    public static class OrbEmblem
    {
        // 돌테 바깥과 안쪽의 반지름, 안을 나누는 칸 수
        private const float Radius = 1.02f, Inner = 0.88f;
        private const int Cells = 130;
        // 돌판 위로 솟는 높이. 가운데가 볼록해 구슬처럼 빛을 받는다
        private const float Floor = 0.07f, Dome = 0.1f;
        private const float WaterLine = -0.2f, IslandHalf = 0.76f, Larger = 1.16f;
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

            // 섬 위의 것들은 물가를 기준으로 조금 키워 얹는다
            Vector2 at = p;
            p = new Vector2(p.x, p.y - WaterLine) / Larger + Vector2.up * WaterLine;
            float land = LandAt(p.x), thing = Mathf.Max(Pine(p), Mathf.Max(Ring(p), Palm(p)));
            thing = Mathf.Max(thing, Mathf.Max(Boulder(p, -0.29f, 0.06f), Mathf.Max(Boulder(p, 0.66f, 0.075f), Boulder(p, 0.24f, 0.05f))));
            if (thing > 0f) return thing;
            if (p.y < land) return p.y < WaterLine + 0.05f ? 0.045f : 0.07f;

            // 유리에 맺힌 빛
            float angle = Mathf.Atan2(at.y, at.x) * Mathf.Rad2Deg;
            return Mathf.Abs(at.magnitude - 0.86f) < 0.04f && angle > 112f && angle < 148f ? 0.06f : 0f;
        }

        // 낮고 길게 누운 섬의 등
        private static float LandAt(float x) => WaterLine + 0.18f * Mathf.Sqrt(Mathf.Clamp01(1f - x * x / (IslandHalf * IslandHalf)));

        // 세 층으로 처진 소나무
        private static float Pine(Vector2 p)
        {
            const float x = -0.47f, foot = -0.06f;
            float side = Mathf.Abs(p.x - x), best = 0f;
            for (int i = 0; i < 3; i++)
            {
                float down = foot + 0.48f - i * 0.12f - p.y, half = 0.09f + i * 0.04f;
                if (down < 0f || down > 0.2f || side > half * down / 0.2f) continue;
                best = Mathf.Max(best, 0.135f - i * 0.012f - 0.25f * side - (0.2f - down) * 0.12f);
            }

            return best > 0f ? best : side < 0.025f && p.y > foot - 0.05f && p.y < foot + 0.2f ? 0.1f : 0f;
        }

        // 섬마다 서 있는 돌고리. 돌과 돌 사이는 가늘게 팬다
        private static float Ring(Vector2 p)
        {
            Vector2 from = p - new Vector2(-0.02f, 0.17f);
            float reach = Mathf.Abs(from.magnitude - 0.2f), angle = Mathf.Repeat(Mathf.Atan2(from.y, from.x) * Mathf.Rad2Deg, 360f);
            if (reach > 0.043f || p.y < LandAt(p.x) - 0.01f) return 0f;
            return Mathf.Repeat(angle + 3f, 40f) < 6f ? 0.1f : 0.135f;
        }

        // 휘어 자란 야자수. 잎은 꼭대기에서 사방으로 늘어진다
        private static float Palm(Vector2 p)
        {
            var top = new Vector2(0.49f, 0.33f);
            float rise = Mathf.InverseLerp(-0.1f, top.y, p.y), middle = Mathf.Lerp(0.38f, top.x, rise * rise);
            float best = p.y > -0.1f && p.y < top.y && Mathf.Abs(p.x - middle) < 0.032f - rise * 0.01f ? 0.11f - (Mathf.Repeat(p.y, 0.07f) < 0.018f ? 0.03f : 0f) : 0f;
            const int steps = 14;
            for (int i = 0; i < 5; i++)
            {
                float angle = (-8f + i * 49f) * Mathf.Deg2Rad;
                for (int k = 0; k <= steps; k++)
                {
                    float t = k / (float)steps;
                    Vector2 at = top + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * 0.75f) * (0.23f * t) + Vector2.down * (0.13f * t * t);
                    float wide = Mathf.Lerp(0.03f, 0.016f, t);
                    if ((p - at).magnitude < wide) best = Mathf.Max(best, 0.14f - t * 0.02f - (p - at).magnitude * 0.5f);
                }
            }

            return best;
        }

        private static float Boulder(Vector2 p, float x, float size)
        {
            Vector2 from = p - new Vector2(x, LandAt(x) + size * 0.3f);
            float near = 1f - new Vector2(from.x * 0.8f, from.y).magnitude / size;
            return near > 0f ? 0.07f + 0.05f * Mathf.Sqrt(near) : 0f;
        }
    }
}
