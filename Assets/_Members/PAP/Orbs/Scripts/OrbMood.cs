using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>구슬을 꽂은 자리에서 섬 끝까지 땅과 풀의 빛깔이 물결처럼 바뀐다. 셰이더 PAPMood.hlsl이 이 값을 읽는다.</summary>
    public class OrbMood : MonoBehaviour
    {
        private const int Most = 5, SitesPerIsle = 3;
        // 섬 밖으로 45까지 뻗는 바깥 조각의 끝까지 닿는다. 옆 섬과 겹치는 곳은 Centers가 가른다
        private const float HalfWidth = 135f;
        private const float HalfDepth = 115f;
        private const float Reach = 178f;
        private const float SpreadTime = 3f;
        private const float RimLight = 0.5f;

        private static readonly int SpotId = Shader.PropertyToID("_IsleSpot"), CenterId = Shader.PropertyToID("_IsleSites"), WaveId = Shader.PropertyToID("_IsleWave"), FromId = Shader.PropertyToID("_IsleFrom"), ToId = Shader.PropertyToID("_IsleTo");
        // 섬마다 셋씩, 빛깔이 미치는 땅을 가르는 기준점(섬 기준 x, z)과 무게. |p - 기준점|² - 무게가 가장 작은 섬의 땅으로 본다.
        // 경계가 해협과 조각 사이의 바다를 지나도록 task/tools/mood.js로 구한 값이다. Straits.cs나 Sockets.cs를 바꾸면 다시 구한다
        private static readonly Vector3[] Centers =
        {
            new Vector3(7.8f, 2.1f, 96.4f), new Vector3(-42f, 2f, 0f), new Vector3(38.7f, -7.6f, -111.2f),
            new Vector3(0.8f, -5.8f, -39.4f), new Vector3(-42f, 2f, 0f), new Vector3(48.2f, -0.8f, 73.7f),
            new Vector3(-1.6f, -1f, -12.6f), new Vector3(-37.1f, 6.6f, -73.7f), new Vector3(43.2f, -0.5f, -10.8f),
            new Vector3(-1.9f, -1.4f, 16.2f), new Vector3(-33.8f, 2.3f, 7.2f), new Vector3(42f, 2f, 0f),
            new Vector3(-0.9f, 0.8f, 7.2f), new Vector3(-32.2f, 0.2f, 47f), new Vector3(34.6f, -0.1f, 0f)
        };
        // 추위, 더위(2면 모래까지 덮인다), 젖음(음수면 재), 숲. 차례는 OrbTheme과 같다
        private static readonly Vector4[] Moods = { new Vector4(0f, 0f, 0f, 1f), new Vector4(0f, 2f, 0f, 0f), new Vector4(0f, 0f, 1f, 0.6f), new Vector4(1f, 0f, 0f, 0f), new Vector4(0f, 0f, -1f, 0f) };

        [Tooltip("섬 차례대로")]
        [SerializeField] private Transform[] isles;

        private readonly Vector4[] spots = new Vector4[Most], centers = new Vector4[Most * SitesPerIsle], waves = new Vector4[Most], from = new Vector4[Most], to = new Vector4[Most];

        private void Awake()
        {
            for (int i = 0; i < isles.Length; i++)
            {
                Vector3 at = isles[i].position;
                spots[i] = new Vector4(at.x, at.z, HalfWidth, HalfDepth);
                for (int k = i * SitesPerIsle; k < (i + 1) * SitesPerIsle; k++) centers[k] = new Vector4(at.x + Centers[k].x, at.z + Centers[k].y, Centers[k].z);
            }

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
            Shader.SetGlobalVectorArray(CenterId, centers);
            Shader.SetGlobalVectorArray(WaveId, waves);
            Shader.SetGlobalVectorArray(FromId, from);
            Shader.SetGlobalVectorArray(ToId, to);
        }
    }
}
