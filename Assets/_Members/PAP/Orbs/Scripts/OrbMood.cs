using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>구슬을 꽂은 자리에서 섬 끝까지 땅과 풀의 빛깔이 물결처럼 바뀐다. 셰이더 PAPMood.hlsl이 이 값을 읽는다.</summary>
    public class OrbMood : MonoBehaviour
    {
        private const int Most = 5;
        private const float HalfWidth = 82f;
        private const float HalfDepth = 60f;
        private const float Reach = 112f;
        private const float SpreadTime = 3f;
        private const float RimLight = 0.5f;

        private static readonly int SpotId = Shader.PropertyToID("_IsleSpot"), WaveId = Shader.PropertyToID("_IsleWave"), FromId = Shader.PropertyToID("_IsleFrom"), ToId = Shader.PropertyToID("_IsleTo");
        // 추위, 더위(2면 모래까지 덮인다), 젖음(음수면 재), 숲. 차례는 OrbTheme과 같다
        private static readonly Vector4[] Moods = { new Vector4(0f, 0f, 0f, 1f), new Vector4(0f, 2f, 0f, 0f), new Vector4(0f, 0f, 1f, 0.6f), new Vector4(1f, 0f, 0f, 0f), new Vector4(0f, 0f, -1f, 0f) };

        [Tooltip("섬 차례대로")]
        [SerializeField] private Transform[] isles;

        private readonly Vector4[] spots = new Vector4[Most], waves = new Vector4[Most], from = new Vector4[Most], to = new Vector4[Most];

        private void Awake()
        {
            for (int i = 0; i < isles.Length; i++) spots[i] = new Vector4(isles[i].position.x, isles[i].position.z, HalfWidth, HalfDepth);
            Apply();
        }

        // 다른 씬의 땅에 빛깔이 남지 않게 한다
        private void OnDestroy()
        {
            System.Array.Clear(spots, 0, Most);
            Apply();
        }

        public Tween Spread(Transform isle, Vector3 center, OrbTheme? theme)
        {
            int index = System.Array.IndexOf(isles, isle);
            from[index] = to[index];
            to[index] = theme == null ? Vector4.zero : Moods[(int)theme.Value];
            return DOVirtual.Float(0f, 1f, SpreadTime, t =>
            {
                waves[index] = new Vector4(center.x, center.z, t * Reach, (1f - t) * RimLight);
                Apply();
            }).SetEase(Ease.InOutSine).SetLink(gameObject);
        }

        private void Apply()
        {
            Shader.SetGlobalVectorArray(SpotId, spots);
            Shader.SetGlobalVectorArray(WaveId, waves);
            Shader.SetGlobalVectorArray(FromId, from);
            Shader.SetGlobalVectorArray(ToId, to);
        }
    }
}
