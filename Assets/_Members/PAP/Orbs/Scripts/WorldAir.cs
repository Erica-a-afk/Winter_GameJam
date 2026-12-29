using UnityEngine;
using UnityEngine.Rendering;

namespace PAP.Orbs
{
    /// <summary>
    /// 섬마다 다른 공기. 해의 높이와 색, 안개, 색감, 날리는 것을 섬을 옮길 때마다 천천히 바꾼다.
    /// 구슬을 꽂으면 그 구슬의 세계 쪽으로 섬 전체의 공기가 기운다.
    /// </summary>
    public class WorldAir : MonoBehaviour
    {
        private const float BlendTime = 2.8f, FocusSpeed = 2.5f;
        // 꽂은 구슬의 공기가 차지하는 몫. 나머지는 섬 자신의 공기다
        private const float OrbShare = 0.5f;
        // 0은 바다, 그다음은 구슬 차례
        private const int Count = 6;

        /// <summary>한 세계의 공기.</summary>
        private readonly struct Air
        {
            public readonly Vector2 Angles;
            public readonly Color Sun, Sky, Fog, Glow;
            public readonly float Power;
            public readonly Vector4 Shape, Drift;

            /// <param name="angles">해의 높이와 방향</param>
            /// <param name="sky">그늘에 드는 하늘빛에 곱하는 색</param>
            /// <param name="fog">안개색. 알파는 가장 짙을 때</param>
            /// <param name="glow">해 쪽 안개에 더하는 빛. 알파는 구름 그림자</param>
            /// <param name="shape">옅어지기 시작하는 거리, 다 짙어지는 거리, 낮게 깔리는 정도, 결의 뚜렷함</param>
            /// <param name="drift">흐르는 빠르기와 결의 촘촘함</param>
            public Air(Vector2 angles, Color sun, float power, Color sky, Color fog, Color glow, Vector4 shape, Vector3 drift) =>
                (Angles, Sun, Power, Sky, Fog, Glow, Shape, Drift) = (angles, sun, power, sky, fog, glow, shape, drift);
        }

        private static readonly Air[] Airs =
        {
            // 바다: 맑고 멀리만 옅게 바랜다
            new Air(new Vector2(38f, -52f), new Color(1f, 0.92f, 0.80f), 1.8f, new Color(1f, 1f, 1f), new Color(0.50f, 0.62f, 0.70f, 0.22f), new Color(0.20f, 0.15f, 0.08f, 0.14f), new Vector4(60f, 260f, 0f, 0.2f), new Vector3(0.8f, 0.3f, 0.03f)),
            // 평원: 아침 해가 비스듬히 들고 멀리 푸른 안개
            new Air(new Vector2(36f, -56f), new Color(1f, 0.89f, 0.70f), 2.05f, new Color(1.12f, 1.16f, 1.12f), new Color(0.56f, 0.66f, 0.62f, 0.38f), new Color(0.42f, 0.30f, 0.12f, 0.20f), new Vector4(6f, 28f, 0.2f, 0.5f), new Vector3(0.7f, 0.25f, 0.05f)),
            // 사막: 낮고 뜨거운 해, 낮게 흐르는 모래 먼지
            new Air(new Vector2(33f, -44f), new Color(1f, 0.80f, 0.54f), 2.25f, new Color(1.10f, 0.94f, 0.80f), new Color(0.72f, 0.50f, 0.30f, 0.46f), new Color(0.42f, 0.22f, 0.06f, 0.06f), new Vector4(5f, 24f, 0.3f, 0.75f), new Vector3(3.6f, 1.1f, 0.07f)),
            // 강: 비 갠 숲의 차분한 해와 물 위에 깔린 물안개
            new Air(new Vector2(42f, -66f), new Color(0.96f, 0.93f, 0.82f), 1.9f, new Color(0.96f, 1.06f, 1.06f), new Color(0.56f, 0.70f, 0.70f, 0.50f), new Color(0.24f, 0.24f, 0.14f, 0.18f), new Vector4(4f, 22f, 0.35f, 0.7f), new Vector3(0.45f, 0.35f, 0.075f)),
            // 얼음: 창백한 겨울 해와 흰 안개
            new Air(new Vector2(31f, -38f), new Color(1f, 0.96f, 0.92f), 1.85f, new Color(1.10f, 1.08f, 1.10f), new Color(0.80f, 0.86f, 0.92f, 0.54f), new Color(0.16f, 0.14f, 0.10f, 0.06f), new Vector4(3f, 19f, 0.1f, 0.5f), new Vector3(1.5f, 0.6f, 0.055f)),
            // 화산: 연기에 가린 붉은 해와 용암빛이 밴 재 안개
            new Air(new Vector2(35f, -60f), new Color(1f, 0.70f, 0.48f), 2.3f, new Color(1.32f, 1.02f, 0.96f), new Color(0.40f, 0.16f, 0.11f, 0.56f), new Color(0.52f, 0.13f, 0.02f, 0.16f), new Vector4(5f, 24f, 0.1f, 0.6f), new Vector3(0.9f, 0.5f, 0.05f))
        };

