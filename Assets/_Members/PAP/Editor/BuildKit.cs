using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static PAP.EditorTools.LowPolyMesh;
using Object = UnityEngine.Object;

namespace PAP.EditorTools
{
    /// <summary>메시·재질·프리팹을 에셋으로 저장하고 오브젝트를 조립하는 공용 도구.</summary>
    public static class BuildKit
    {
        public const string Root = "Assets/_Members/PAP";
        public const int WallLayer = 4;   // 내장 레이어 Water: 거북이만 막는 투명 벽
        public const int TurtleLayer = 2; // 내장 레이어 Ignore Raycast
        public const float AreaFov = 35f;

        public static Material Solid, Actor, Hidden, Foliage, IceMaterial, IceBlock, Water, Lake, Puddle, Spill, Flood, Lava, HotLava, LavaLake, BowlLava, JarLava, Outline, Sea, Ring, Ripple;
        public static PhysicsMaterial IceSlide;

        public static void CreateMaterials()
        {
            Texture2D waves = TextureFactory.WaveNormal(Root + "/Textures/WaveNormal.png");
            Texture2D foam = TextureFactory.Foam(Root + "/Textures/Foam.png");

            Solid = GetSurface("Solid");
            IceMaterial = GetMaterial("FrozenLake", "PAP/Ice");
            IceBlock = GetMaterial("IceBlock", "PAP/IceBlock");
            Foliage = GetMaterial("Foliage", "PAP/Foliage");
            Foliage.SetTexture("_LeafTex", TextureFactory.Sprig(Root + "/Textures/Sprig.png"));
            // 보이는 자리를 스텐실에 남기려고 다른 불투명한 것들보다 나중에 그린다
            Actor = GetSurface("Actor");
            Actor.SetFloat("_StencilMark", 8f);
            Actor.renderQueue = 2400;
            Hidden = GetMaterial("Hidden", "PAP/Hidden");

            Sea = GetMaterial("Sea", "PAP/Sea");
            Water = GetMaterial("River", "PAP/Stream");
            // 땅에 잠깐 고인 물. 얕아서 바닥이 비치고 물결도 포말도 없다
            Puddle = GetMaterial("Puddle", "PAP/Stream");
            Puddle.SetFloat("_World", 1f);
            Puddle.SetFloat("_Height", 0.012f);
            Puddle.SetFloat("_Foam", 0f);
            Puddle.SetFloat("_Shore", 0f);
            Lake = GetMaterial("Lake", "PAP/Stream");
            Lake.SetFloat("_World", 1f);
            Lake.SetFloat("_Height", 0.05f);
            Lake.SetFloat("_Foam", 0.05f);
            Water.SetFloat("_Speed", 1.9f);
            Water.SetFloat("_Height", 0.15f);
            Water.SetFloat("_Foam", 0.4f);
            Spill = GetMaterial("Spill", "PAP/Stream");
            Spill.SetFloat("_Speed", 3.4f);
            Spill.SetFloat("_Height", 0.2f);
            Spill.SetFloat("_Foam", 0.75f);
            Spill.SetFloat("_Depth", 0.4f);
            // 메마른 강에 밀려드는 물. 다 차오른 뒤에는 느린 강이 된다
            Flood = GetMaterial("Flood", "PAP/Stream");
            Flood.SetFloat("_Speed", 0.7f);
            Flood.SetFloat("_Height", 0.07f);
            Flood.SetFloat("_Foam", 0.08f);
            Flood.SetFloat("_Depth", 1.1f);
            foreach (Material material in new[] { Sea, Water, Lake, Puddle, Spill, Flood })
            {
                material.SetTexture("_WaveNormal", waves);
                material.SetTexture("_FoamTex", foam);
            }

            // 바다와 이어 보이는 푸른 민물
            foreach (Material material in new[] { Water, Lake, Puddle, Spill, Flood })
            {
                material.SetColor("_Deep", new Color(0.010f, 0.066f, 0.128f));
                material.SetColor("_Shallow", new Color(0.040f, 0.205f, 0.285f));
                material.SetVector("_Absorb", new Vector4(1.55f, 0.62f, 0.34f, 0f));
            }

            // 흐르는 줄기는 껍질이 덜 덮여 밝고, 고인 호수는 두껍게 굳어 어둡다
            Lava = GetMaterial("Lava", "PAP/Lava");
            Lava.SetFloat("_Speed", 0.55f);
            Lava.SetFloat("_Crust", 0.45f);
            // 갓 터져 나와 아직 껍질이 앉지 않은 용암
            HotLava = GetMaterial("HotLava", "PAP/Lava");
            HotLava.SetFloat("_Speed", 1.1f);
            HotLava.SetFloat("_Crust", -0.3f);
            HotLava.SetFloat("_Heat", 1.25f);
            HotLava.SetFloat("_Width", 0.5f);
            LavaLake = GetMaterial("LavaLake", "PAP/Lava");
            LavaLake.SetFloat("_World", 1f);
            LavaLake.SetFloat("_Speed", 0.07f);
            LavaLake.SetFloat("_Crust", 0.62f);
            // 그릇에 담긴 용암. 얕아도 기슭처럼 굳지 않는다
            BowlLava = GetMaterial("BowlLava", "PAP/Lava");
            BowlLava.SetFloat("_Local", 2.2f);
            BowlLava.SetFloat("_Crust", 0.05f);
            JarLava = GetMaterial("JarLava", "PAP/Lava");
            JarLava.SetFloat("_Local", 3.6f);
            JarLava.SetFloat("_Crust", -0.25f);
            foreach (Material material in new[] { BowlLava, JarLava })
            {
                material.SetFloat("_World", 1f);
                material.SetFloat("_Bank", 0f);
                material.SetFloat("_Speed", 0.05f);
                material.SetFloat("_Heat", 1.15f);
            }

            foreach (Material material in new[] { Lava, HotLava, LavaLake, BowlLava, JarLava })
            {
                material.SetTexture("_DetailTex", Surfaces.Detail());
                material.SetTexture("_ShapeTex", Surfaces.Shape());
            }

            Outline = GetMaterial("Outline", "PAP/Outline");
            Outline.SetFloat("_Width", 5.5f);
            Ring = GetMaterial("HoverRing", "PAP/HoverRing");
            Ripple = GetMaterial("Ripple", "PAP/Ripple");

            string path = Root + "/Materials/IceSlide.physicMaterial";
            IceSlide = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
            if (IceSlide != null) return;
            IceSlide = new PhysicsMaterial { dynamicFriction = 0.02f, staticFriction = 0.02f, bounciness = 0f, frictionCombine = PhysicsMaterialCombine.Minimum };
            AssetDatabase.CreateAsset(IceSlide, path);
        }

