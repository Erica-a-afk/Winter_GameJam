using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>섬 둘레 바다에 홀로 선 바위기둥과 파도가 뚫은 바위 아치.</summary>
    public static class SeaRocks
    {
        /// <summary>위가 풀로 덮인 각진 바위기둥 무리.</summary>
        public static void Stack(Transform root, string meshName, Vector2 at, float radius, float height, Palette colors, int seed)
        {
            GameObject stack = BuildKit.Model(root, "SeaStack", meshName, new Vector3(at.x, 0f, at.y), seed * 37f, m =>
            {
                var random = new System.Random(seed);
                for (int i = 0; i < 16; i++)
                {
                    float angle = i * 2.399f, reach = radius * Mathf.Sqrt(i / 16f), tall = height * (1f - reach / radius * 0.55f) * Range(random, 0.85f, 1.1f);
                    var foot = new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach);
                    m.Slab(foot + Vector3.up * (tall * 0.5f - 1f), new Vector3(radius * 0.62f, tall + 2f, radius * 0.56f), Range(random, 0f, 90f), Color.Lerp(colors.Rock, colors.RockLight, Range(random, 0.1f, 0.8f)), i + seed, 0.2f, 0.14f, Quaternion.Euler(Range(random, -4f, 4f), 0f, Range(random, -4f, 4f)));
                    if (i < 9) m.Blob(foot + Vector3.up * (tall + 0.02f), new Vector3(radius * 0.36f, 0.22f, radius * 0.33f), Shade(colors.GrassDark, 0.8f), Shade(colors.GrassLight, 0.72f), i + seed, 0.2f, 3);
                }
            });
            GameObject tree = BuildKit.Spawn(OrbKit.Prop(seed % 2 == 0 ? "Tree_A" : "Bush"), stack.transform);
            tree.transform.localPosition = Vector3.up * height;
        }

        /// <summary>두 다리가 바다에 선 큰 바위 아치.</summary>
        public static void Arch(Transform root, string meshName, Vector2 at, float yaw, float half, float height, Palette colors)
        {
            BuildKit.Model(root, "SeaArch", meshName, new Vector3(at.x, 0f, at.y), yaw, m =>
            {
                const int count = 13;
                for (int i = 0; i < count; i++)
                {
                    float a = Mathf.PI * i / (count - 1f);
                    var middle = new Vector3(-Mathf.Cos(a) * half, Mathf.Sin(a) * height - 0.4f, Mathf.Sin(i * 1.7f) * 0.3f);
                    float thick = Mathf.Lerp(2.5f, 1.6f, Mathf.Sin(a));
                    m.Slab(middle, new Vector3(thick * 1.15f, thick * 1.2f, thick * 1.25f), i * 23f % 30f, Color.Lerp(colors.Rock, colors.RockLight, i * 5 % 7 / 7f), i, 0.32f, 0.16f, Quaternion.Euler(0f, 0f, 90f - a * Mathf.Rad2Deg));
                    if (i is > 3 and < 9) m.Blob(middle + Vector3.up * (thick * 0.56f), new Vector3(1.1f, 0.2f, 0.95f), colors.GrassDark, colors.GrassLight, i, 0.2f, 3);
                }

                for (int s = -1; s <= 1; s += 2)
                    for (int i = 0; i < 4; i++) m.Slab(new Vector3(s * (half + 0.4f) + (i % 2 - 0.5f) * 1.8f, -0.2f, (i / 2 - 0.5f) * 2f), new Vector3(1.9f, 2.4f + i * 0.5f, 1.8f), i * 31f, Shade(colors.Rock, 0.9f + i * 0.06f), i + 30, 0.24f, 0.14f);
            });
        }
    }
}
