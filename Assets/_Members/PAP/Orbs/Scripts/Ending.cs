using System;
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
        private const float WalkTime = 14f;
        private const float WalkLength = 6.8f;
        private const float WalkPace = 0.45f;
        private const float SettleTime = 1.5f;
        // 들판은 넓어서 섬의 안개를 그대로 두면 뿌옇다
        private const float FieldAir = 5f;

        [SerializeField] private Soundscape soundscape;
        [SerializeField] private HeartResult[] hearts;
        [Tooltip("다섯 섬이 모두 보이는 화면")]
        [SerializeField] private Cutscene worldScene;
        [SerializeField] private ScreenFade fade;
        [Tooltip("이 세계를 업고 걷는 큰 거북이. 처음에는 꺼 둔다")]
        [SerializeField] private GameObject diorama;
        [SerializeField] private TurtleBody bearer;
        [SerializeField] private Cutscene lastScene;
        [SerializeField] private Credits credits;
        [SerializeField] private WorldAir air;

        /// <summary>크레딧까지 모두 끝나 화면이 덮여 있다.</summary>
        public event Action Finished;

        /// <summary>마지막 장면이 시작되었는지</summary>
        public bool IsOver { get; private set; }

        private void OnEnable() => HeartResult.Changed += OnHeart;
        private void OnDisable() => HeartResult.Changed -= OnHeart;

        private void OnHeart()
        {
            if (IsOver || hearts.Length < 5 || hearts.Any(heart => !heart.IsAwake)) return;
            IsOver = true;
            StartCoroutine(Play());
        }

        private IEnumerator Play()
        {
            yield return new WaitForSeconds(WakePause);
            yield return worldScene.Hold(null);
            yield return new WaitForSeconds(OverviewTime);
            soundscape.EnterEnding();
            yield return fade.Cover();
            diorama.SetActive(true);
            bearer.SetSwimming(false, true);
            // 몸은 Animate가 매번 제자리로 되돌리므로 그 위의 뿌리를 옮긴다
            Transform root = bearer.transform.parent;
            root.DOMove(root.forward * WalkLength, WalkTime).SetRelative().SetEase(Ease.Linear).SetLink(gameObject).OnUpdate(() => bearer.Animate(WalkPace, true))
                // 다 걸은 뒤에도 제자리에서 발을 구르지 않게 멈춰 세운다
                .OnComplete(() => DOVirtual.Float(WalkPace, 0f, SettleTime, pace => bearer.Animate(pace, true)).SetLink(gameObject));
            air.Jump(root.position, FieldAir);
            yield return lastScene.Hold(null);
            yield return new WaitForSeconds(CutPause);
            yield return fade.Reveal();
            yield return new WaitForSeconds(WalkTime + SettleTime - CutPause);
            yield return fade.Cover();
            diorama.SetActive(false);
            yield return credits.Play(fade);
            Finished?.Invoke();
        }
    }
}