        internal static Material GetSurface(string name)
        {
            Material material = GetMaterial(name, "PAP/Surface");
            material.SetTexture("_DetailTex", Surfaces.Detail());
            material.SetTexture("_ShapeTex", Surfaces.Shape());
            return material;
        }

        /// <summary>섬 지형의 재질. 평평한 땅은 ground, 길은 path로 덮는다.</summary>
        public static Material Ground(string name, Surface ground, Surface path)
        {
            Material material = GetSurface(name);
            material.SetFloat("_Terrain", 1f);
            material.SetFloat("_Layer", (float)ground);
            material.SetFloat("_PathLayer", (float)path);
            material.SetFloat("_ShoreLayer", (float)Surface.Sand);
            material.SetFloat("_CliffLayer", (float)Surface.Rock);
            return material;
        }

        internal static Material GetMaterial(string name, string shader)
        {
            string path = $"{Root}/Materials/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find(shader));
                AssetDatabase.CreateAsset(material, path);
            }

            material.shader = Shader.Find(shader);
            EditorUtility.SetDirty(material);
            return material;
        }

        public static Mesh SaveMesh(string name, Mesh mesh)
        {
            string path = $"{Root}/Meshes/{name}.asset";
            mesh.name = name;
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }

            // 통째로 덮어쓰면 화면에 옛 모양이 남아서 내용을 새로 채운다
            existing.Clear();
            existing.indexFormat = mesh.indexFormat;
            existing.vertices = mesh.vertices;
            existing.normals = mesh.normals;
            existing.colors32 = mesh.colors32;
            existing.uv = mesh.uv;
            var surfaces = new List<Vector4>();
            mesh.GetUVs(1, surfaces);
            existing.SetUVs(1, surfaces);
            existing.triangles = mesh.triangles;
            existing.RecalculateBounds();
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(mesh);
            return existing;
        }

        public static GameObject SavePrefab(GameObject source, string name)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(source, $"{Root}/Prefabs/{name}.prefab");
            Object.DestroyImmediate(source);
            return prefab;
        }

        public static GameObject Part(Transform parent, string name, Mesh mesh, Material material)
        {
            var part = new GameObject(name);
            part.transform.SetParent(parent, false);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial = material;
            return part;
        }

        /// <summary>모델과 (있다면) 바람에 흔들리는 잎을 한 오브젝트로 만든다.</summary>
        public static GameObject Model(Transform parent, string name, string meshName, Vector3 position, float yaw, Action<LowPolyMesh> build)
        {
            var mesh = new LowPolyMesh();
            build(mesh);
            GameObject part = Part(parent, name, SaveMesh(meshName, mesh.ToMesh()), Solid);
            part.transform.localPosition = position;
            part.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            if (mesh.HasLeaves) Part(part.transform, "Leaves", SaveMesh(meshName + "_Leaves", mesh.Leaves.ToMesh()), Foliage);
            return part;
        }

        public static Transform Child(Transform parent, string name, Vector3 localPosition)
        {
            Transform child = new GameObject(name).transform;
            child.SetParent(parent, false);
            child.localPosition = localPosition;
            return child;
        }

        public static GameObject Spawn(GameObject prefab, Transform parent) => (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);

        public static void NoShadow(GameObject part) => part.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

        public static void SetFields(Object target, params (string name, Object value)[] fields)
        {
            var serialized = new SerializedObject(target);
            foreach ((string name, Object value) in fields) serialized.FindProperty(name).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetNumber(Object target, string name, float value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(name).floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetChoice(Object target, string name, int value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(name).intValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetFlag(Object target, string name, bool value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(name).boolValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>무언가에 가려져도 검은 점무늬로 비춰 보이게 한다. 거북이와 들고 다니는 물건용.</summary>
        public static void ShowWhenHidden(GameObject root)
        {
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
                if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer) renderer.sharedMaterials = new[] { renderer.sharedMaterial == JarLava ? JarLava : Actor, Hidden };
        }

        public static void SetArray(Object target, string name, IReadOnlyList<Object> values)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty array = serialized.FindProperty(name);
            array.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetRoute(Object target, string name, IReadOnlyList<Vector4> values)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty array = serialized.FindProperty(name);
            array.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++) array.GetArrayElementAtIndex(i).vector4Value = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>물머리에서 앞으로 튀어 오르는 물보라. 켜 두는 동안 계속 나온다.</summary>
        public static ParticleSystem CreateSpray(Transform parent, float strength)
        {
            ParticleSystem spray = CreateBurst(parent, "Spray", new Color(0.9f, 0.96f, 1f, 0.12f), 0);
            ParticleSystem.MainModule main = spray.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.95f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f * strength, 6.5f * strength);
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.17f);
            main.gravityModifier = 1.1f;
            main.maxParticles = 900;
            ParticleSystem.EmissionModule emission = spray.emission;
            emission.rateOverTime = 620f * strength;
            ParticleSystem.ShapeModule shape = spray.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.rotation = new Vector3(-48f, 0f, 0f);
            shape.randomDirectionAmount = 0.22f;
            return spray;
        }

        public static ParticleSystem CreateBurst(Transform parent, string name, Color color, int count, float scale = 1f)
        {
            var holder = new GameObject(name);
            holder.transform.SetParent(parent, false);
            var particles = holder.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = particles.main;
            main.duration = 0.6f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.95f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f * scale, 1.9f * scale);
            main.startSize = new ParticleSystem.MinMaxCurve(0.07f * scale, 0.2f * scale);
            main.startColor = color;
            main.gravityModifier = 0.12f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count), new ParticleSystem.Burst(0.25f, (short)(count / 2)) });

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 38f;
            shape.radius = 0.3f * scale;
            shape.rotation = new Vector3(-90f, 0f, 0f);

            ParticleSystem.SizeOverLifetimeModule size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(0.25f, 1f), new Keyframe(1f, 0f)));

            var bubble = new LowPolyMesh();
            bubble.Blob(Vector3.zero, Vector3.one * 0.5f, Color.white, Color.white, 1, 0f, 2);
            var renderer = holder.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.mesh = SaveMesh("Bubble", bubble.ToMesh());
            renderer.sharedMaterial = Solid;
            renderer.enableGPUInstancing = false;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return particles;
        }

        private const float WindSpeed = 6f;

        /// <summary>켜져 있는 동안 바닥에서 솟는 바람. 곧게 뻗는 바람 줄기와 휘말려 오르는 잎.</summary>
        public static void CreateWind(Transform parent, float radius, float height)
        {
            for (int kind = 0; kind < 2; kind++)
            {
                bool isLeaf = kind == 1;
                ParticleSystem wind = CreateBurst(parent, isLeaf ? "Leaves" : "Streaks", isLeaf ? new Color(0.62f, 0.7f, 0.34f, 0f) : new Color(0.86f, 0.97f, 0.96f, 0.45f), 0);
                ParticleSystem.MainModule main = wind.main;
                main.loop = true;
                main.playOnAwake = true;
                main.startLifetime = height / WindSpeed;
                main.startSpeed = new ParticleSystem.MinMaxCurve(WindSpeed * 0.8f, WindSpeed);
                main.gravityModifier = 0f;
                if (isLeaf) main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.18f);
                else
                {
                    main.startSize3D = true;
                    main.startSizeX = main.startSizeZ = 0.05f;
                    main.startSizeY = new ParticleSystem.MinMaxCurve(0.7f, 1.6f);
                }

                ParticleSystem.EmissionModule emission = wind.emission;
                emission.SetBursts(new ParticleSystem.Burst[0]);
                emission.rateOverTime = isLeaf ? 9f : 60f;
                ParticleSystem.ShapeModule shape = wind.shape;
                shape.angle = 0f;
                shape.radius = radius;
                wind.GetComponent<ParticleSystemRenderer>().alignment = ParticleSystemRenderSpace.World;
            }
        }

        /// <summary>돌풍 한 번에 벼랑 위까지 떠올랐다가 힘을 잃는 잎들.</summary>
        public static ParticleSystem CreateGust(Transform parent, float height)
        {
            const float rise = 2.2f;
            ParticleSystem gust = CreateBurst(parent, "GustLeaves", new Color(0.72f, 0.62f, 0.28f, 0f), 0);
            ParticleSystem.MainModule main = gust.main;
            main.duration = 1f;
            main.startLifetime = rise * 1.7f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(height * 1.7f / rise, height * 2.1f / rise);
            main.startSize = new ParticleSystem.MinMaxCurve(0.16f, 0.28f);
            main.gravityModifier = height * 2f / (rise * rise * 9.81f);
            ParticleSystem.EmissionModule emission = gust.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 9), new ParticleSystem.Burst(0.5f, 7), new ParticleSystem.Burst(1f, 5) });
            ParticleSystem.ShapeModule shape = gust.shape;
            shape.angle = 5f;
            shape.radius = 0.9f;
            return gust;
        }

        /// <summary>전체 지도에서 항아리 자리를 알려 주는 작은 반짝임.</summary>
        public static ParticleSystem CreateGlint(Transform parent)
        {
            ParticleSystem glint = CreateBurst(parent, "JarGlint", new Color(1f, 0.9f, 0.55f, 1f), 0);
            ParticleSystem.MainModule main = glint.main;
            main.loop = true;
            main.duration = 1.6f;
            main.startLifetime = 0.9f;
            main.startSpeed = 0f;
            main.startSize3D = true;
            main.startSizeX = new ParticleSystem.MinMaxCurve(0.5f, 0.5f);
            main.startSizeY = 0.5f;
            main.startSizeZ = 5f;
            main.gravityModifier = 0f;
            ParticleSystem.EmissionModule emission = glint.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1), new ParticleSystem.Burst(0.8f, 1) });
            ParticleSystem.ShapeModule shape = glint.shape;
            shape.enabled = false;
            // 납작한 네모를 십자로 겹친 별 모양
            var star = new LowPolyMesh();
            star.Blob(Vector3.zero, new Vector3(0.5f, 0.5f, 0.5f), Color.white, Color.white, 1, 0f, 2);
            star.Blob(Vector3.zero, new Vector3(5f, 0.5f, 0.05f), Color.white, Color.white, 2, 0f, 2);
            var renderer = glint.GetComponent<ParticleSystemRenderer>();
            renderer.mesh = SaveMesh("Glint", star.ToMesh());
            renderer.alignment = ParticleSystemRenderSpace.World;
            return glint;
        }

        /// <summary>계속 타오르는 불꽃과 불빛.</summary>
        public static GameObject CreateFlame(Transform parent, Vector3 position, float size)
        {
            Transform flame = Child(parent, "Flame", position);
            ParticleSystem particles = CreateBurst(flame, "Fire", new Color(1f, 0.52f, 0.14f, 1f), 0, size);
            ParticleSystem.MainModule main = particles.main;
            main.loop = true;
            main.playOnAwake = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.7f * size, 1.3f * size);
            main.startSize = new ParticleSystem.MinMaxCurve(0.2f * size, 0.42f * size);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.36f, 0.08f, 1f), new Color(1f, 0.76f, 0.3f, 1f));
            main.gravityModifier = -0.15f;
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 26f;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.angle = 8f;
            shape.radius = 0.1f * size;

            var light = Child(flame, "Light", Vector3.up * 0.4f).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.58f, 0.24f);
            light.range = 4f + 3f * size;
            light.intensity = 9f * size;
            return flame.gameObject;
        }

        public static CinemachineCamera CreateVirtualCamera(string name, float fov, int priority)
        {
            var camera = new GameObject(name).AddComponent<CinemachineCamera>();
            LensSettings lens = LensSettings.Default;
            lens.FieldOfView = fov;
            lens.NearClipPlane = 0.3f;
            lens.FarClipPlane = 300f;
            camera.Lens = lens;
            camera.Priority = priority;
            return camera;
        }

        /// <summary>바닥의 한 지점을 정해진 각도와 거리에서 비추는 고정 카메라.</summary>
        public static CinemachineCamera CreateShot(Transform parent, string name, Vector3 target, float distance, float pitch, int priority, float yaw = 0f)
        {
            CinemachineCamera shot = CreateVirtualCamera(name, AreaFov, priority);
            shot.transform.SetParent(parent, false);
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            shot.transform.SetLocalPositionAndRotation(target - rotation * Vector3.forward * distance, rotation);
            return shot;
        }

        public static void EnsureFolder(string folder)
        {
            string path = $"{Root}/{folder}";
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
        }
    }
}
