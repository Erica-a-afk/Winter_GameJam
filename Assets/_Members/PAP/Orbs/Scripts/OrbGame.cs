using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PAP.Orbs
{
    /// <summary>
    /// 구슬 세계의 흐름. 첫 구슬이 해변으로 떠밀려 오는 장면으로 시작한다.
    /// 어느 물가에서든 바다로 뛰어들면 전체 지도가 열리고, 섬을 누르면 잠수해서 그 섬 해변에 나온다.
    /// 구슬을 업고는 헤엄칠 수 없어서, 구슬은 늘 던져서 먼저 보낸다.
    /// </summary>
    public class OrbGame : MonoBehaviour
    {
        // 첫 장면은 짧게. 거북이가 잠기자마자 화면이 내려가고, 그동안 구슬이 굴러 온다
        private const float OpeningPause = 0.35f, OpeningZoom = 0.9f;
        private const float RollBackPause = 0.25f;

        [SerializeField] private TitleScreen title;
        [SerializeField] private IslandCamera islandCamera;
        [SerializeField] private Turtle turtle;
        [Tooltip("거북이가 떠서 기다리는 바다")]
        [SerializeField] private Transform hubPoint;
        [SerializeField] private Island[] islands;
        [Tooltip("첫 장면에서 떠밀려 오는 구슬과, 바다에서 해변까지의 자리")]
        [SerializeField] private WorldOrb firstOrb;
        [SerializeField] private Transform driftFrom;
        [SerializeField] private Transform driftTo;

        [Tooltip("구슬을 업은 동안에만 바다로 떨어지지 않게 막는 투명 벽")]
        [SerializeField] private Collider[] seaWalls;

        [SerializeField] private Soundscape soundscape;
        [SerializeField] private KeyGuide guide;

        private bool isChoosing;
        private bool isMoving = true;
        private Island hovered;
        private Island visited;

        private void OnEnable()
        {
            Cutscene.Changed += OnCutscene;
            HeartResult.Completed += turtle.Quicken;
        }

        private void OnDisable()
        {
            Cutscene.Changed -= OnCutscene;
            HeartResult.Completed -= turtle.Quicken;
        }

        private void Start()
        {
            turtle.FloatAt(hubPoint);
            StartCoroutine(PlayOpening());
        }

        private void Update()
        {
            if (SettingsMenu.IsPaused) return;
            foreach (Collider wall in seaWalls) wall.enabled = turtle.IsCarrying;
            if (isChoosing) ChooseIsland();
            else if (!isMoving && turtle.IsInSea) StartCoroutine(turtle.IsCarrying ? SinkAndRollBack() : LeaveIsland());
        }

        private void OnCutscene(bool isPlaying)
        {
            if (!isMoving) turtle.SetControl(!isPlaying);
        }

        private IEnumerator PlayOpening()
        {
            // 메인화면이 생기기 전에 지은 씬도 그대로 시작된다
            if (title != null) yield return title.Play();
            yield return new WaitForSeconds(OpeningPause);
            visited = islands[0];
            yield return turtle.Dive(visited.transform.position - turtle.transform.position);
            soundscape.Enter(visited);
            StartCoroutine(firstOrb.DriftAshore(driftFrom.position, driftTo.position));
            yield return islandCamera.ShowIsland(visited, OpeningZoom);
            yield return Land();
            guide.Begin();
        }

        private IEnumerator Land()
        {
            yield return turtle.ComeAshore(visited);
            islandCamera.Follow(visited, turtle.transform);
            turtle.SetControl(true);
            isMoving = false;
        }

        private void StartChoosing()
        {
            isChoosing = true;
            foreach (WorldOrb orb in WorldOrb.All) orb.ShowGlint(true);
        }

        private void ChooseIsland()
        {
            SetHovered(FindIslandUnderPointer());
            if (hovered != null && Mouse.current.leftButton.wasPressedThisFrame) StartCoroutine(EnterIsland(hovered));
        }

        private Island FindIslandUnderPointer()
        {
            Ray ray = islandCamera.View.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (!new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance)) return null;
            Vector3 point = ray.GetPoint(distance);
            foreach (Island island in islands)
                if (island.Contains(point)) return island;
            return null;
        }

        private void SetHovered(Island island)
        {
            if (hovered == island) return;
            if (hovered != null) hovered.SetHighlighted(false);
            hovered = island;
            if (hovered == null) return;
            hovered.SetHighlighted(true);
            SoundPlayer.Play(Sound.Tick);
        }

        private IEnumerator EnterIsland(Island island)
        {
            isChoosing = false;
            visited = island;
            SetHovered(null);
            SoundPlayer.Play(Sound.Accept);
            foreach (WorldOrb orb in WorldOrb.All) orb.ShowGlint(false);
            yield return turtle.Dive(island.transform.position - turtle.transform.position);
            soundscape.Enter(island);
            yield return islandCamera.ShowIsland(island);
            yield return Land();
        }

        private IEnumerator LeaveIsland()
        {
            isMoving = true;
            turtle.SetControl(false);
            yield return turtle.Dive(turtle.transform.forward);
            visited.Visit(null);
            soundscape.Enter(null);
            yield return islandCamera.ShowOverview();
            yield return turtle.SurfaceAt(hubPoint);
            StartChoosing();
        }

        private IEnumerator SinkAndRollBack()
        {
            isMoving = true;
            yield return turtle.Sink();
            yield return new WaitForSeconds(RollBackPause);
            turtle.RollBackToDryPlace();
            turtle.SetControl(true);
            isMoving = false;
        }
    }
}
