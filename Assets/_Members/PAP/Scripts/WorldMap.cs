using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PAP
{
    /// <summary>
    /// 게임 흐름. 전체 지도에서 시작한다. 섬에서는 해변 바닷물에 닿으면 전체 지도가 열리고,
    /// 섬을 클릭하면 잠수해서 그 섬 입구 해변에 뿅 나타난다.
    /// 항아리를 든 채로는 나갈 수 없어서 가라앉은 뒤 나가기 직전으로 되돌아온다.
    /// </summary>
    public class WorldMap : MonoBehaviour
    {
        private const float RollBackPause = 0.25f;
        private const float GlintHeight = 9f;

        [SerializeField] private IslandCamera islandCamera;
        [SerializeField] private Turtle turtle;
        [SerializeField] private Jar jar;
        [Tooltip("전체 지도에서 항아리가 있는 자리에 떠 있는 반짝임")]
        [SerializeField] private ParticleSystem jarGlint;
        [Tooltip("거북이가 떠서 기다리는 바다")]
        [SerializeField] private Transform hubPoint;
        [SerializeField] private Island[] islands;

        private bool isChoosing;
        private Island hovered;
        private Island visited;

        private void OnEnable() => Cutscene.Changed += OnCutscene;
        private void OnDisable() => Cutscene.Changed -= OnCutscene;

        private void Start()
        {
            turtle.FloatAt(hubPoint);
            StartChoosing();
        }

        private void Update()
        {
            if (isChoosing) ChooseIsland();
            else if (turtle.IsInSea) StartCoroutine(turtle.IsCarrying ? SinkAndRollBack() : LeaveIsland());
        }

        private void OnCutscene(bool isPlaying) => turtle.SetControl(!isPlaying);

        private void StartChoosing()
        {
            // 처음에는 표시하지 않는다. 항아리는 평지에서 바다 건너로 직접 발견해야 한다
            if (jar.WasThrown) jarGlint.Play();
            isChoosing = true;
        }

        private void ChooseIsland()
        {
            jarGlint.transform.position = jar.transform.position + Vector3.up * GlintHeight;
            SetHovered(FindIslandUnderPointer());
            if (hovered != null && Mouse.current.leftButton.wasPressedThisFrame) StartCoroutine(EnterIsland(hovered));
        }

        private Island FindIslandUnderPointer()
        {
            Ray ray = islandCamera.View.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (!new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance)) return null;

            Vector3 point = ray.GetPoint(distance);
            foreach (Island island in islands)
            {
                if (island.Contains(point)) return island;
            }

            return null;
        }

        private void SetHovered(Island island)
        {
            if (hovered == island) return;
            if (hovered != null) hovered.SetHighlighted(false);
            hovered = island;
            if (hovered != null) hovered.SetHighlighted(true);
        }

        private IEnumerator EnterIsland(Island island)
        {
            isChoosing = false;
            visited = island;
            SetHovered(null);
            jarGlint.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            yield return turtle.Dive(island.transform.position - turtle.transform.position);
            yield return islandCamera.ShowIsland(island);
            yield return turtle.ComeAshore(island);
            islandCamera.Follow(island, turtle.transform);
            turtle.SetControl(true);
        }

        private IEnumerator LeaveIsland()
        {
            turtle.SetControl(false);
            yield return turtle.Dive(visited.ShorePoint.position - visited.SpawnPoint.position);
            visited.Visit(null);
            yield return islandCamera.ShowOverview();
            yield return turtle.SurfaceAt(hubPoint);
            StartChoosing();
        }

        private IEnumerator SinkAndRollBack()
        {
            yield return turtle.Sink();
            yield return new WaitForSeconds(RollBackPause);
            turtle.RollBackToDryPlace();
            turtle.SetControl(true);
        }
    }
}
