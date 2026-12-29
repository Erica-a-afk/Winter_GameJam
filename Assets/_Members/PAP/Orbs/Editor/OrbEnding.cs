using System.Linq;
using PAP.EditorTools;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 마지막 장면. 다섯 섬이 떠 있는 바다가 통째로 유리구슬 하나에 담겨 있고, 큰 거북이가 그것을 업고 풀밭을 걸어간다.
    /// 게임이 벌어지는 바다에서 멀리 떨어진 곳에 꺼진 채로 있다.
    /// </summary>
    public static class OrbEnding
    {
        private static readonly Vector3 Place = new Vector3(0f, 0f, 3000f);
        private const float BearerScale = 6f, FieldSize = 70f, GlobeSize = 2.5f;

        public static void Build((Transform Root, HeartResult Heart)[] isles, Vector3 center, float distance)
        {
            var root = new GameObject("Ending").transform;
            Cutscene Scene(string name, Vector3 target, float far, float pitch, float yaw, float fov)
            {
                Transform holder = BuildKit.Child(root, name, Vector3.zero);
                CinemachineCamera shot = BuildKit.CreateShot(holder, "CM " + name, target, far, pitch, -1, yaw);
                shot.Lens.FarClipPlane = 1600f;
                shot.Lens.FieldOfView = fov;
                var scene = holder.gameObject.AddComponent<Cutscene>();
                BuildKit.SetFields(scene, ("shot", shot));
                return scene;
            }

            Cutscene world = Scene("WorldScene", center, distance, 62f, 0f, 50f), last = Scene("LastScene", Place + new Vector3(0f, 4.4f, 0f), 27f, 13f, 152f, 40f);

            Transform diorama = BuildKit.Child(root, "Diorama", Place);
            BuildField(diorama);
            GameObject turtle = BuildKit.Spawn(AssetDatabase.LoadAssetAtPath<GameObject>(BuildKit.Root + "/Prefabs/Turtle.prefab"), diorama);
            PrefabUtility.UnpackPrefabInstance(turtle, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            Transform hold = (Transform)new SerializedObject(turtle.GetComponent<Turtle>()).FindProperty("holdPoint").objectReferenceValue;
            Object.DestroyImmediate(turtle.GetComponent<Turtle>());
            Object.DestroyImmediate(turtle.GetComponent<CharacterController>());
            turtle.name = "WorldBearer";
            turtle.transform.localPosition = new Vector3(-4f, 0f, 0f);
            turtle.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            turtle.transform.localScale = Vector3.one * BearerScale;
            BuildGlobe(hold, isles.Select(isle => isle.Root).ToArray(), center);

            var ending = root.gameObject.AddComponent<Ending>();
            BuildKit.SetFields(ending, ("worldScene", world), ("fade", WorldBuilder.CreateFade()), ("diorama", diorama.gameObject), ("bearer", turtle.GetComponentInChildren<TurtleBody>()), ("lastScene", last));
            BuildKit.SetArray(ending, "hearts", isles.Where(isle => isle.Heart != null).Select(isle => (Object)isle.Heart).ToList());
            diorama.gameObject.SetActive(false);
        }

        // 다섯 섬의 땅을 그대로 줄여 유리구슬에 담는다
        private static void BuildGlobe(Transform hold, Transform[] isles, Vector3 center)
        {
            Transform globe = BuildKit.Child(hold, "WorldGlobe", Vector3.zero);
            globe.localScale = Vector3.one * (GlobeSize / BearerScale / hold.lossyScale.x * BearerScale);
            globe.position = hold.position + Vector3.up * GlobeSize * 0.9f;
            Transform scenery = BuildKit.Child(globe, "Scenery", Vector3.down * 0.12f);
            float widest = isles.Max(isle => Vector3.Distance(isle.position, center)) + 80f;
            scenery.localScale = Vector3.one * (0.9f / widest);
            foreach (Transform isle in isles)
                foreach (string part in new[] { "Terrain", "Cliffs" })
                {
                    Transform source = isle.Find(part);
                    if (source == null || !source.TryGetComponent(out MeshFilter filter)) continue;
                    GameObject copy = BuildKit.Part(scenery, isle.name + part, filter.sharedMesh, source.GetComponent<MeshRenderer>().sharedMaterial);
                    copy.transform.localPosition = isle.position - center;
                    BuildKit.NoShadow(copy);
                }

            GameObject sea = BuildKit.Model(scenery, "GlobeSea", "Orb_GlobeSea", Vector3.zero, 0f, m => m.Turned(Vector3.zero, Vector3.up, Hex("1F5468"), 48, new Vector2(0f, -widest * 0.8f), new Vector2(widest * 0.6f, -widest * 0.62f), new Vector2(widest * 0.92f, -widest * 0.24f), new Vector2(widest, 0f), new Vector2(0f, 0f)));
            BuildKit.NoShadow(sea);
            var ball = new LowPolyMesh();
            ball.Blob(Vector3.zero, Vector3.one, Color.white, Color.white, 1, 0f, 5);
            Material glass = BuildKit.GetMaterial("Orb_Glass_World", "PAP/Globe");
            glass.SetColor("_Tint", Hex("E2EFF4"));
            glass.SetFloat("_Fill", 0.03f);
            glass.SetFloat("_Glow", 0.6f);
            BuildKit.NoShadow(BuildKit.Part(globe, "Glass", BuildKit.SaveMesh("Orb_WorldGlobe", ball.ToMesh()), glass));
        }

        private static void BuildField(Transform root)
        {
            var mesh = new LowPolyMesh();
            const int count = 60;
            Vector3 At(int x, int z)
            {
                Vector2 p = new Vector2(x - count * 0.5f, z - count * 0.5f) / count * FieldSize * 2f;
                float away = Mathf.Clamp01((Mathf.Abs(p.y) - 9f) / 30f);
                return new Vector3(p.x, away * away * 13f + (Mathf.PerlinNoise(p.x * 0.08f + 9f, p.y * 0.08f) - 0.5f) * 2.4f * Mathf.Clamp01((Mathf.Abs(p.y) - 5f) / 6f), p.y);
            }

            for (int x = 0; x < count; x++)
                for (int z = 0; z < count; z++)
                {
                    Vector3 a = At(x, z), b = At(x, z + 1), c = At(x + 1, z + 1), d = At(x + 1, z);
                    Color tone = Color.Lerp(Hex("5C7A33"), Hex("93A34C"), Mathf.PerlinNoise(a.x * 0.12f + 3f, a.z * 0.12f));
                    mesh.GroundTri(a, b, c, Vector3.up, Vector3.up, Vector3.up, tone, tone, tone, 1f, 1f, 1f, Vector2.zero, Vector2.zero, Vector2.zero);
                    mesh.GroundTri(a, c, d, Vector3.up, Vector3.up, Vector3.up, tone, tone, tone, 1f, 1f, 1f, Vector2.zero, Vector2.zero, Vector2.zero);
                }

            BuildKit.Part(root, "Field", BuildKit.SaveMesh("Orb_EndingField", mesh.ToMesh(true)), OrbWorlds.GroundOf("Island_Plains"));
            var random = new System.Random(4);
            string[] kinds = { "TallGrass", "Flower_White", "Grass", "Flower_Violet", "TallGrass", "Tree_A", "Tree_B", "Bush" };
            for (int i = 0; i < 260; i++)
            {
                string kind = kinds[random.Next(i % 9 == 0 ? 8 : 5)];
                Vector2 p = new Vector2(Range(random, -44f, 44f), Range(random, -34f, 34f));
                if (Mathf.Abs(p.y) < (kind.StartsWith("Tree") || kind == "Bush" ? 13f : 5f)) continue;
                GameObject plant = BuildKit.Spawn(OrbKit.Prop(kind), root);
                float away = Mathf.Clamp01((Mathf.Abs(p.y) - 9f) / 30f);
                plant.transform.localPosition = new Vector3(p.x, away * away * 13f + (Mathf.PerlinNoise(p.x * 0.08f + 9f, p.y * 0.08f) - 0.5f) * 2.4f * Mathf.Clamp01((Mathf.Abs(p.y) - 5f) / 6f) - 0.1f, p.y);
                plant.transform.localRotation = Quaternion.Euler(0f, Range(random, 0f, 360f), 0f);
                plant.transform.localScale = Vector3.one * (kind.StartsWith("Tree") ? 2.6f : 1.6f);
            }
        }
    }
}
