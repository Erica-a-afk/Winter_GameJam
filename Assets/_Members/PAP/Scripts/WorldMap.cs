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
        private const float PlungePause = 0.7f;
        private const float BlackPause = 0.25f;
        // 지하는 지도 밖 아주 먼 곳에 있다
        private const float MapReach = 300f;

        [SerializeField] private IslandCamera islandCamera;
        [SerializeField] private Turtle turtle;
        [SerializeField] private Jar jar;
        [Tooltip("전체 지도에서 항아리가 있는 자리에 떠 있는 반짝임")]
        [SerializeField] private ParticleSystem jarGlint;
        [Tooltip("거북이가 떠서 기다리는 바다")]
        [SerializeField] private Transform hubPoint;
        [SerializeField] private Island[] islands;
        [SerializeField] private ScreenFade fade;
        [Tooltip("지하에 있는 항아리를 전체 지도에서 알려 줄 자리. 동굴로 내려가는 얼음 섬의 구멍")]
        [SerializeField] private Transform caveMouth;

        // 떨어지거나 지하를 오가느라 화면이 덮여 있는 동안
        private bool isMoving;
        private bool isChoosing;
        private Island hovered;
        private Island visited;

        private void OnEnable()
        {
            Cutscene.Changed += OnCutscene;
            IceTile.Broken += OnIceBroken;
            Abyss.Swallowed += OnSwallowed;
            Passageway.Entered += OnPassageway;
        }

        private void OnDisable()
        {
            Cutscene.Changed -= OnCutscene;
            IceTile.Broken -= OnIceBroken;
            Abyss.Swallowed -= OnSwallowed;
            Passageway.Entered -= OnPassageway;
        }

        private void Start()
        {
            turtle.FloatAt(hubPoint);
            StartChoosing();
        }

        private void Update()
        {
            if (isChoosing) ChooseIsland();
            else if (!isMoving && turtle.IsInSea) StartCoroutine(turtle.IsCarrying ? SinkAndRollBack() : LeaveIsland());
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
            bool isUnderground = jar.transform.position.magnitude > MapReach;
            jarGlint.transform.position = (isUnderground ? caveMouth.position : jar.transform.position) + Vector3.up * GlintHeight;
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

        // 들고 밟았으면 거북이가 함께 떨어지고, 던진 항아리가 깼으면 항아리만 떨어진다
        private void OnIceBroken(IceTile tile, Carryable thrown)
        {
            if (!isMoving) StartCoroutine(thrown == null ? DropAndRollBack(tile) : LoseAndTakeBack(thrown, tile));
        }

        private void OnSwallowed(Carryable item)
        {
            if (!isMoving) StartCoroutine(LoseAndTakeBack(item, null));
        }

        private void OnPassageway(Passageway way)
        {
            if (!isMoving) StartCoroutine(Travel(way));
        }

        private IEnumerator DropAndRollBack(IceTile tile)
        {
            isMoving = true;
            yield return turtle.Drop();
            yield return fade.Cover();
            tile.Restore();
            turtle.RollBackDrop();
            yield return Reappear();
        }

        private IEnumerator LoseAndTakeBack(Carryable item, IceTile tile)
        {
            isMoving = true;
            turtle.SetControl(false);
            item.Plunge();
            yield return new WaitForSeconds(PlungePause);
            yield return fade.Cover();
            if (tile != null) tile.Restore();
            turtle.TakeBack(item);
            yield return Reappear();
        }

        private IEnumerator Travel(Passageway way)
        {
            isMoving = true;
            turtle.SetControl(false);
            yield return fade.Cover();
            visited = way.Destination;
            turtle.Arrive(visited, way.Arrival, way.IsDrop);
            yield return islandCamera.Jump(visited, turtle.transform);
            yield return Reappear();
        }

        private IEnumerator Reappear()
        {
            yield return new WaitForSeconds(BlackPause);
            turtle.SetControl(true);
            isMoving = false;
            yield return fade.Reveal();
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