        private static readonly int FogColor = Shader.PropertyToID("_PAPFogColor"), FogGlow = Shader.PropertyToID("_PAPFogGlow"), FogShape = Shader.PropertyToID("_PAPFogShape"),
            FogDrift = Shader.PropertyToID("_PAPFogDrift"), FogFocus = Shader.PropertyToID("_PAPFogFocus"), SkyTint = Shader.PropertyToID("_PAPSkyTint"),
            Heat = Shader.PropertyToID("_PAPHeat");

        [SerializeField] private Soundscape scape;
        [SerializeField] private Transform turtle;
        [SerializeField] private Light sun;
        [Tooltip("구슬 차례대로, 그 세계의 색감")]
        [SerializeField] private Volume[] grades;
        [Tooltip("날리는 것들이 거북이를 따라다니게 묶은 자리")]
        [SerializeField] private Transform around;
        [Tooltip("구슬 차례대로, 그 세계에 날리는 것. 맨 끝은 화산의 불티")]
        [SerializeField] private ParticleSystem[] motes;

        private readonly float[] shares = new float[Count];
        private Vector3 focus;
        // 크레딧에서 거북이 대신 비추는 자리와, 안개를 멀리 미는 정도
        private Vector3? stage;
        private float reach = 1f;
        private Vector2 drift;
        private float[] rates;

        private void Awake()
        {
            rates = new float[motes.Length];
            for (int i = 0; i < motes.Length; i++) rates[i] = motes[i].emission.rateOverTime.constant;
            shares[0] = 1f;
            focus = turtle.position;
            Show(shares, focus, 1f);
        }

        private void LateUpdate()
        {
            float whole = 0f;
            for (int i = 0; i < Count; i++)
            {
                shares[i] = Mathf.MoveTowards(shares[i], ShareOf(i), Time.deltaTime / BlendTime);
                whole += shares[i];
            }

            Vector3 middle = stage ?? turtle.position;
            focus = Vector3.Lerp(focus, middle, 1f - Mathf.Exp(-FocusSpeed * Time.deltaTime));
            around.position = middle;
            Show(shares, focus, whole);
            for (int i = 0; i < motes.Length; i++)
            {
                ParticleSystem.EmissionModule emission = motes[i].emission;
                emission.rateOverTime = rates[i] * shares[Mathf.Min(i + 1, Count - 1)];
            }
        }

        /// <summary>화면이 덮여 있는 동안 다른 자리의 공기로 바로 넘어간다. 멀리서 비출수록 distance를 키워 안개를 뒤로 민다.</summary>
        public void Jump(Vector3 at, float distance)
        {
            (stage, focus, reach) = (at, at, distance);
            for (int i = 0; i < Count; i++) shares[i] = ShareOf(i);
        }

        // 지금 그 공기가 차지해야 하는 몫
        private float ShareOf(int i)
        {
            int own = scape.Isle + 1, world = scape.World + 1;
            if (own == world || own == 0) return i == world ? 1f : 0f;
            return i == world ? OrbShare : i == own ? 1f - OrbShare : 0f;
        }

        /// <summary>세계마다의 몫대로 공기를 섞어 보인다.</summary>
        public void Show(float[] mix, Vector3 at, float whole)
        {
            Vector2 angles = Vector2.zero;
            Color light = Color.clear, sky = Color.clear, fog = Color.clear, glow = Color.clear;
            Vector4 shape = Vector4.zero, flow = Vector4.zero;
            float power = 0f, soFar = mix[0];
            for (int i = 0; i < Count; i++)
            {
                float share = mix[i] / whole;
                Air air = Airs[i];
                angles += air.Angles * share;
                light += air.Sun * share;
                sky += air.Sky * share;
                fog += air.Fog * share;
                glow += air.Glow * share;
                shape += air.Shape * share;
                flow += air.Drift * share;
                power += air.Power * share;
                if (i == 0) continue;
                // 색감은 차례로 덮이므로, 앞선 것들과 견준 몫을 준다
                soFar += mix[i];
                grades[i - 1].weight = mix[i] > 0f ? mix[i] / soFar : 0f;
            }

            sun.transform.rotation = Quaternion.Euler(angles.x, angles.y, 0f);
            sun.color = light;
            sun.intensity = power;
            // 빠르기에 시간을 곱하면 섬을 옮길 때 결이 튀므로 흐른 만큼을 쌓는다
            drift += new Vector2(flow.x, flow.y) * Time.deltaTime;
            Shader.SetGlobalVector(FogColor, fog);
            Shader.SetGlobalVector(FogGlow, glow);
            Shader.SetGlobalVector(FogShape, new Vector4(shape.x * reach, shape.y * reach, shape.z, shape.w));
            Shader.SetGlobalVector(FogDrift, new Vector4(drift.x, drift.y, flow.z, 0f));
            Shader.SetGlobalVector(FogFocus, at);
            // 게임 밖에서는 이 값이 비어 있으므로 1에서 벗어난 만큼만 넘긴다
            Shader.SetGlobalVector(SkyTint, sky - Color.white);
            // 맨 끝이 화산. 그 몫만큼 열기로 일렁인다
            Shader.SetGlobalFloat(Heat, mix[Count - 1] / whole);
        }

        private void OnDestroy()
        {
            Shader.SetGlobalVector(FogColor, Vector4.zero);
            Shader.SetGlobalVector(FogGlow, Vector4.zero);
            Shader.SetGlobalVector(SkyTint, Vector4.zero);
            Shader.SetGlobalFloat(Heat, 0f);
        }
    }
}
