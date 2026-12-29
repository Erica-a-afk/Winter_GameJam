using System.Collections.Generic;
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
        private const float BearerScale = 6f, FieldSize = 100f, GlobeSize = 3.7f, SkyRadius = 400f;
        // 거북이와 구슬이 걷는 내내 화면에 들어오는 자리. Ending의 WalkLength만큼 가운데를 지나 걷는다
        private const float LookHeight = 6.1f, LookDistance = 22f, LookPitch = 17f, LookYaw = 152f, WalkStart = -3.4f;
        // 구슬 속 섬이 차지하는 폭과 물 높이(구슬 반지름에 견준 값). 땅의 높낮이는 멀리서도 보이게 부풀린다
        private const float IslesInGlobe = 0.93f, SeaInGlobe = 0.22f, Relief = 1.6f;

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

            Cutscene world = Scene("WorldScene", center, distance, 62f, 0f, 50f), last = Scene("LastScene", Place + new Vector3(0f, LookHeight, 0f), LookDistance, LookPitch, LookYaw, 40f);

            Transform diorama = BuildKit.Child(root, "Diorama", Place);
            BuildField(diorama);
            BuildSky(diorama);
            GameObject turtle = BuildKit.Spawn(AssetDatabase.LoadAssetAtPath<GameObject>(BuildKit.Root + "/Prefabs/Turtle.prefab"), diorama);
            PrefabUtility.UnpackPrefabInstance(turtle, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            Transform hold = (Transform)new SerializedObject(turtle.GetComponent<Turtle>()).FindProperty("holdPoint").objectReferenceValue;
            Object.DestroyImmediate(turtle.GetComponent<Turtle>());
            Object.DestroyImmediate(turtle.GetComponent<CharacterController>());
            turtle.name = "WorldBearer";
            turtle.transform.localPosition = new Vector3(WalkStart, 0f, 0f);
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
            Transform scenery = BuildKit.Child(globe, "Scenery", Vector3.down * SeaInGlobe);
            // 바로 앞 장면의 전체 지도와 같은 방향으로 보여서, 방금 떠나온 그 바다임을 알아보게 한다
            scenery.rotation = Quaternion.Euler(0f, LookYaw, 0f);
            float widest = isles.Max(isle => Vector3.Distance(isle.position, center)) + 80f;
            float size = IslesInGlobe / widest;
            scenery.localScale = new Vector3(size, size * Relief, size);
            foreach (Transform isle in isles)
                foreach (string part in new[] { "Terrain", "Cliffs", "LavaRiver", "CraterLava" })
                {
                    Transform source = isle.Find(part);
                    if (source == null || !source.TryGetComponent(out MeshFilter filter)) continue;
                    GameObject copy = BuildKit.Part(scenery, isle.name + part, filter.sharedMesh, source.GetComponent<MeshRenderer>().sharedMaterial);
                    copy.transform.localPosition = isle.position - center + isle.InverseTransformPoint(source.position);
                    BuildKit.NoShadow(copy);
                }

            Mesh water = CreateGlobeSea(isles.Select(isle => isle.Find("Terrain").GetComponent<Collider>()).ToArray(), at => center + scenery.InverseTransformPoint(globe.TransformPoint(at)));
            Material ocean = BuildKit.GetMaterial("Orb_GlobeOcean", "PAP/GlobeSea");
            ocean.SetColor("_Deep", new Color(0.006f, 0.085f, 0.175f));
            ocean.SetColor("_Shallow", new Color(0.045f, 0.40f, 0.42f));
            ocean.SetFloat("_Absorb", 0.3f);
            foreach (string map in new[] { "_WaveNormal", "_FoamTex" }) ocean.SetTexture(map, BuildKit.Sea.GetTexture(map));
            BuildKit.NoShadow(BuildKit.Part(globe, "GlobeSea", BuildKit.SaveMesh("Orb_GlobeSea", water), ocean));
            var ball = new LowPolyMesh();
            ball.Blob(Vector3.zero, Vector3.one, Color.white, Color.white, 1, 0f, 5);
            Material glass = BuildKit.GetMaterial("Orb_Glass_World", "PAP/Globe");
            glass.SetColor("_Tint", Hex("E2EFF4"));
            glass.SetFloat("_Fill", 0.03f);
            glass.SetFloat("_Glow", 0.6f);
            BuildKit.NoShadow(BuildKit.Part(globe, "Glass", BuildKit.SaveMesh("Orb_WorldGlobe", ball.ToMesh()), glass));
        }

        // 유리에 꼭 맞게 찬 물. 수면의 정점마다 그 자리의 진짜 물 깊이를 적어 물가가 옅어지고 포말이 인다. toSea는 구슬 속 자리를 섬들이 있는 바다로 옮긴다
        private static Mesh CreateGlobeSea(Collider[] grounds, System.Func<Vector3, Vector3> toSea)
        {
            const int cells = 200, around = 96, rings = 20;
            const float inside = 0.985f, deepest = 12f, skyHeight = 60f;
            float brim = Mathf.Asin(-SeaInGlobe / inside), radius = Mathf.Cos(brim) * inside;
            var places = new List<Vector3>();
            var normals = new List<Vector3>();
            var data = new List<Vector2>();
            var triangles = new List<int>();
            Physics.SyncTransforms();

            float DepthAt(Vector3 at)
            {
                Vector3 sea = toSea(at);
                var ray = new Ray(new Vector3(sea.x, skyHeight, sea.z), Vector3.down);
                float depth = deepest;
                foreach (Collider ground in grounds)
                    if (ground.Raycast(ray, out RaycastHit hit, skyHeight * 2f)) depth = Mathf.Min(depth, -hit.point.y);
                return depth;
            }

            for (int z = 0; z <= cells; z++)
                for (int x = 0; x <= cells; x++)
                {
                    Vector2 flat = Vector2.ClampMagnitude(new Vector2(x, z) / cells * 2f - Vector2.one, 1f) * radius;
                    var at = new Vector3(flat.x, -SeaInGlobe, flat.y);
                    places.Add(at);
                    normals.Add(Vector3.up);
                    data.Add(new Vector2(DepthAt(at), 1f));
                }

            for (int z = 0; z < cells; z++)
                for (int x = 0; x < cells; x++)
                {
                    int a = z * (cells + 1) + x, b = a + cells + 1;
                    triangles.AddRange(new[] { a, b, b + 1, a, b + 1, a + 1 });
                }

            int first = places.Count;
            for (int ring = 0; ring <= rings; ring++)
                for (int i = 0; i <= around; i++)
                {
                    float down = ring / (float)rings, angle = Mathf.Lerp(brim, -Mathf.PI * 0.5f, down), turn = i * Mathf.PI * 2f / around;
                    var way = new Vector3(Mathf.Cos(turn) * Mathf.Cos(angle), Mathf.Sin(angle), Mathf.Sin(turn) * Mathf.Cos(angle));
                    places.Add(way * inside);
                    normals.Add(way);
                    data.Add(new Vector2(down, 0f));
                }

            for (int ring = 0; ring < rings; ring++)
                for (int i = 0; i < around; i++)
                {
                    int a = first + ring * (around + 1) + i, b = a + around + 1;
                    triangles.AddRange(new[] { a, a + 1, b + 1, a, b + 1, b });
                }

            var mesh = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(places);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, data);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        // 거북이가 걷는 z = 0 둘레는 평평하고, 양옆으로 갈수록 언덕이 된다
        private static float FieldHeight(Vector2 p)
        {
            float away = Mathf.Clamp01((Mathf.Abs(p.y) - 9f) / 46f), side = Mathf.Abs(p.y);
            float roll = (Mathf.PerlinNoise(p.x * 0.08f + 9f, p.y * 0.08f + 40f) - 0.5f) * 2.4f * Mathf.Clamp01((side - 5f) / 6f);
            float ridge = Mathf.PerlinNoise(p.x * 0.026f + 5f, p.y * 0.026f + 40f) * 15f * Mathf.Clamp01((side - 22f) / 30f);
            return away * away * 8f + roll + ridge;
        }

        private static void BuildField(Transform root)
        {
            var mesh = new LowPolyMesh();
            const int count = 90;
            Vector3 At(int x, int z)
            {
                Vector2 p = new Vector2(x - count * 0.5f, z - count * 0.5f) / count * FieldSize * 2f;
                return new Vector3(p.x, FieldHeight(p), p.y);
            }

            Color Tone(Vector3 at) => Color.Lerp(Hex("4F6D2E"), Hex("87964A"), Mathf.PerlinNoise(at.x * 0.07f + 53f, at.z * 0.07f + 50f) * 0.7f + Mathf.PerlinNoise(at.x * 0.31f + 50f, at.z * 0.31f + 57f) * 0.3f);
            for (int x = 0; x < count; x++)
                for (int z = 0; z < count; z++)
                {
                    Vector3 a = At(x, z), b = At(x, z + 1), c = At(x + 1, z + 1), d = At(x + 1, z);
                    Color ta = Tone(a), tb = Tone(b), tc = Tone(c), td = Tone(d);
                    mesh.GroundTri(a, b, c, Vector3.up, Vector3.up, Vector3.up, ta, tb, tc, 1f, 1f, 1f, Vector2.zero, Vector2.zero, Vector2.zero);
                    mesh.GroundTri(a, c, d, Vector3.up, Vector3.up, Vector3.up, ta, tc, td, 1f, 1f, 1f, Vector2.zero, Vector2.zero, Vector2.zero);
                }

            BuildKit.Part(root, "Field", BuildKit.SaveMesh("Orb_EndingField", mesh.ToMesh(true)), OrbWorlds.GroundOf("Island_Plains"));
            var random = new System.Random(4);
            // 걷는 길 둘레는 낮은 풀과 꽃, 먼 언덕은 나무와 덤불. 나무는 구슬 뒤에 비쳐 섬을 가리지 않게 멀리 둔다. 카메라가 있는 +z 쪽에는 앞을 가릴 것을 두지 않는다
            Scatter(root, random, new[] { "TallGrass", "Grass", "Flower_White", "Grass", "Flower_Violet", "Grass", "TallGrass" }, 420, 46f, -40f, 24f, 3.6f, 1.3f, 1.9f);
            Scatter(root, random, new[] { "Bush", "Fern", "Boulder_Slate", "Bush", "Thicket" }, 40, 60f, -46f, -15f, 15f, 1.5f, 2.3f);
            Scatter(root, random, new[] { "Tree_A", "Tree_B", "Tree_A", "Tree_Autumn", "Tree_B" }, 64, 90f, -80f, -30f, 30f, 2.1f, 3.2f);
        }

        // clear는 거북이가 걷는 길에서 비워 두는 폭
        private static void Scatter(Transform root, System.Random random, string[] kinds, int count, float wide, float back, float front, float clear, float small, float large)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 p = new Vector2(Range(random, -wide, wide), Range(random, back, front));
                float turn = Range(random, 0f, 360f), size = Range(random, small, large);
                if (Mathf.Abs(p.y) < clear) continue;
                GameObject plant = BuildKit.Spawn(OrbKit.Prop(kinds[i % kinds.Length]), root);
                plant.transform.localPosition = new Vector3(p.x, FieldHeight(p) - 0.1f, p.y);
                plant.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
                plant.transform.localScale = Vector3.one * size;
            }
        }

        // 구슬 바깥 세상의 하늘. 게임 속 바다의 배경색과 달라야 다른 세상에 나온 것이 느껴진다
        private static void BuildSky(Transform root)
        {
            const int sides = 32, rows = 10;
            Color low = Hex("B9CBCB").linear, high = Hex("4F83AC").linear;
            Vector3 At(int i, int row) => Quaternion.Euler(-Mathf.Lerp(-8f, 90f, row / (float)rows), i * 360f / sides, 0f) * Vector3.forward * SkyRadius;
            Color Tone(int row) => Color.Lerp(low, high, Mathf.Sqrt(Mathf.Clamp01((row - 0.8f) / (rows - 0.8f))));
            var vertices = new System.Collections.Generic.List<Vector3>();
            var colors = new System.Collections.Generic.List<Color>();
            var triangles = new System.Collections.Generic.List<int>();
            for (int row = 0; row <= rows; row++)
                for (int i = 0; i <= sides; i++)
                {
                    vertices.Add(At(i, row));
                    colors.Add(Tone(row));
                    if (row == rows || i == sides) continue;
                    int a = row * (sides + 1) + i, b = a + sides + 1;
                    triangles.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 });
                }

            var sky = new Mesh { vertices = vertices.ToArray(), colors = colors.ToArray(), triangles = triangles.ToArray() };
            sky.RecalculateBounds();
            Material paint = BuildKit.GetMaterial("Orb_EndingSky", "Universal Render Pipeline/Particles/Unlit");
            paint.SetFloat("_Cull", 0f);
            BuildKit.NoShadow(BuildKit.Part(root, "Sky", BuildKit.SaveMesh("Orb_EndingSky", sky), paint));
        }
    }
}
