using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>
    /// 섬·거북이·물건 프리팹과 씬을 만든다.
    /// 다시 실행하면 프리팹과 씬을 덮어쓰므로 손으로 고친 뒤에는 실행하지 않는다.
    /// </summary>
    public static class WorldBuilder
    {
        private const string ScenePath = BuildKit.Root + "/Scenes/PAP_World.unity";
        private const float OverviewDistance = 228f;
        private const float OverviewPitch = 74f;
        private const float EndingDistance = 560f;
        private const float EndingPitch = 48f;
        private const float EndingFov = 35f;
        private const float FarPlane = 1400f;
        internal const float ViewAspect = 16f / 9f;

        // 거북이가 떠 있는, 다섯 섬으로 둘러싸인 한가운데 바다
        private static readonly Vector3 HubPoint = new Vector3(0f, 0f, -15f);
        // 마지막 장면에서 섬들을 두르는 등딱지의 반지름
        private static readonly Vector2 ShellSize = new Vector2(152f, 130f);

        /// <summary>해의 기울기와 방향. 동굴 천장의 구멍도 이 각도에 맞춰 뚫는다.</summary>
        public static readonly Vector3 SunAngles = new Vector3(38f, -52f, 0f);

        public static readonly Dictionary<string, GameObject> Props = new Dictionary<string, GameObject>();

        [MenuItem("PAP/월드 다시 만들기 (프리팹·씬 덮어씀)")]
        private static void BuildFromMenu()
        {
            bool confirmed = EditorUtility.DisplayDialog("월드 다시 만들기",
                "PAP 폴더의 섬·거북이·물건 프리팹과 PAP_World 씬을 새로 만듭니다.\n직접 고친 내용은 사라집니다.", "만들기", "취소");
            if (confirmed && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Build();
        }

        public static void Build()
        {
            foreach (string folder in new[] { "Materials", "Meshes", "Textures", "Prefabs", "Prefabs/Props", "Prefabs/Islands", "Scenes", "Settings", "Animations" })
                BuildKit.EnsureFolder(folder);

            BuildKit.CreateMaterials();
            CreateProps();
            GameObject jar = ActorBuilder.CreateJar(), turtle = ActorBuilder.CreateTurtle();
            // 지하는 지도에 없는 여섯째 땅이다. 언제나 맨 뒤에 둔다
            List<IslandPlan> plans = IslandPlans.All();
            plans.Add(UnderPlan.Create());
            List<GameObject> islands = plans.Select(CreateIsland).ToList();
            CreateScene(plans, islands, turtle, jar);
            AssetDatabase.SaveAssets();
        }

        /// <summary>소품만 새로 만든다. 구슬 씬은 만들어 둔 소품을 가져다 쓰므로, PropModels를 고치면 구슬 씬보다 먼저 실행한다.</summary>
        [MenuItem("PAP/소품 다시 만들기 (소품 프리팹 덮어씀)")]
        public static void BuildProps()
        {
            BuildKit.CreateMaterials();
            CreateProps();
            AssetDatabase.SaveAssets();
        }

        // ---------------------------------------------------------------- 섬 프리팹

        private static Material GroundMaterial(string island)
        {
            (Surface ground, Surface path) = island switch
            {
                "Desert" => (Surface.Sand, Surface.Dirt),
                "Ice" => (Surface.Snow, Surface.Stone),
                "Volcano" => (Surface.Ash, Surface.Dirt),
                "Under" => (Surface.Stone, Surface.Stone),
                _ => (Surface.Grass, Surface.Dirt)
            };
            return BuildKit.Ground("Ground_" + island, ground, path);
        }

        private static GameObject CreateIsland(IslandPlan plan)
        {
            var root = new GameObject(plan.Name);
            var island = root.AddComponent<Island>();

            GameObject terrain = BuildKit.Part(root.transform, "Terrain", BuildKit.SaveMesh(plan.Name + "_Terrain", plan.BuildTerrain()), GroundMaterial(plan.Name.Replace("Island_", "")));
            var terrainCollider = terrain.AddComponent<MeshCollider>();
            GameObject hover = BuildKit.Part(root.transform, "HoverRing", BuildKit.SaveMesh(plan.Name + "_Ring", plan.BuildHoverRing()), BuildKit.Ring);
            BuildKit.NoShadow(hover);
            hover.SetActive(false);
            var wall = new GameObject("TurtleWall") { layer = BuildKit.WallLayer };
            wall.transform.SetParent(root.transform, false);
            wall.AddComponent<MeshCollider>().sharedMesh = BuildKit.SaveMesh(plan.Name + "_Wall", plan.BuildWalls());

            var site = new IslandSite(plan, root.transform);
            GimmickBuilder.Build(site);
            new IslandDresser(plan, root.transform, Props).Dress();

            Vector2 inward = (plan.BeachIn - plan.BeachOut).normalized;
            Transform spawn = BuildKit.Child(root.transform, "SpawnPoint", plan.OnGround(plan.Shore + inward * 2.4f, 0.05f));
            spawn.localRotation = Quaternion.LookRotation(new Vector3(inward.x, 0f, inward.y));
            Transform shore = BuildKit.Child(root.transform, "ShorePoint", plan.OnGround(plan.Shore));

            var points = new List<Vector3>();
            var zones = new List<int>();
            plan.BakeWalk(points, zones);
            WalkPruner.Prune(root.transform, spawn.localPosition, plan.Starts.Select(start => plan.OnGround(start)).ToList(), points, zones);
            foreach ((Vector3 point, string zone) in plan.Rests)
            {
                points.Add(point);
                zones.Add(plan.LockedAreas.FindIndex(locked => locked.Name == zone));
            }

            foreach (River river in root.GetComponentsInChildren<River>()) MoveLanding(river, points, zones);

            BuildKit.SetFields(island, ("terrain", terrainCollider), ("spawnPoint", spawn), ("shorePoint", shore), ("hoverRing", hover));
            BuildKit.SetArray(island, "zones", site.Zones);
            CoverGaps(plan, points);
            BuildKit.SetArray(island, "cameraAreas", plan.Rooms.Select(room => CreateRoom(root.transform, room)).ToList());
            SetWalkPoints(island, points, zones);
            return BuildKit.SavePrefab(root, "Islands/" + plan.Name);
        }

        // 구역 하나가 한 화면에 들어오는 거리에 고정 카메라를 둔다
        internal static CameraArea CreateRoom(Transform root, IslandPlan.Room room)
        {
            var center = new Vector3(room.Center.x, room.Height, room.Center.y);
            Transform holder = BuildKit.Child(root, "Area_" + room.Name, Vector3.zero);
            holder.gameObject.layer = BuildKit.TurtleLayer;
            var box = holder.gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = center + new Vector3(room.ZoneOffset.x, 0f, room.ZoneOffset.y);
            Vector2 zone = room.Zone ?? room.Half;
            box.size = new Vector3(zone.x * 2f, 0.5f, zone.y * 2f);
            var area = holder.gameObject.AddComponent<CameraArea>();
            BuildKit.SetFields(area, ("area", box), ("shot", BuildKit.CreateShot(holder, "CM " + room.Name, center + Vector3.back * room.Lower, RoomDistance(room), room.Pitch, 0)));
            BuildKit.SetFlag(area, "isIndoor", room.IsIndoor);
            return area;
        }

        private static float RoomDistance(IslandPlan.Room room) => RoomDistance(room, room.Pitch);

        /// <summary>그 각도로 기울였을 때 카메라가 놓이는 자리.</summary>
        internal static Vector3 EyeOf(IslandPlan.Room room, float pitch) =>
            new Vector3(room.Center.x, room.Height, room.Center.y - room.Lower) - Quaternion.Euler(pitch, 0f, 0f) * Vector3.forward * RoomDistance(room, pitch);

        private static float RoomDistance(IslandPlan.Room room, float pitch)
        {
            float half = Mathf.Tan(BuildKit.AreaFov * 0.5f * Mathf.Deg2Rad);
            return Mathf.Max(room.Half.x / (half * ViewAspect), room.Half.y * Mathf.Sin(pitch * Mathf.Deg2Rad) / half * room.Margin);
        }

        private static float RoomMargin(IslandPlan.Room room, Vector3 point)
        {
            if (room.IsIndoor)
            {
                Vector2 zone = room.Zone ?? room.Half;
                return Mathf.Abs(point.x - room.Center.x - room.ZoneOffset.x) < zone.x && Mathf.Abs(point.z - room.Center.y - room.ZoneOffset.y) < zone.y ? 1f : -1f;
            }

            Quaternion look = Quaternion.Euler(room.Pitch, 0f, 0f);
            Vector3 eye = new Vector3(room.Center.x, room.Height, room.Center.y) - look * Vector3.forward * RoomDistance(room);
            return CameraArea.GetMargin(eye, look, BuildKit.AreaFov, point, ViewAspect);
        }

        // 거북이가 갈 수 있는데 어느 화면에도 넉넉히 잡히지 않는 땅이 없어질 때까지, 가장 많이 메우는 자리에 카메라를 더한다
        internal static void CoverGaps(IslandPlan plan, List<Vector3> walkPoints, float halfX = 14f, float halfZ = 10f)
        {
            // 화면을 넘기는 기준(Island.EdgeMargin)보다 여유 있게 잡는다
            const float enough = 0.28f;
            var points = new List<Vector3>(walkPoints);
            foreach (IslandPlan.Passage way in plan.Passages)
                for (float t = 0f; t <= 1f; t += 0.1f)
                {
                    Vector2 p = Vector2.Lerp(way.A, way.B, t);
                    points.Add(new Vector3(p.x, Mathf.Max(plan.Height(way.A), plan.Height(way.B)), p.y));
                }

            for (float t = 0f; t <= 1f; t += 0.1f) points.Add(plan.OnGround(Vector2.Lerp(plan.BeachIn, plan.Shore, t)));

            List<Vector3> gaps = points.Where(point => plan.Rooms.All(room => RoomMargin(room, point) < enough)).ToList();
            for (int count = 1; gaps.Count > 0; count++)
            {
                IslandPlan.Room best = null;
                int bestCovered = 0;
                for (int i = 0; i < gaps.Count; i += 3)
                {
                    var room = new IslandPlan.Room { Name = "Extra" + count, Center = new Vector2(gaps[i].x, gaps[i].z), Half = new Vector2(halfX, halfZ), Height = gaps[i].y, Pitch = 52f };
                    int covered = gaps.Count(point => RoomMargin(room, point) >= enough);
                    if (covered <= bestCovered) continue;
                    (best, bestCovered) = (room, covered);
                }

                plan.Rooms.Add(best);
                gaps.RemoveAll(point => RoomMargin(best, point) >= enough);
            }
        }

        // 강 끝에서 가장 가까운, 처음부터 걸어갈 수 있는 자리
        private static void MoveLanding(River river, List<Vector3> points, List<int> zones)
        {
            var landing = (Transform)new SerializedObject(river).FindProperty("landing").objectReferenceValue;
            landing.localPosition = points.Where((_, i) => zones[i] < 0).OrderBy(point => (point - landing.localPosition).sqrMagnitude).First();
        }

        private static void SetWalkPoints(Island island, List<Vector3> points, List<int> zones)
        {
            var serialized = new SerializedObject(island);
            SerializedProperty walkPoints = serialized.FindProperty("walkPoints"), walkZones = serialized.FindProperty("walkZones");
            walkPoints.arraySize = walkZones.arraySize = points.Count;
            for (int i = 0; i < points.Count; i++)
            {
                walkPoints.GetArrayElementAtIndex(i).vector3Value = points[i];
                walkZones.GetArrayElementAtIndex(i).intValue = zones[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateProps()
        {
            Props.Clear();
            foreach (KeyValuePair<string, PropModels.Prop> pair in PropModels.All())
            {
                var holder = new GameObject("Holder");
                GameObject prop = BuildKit.Model(holder.transform, pair.Key, "Prop_" + pair.Key, Vector3.zero, 0f, pair.Value.Build);
                prop.transform.SetParent(null);
                Object.DestroyImmediate(holder);
                if (pair.Value.Solid == PropModels.Solid.Trunk)
                {
                    var capsule = prop.AddComponent<CapsuleCollider>();
                    capsule.radius = pair.Value.Radius;
                    capsule.height = pair.Value.Height + pair.Value.Radius;
                    capsule.center = Vector3.up * (pair.Value.Height * 0.5f);
                }
                else if (pair.Value.Solid == PropModels.Solid.Round)
                {
                    var sphere = prop.AddComponent<SphereCollider>();
                    sphere.radius = pair.Value.Radius;
                    sphere.center = Vector3.up * pair.Value.Height;
                }

                Props[pair.Key] = BuildKit.SavePrefab(prop, "Props/" + pair.Key);
            }
        }

        // ---------------------------------------------------------------- 씬

        private static void CreateScene(List<IslandPlan> plans, List<GameObject> prefabs, GameObject turtlePrefab, GameObject jarPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Transform world = new GameObject("World").transform;
            var islands = new List<Island>();
            for (int i = 0; i < plans.Count; i++)
            {
                GameObject island = BuildKit.Spawn(prefabs[i], world);
                island.transform.position = new Vector3(plans[i].Center.x, 0f, plans[i].Center.y);
                islands.Add(island.GetComponent<Island>());
            }

            BuildKit.NoShadow(BuildKit.Part(world, "Sea", BuildKit.SaveMesh("Sea", CreateSea()), BuildKit.Sea));
            PlaceSeaRocks(world, plans.Where(plan => plan.Cave == null).ToList());
            ConnectPassages(islands);

            Transform hub = BuildKit.Child(null, "HubPoint", HubPoint);
            hub.rotation = Quaternion.Euler(0f, 180f, 0f);
            GameObject turtle = BuildKit.Spawn(turtlePrefab, null);
            turtle.transform.SetPositionAndRotation(hub.position, hub.rotation);
            Jar jar = ConnectStory(plans, islands, jarPrefab);

            IslandCamera islandCamera = CreateCamera();
            CreateLighting();
            CreateJarIcon(islandCamera, jar);
            ConnectEnding(islands, islandCamera);

            var map = new GameObject("WorldMap").AddComponent<WorldMap>();
            BuildKit.SetFields(map, ("islandCamera", islandCamera), ("turtle", turtle.GetComponent<Turtle>()), ("hubPoint", hub), ("jar", jar), ("jarGlint", BuildKit.CreateGlint(null)),
                ("fade", CreateFade()), ("caveMouth", islands[3].transform.Find("ThinFloor")));
            BuildKit.SetArray(map, "islands", islands.Where((_, i) => plans[i].Cave == null).ToList());
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        // 땅 위와 지하의 계단과 구멍을 같은 이름끼리 잇는다
        private static void ConnectPassages(List<Island> islands)
        {
            foreach (Island island in islands)
                foreach (Passageway way in island.GetComponentsInChildren<Passageway>(true))
                {
                    string arrival = way.name.Replace("Way_", "Arrive_");
                    Island destination = islands.First(other => other != island && other.transform.Find(arrival) != null);
                    BuildKit.SetFields(way, ("destination", destination), ("arrival", destination.transform.Find(arrival)));
                }
        }

        // 떨어지거나 지하를 오갈 때 화면을 덮는 검은 막
        internal static ScreenFade CreateFade()
        {
            var holder = new GameObject("FadeCanvas", typeof(Canvas));
            var canvas = holder.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var cover = new GameObject("Cover", typeof(Image)).GetComponent<Image>();
            cover.transform.SetParent(holder.transform, false);
            cover.rectTransform.anchorMin = Vector2.zero;
            cover.rectTransform.anchorMax = Vector2.one;
            cover.rectTransform.sizeDelta = Vector2.zero;
            cover.color = Color.clear;
            cover.raycastTarget = false;
            cover.enabled = false;
            var fade = holder.AddComponent<ScreenFade>();
            BuildKit.SetFields(fade, ("cover", cover));
            return fade;
        }

        // 항아리를 놓고, 섬을 넘나드는 장치들을 잇는다
        private static Jar ConnectStory(List<IslandPlan> plans, List<Island> islands, GameObject jarPrefab)
        {
            Transform river = islands[2].transform, desert = islands[1].transform;
            GameObject jar = BuildKit.Spawn(jarPrefab, null);
            jar.transform.position = river.position + plans[2].OnGround(IslandPlans.JarSpot, ActorBuilder.JarHeight + 0.02f);

            BuildKit.SetFields(new GameObject("FloodStory").AddComponent<FloodStory>(),
                ("dam", river.GetComponentInChildren<Dam>()), ("bloom", desert.GetComponentInChildren<DesertBloom>()), ("damScene", FindScene(river, "DamScene")), ("desertScene", FindScene(desert, "DesertScene")));

            // 항아리를 주고받는 길목. 0 평지, 1 사막, 2 강, 3 얼음, 4 화산. 화산에서 강으로는 절벽 위에서 내려 던지기만 한다
            int[][] straits = { new[] { 1, 2 }, new[] { 0, 2, 3 }, new[] { 0, 1 }, new[] { 1, 4 }, new[] { 3 } };
            for (int i = 0; i < straits.Length; i++) BuildKit.SetArray(islands[i], "neighbours", straits[i].Select(n => (Object)islands[n]).ToList());
            BuildKit.SetFields(islands[4], ("belowCliff", islands[2]));

            // 두 섬을 잇는 굴은 한쪽을 깨면 양쪽이 함께 뚫린다
            BurrowPlug[] plugs = islands.SelectMany(island => island.GetComponentsInChildren<BurrowPlug>()).ToArray();
            foreach (BurrowPlug plug in plugs) BuildKit.SetFields(plug, ("other", plugs.First(p => p != plug && p.name == plug.name)));
            return jar.GetComponent<Jar>();
        }

        // 봉화의 차례: 강, 평지, 사막, 얼음. 석판 그림 속 불꽃의 차례와 같다
        private static void ConnectEnding(List<Island> islands, IslandCamera islandCamera)
        {
            Transform ice = islands[3].transform;
            List<Island> lit = new[] { 2, 0, 1, 3 }.Select(i => islands[i]).ToList();
            WorldTurtle worldTurtle = WorldTurtleBuilder.Create(null, Vector3.zero, ShellSize);
            Transform holder = BuildKit.Child(null, "EndingScene", Vector3.zero);
            var scene = holder.gameObject.AddComponent<Cutscene>();
            CinemachineCamera shot = BuildKit.CreateShot(holder, "CM Ending", new Vector3(0f, 0f, -34f), EndingDistance, EndingPitch, 0);
            shot.Lens.FieldOfView = EndingFov;
            shot.Lens.FarClipPlane = FarPlane;
            BuildKit.SetFields(scene, ("shot", shot));

            var story = new GameObject("BeaconStory").AddComponent<BeaconStory>();
            BuildKit.SetFields(story, ("tablet", ice.GetComponentInChildren<FrozenTablet>()), ("tabletScene", FindScene(ice, "TabletScene")),
                ("worldTurtle", worldTurtle), ("endingScene", scene), ("islandCamera", islandCamera));
            BuildKit.SetArray(story, "beacons", lit.Select(island => (Object)island.GetComponentInChildren<Beacon>()).ToList());
            BuildKit.SetArray(story, "beaconScenes", lit.Select(island => (Object)FindScene(island.transform, "BeaconScene")).ToList());
        }

        private static Cutscene FindScene(Transform island, string name) => island.GetComponentsInChildren<Cutscene>(true).First(cutscene => cutscene.name == name);

        // 물결이 실제로 출렁이도록 촘촘한 격자로 만들고, 바깥은 멀리까지 넓게 편다
        internal static Mesh CreateSea()
        {
            const int cells = 240;
            const float inner = 1.6f;
            var points = new Vector3[(cells + 1) * (cells + 1)];
            var triangles = new int[cells * cells * 6];
            float Spread(int i)
            {
                float t = i - cells * 0.5f, far = Mathf.Max(0f, Mathf.Abs(t) - 106f);
                return t * inner + Mathf.Sign(t) * far * far * 2f;
            }

            for (int z = 0, v = 0; z <= cells; z++)
                for (int x = 0; x <= cells; x++, v++) points[v] = new Vector3(Spread(x), 0f, Spread(z));
            for (int z = 0, t = 0; z < cells; z++)
            {
                for (int x = 0; x < cells; x++, t += 6)
                {
                    int a = z * (cells + 1) + x, b = a + cells + 1;
                    (triangles[t], triangles[t + 1], triangles[t + 2]) = (a, b, b + 1);
                    (triangles[t + 3], triangles[t + 4], triangles[t + 5]) = (a, b + 1, a + 1);
                }
            }

            var mesh = new Mesh { vertices = points, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void PlaceSeaRocks(Transform world, List<IslandPlan> plans)
        {
            Transform holder = BuildKit.Child(world, "SeaRocks", Vector3.zero);
            var random = new System.Random(5);
            for (int attempt = 0, done = 0; attempt < 1800 && done < 40; attempt++)
            {
                var p = new Vector2(Range(random, -138f, 138f), Range(random, -116f, 116f));
                float nearest = plans.Max(plan => plan.Inland(p - plan.Center));
                if (nearest > -5f || nearest < -16f || Vector2.Distance(p, new Vector2(HubPoint.x, HubPoint.z)) < 14f) continue;
                GameObject rock = BuildKit.Spawn(Props["SeaRock"], holder);
                rock.transform.localPosition = new Vector3(p.x, -0.1f, p.y);
                rock.transform.localRotation = Quaternion.Euler(0f, Range(random, 0f, 360f), 0f);
                rock.transform.localScale = Vector3.one * Range(random, 1f, 2.6f);
                done++;
            }
        }

        private static IslandCamera CreateCamera()
        {
            CinemachineCamera overview = BuildKit.CreateVirtualCamera("CM Overview", 50f, 20);
            overview.transform.rotation = Quaternion.Euler(OverviewPitch, 0f, 0f);
            overview.transform.position = new Vector3(0f, 0f, -7f) - overview.transform.forward * OverviewDistance;

            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Hex("35586B");
            camera.farClipPlane = FarPlane;
            camera.fieldOfView = 50f;
            camera.transform.SetPositionAndRotation(overview.transform.position, overview.transform.rotation);
            UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.requiresDepthTexture = true;
            data.requiresColorTexture = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            var brain = cameraObject.AddComponent<CinemachineBrain>();
            var islandCamera = cameraObject.AddComponent<IslandCamera>();
            BuildKit.SetFields(islandCamera, ("view", camera), ("brain", brain), ("overviewCamera", overview));
            return islandCamera;
        }

        // 던진 항아리가 화면 밖에 있을 때 가장자리에 뜨는 흰 그림과 화살촉
        private static void CreateJarIcon(IslandCamera islandCamera, Jar jar)
        {
            var holder = new GameObject("JarIconCanvas", typeof(Canvas), typeof(CanvasScaler));
            holder.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = holder.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            Image icon = Mark(holder.transform, "JarIcon", 78f, TextureFactory.JarMark(BuildKit.Root + "/Textures/JarMark.png"));
            Image arrow = Mark(icon.transform, "Arrow", 46f, TextureFactory.ArrowMark(BuildKit.Root + "/Textures/ArrowMark.png"));
            BuildKit.SetFields(holder.AddComponent<JarIcon>(), ("islandCamera", islandCamera), ("jar", jar), ("canvas", (RectTransform)holder.transform), ("icon", icon), ("arrow", arrow));

            Image Mark(Transform parent, string name, float size, Sprite sprite)
            {
                var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
                image.transform.SetParent(parent, false);
                image.rectTransform.sizeDelta = Vector2.one * size;
                image.sprite = sprite;
                image.raycastTarget = false;
                image.enabled = false;
                return image;
            }
        }

        internal static void CreateLighting(string profile = "PAP_PostProcess")
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.92f, 0.80f);
            sun.intensity = 1.8f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 1f;
            sun.transform.rotation = Quaternion.Euler(SunAngles);

            var volume = new GameObject("PostProcess").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = CreateProfile(profile);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.36f, 0.42f, 0.52f);
            RenderSettings.skybox = null;
            RenderSettings.fog = false;
        }

        private static VolumeProfile CreateProfile(string name)
        {
            string path = $"{BuildKit.Root}/Settings/{name}.asset";
            AssetDatabase.DeleteAsset(path);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);

            profile.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            var bloom = profile.Add<Bloom>();
            bloom.threshold.Override(1.1f);
            bloom.intensity.Override(0.5f);
            bloom.scatter.Override(0.65f);
            var grade = profile.Add<ColorAdjustments>();
            grade.postExposure.Override(0.45f);
            grade.contrast.Override(8f);
            grade.saturation.Override(-10f);
            var split = profile.Add<SplitToning>();
            split.shadows.Override(new Color(0.46f, 0.50f, 0.55f));
            split.highlights.Override(new Color(0.54f, 0.51f, 0.47f));
            var vignette = profile.Add<Vignette>();
            vignette.intensity.Override(0.24f);
            vignette.smoothness.Override(0.5f);
            foreach (VolumeComponent component in profile.components)
            {
                component.hideFlags = HideFlags.HideInHierarchy;
                AssetDatabase.AddObjectToAsset(component, profile);
            }

            EditorUtility.SetDirty(profile);
            return profile;
        }
    }
}
