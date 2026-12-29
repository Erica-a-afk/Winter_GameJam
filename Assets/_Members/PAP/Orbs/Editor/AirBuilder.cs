using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace PAP.Orbs.EditorTools
{
    /// <summary>섬마다 다른 공기를 놓는다. 화면을 덮는 안개, 세계마다의 색감, 거북이 둘레에 날리는 것.</summary>
    public static class AirBuilder
    {
        // 날리는 것은 거북이 둘레의 이 상자에서 나온다
        private static readonly Vector3 Room = new Vector3(34f, 12f, 34f);

        /// <summary>한 세계의 색감.</summary>
        private readonly struct Grade
        {
            public readonly float Exposure, Contrast, Saturation, Warmth, Tint, Bloom, Vignette;
            public readonly Color Shadows, Highlights;

            public Grade(float exposure, float contrast, float saturation, float warmth, float tint, float bloom, float vignette, Color shadows, Color highlights) =>
                (Exposure, Contrast, Saturation, Warmth, Tint, Bloom, Vignette, Shadows, Highlights) = (exposure, contrast, saturation, warmth, tint, bloom, vignette, shadows, highlights);
        }

        // 차례는 OrbTheme과 같다. 그늘과 볕의 색을 갈라 영화 같은 톤을 낸다
        private static readonly Grade[] Grades =
        {
            new Grade(0.42f, 15f, -3f, 7f, -2f, 0.55f, 0.27f, new Color(0.42f, 0.51f, 0.55f), new Color(0.57f, 0.52f, 0.43f)),
            new Grade(0.36f, 15f, -14f, 5f, 0f, 0.5f, 0.29f, new Color(0.42f, 0.48f, 0.56f), new Color(0.60f, 0.51f, 0.39f)),
            new Grade(0.60f, 13f, -8f, -2f, -3f, 0.6f, 0.29f, new Color(0.38f, 0.52f, 0.55f), new Color(0.54f, 0.53f, 0.45f)),
            new Grade(0.50f, 14f, -20f, -5f, 1f, 0.65f, 0.28f, new Color(0.40f, 0.49f, 0.60f), new Color(0.51f, 0.52f, 0.52f)),
            new Grade(0.85f, 14f, -12f, 5f, 2f, 0.8f, 0.34f, new Color(0.45f, 0.48f, 0.55f), new Color(0.62f, 0.49f, 0.39f))
        };

        public static WorldAir Build(Transform turtle)
        {
            Transform root = new GameObject("Air").transform;
            var air = root.gameObject.AddComponent<WorldAir>();
            BuildKit.SetFields(air, ("scape", Object.FindFirstObjectByType<Soundscape>()), ("turtle", turtle), ("sun", GameObject.Find("Sun").GetComponent<Light>()));

            var sheet = new Mesh { vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(-0.5f, 0.5f), new Vector3(0.5f, 0.5f), new Vector3(0.5f, -0.5f) }, triangles = new[] { 0, 1, 2, 0, 2, 3 } };
            sheet = BuildKit.SaveMesh("Orb_AirSheet", sheet);
            // 어디를 보고 있어도 그려지게. 저장하면서 범위를 다시 재므로 그 뒤에 넣는다
            sheet.bounds = new Bounds(Vector3.zero, Vector3.one * 10000f);
            GameObject fog = BuildKit.Part(root, "Fog", sheet, BuildKit.GetMaterial("Orb_Air", "PAP/Air"));
            BuildKit.NoShadow(fog);
            BuildKit.NoShadow(BuildKit.Part(root, "Heat", sheet, BuildKit.GetMaterial("Orb_Heat", "PAP/Heat")));

            string[] names = Enum.GetNames(typeof(OrbTheme));
            BuildKit.SetArray(air, "grades", names.Select((name, i) => (Object)CreateGrade(root, name, Grades[i])).ToList());

            Transform around = BuildKit.Child(root, "Motes", Vector3.zero);
            BuildKit.SetFields(air, ("around", around));
            BuildKit.SetArray(air, "motes", new List<Object>
            {
                // 볕에 떠다니는 꽃가루
                Mote(around, "Pollen", 24f, new Vector2(5f, 9f), new Vector2(0.05f, 0.11f), new Color(1f, 0.95f, 0.72f, 0.62f), new Vector3(0.45f, 0.06f, 0.2f), 0.55f, 1.25f, 0.7f, 0f),
                // 낮게 스치는 모래
                Mote(around, "Sand", 200f, new Vector2(1.4f, 2.6f), new Vector2(0.03f, 0.065f), new Color(0.96f, 0.76f, 0.50f, 0.42f), new Vector3(6.4f, 0.1f, 2f), 0.9f, 1f, 0.8f, 0.05f, 2.4f),
                // 물가에 떠도는 물방울
                Mote(around, "Mist", 34f, new Vector2(4f, 7f), new Vector2(0.045f, 0.1f), new Color(0.86f, 0.97f, 0.96f, 0.45f), new Vector3(0.3f, 0.16f, 0.2f), 0.4f, 1.1f, 0.8f, 0f, 5f),
                // 눈
                Mote(around, "Snow", 240f, new Vector2(6f, 9f), new Vector2(0.06f, 0.16f), new Color(0.96f, 0.98f, 1f, 0.85f), new Vector3(1.3f, -1.25f, 0.5f), 0.7f, 1f, 0.6f, 0f),
                // 내리는 재와 솟는 불티
                Mote(around, "Ash", 90f, new Vector2(6f, 9f), new Vector2(0.05f, 0.13f), new Color(0.30f, 0.27f, 0.26f, 0.75f), new Vector3(0.8f, -0.7f, 0.4f), 0.8f, 1f, 0.4f, 0f),
                Mote(around, "Ember", 34f, new Vector2(2.5f, 5f), new Vector2(0.045f, 0.1f), new Color(1f, 0.42f, 0.12f, 0.95f), new Vector3(0.7f, 1.1f, 0.35f), 1.1f, 4.5f, 0.6f, 0f, 4f)
            });
            return air;
        }

        private static Volume CreateGrade(Transform root, string name, Grade grade)
        {
            string path = $"{BuildKit.Root}/Settings/PAP_Air_{name}.asset";
            AssetDatabase.DeleteAsset(path);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
            var color = profile.Add<ColorAdjustments>();
            color.postExposure.Override(grade.Exposure);
            color.contrast.Override(grade.Contrast);
            color.saturation.Override(grade.Saturation);
            var balance = profile.Add<WhiteBalance>();
            balance.temperature.Override(grade.Warmth);
            balance.tint.Override(grade.Tint);
            var split = profile.Add<SplitToning>();
            split.shadows.Override(grade.Shadows);
            split.highlights.Override(grade.Highlights);
            profile.Add<Bloom>().intensity.Override(grade.Bloom);
            profile.Add<Vignette>().intensity.Override(grade.Vignette);
            // 필름 알갱이. 겨우 느껴질 만큼만
            var grain = profile.Add<FilmGrain>();
            grain.type.Override(FilmGrainLookup.Thin1);
            grain.intensity.Override(0.16f);
            grain.response.Override(0.85f);
            foreach (VolumeComponent component in profile.components)
            {
                component.hideFlags = HideFlags.HideInHierarchy;
                AssetDatabase.AddObjectToAsset(component, profile);
            }

            EditorUtility.SetDirty(profile);
            var volume = BuildKit.Child(root, "Grade_" + name, Vector3.zero).gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1f + Array.IndexOf(Enum.GetNames(typeof(OrbTheme)), name);
            volume.weight = 0f;
            volume.sharedProfile = profile;
            return volume;
        }

        /// <param name="flow">바람에 실려 가는 빠르기</param>
        /// <param name="wander">제멋대로 떠도는 세기</param>
        /// <param name="stretch">빠르기만큼 길게 늘이는 정도. 0이면 둥글다</param>
        /// <param name="height">나오는 상자의 높이</param>
        private static ParticleSystem Mote(Transform around, string name, float rate, Vector2 life, Vector2 size, Color color, Vector3 flow, float wander, float glow, float soft, float stretch, float height = 12f)
        {
            var holder = new GameObject(name);
            holder.transform.SetParent(around, false);
            var particles = holder.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = particles.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life.x, life.y);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y);
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = Mathf.CeilToInt(rate * life.y);
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(Room.x, height, Room.z);
            // 바람이 불어오는 쪽에서 나와 둘레를 지나간다
            Vector3 lead = flow * ((life.x + life.y) * -0.25f);
            shape.position = new Vector3(lead.x, height * 0.5f + Mathf.Max(lead.y, 0f), lead.z);
            ParticleSystem.VelocityOverLifetimeModule wind = particles.velocityOverLifetime;
            wind.enabled = true;
            wind.space = ParticleSystemSimulationSpace.World;
            wind.x = new ParticleSystem.MinMaxCurve(flow.x * 0.7f, flow.x * 1.3f);
            wind.y = new ParticleSystem.MinMaxCurve(Mathf.Min(flow.y * 0.7f, flow.y * 1.3f), Mathf.Max(flow.y * 0.7f, flow.y * 1.3f));
            wind.z = new ParticleSystem.MinMaxCurve(flow.z * 0.7f, flow.z * 1.3f);
            ParticleSystem.NoiseModule noise = particles.noise;
            noise.enabled = true;
            noise.strength = wander;
            noise.frequency = 0.35f;
            noise.quality = ParticleSystemNoiseQuality.Medium;
            ParticleSystem.ColorOverLifetimeModule fade = particles.colorOverLifetime;
            fade.enabled = true;
            var ramp = new Gradient();
            ramp.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.18f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) });
            fade.color = ramp;

            Material material = BuildKit.GetMaterial("Orb_Mote_" + name, "PAP/Mote");
            material.SetFloat("_Glow", glow);
            material.SetFloat("_Soft", soft);
            var renderer = holder.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            if (stretch > 0f)
            {
                renderer.renderMode = ParticleSystemRenderMode.Stretch;
                renderer.velocityScale = stretch;
                renderer.lengthScale = 1f;
            }

            return particles;
        }
    }
}
