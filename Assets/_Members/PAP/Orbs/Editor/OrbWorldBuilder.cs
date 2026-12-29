using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;
using Object = UnityEngine.Object;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// '구슬 세계' 씬을 만든다. IsleRecipe를 물려받은 섬을 모두 찾아 짓는다. 다시 실행하면 씬을 덮어쓴다.
    /// 다른 씬(PAP_World, PAP_TinyWorlds, PAP_MergeIslands)은 건드리지 않는다.
    /// </summary>
    public static class OrbWorldBuilder
    {
        private const string SeaWall = "SeaWall";
        private const string ScenePath = BuildKit.Root + "/Scenes/PAP_OrbWorld.unity";
        private const float FarPlane = 1600f;
        // 조각까지 붙은 섬 전체가 한 화면에 들어오는 거리. 폭에 견준 값이다
        private const float WholePerWidth = 0.8f;
        // 길을 비추는 화면 하나의 반폭
        private const float GapHalfX = 11f, GapHalfZ = 8f;
        private const float OverviewFov = 50f, OverviewPitch = 70f;
        // 섬 한가운데에서 가장자리까지, 그리고 전체 지도에서 보이는 폭에 견준 카메라 거리
        private const float IsleHalfWidth = 62f, IsleHalfDepth = 52f, DistancePerWidth = 0.755f, ScreenShape = 1.6f, SeaPerDistance = 0.0054f;

        private class Isle
        {
            public IsleRecipe Recipe;
            public Island Island;
            public IslandPlan Plan;
            public IslandSite Site;
            public IsleParts Parts;
        }

        [MenuItem("PAP/구슬 세계 씬 다시 만들기 (씬 덮어씀)")]
        private static void BuildFromMenu()
        {
            bool confirmed = EditorUtility.DisplayDialog("구슬 세계 씬 다시 만들기", "PAP_OrbWorld 씬을 새로 만듭니다.\n그 씬에서 직접 고친 내용은 사라집니다.", "만들기", "취소");
            if (confirmed && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Build();
        }

        public static void Build()
        {
            BuildKit.CreateMaterials();
            SoundBuilder.Prepare();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Transform world = new GameObject("World").transform;
            Isle[] isles = TypeCache.GetTypesDerivedFrom<IsleRecipe>().Where(type => !type.IsAbstract).Select(type => (IsleRecipe)Activator.CreateInstance(type)).OrderBy(recipe => recipe.Order).Select(recipe => Create(world, recipe)).ToArray();
            Isle plain = isles[0];

            // 구슬 속에는 그 섬에서 그 구슬로 만나는 세계가 작게 들어 있다
            var orbs = new List<WorldOrb>();
            foreach (Isle isle in isles)
            {
                OrbWorlds inside = isle.Parts.Worlds[(int)isle.Recipe.Orb];
                orbs.Add(inside == null ? null : OrbKit.Orb(isle.Recipe.Orb, inside, isle.Recipe.Glass));
                if (orbs[^1] != null) OrbKit.Haunt(isle.Parts.Heart, orbs[^1]);
            }

            foreach (Isle isle in isles) isle.Island.transform.position = Straits.PlaceOf(isle.Recipe.Name);
            foreach (Isle isle in isles)
                foreach ((LaunchSpot spot, string target) in isle.Parts.Launches) Aim(spot, isles.FirstOrDefault(other => other.Recipe.Name == target), isle);
            WorldOrb plainOrb = orbs[0];
            for (int i = 1; i < isles.Length; i++)
            {
                if (orbs[i] == null) continue;
                orbs[i].transform.position = isles[i].Parts.Treasure.position + Vector3.up * 0.5f;
                BuildKit.SetFields(orbs[i], ("cage", isles[i].Parts.Cage));
            }

            // 섬이 모두 들어오는 전체 지도
            float left = isles.Min(isle => isle.Island.transform.position.x) - IsleHalfWidth, right = isles.Max(isle => isle.Island.transform.position.x) + IsleHalfWidth;
            float near = isles.Min(isle => isle.Island.transform.position.z) - IsleHalfDepth, back = isles.Max(isle => isle.Island.transform.position.z) + IsleHalfDepth;
            Vector3 center = new Vector3((left + right) * 0.5f, 0f, (near + back) * 0.5f);
            float distance = Mathf.Max(right - left, (back - near) * ScreenShape) * DistancePerWidth;

            GameObject sea = BuildKit.Part(world, "Sea", BuildKit.SaveMesh("Orb_Sea", WorldBuilder.CreateSea()), BuildKit.Sea);
            sea.transform.position = center;
            sea.transform.localScale = new Vector3(distance * SeaPerDistance, 1f, distance * SeaPerDistance);
            BuildKit.NoShadow(sea);

            Transform hub = BuildKit.Child(null, "HubPoint", Straits.Hub);
            hub.rotation = Quaternion.Euler(0f, 180f, 0f);
            GameObject turtle = BuildKit.Spawn(AssetDatabase.LoadAssetAtPath<GameObject>(BuildKit.Root + "/Prefabs/Turtle.prefab"), null);
            turtle.transform.SetPositionAndRotation(hub.position, hub.rotation);

            IslandPlan plan = plain.Plan;
            Vector2 inland = (plan.BeachIn - plan.BeachOut).normalized;
            Transform from = BuildKit.Child(plain.Island.transform, "DriftFrom", new Vector3(plan.Shore.x - inland.x * 15f - 3f, 0f, plan.Shore.y - inland.y * 15f));
            Transform to = BuildKit.Child(plain.Island.transform, "DriftTo", plan.OnGround(plan.Shore + inland * 5.6f + V(1.6f, 0f)));
            plainOrb.transform.position = from.position;

            var game = new GameObject("OrbGame").AddComponent<OrbGame>();
            IslandCamera islandCamera = CreateCamera(center, distance);
            TitleScreen title = TitleBuilder.Build(center, islandCamera);
            BuildKit.SetFields(game, ("title", title), ("islandCamera", islandCamera), ("turtle", turtle.GetComponent<Turtle>()), ("hubPoint", hub), ("firstOrb", plainOrb), ("driftFrom", from), ("driftTo", to));
            BuildKit.SetArray(game, "islands", isles.Select(isle => (Object)isle.Island).ToList());
            BuildKit.SetArray(game, "seaWalls", isles.Select(isle => (Object)isle.Island.transform.Find(SeaWall).GetComponent<Collider>()).ToList());
            var mood = game.gameObject.AddComponent<OrbMood>();
            BuildKit.SetArray(mood, "isles", isles.Select(isle => (Object)isle.Island.transform).ToList());
            foreach (Isle isle in isles) BuildKit.SetFields(isle.Site.Root.GetComponentInChildren<MergeSite>(), ("mood", mood));
            OrbEnding.Build(isles.Select(isle => (isle.Island.transform, isle.Parts.Heart)).ToArray(), center, distance);
            // 구슬을 꽂기 전의 모습으로 저장한다
            foreach (OrbWorlds orb in isles.SelectMany(isle => isle.Parts.Worlds).Where(orb => orb != null)) orb.Root.gameObject.SetActive(false);
            Camera view = Camera.main;
            BuildKit.SetFields(game, ("guide", KeyGuideBuilder.Build(turtle.GetComponent<Turtle>(), plainOrb)));
            OrbSounds.Build(isles.Select(isle => isle.Island).ToArray(), isles.Select(isle => isle.Site.Root.GetComponentInChildren<MergeSite>()).ToArray(), game, turtle.transform, view);
            var progress = game.gameObject.AddComponent<Progress>();
            BuildKit.SetFields(progress, ("turtle", turtle.GetComponent<Turtle>()));
            BuildKit.SetArray(progress, "isles", isles.Select(isle => (Object)isle.Island).ToList());
            BuildKit.SetArray(progress, "sites", isles.Select(isle => (Object)isle.Site.Root.GetComponentInChildren<MergeSite>()).ToList());
            BuildKit.SetArray(progress, "hearts", isles.Select(isle => (Object)isle.Parts.Heart).ToList());
            BuildKit.SetArray(progress, "orbs", orbs.Select(orb => (Object)orb).ToList());
            BuildKit.SetArray(progress, "puzzles", isles.SelectMany(isle => isle.Parts.Puzzles).Select(puzzle => (Object)puzzle).ToList());
            BuildKit.SetArray(progress, "latches", isles.SelectMany(isle => isle.Site.Root.GetComponentsInChildren<GateLatch>(true)).Select(latch => (Object)latch).ToList());
            SetNames(progress, "ids", isles.SelectMany(isle => isle.Parts.Puzzles.Select(puzzle => isle.Recipe.Name + "/" + puzzle.name)).ToArray());
            BuildKit.SetFields(game, ("progress", progress), ("ending", Object.FindFirstObjectByType<Ending>()), ("fade", WorldBuilder.CreateFade()));
            KeepLeaves();
            WorldBuilder.CreateLighting("PAP_Orb_PostProcess");
            WorldAir air = AirBuilder.Build(turtle.transform);
            CreditsBuilder.Build(isles.Select(isle => isle.Island).ToArray(), islandCamera, air);
            TitleBuilder.TakePortraits(title, orbs);
            SettingsMenuBuilder.Build(GameObject.Find("Sun").GetComponent<Light>(), SoundBuilder.Mixer);
            ScenePacker.Pack(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
        }

        // 사막 구슬을 꽂으면 나무의 잎이 모두 진다. 마른 땅에서 사는 것들만 잎을 지킨다
        private static readonly string[] Hardy = { "Palm", "Cactus", "Agave", "Dry" };

        private static void KeepLeaves()
        {
            Material hardy = BuildKit.GetMaterial("Foliage_Hardy", "PAP/Foliage");
            hardy.CopyPropertiesFromMaterial(BuildKit.Foliage);
            hardy.SetFloat("_Wither", 0f);
            foreach (MeshRenderer look in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(look => look.sharedMaterial == BuildKit.Foliage))
                for (Transform up = look.transform; up != null; up = up.parent)
                    if (Hardy.Any(up.name.StartsWith))
                    {
                        look.sharedMaterial = hardy;
                        break;
                    }
        }

        // ---------------------------------------------------------------- 섬

        private static Isle Create(Transform world, IsleRecipe recipe)
        {
            IslandPlan plan = recipe.Plan();
            Transform root = BuildKit.Child(world, "Isle_" + recipe.Name, Vector3.zero);
            var island = root.gameObject.AddComponent<Island>();
            var site = new IslandSite(plan, root);

            // 눈에 보이는 땅은 잘린 채로, 퍼즐과 벽은 온전한 땅을 기준으로 만든다
            plan.IsCut = true;
            GameObject terrain = BuildKit.Part(root, "Terrain", BuildKit.SaveMesh(plan.Name + "_Terrain", plan.BuildTerrain()), OrbWorlds.GroundOf(plan.Theme));
            var collider = terrain.AddComponent<MeshCollider>();
            GameObject hover = BuildKit.Part(root, "HoverRing", BuildKit.SaveMesh(plan.Name + "_Ring", plan.BuildHoverRing()), BuildKit.Ring);
            BuildKit.NoShadow(hover);
            hover.SetActive(false);
            plan.IsCut = false;

            recipe.Build(site);
            Clear(site);
            IsleWorks.Sweep(site);
            IsleParts parts = IsleWorks.Connect(site, recipe);
            foreach (OrbTheme theme in Enum.GetValues(typeof(OrbTheme)))
            {
                OrbWorlds orb = parts.Worlds[(int)theme];
                if (orb == null) continue;
                recipe.Dress(orb, theme);
                PieceScenes.Fill(orb, plan);
                orb.Decorate();
            }

            plan.IsCut = true;
            Rim(site);
            OrbBloom.Plant(site, parts);
            new IslandDresser(plan, root, Props()).Dress();
            plan.IsCut = false;
            Sightlines.Clear(site, IsleLayout.Of(plan));
            OrbKit.FrameReveals(site);

            Mesh pits = Pitfalls.BuildWalls(plan, collider);
            if (pits != null) Wall(root, "PitWall", plan.Name + "_PitWall", pits);
            Wall(root, "TurtleWall", plan.Name + "_Wall", plan.BuildWalls(false));
            // 빈손이면 어디서든 바다로 뛰어들 수 있고, 구슬을 업었을 때만 막는다
            Wall(root, SeaWall, plan.Name + "_SeaWall", plan.BuildWalls(true));
            Vector2 inward = (plan.BeachIn - plan.BeachOut).normalized;
            Transform spawn = BuildKit.Child(root, "SpawnPoint", plan.OnGround(plan.Shore + inward * 2.4f, 0.05f));
            spawn.localRotation = Quaternion.LookRotation(new Vector3(inward.x, 0f, inward.y));
            Transform shore = BuildKit.Child(root, "ShorePoint", plan.OnGround(plan.Shore));
            BuildKit.SetFields(island, ("terrain", collider), ("spawnPoint", spawn), ("shorePoint", shore), ("hoverRing", hover));

            var points = new List<Vector3>();
            plan.BakeWalk(points, new List<int>());
            WorldBuilder.CoverGaps(plan, points, GapHalfX, GapHalfZ);
            Merge(site, island, parts);
            // 구슬이 있어야 나오는 판은 땅속에 숨긴 채로 저장한다
            foreach (MergePuzzle puzzle in parts.Puzzles.Where(puzzle => !puzzle.IsResident)) puzzle.Show(false);
            BuildKit.SetArray(island, "cameraAreas", IsleViews.Create(site, parts));
            return new Isle { Recipe = recipe, Island = island, Plan = plan, Site = site, Parts = parts };
        }

        private static GameObject Wall(Transform root, string name, string meshName, Mesh mesh)
        {
            var wall = new GameObject(name) { layer = BuildKit.WallLayer };
            wall.transform.SetParent(root, false);
            wall.AddComponent<MeshCollider>().sharedMesh = BuildKit.SaveMesh(meshName, mesh);
            return wall;
        }

        private static void SetNames(Object target, string field, string[] names)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty array = serialized.FindProperty(field);
            array.arraySize = names.Length;
            for (int i = 0; i < names.Length; i++) array.GetArrayElementAtIndex(i).stringValue = names[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Dictionary<string, GameObject> Props() =>
            AssetDatabase.FindAssets("t:Prefab", new[] { BuildKit.Root + "/Prefabs/Props" }).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<GameObject>).ToDictionary(prop => prop.name);

        // 빠진 자리에 걸친 섬의 구조물과 바위를 치운다. 구슬 속 땅이 그 자리에 솟는다
        private static void Clear(IslandSite site)
        {
            IslandPlan plan = site.Plan;
            var gone = new List<string>();
            foreach (MeshRenderer renderer in site.Root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (renderer == null || renderer.name is "Terrain" or "HoverRing" || renderer.bounds.size.magnitude > 60f) continue;
                Vector3 middle = site.Root.InverseTransformPoint(renderer.bounds.center);
                if (plan.SocketInside(V(middle.x, middle.z)) < (renderer.name.StartsWith("Sea") ? -3f : -0.4f)) continue;
                Transform thing = renderer.transform;
                while (thing.parent != site.Root && thing.parent.localPosition != Vector3.zero) thing = thing.parent;
                gone.Add(thing.name);
                Object.DestroyImmediate(thing.gameObject);
            }

            plan.Obstacles.RemoveAll(obstacle => plan.SocketInside(obstacle.Center) > -0.4f);
            if (gone.Count > 0) Debug.Log(plan.Name + " 빠진 자리에서 치움: " + string.Join(", ", gone));
        }

        // 뜯겨 나간 둘레의 바위벽. 위쪽은 땅보다 조금 낮아서 합쳐지면 새 땅에 덮인다
        private static void Rim(IslandSite site)
        {
            IslandPlan plan = site.Plan;
            var random = new System.Random(plan.Seed + 5);
            BuildKit.Model(site.Root, "HoleRim", site.MeshName("HoleRim"), Vector3.zero, 0f, m =>
            {
                int i = 0;
                plan.SocketEdge(0f, 1.3f, (a, b) =>
                {
                    if (Vector2.Distance(a, b) < 0.5f) return;
                    Vector2 middle = (a + b) * 0.5f, outward = plan.SocketOutward(middle);
                    float land = plan.Height(middle + outward * 1.6f), angle = Mathf.Atan2(outward.x, outward.y) * Mathf.Rad2Deg;
                    if (land < 1f) return;
                    for (int layer = 0; layer < 3; layer++)
                    {
                        float top = land - 0.14f - layer * Range(random, 0.8f, 1.5f), tall = top + 3.4f;
                        Vector2 at = middle + outward * (0.5f - layer * 0.62f);
                        m.Slab(new Vector3(at.x, top - tall * 0.5f, at.y), new Vector3(Range(random, 1.3f, 1.8f) * (1f - layer * 0.14f), tall, Range(random, 1f, 1.4f)), angle + Range(random, -9f, 9f), Shade(Color.Lerp(plan.Colors.Rock, plan.Colors.RockLight, Range(random, 0f, 0.8f)), 1f - layer * 0.1f), i++, 0.16f, 0.1f);
                    }
                });
            });
        }

        private static void Merge(IslandSite site, Island island, IsleParts parts)
        {
            IslandPlan plan = site.Plan;
            Vector3 hole = plan.Hole;
            var ring = new LowPolyMesh();
            plan.SocketEdge(-1.2f, 0.9f, (from, to) =>
            {
                Vector3 up = Vector3.up * 16f, a = new Vector3(from.x - hole.x, -3f, from.y - hole.y), b = new Vector3(to.x - hole.x, -3f, to.y - hole.y);
                ring.Quad(a, b, b + up, a + up, Color.white);
                ring.Quad(a, a + up, b + up, b, Color.white);
            });

            Transform holder = BuildKit.Child(site.Root, "MergeSite", new Vector3(hole.x, PlainIsle.Ground, hole.y));
            var wall = new GameObject("HoleWall") { layer = BuildKit.WallLayer };
            wall.transform.SetParent(holder, false);
            var collider = wall.AddComponent<MeshCollider>();
            collider.sharedMesh = BuildKit.SaveMesh(site.Plan.Name + "_HoleWall", ring.ToMesh());

            // 덩이마다 물이 튀고, 바깥 덩이는 섬 한가운데에서 먼 쪽으로 떨어져 있다가 들어온다
            var splashes = new List<Object>();
            var ways = new List<Vector3>();
            foreach (Socket socket in plan.Sockets)
            {
                Vector2 middle = socket.Box.center, away = middle - V(0f, 4f);
                ParticleSystem splash = BuildKit.CreateBurst(holder, "Splash", new Color(0.86f, 0.95f, 1f, 0.3f), socket.IsOuter ? 260 : 90, 3.4f);
                splash.transform.localPosition = new Vector3(middle.x - hole.x, -PlainIsle.Ground, middle.y - hole.y);
                ParticleSystem.ShapeModule shape = splash.shape;
                shape.radius = Mathf.Min(socket.Box.width, socket.Box.height) * 0.42f;
                splashes.Add(splash);
                ways.Add(socket.IsOuter ? new Vector3(away.x, 0f, away.y).normalized : Vector3.zero);
            }

            Rect whole = plan.Bounds;
            var merge = holder.gameObject.AddComponent<MergeSite>();
            BuildKit.SetFields(merge, ("island", island), ("seat", parts.Seat), ("holeWall", collider), ("scene", site.Scene(site.Root, new Vector3(whole.center.x, PlainIsle.Ground, whole.center.y - 4f), Mathf.Max(whole.width, whole.height * ScreenShape) * WholePerWidth, 60f)), ("refuge", parts.Refuge));
            BuildKit.SetFields(merge, ("terrain", site.Root.Find("Terrain").GetComponent<Collider>()), ("dust", site.Dust(holder, Vector3.zero, 1.5f)));
            BuildKit.SetArray(merge, "worlds", parts.Worlds.Select(orb => orb == null ? null : (Object)orb.Root).ToList());
            BuildKit.SetArray(merge, "splashes", splashes);
            var serialized = new SerializedObject(merge);
            SerializedProperty wayArray = serialized.FindProperty("ways");
            wayArray.arraySize = ways.Count;
            for (int i = 0; i < ways.Count; i++) wayArray.GetArrayElementAtIndex(i).vector3Value = ways[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
            BuildKit.SetArray(merge, "puzzles", parts.Puzzles.Select(puzzle => (Object)puzzle).ToList());
            BuildKit.SetArray(merge, "effects", parts.Effects.Select(effect => (Object)effect).ToList());
        }

        // 해협을 사이에 둔 두 돌마루를 잇는다. 양쪽에서 서로 던진다
        private static void Aim(LaunchSpot spot, Isle target, Isle source)
        {
            if (target == null) return;
            Transform landing = target.Parts.Launches.First(other => other.Target == source.Recipe.Name).Spot.transform;
            Face(spot.transform, landing.position);
            BuildKit.SetFields(spot, ("landing", landing));
            ThrowViews.Fit(source.Island.transform, ThrowViews.NameOf(source.Recipe.Name, target.Recipe.Name), spot.transform, landing);
        }

        private static void Face(Transform spot, Vector3 to) =>
            spot.rotation = Quaternion.LookRotation(new Vector3(to.x - spot.position.x, 0f, to.z - spot.position.z));

        // ---------------------------------------------------------------- 카메라

        private static IslandCamera CreateCamera(Vector3 center, float distance)
        {
            CinemachineCamera overview = BuildKit.CreateVirtualCamera("CM Overview", OverviewFov, 20);
            overview.Lens.FarClipPlane = FarPlane;
            overview.transform.rotation = Quaternion.Euler(OverviewPitch, 0f, 0f);
            overview.transform.position = center - overview.transform.forward * distance;

            var holder = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = holder.AddComponent<Camera>();
            holder.AddComponent<AudioListener>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Hex("35586B");
            camera.farClipPlane = FarPlane;
            camera.fieldOfView = OverviewFov;
            camera.transform.SetPositionAndRotation(overview.transform.position, overview.transform.rotation);
            UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = data.requiresDepthTexture = data.requiresColorTexture = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            var islandCamera = holder.AddComponent<IslandCamera>();
            BuildKit.SetFields(islandCamera, ("view", camera), ("brain", holder.AddComponent<CinemachineBrain>()), ("overviewCamera", overview));
            return islandCamera;
        }
    }
}
