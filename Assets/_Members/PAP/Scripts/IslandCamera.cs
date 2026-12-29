using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PAP
{
    /// <summary>전체 섬 탑뷰와 섬 안 구역별 고정 카메라를 오간다. 섬 안에서는 거북이를 따라가지 않는다.</summary>
    public class IslandCamera : MonoBehaviour
    {
        private const int ActivePriority = 20;
        private const int IdlePriority = 0;
        private const float TravelBlend = 1.3f;
        private const float AreaBlend = 0.8f;
        private const float EndingBlend = 7f;
        private const float TitleBlend = 2.4f;
        // 기둥 뒤를 스쳐 갈 때마다 화면이 바뀌지 않게, 이만큼 계속 가려야 바꾼다
        private const float HiddenPatience = 0.35f;

        // 탑뷰는 아주 높이 있어서 그림자 거리를 늘려야 섬 그림자가 보인다
        private const float OverviewShadowDistance = 420f;
        private const float IslandShadowDistance = 75f;

        [SerializeField] private Camera view;
        [SerializeField] private CinemachineBrain brain;
        [SerializeField] private CinemachineCamera overviewCamera;

        private UniversalRenderPipelineAsset pipeline;
        private float originalShadowDistance;
        private Island island;
        private Transform target;
        private CameraArea area;
        private float hiddenTime;

        public Camera View => view;
        /// <summary>섬 안을 비추는 중인지. 전체 지도나 마지막 장면에서는 false.</summary>
        public bool IsOnIsland => island != null;

        private void Awake()
        {
            pipeline = UniversalRenderPipeline.asset;
            originalShadowDistance = pipeline.shadowDistance;
            pipeline.shadowDistance = OverviewShadowDistance;
        }

        // 팀 공용 렌더 설정이라 끝나면 원래 값으로 돌려놓는다
        private void OnDestroy() => pipeline.shadowDistance = originalShadowDistance;

        private void LateUpdate()
        {
            if (island == null) return;
            hiddenTime = area != null && !brain.IsBlending && !area.Sees(target.position) ? hiddenTime + Time.deltaTime : 0f;
            UseArea(island.FindView(target.position, area, view.aspect, hiddenTime > HiddenPatience));
        }

        /// <summary>메인화면의 바다에서 하늘로 떠올라 전체 지도가 된다.</summary>
        public IEnumerator LeaveTitle(CinemachineCamera title)
        {
            SetBlend(TitleBlend);
            title.Priority = IdlePriority;
            yield return WaitForBlend();
        }

        public IEnumerator ShowOverview()
        {
            island = null;
            SetBlend(TravelBlend);
            pipeline.shadowDistance = OverviewShadowDistance;
            UseArea(null);
            overviewCamera.Priority = ActivePriority;
            yield return WaitForBlend();
        }

        /// <summary>입구 해변 화면으로 내려간다. 거북이가 뭍에 오를 때까지 그 화면에 머문다.</summary>
        public IEnumerator ShowIsland(Island destination, float time = TravelBlend)
        {
            SetBlend(time);
            overviewCamera.Priority = IdlePriority;
            UseArea(destination.FindArea(destination.SpawnPoint.position));
            yield return WaitForBlend();
            pipeline.shadowDistance = IslandShadowDistance;
            SetBlend(AreaBlend);
        }

        /// <summary>마지막 장면은 아주 천천히 멀어진다.</summary>
        public void PrepareEnding()
        {
            island = null;
            pipeline.shadowDistance = OverviewShadowDistance;
            SetBlend(EndingBlend);
        }

        /// <summary>크레딧. 화면이 덮여 있는 동안 우선순위가 가장 높은 화면으로 바로 넘어간다.</summary>
        public IEnumerator Stage(float shadowDistance)
        {
            island = null;
            pipeline.shadowDistance = shadowDistance;
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
            yield return WaitForBlend();
        }

        /// <summary>이제부터 거북이가 화면을 벗어나기 직전마다 다음 화면으로 바꿔 간다.</summary>
        public void Follow(Island visited, Transform turtle)
        {
            island = visited;
            target = turtle;
        }

        /// <summary>화면이 덮여 있는 동안 지하나 다른 섬의 화면으로 바로 넘어간다.</summary>
        public IEnumerator Jump(Island destination, Transform turtle)
        {
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
            UseArea(destination.FindArea(turtle.position));
            Follow(destination, turtle);
            yield return WaitForBlend();
            SetBlend(AreaBlend);
        }

        /// <summary>화면이 덮여 있는 동안 전체 지도에서 섬 안의 화면으로 바로 넘어간다.</summary>
        public IEnumerator Enter(Island destination, Transform turtle)
        {
            overviewCamera.Priority = IdlePriority;
            yield return Jump(destination, turtle);
            pipeline.shadowDistance = IslandShadowDistance;
        }

        private void UseArea(CameraArea next)
        {
            if (next == area) return;
            if (area != null) area.Shot.Priority = IdlePriority;
            area = next;
            if (area != null) area.Shot.Priority = ActivePriority;
        }

        private void SetBlend(float time) =>
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, time);

        private IEnumerator WaitForBlend()
        {
            // 우선순위 변경은 다음 브레인 갱신 때 반영된다
            yield return null;
            yield return null;
            yield return new WaitWhile(() => brain.IsBlending);
        }
    }
}
