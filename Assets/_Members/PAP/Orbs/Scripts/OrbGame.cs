using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace PAP.Orbs
{
    /// <summary>
    /// 구슬 세계의 흐름. 첫 구슬이 해변으로 떠밀려 오는 장면으로 시작한다.
    /// 어느 물가에서든 바다로 뛰어들면 전체 지도가 열리고, 섬을 누르면 잠수해서 그 섬 해변에 나온다.
    /// 구슬을 업고는 헤엄칠 수 없어서, 구슬은 늘 던져서 먼저 보낸다.
    /// 진행은 저절로 저장되고, 다시 켜면 메인화면 다음에 하던 자리에서 이어진다.
    /// </summary>
    [DefaultExecutionOrder(-50)] // 저장을 되돌린 다음에 구슬과 문이 시작해야 한다
    public class OrbGame : MonoBehaviour
    {
        // 첫 장면은 짧게. 거북이가 잠기자마자 화면이 내려가고, 그동안 구슬이 굴러 온다
        private const float OpeningPause = 0.35f, OpeningZoom = 0.9f;
        private const float RollBackPause = 0.25f;
        private const float SaveGap = 1.5f;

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
        [SerializeField] private Progress progress;
        [SerializeField] private Ending ending;
        [Tooltip("이어서 시작할 때 화면을 덮는 막")]
        [SerializeField] private ScreenFade fade;

        private bool isChoosing;
        private bool isMoving = true;
        // 첫 장면이 끝났거나 저장에서 이어져, 이제부터 저장해도 되는지
        private bool isSaving;
        private bool isAtSea = true;
        private float nextSave;
        private Island hovered;
        private Island visited;

        private void OnEnable()
        {
            Cutscene.Changed += OnCutscene;
            HeartResult.Completed += turtle.Quicken;
            SettingsMenu.Restarted += Restart;
            SettingsMenu.Rescued += Rescue;
            ending.Finished += Reload;
        }

        private void OnDisable()
        {
            Cutscene.Changed -= OnCutscene;
            HeartResult.Completed -= turtle.Quicken;
            SettingsMenu.Restarted -= Restart;
            SettingsMenu.Rescued -= Rescue;
            ending.Finished -= Reload;
        }

        private void Start()
        {
            turtle.FloatAt(hubPoint);
            SaveData data = SaveFile.Read();
            if (data == null) StartCoroutine(PlayOpening());
            else
            {
                SoundPlayer.IsHushed = true;
                progress.Restore(data);
                StartCoroutine(Continue(data));
            }
        }

        // 메인화면 뒤에서 섬이 제 모습을 갖추는 동안 기다렸다가, 하던 자리에서 다시 시작한다
        private IEnumerator Continue(SaveData data)
        {
            if (title != null) yield return title.Play();
            yield return new WaitUntil(() => progress.IsSettled);
            SoundPlayer.IsHushed = false;
            isSaving = true;
            if (data.isle < 0)
            {
                StartChoosing();
                yield break;
            }

            yield return fade.Cover();
            visited = progress.PlaceTurtle(data);
            soundscape.Enter(visited);
            yield return islandCamera.Enter(visited, turtle.transform);
            isAtSea = false;
            yield return fade.Reveal();
            guide.Begin();
            turtle.SetControl(true);
            isMoving = false;
        }

        private void Save()
        {
            nextSave = Time.unscaledTime + SaveGap;
            if (isSaving && !ending.IsOver) progress.Save(isAtSea ? null : visited);
        }

        private void OnApplicationQuit() => Save();

        // 설정에서 처음부터를 골랐다
        private void Restart()
        {
            isSaving = false;
            SaveFile.Delete();
            Reload();
        }

        // 끼었을 때. 연출이나 굴을 지나는 중에는 저절로 끝나므로 기다리게 둔다
        private void Rescue()
        {
            if (!isMoving && !isAtSea && !ending.IsOver && turtle.CanControl) StartCoroutine(ReturnToBeach());
        }

        private IEnumerator ReturnToBeach()
        {
            isMoving = true;
            turtle.SetControl(false);
            yield return fade.Cover();
            turtle.WakeAtBeach(visited);
            yield return islandCamera.Enter(visited, turtle.transform);
            yield return fade.Reveal();
            turtle.SetControl(true);
            isMoving = false;
        }

        // 씬을 새로 열어 메인화면으로 돌아간다. 크레딧이 끝났을 때는 저장이 남아 있어 하던 자리에서 다시 이어진다
        private static void Reload()
        {
            DOTween.KillAll();
            Scene scene = SceneManager.GetActiveScene();
#if UNITY_EDITOR
            // 편집기에서는 빌드 목록에 없는 씬도 다시 열 수 있어야 한다
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadScene(scene.buildIndex);
#endif
        }

        private void Update()
        {
            if (SettingsMenu.IsPaused) return;
            if (Time.unscaledTime > nextSave) Save();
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
            isSaving = true;
        }

        private IEnumerator Land()
        {
            yield return turtle.ComeAshore(visited);
            islandCamera.Follow(visited, turtle.transform);
            turtle.SetControl(true);
            isMoving = isAtSea = false;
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
            isAtSea = true;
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
