using System.Collections;
using System.Linq;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>다섯 섬의 심장이 한꺼번에 깨어나면 세계에서 멀어져, 이 바다도 누군가의 구슬이었음을 보여 준다.</summary>
    public class Ending : MonoBehaviour
    {
        private const float WakePause = 1.5f;
        private const float OverviewTime = 5f;
        private const float CutPause = 1.2f;
        private const float WalkTime = 16f;
        private const float WalkLength = 9f;
        private const float WalkPace = 0.45f;

        [SerializeField] private HeartResult[] hearts;
        [Tooltip("다섯 섬이 모두 보이는 화면")]
        [SerializeField] private Cutscene worldScene;
        [SerializeField] private ScreenFade fade;
        [Tooltip("이 세계를 업고 걷는 큰 거북이. 처음에는 꺼 둔다")]
        [SerializeField] private GameObject diorama;
        [SerializeField] private TurtleBody bearer;
        [SerializeField] private Cutscene lastScene;

        private bool isOver;

        private void OnEnable() => HeartResult.Changed += OnHeart;
        private void OnDisable() => HeartResult.Changed -= OnHeart;

        private void OnHeart()
        {
            if (isOver || hearts.Length < 5 || hearts.Any(heart => !heart.IsAwake)) return;
            isOver = true;
            StartCoroutine(Play());
        }

        private IEnumerator Play()
        {
            yield return new WaitForSeconds(WakePause);
            yield return worldScene.Hold(null);
            yield return new WaitForSeconds(OverviewTime);
            yield return fade.Cover();
            diorama.SetActive(true);
            bearer.SetSwimming(false, true);
            bearer.transform.DOMove(bearer.transform.forward * WalkLength, WalkTime).SetRelative().SetEase(Ease.Linear).SetLink(gameObject).OnUpdate(() => bearer.Animate(WalkPace, true));
            yield return lastScene.Hold(null);
            yield return new WaitForSeconds(CutPause);
            yield return fade.Reveal();
        }
    }
}
