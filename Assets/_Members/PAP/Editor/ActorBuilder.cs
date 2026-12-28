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
    /// <summary>거북이와 항아리 프리팹.</summary>
    public static class ActorBuilder
    {
        private const float JarMass = 2f;

        public static GameObject CreateTurtle()
        {
            var root = new GameObject("Turtle") { layer = BuildKit.TurtleLayer };
            var controller = root.AddComponent<CharacterController>();
            controller.radius = 0.38f;
            controller.height = 0.8f;
            controller.center = new Vector3(0f, 0.43f, 0f);
            controller.slopeLimit = 42f;
            controller.stepOffset = 0.12f;
            controller.skinWidth = 0.03f;

            var model = new GameObject("Model");
            model.transform.SetParent(root.transform, false);
            var body = model.AddComponent<TurtleBody>();
            Transform hold = TurtleRig.Create(model.transform, body);
            ParticleSystem bubbles = BuildKit.CreateBurst(root.transform, "Bubbles", new Color(0.86f, 0.97f, 1f, 0.35f), 40);
            bubbles.transform.localPosition = Vector3.up * 0.35f;
            ParticleSystem.MainModule splash = bubbles.main;
            splash.scalingMode = ParticleSystemScalingMode.Hierarchy; // 탑뷰에서 커진 거북이만큼 물보라도 커진다
            ParticleSystem ripples = CreateRipples(root.transform);
            BuildKit.ShowWhenHidden(root);
            BuildKit.SetFields(root.AddComponent<Turtle>(), ("controller", controller), ("body", body), ("holdPoint", hold), ("bubbles", bubbles), ("ripples", ripples));
            return BuildKit.SavePrefab(root, "Turtle");
        }

        // 물에 떠 있을 때 머리 둘레로 퍼지는 고리. 높은 탑뷰에서도 거북이를 찾게 해 준다
        private static ParticleSystem CreateRipples(Transform parent)
        {
            var ring = new LowPolyMesh();
            const int sides = 40;
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides, b = (i + 1) * Mathf.PI * 2f / sides;
                Vector3 from = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), to = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b));
                ring.Quad(from * 0.46f, from * 0.5f, to * 0.5f, to * 0.46f, Color.white);
            }

            var holder = new GameObject("Ripples");
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = Vector3.up * 0.84f; // 떠 있을 때 수면 바로 위
            var particles = holder.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = particles.main;
            main.playOnAwake = false;
            main.startLifetime = 2.6f;
            main.startSpeed = 0f;
            main.startSize = 3.4f;
            main.startColor = new Color(1f, 1f, 1f, 0.55f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 1.1f;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.enabled = false;
            ParticleSystem.SizeOverLifetimeModule size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.25f, 1f, 1f));
            ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
            color.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
            color.color = fade;
            var renderer = holder.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.alignment = ParticleSystemRenderSpace.World;
            renderer.mesh = BuildKit.SaveMesh("Ripple", ring.ToMesh());
            renderer.sharedMaterial = BuildKit.Ripple;
            renderer.enableGPUInstancing = false;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return particles;
        }

        /// <summary>항아리 중심에서 바닥까지의 거리</summary>
        public const float JarHeight = 0.3f;

        public static GameObject CreateJar()
        {
            return CreateItem<Jar>("Jar", m =>
            {
                Color dark = Hex("8C4F36"), clay = Hex("B5623C"), light = Hex("C47C52");
                // 물레로 빚은 둥근 배, 좁은 목, 바깥으로 말린 입. 안쪽까지 한 번에 이어진다
                m.Turned(Vector3.zero, Vector3.up, clay, 32,
                    new Vector2(0.15f, -JarHeight), new Vector2(0.165f, -JarHeight + 0.015f), new Vector2(0.21f, -0.225f), new Vector2(0.275f, -0.14f), new Vector2(0.315f, -0.05f), new Vector2(0.325f, 0.02f), new Vector2(0.31f, 0.085f), new Vector2(0.265f, 0.145f), new Vector2(0.215f, 0.185f), new Vector2(0.193f, 0.215f), new Vector2(0.195f, 0.245f),
                    new Vector2(0.225f, 0.272f), new Vector2(0.252f, 0.282f), new Vector2(0.262f, 0.295f), new Vector2(0.252f, 0.309f), new Vector2(0.222f, 0.31f), new Vector2(0.18f, 0.285f), new Vector2(0.165f, 0.23f), new Vector2(0.22f, 0.12f), new Vector2(0f, 0.1f));
                // 어깨에 눌러 두른 두 줄 띠
                foreach (float y in new[] { 0.052f, 0.098f }) m.Turned(Vector3.up * y, Vector3.up, light, 32, new Vector2(0.29f, -0.013f), new Vector2(0.327f - (y - 0.052f) * 0.45f, -0.008f), new Vector2(0.327f - (y - 0.052f) * 0.55f, 0.006f), new Vector2(0.28f, 0.012f));
                for (int s = -1; s <= 1; s += 2)
                {
                    var handle = new List<Vector3>();
                    foreach (Vector2 p in new[] { new Vector2(0.19f, 0.225f), new Vector2(0.27f, 0.25f), new Vector2(0.35f, 0.235f), new Vector2(0.395f, 0.175f), new Vector2(0.39f, 0.1f), new Vector2(0.345f, 0.04f), new Vector2(0.295f, 0.015f) }) handle.Add(new Vector3(s * p.x, p.y, 0f));
                    m.Bar(handle, t => Mathf.Lerp(0.034f, 0.04f, Mathf.Abs(t - 0.5f) * 2f), dark, 10);
                }
            }, (root, model) =>
            {
                GameObject water = BuildKit.Model(model, "Water", "Jar_Water", Vector3.up * 0.3f, 0f, m => m.Blob(Vector3.zero, new Vector3(0.21f, 0.05f, 0.21f), Glow(Hex("2F8FB5"), 0.25f), Glow(Hex("8FDCEB"), 0.35f), 3, 0.05f, 3));
                GameObject ice = BuildKit.Model(model, "Ice", "Jar_Ice", Vector3.up * 0.34f, 0f, m =>
                {
                    m.Rock(Vector3.zero, new Vector3(0.22f, 0.2f, 0.22f), Glow(Hex("A9DCF0"), 0.25f), 8, 13, 0f, 2);
                    m.Rock(new Vector3(0.1f, 0.12f, 0.05f), new Vector3(0.1f, 0.17f, 0.1f), Glow(Hex("D5F0F8"), 0.25f), 9, 13, 30f, 2);
                });
                GameObject lava = BuildKit.Model(model, "Lava", "Jar_Lava", Vector3.up * 0.3f, 0f, m => m.Blob(Vector3.zero, new Vector3(0.21f, 0.08f, 0.21f), Glow(Hex("E0481A"), 1f), Glow(Hex("FFB545"), 1f), 6, 0.15f, 3));
                lava.GetComponent<Renderer>().sharedMaterial = BuildKit.JarLava;
                ParticleSystem steam = BuildKit.CreateBurst(root, "Steam", new Color(0.95f, 0.97f, 1f, 0.3f), 34, 1.4f);
                BuildKit.SetFields(root.GetComponent<Jar>(), ("water", water), ("ice", ice), ("lava", lava), ("steam", steam));
                ice.SetActive(false);
                water.SetActive(false);
                lava.SetActive(false);
            });
        }

        private static GameObject CreateItem<T>(string name, Action<LowPolyMesh> build, Action<Transform, Transform> extra) where T : Carryable
        {
            var root = new GameObject(name);
            var body = root.AddComponent<Rigidbody>();
            body.mass = JarMass;
            body.linearDamping = 0.15f;
            body.angularDamping = 2.5f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.Continuous;
            body.excludeLayers = 1 << BuildKit.WallLayer;
            var sphere = root.AddComponent<SphereCollider>();
            sphere.radius = 0.3f;

            GameObject model = BuildKit.Model(root.transform, "Model", name, Vector3.zero, 0f, build);
            ParticleSystem bubbles = BuildKit.CreateBurst(root.transform, "Bubbles", new Color(0.86f, 0.97f, 1f, 0.35f), 26);
            ParticleSystem embers = BuildKit.CreateBurst(root.transform, "Embers", new Color(1f, 0.5f, 0.14f, 1f), 26);
            var item = root.AddComponent<T>();
            BuildKit.SetFields(item, ("body", body), ("sphere", sphere), ("model", model.transform), ("bubbles", bubbles), ("embers", embers));
            BuildKit.SetNumber(item, "restHeight", -model.GetComponent<MeshFilter>().sharedMesh.bounds.min.y);
            extra?.Invoke(root.transform, model.transform);
            BuildKit.ShowWhenHidden(root);

            // 평소에는 꺼 두는 흰 외곽선
            var outline = BuildKit.Part(model.transform, "Outline", BuildKit.SaveMesh(name + "_Outline", Weld(model.GetComponent<MeshFilter>().sharedMesh)), BuildKit.Outline).GetComponent<Renderer>();
            outline.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            outline.enabled = false;
            BuildKit.SetFields(item, ("outline", outline));
            return BuildKit.SavePrefab(root, name);
        }

        // 부풀렸을 때 모서리가 벌어지지 않게, 같은 자리의 점은 법선을 하나로 모은다
        private static Mesh Weld(Mesh source)
        {
            Vector3[] points = source.vertices, normals = source.normals;
            var sums = new Dictionary<Vector3Int, Vector3>();
            for (int i = 0; i < points.Length; i++)
            {
                sums.TryGetValue(Key(points[i]), out Vector3 sum);
                sums[Key(points[i])] = sum + normals[i];
            }

            for (int i = 0; i < points.Length; i++) normals[i] = sums[Key(points[i])].normalized;
            return new Mesh { indexFormat = source.indexFormat, vertices = points, normals = normals, triangles = source.triangles };

            static Vector3Int Key(Vector3 p) => Vector3Int.RoundToInt(p * 2000f);
        }
    }
}
