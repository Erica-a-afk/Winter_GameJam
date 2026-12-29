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
        private const string ScenePath = BuildKit.Root + "/Scenes/PAP_OrbWorld.unity";
        private const float FarPlane = 1600f;
        // 섬 전체가 한 화면에 들어오는 거리
        private const float WholeIsle = 128f;
        private const float OverviewFov = 50f, OverviewPitch = 70f;
        // 섬 한가운데에서 가장자리까지, 그리고 전체 지도에서 보이는 폭에 견준 카메라 거리
        private const float IsleHalfWidth = 80f, IsleHalfDepth = 58f, DistancePerWidth = 0.755f, ScreenShape = 1.6f, SeaPerDistance = 0.0054f;

        // 평야와 사막 사이의 바다. 거북이가 떠서 기다린다
        private static readonly Vector3 Hub = new Vector3(-94f, 0f, -34f);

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
            }

            foreach (Isle isle in isles) isle.Island.transform.position = isle.Recipe.Place;
            foreach (Isle isle in isles)
                foreach ((LaunchSpot spot, string target) in isle.Parts.Launches) Aim(spot, isles.FirstOrDefault(other => other.Recipe.Name == target), isle.Recipe.Name);
            WorldOrb plainOrb = orbs[0];
            for (int i = 1; i < isles.Length; i++)
                if (orbs[i] != null) orbs[i].transform.position = isles[i].Parts.Treasure.position + Vector3.up * 0.5f;

            // 섬이 모두 들어오는 전체 지도
            float left = isles.Min(isle => isle.Recipe.Place.x) - IsleHalfWidth, right = isles.Max(isle => isle.Recipe.Place.x) + IsleHalfWidth;
            float near = isles.Min(isle => isle.Recipe.Place.z) - IsleHalfDepth, back = isles.Max(isle => isle.Recipe.Place.z) + IsleHalfDepth;
            Vector3 center = new Vector3((left + right) * 0.5f, 0f, (near + back) * 0.5f);
            float distance = Mathf.Max(right - left, (back - near) * ScreenShape) * DistancePerWidth;

            GameObject sea = BuildKit.Part(world, "Sea", BuildKit.SaveMesh("Orb_Sea", WorldBuilder.CreateSea()), BuildKit.Sea);
            sea.transform.position = center;
            sea.transform.localScale = new Vector3(distance * SeaPerDistance, 1f, distance * SeaPerDistance);
            BuildKit.NoShadow(sea);

            Transform hub = BuildKit.Child(null, "HubPoint", Hub);
            hub.rotation = Quaternion.Euler(0f, 180f, 0f);
            GameObject turtle = BuildKit.Spawn(AssetDatabase.LoadAssetAtPath<GameObject>(BuildKit.Root + "/Prefabs/Turtle.prefab"), null);
            turtle.transform.SetPositionAndRotation(hub.position, hub.rotation);

            IslandPlan plan = plain.Plan;
            Vector2 inland = (plan.BeachIn - plan.BeachOut).normalized;
            Transform from = BuildKit.Child(plain.Island.transform, "DriftFrom", new Vector3(plan.Shore.x - inland.x * 15f - 3f, 0f, plan.Shore.y - inland.y * 15f));
            Transform to = BuildKit.Child(plain.Island.transform, "DriftTo", plan.OnGround(plan.Shore + inland * 5.6f + V(1.6f, 0f)));
            plainOrb.transform.position = from.position;

            var game = new GameObject("OrbGame").AddComponent<OrbGame>();
            BuildKit.SetFields(game, ("islandCamera", CreateCamera(center, distance)), ("turtle", turtle.GetComponent<Turtle>()), ("hubPoint", hub), ("firstOrb", plainOrb), ("driftFrom", from), ("driftTo", to));
            BuildKit.SetArray(game, "islands", isles.Select(isle => (Object)isle.Island).ToList());
            var mood = game.gameObject.AddComponent<OrbMood>();
            BuildKit.SetArray(mood, "isles", isles.Select(isle => (Object)isle.Island.transform).ToList());
            foreach (Isle isle in isles) BuildKit.SetFields(isle.Site.Root.GetComponentInChildren<MergeSite>(), ("mood", mood));
            OrbEnding.Build(isles.Select(isle => (isle.Island.transform, isle.Parts.Heart)).ToArray(), center, distance);
            // 구슬을 꽂기 전의 모습으로 저장한다
            foreach (OrbWorlds orb in isles.SelectMany(isle => isle.Parts.Worlds).Where(orb => orb != null)) orb.Root.gameObject.SetActive(false);
            WorldBuilder.CreateLighting("PAP_Orb_PostProcess");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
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
            IsleParts parts = recipe.Connect(site);
            Rim(site);
            OrbBloom.Plant(site, parts);
            plan.IsCut = true;
            plan.Paved.Add(new Vector3(plan.Hole.x, plan.Hole.y, plan.Hole.z + 1.4f));
            new IslandDresser(plan, root, Props()).Dress();
            plan.IsCut = false;

            GameObject wall = Wall(root, "TurtleWall", plan.Name + "_Wall", plan.BuildWalls());
            if (recipe.Dry != null)
            {
                plan.Dry = recipe.Dry;
                GameObject dryWall = Wall(root, "TurtleWall_Dry", plan.Name + "_WallDry", plan.BuildWalls());
                dryWall.SetActive(false);
                foreach (LakeEffect lake in parts.Effects.OfType<LakeEffect>()) BuildKit.SetFields(lake, ("wetWall", wall), ("dryWall", dryWall));
            }

            Vector2 inward = (plan.BeachIn - plan.BeachOut).normalized;
            Transform spawn = BuildKit.Child(root, "SpawnPoint", plan.OnGround(plan.Shore + inward * 2.4f, 0.05f));
            spawn.localRotation = Quaternion.LookRotation(new Vector3(inward.x, 0f, inward.y));
            Transform shore = BuildKit.Child(root, "ShorePoint", plan.OnGround(plan.Shore));
            BuildKit.SetFields(island, ("terrain", collider), ("spawnPoint", spawn), ("shorePoint", shore), ("hoverRing", hover));

            // 잘린 자리는 퍼즐 전체가 한 화면에 들어온다
            plan.AddRoom("Hole", plan.Hole.x, plan.Hole.y - 1f, 17f, 14.4f, PlainIsle.Ground, 56f);
            var points = new List<Vector3>();
            plan.BakeWalk(points, new List<int>());
            WorldBuilder.CoverGaps(plan, points);
            BuildKit.SetArray(island, "cameraAreas", plan.Rooms.Select(room => WorldBuilder.CreateRoom(root, room)).ToList());

            Merge(site, island, parts);
            return new Isle { Recipe = recipe, Island = island, Plan = plan, Site = site, Parts = parts };
        }

        private static GameObject Wall(Transform root, string name, string meshName, Mesh mesh)
        {
            var wall = new GameObject(name) { layer = BuildKit.WallLayer };
            wall.transform.SetParent(root, false);
            wall.AddComponent<MeshCollider>().sharedMesh = BuildKit.SaveMesh(meshName, mesh);
            return wall;
        }

        private static Dictionary<string, GameObject> Props() =>
            AssetDatabase.FindAssets("t:Prefab", new[] { BuildKit.Root + "/Prefabs/Props" }).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<GameObject>).ToDictionary(prop => prop.name);

        // 잘려 나간 둘레의 바위벽. 위쪽은 땅보다 조금 낮아서 합쳐지면 새 땅에 덮인다
        private static void Rim(IslandSite site)
        {
            IslandPlan plan = site.Plan;
            var random = new System.Random(plan.Seed + 5);
            BuildKit.Model(site.Root, "HoleRim", site.MeshName("HoleRim"), new Vector3(plan.Hole.x, 0f, plan.Hole.y), 0f, m =>
            {
                const int count = 58;
                for (int i = 0; i < count; i++)
                    for (int layer = 0; layer < 3; layer++)
                    {
                        float angle = (i + layer * 0.4f) * 360f / count + Range(random, -1.6f, 1.6f), top = PlainIsle.Ground - 0.14f - layer * Range(random, 0.8f, 1.5f);
                        float tall = top + 3.4f;
                        Vector3 at = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, top - tall * 0.5f, plan.Hole.z + 0.5f - layer * 0.62f);
                        m.Slab(at, new Vector3(Range(random, 1.2f, 1.7f) * (1f - layer * 0.14f), tall, Range(random, 1f, 1.4f)), angle + Range(random, -9f, 9f), Shade(Color.Lerp(plan.Colors.Rock, plan.Colors.RockLight, Range(random, 0.15f, 0.8f)), 1f - layer * 0.08f), i * 3 + layer, 0.16f, 0.08f);
                    }
            });
        }

        private static void Merge(IslandSite site, Island island, IsleParts parts)
        {
            Vector3 hole = site.Plan.Hole;
            var ring = new LowPolyMesh();
            const int sides = 48;
            for (int i = 0; i < sides; i++)
            {
                Vector3 At(int k) => Quaternion.Euler(0f, k * 360f / sides, 0f) * new Vector3(0f, -3f, hole.z + 1.2f);
                Vector3 up = Vector3.up * 16f, a = At(i), b = At(i + 1);
                ring.Quad(a, b, b + up, a + up, Color.white);
                ring.Quad(a, a + up, b + up, b, Color.white);
            }

            Transform holder = BuildKit.Child(site.Root, "MergeSite", new Vector3(hole.x, PlainIsle.Ground, hole.y));
            var wall = new GameObject("HoleWall") { layer = BuildKit.WallLayer };
            wall.transform.SetParent(holder, false);
            var collider = wall.AddComponent<MeshCollider>();
            collider.sharedMesh = BuildKit.SaveMesh(site.Plan.Name + "_HoleWall", ring.ToMesh());

            ParticleSystem splash = BuildKit.CreateBurst(holder, "Splash", new Color(0.86f, 0.95f, 1f, 0.3f), 260, 3.4f);
            splash.transform.localPosition = Vector3.down * PlainIsle.Ground;
            ParticleSystem.ShapeModule shape = splash.shape;
            shape.radius = hole.z * 0.9f;

            var merge = holder.gameObject.AddComponent<MergeSite>();
            BuildKit.SetFields(merge, ("island", island), ("seat", parts.Seat), ("holeWall", collider), ("scene", site.Scene(site.Root, new Vector3(hole.x * 0.5f, PlainIsle.Ground, hole.y * 0.5f - 4f), WholeIsle, 54f)), ("splash", splash), ("refuge", parts.Refuge));
            BuildKit.SetNumber(merge, "holeRadius", hole.z + 1.6f);
            BuildKit.SetArray(merge, "worlds", parts.Worlds.Select(orb => orb == null ? null : (Object)orb.Root).ToList());
            BuildKit.SetArray(merge, "puzzles", parts.Puzzles.Select(puzzle => (Object)puzzle).ToList());
            if (parts.Heart != null) BuildKit.SetFields(parts.Heart, ("site", merge));
            BuildKit.SetArray(merge, "effects", parts.Effects.Select(effect => (Object)effect).ToList());
        }

        // 던지는 곳에서 건너편 둥지까지가 한눈에 들어오는 화면을 놓는다
        private static void Aim(LaunchSpot spot, Isle target, string source)
        {
            if (target == null) return;
            Transform nest = target.Parts.Nests.TryGetValue(source, out Transform own) ? own : target.Parts.Nest;
            Vector3 from = spot.transform.position, to = nest.position, middle = (from + to) * 0.5f;
            spot.transform.rotation = Quaternion.LookRotation(new Vector3(to.x - from.x, 0f, to.z - from.z));
            Transform holder = BuildKit.Child(spot.transform.parent, "ThrowScene", Vector3.zero);
            holder.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            CinemachineCamera shot = BuildKit.CreateShot(holder, "CM Throw", middle + Vector3.up * 4f, Mathf.Max(60f, Vector3.Distance(from, to) * 1.35f), 38f, -1);
            shot.Lens.FarClipPlane = FarPlane;
            var scene = holder.gameObject.AddComponent<Cutscene>();
            BuildKit.SetFields(scene, ("shot", shot));
            BuildKit.SetFields(spot, ("landing", nest), ("scene", scene));
        }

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
