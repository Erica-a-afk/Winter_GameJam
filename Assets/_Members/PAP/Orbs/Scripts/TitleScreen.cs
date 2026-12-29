using System.Collections;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PAP.Orbs
{
    /// <summary>
    /// 메인화면. 흐린 해수면 위에 게임 이름이 한 글자씩 떠오르고, O 자리에는 섬이 든 구슬이 물에 뜬 듯 흔들리며 돈다(TitleOrb).
    /// 아무 키나 누르면 화면이 또렷해지며 그대로 하늘로 떠올라 전체 지도가 된다.
    /// </summary>
    public class TitleScreen : MonoBehaviour
    {
        private const float DawnTime = 1.6f, LetterDelay = 0.5f, LetterGap = 0.09f, LetterTime = 0.9f, LetterRise = 26f;
        private const float LineTime = 1.1f, PromptTime = 0.8f;
        private const float BreathTime = 1.7f, BreathLow = 0.35f;
        // 구슬이 물결에 흔들리는 크기와 빠르기
        private const float BobHeight = 7f, BobTime = 2.3f, SwayAngle = 5f, SwayTime = 3.1f;
        private const float LeaveTime = 0.6f, LeaveGap = 0.03f, LeaveRise = 40f;
        // 바다를 떠나기 전에 먼저 또렷해져야 같은 바다에서 떠오르는 것이 보인다
        private const float ClearTime = 0.9f;
        private const float SharpFocal = 1f;

        [SerializeField] private IslandCamera islandCamera;
        [SerializeField] private CinemachineCamera shot;
        [Tooltip("글자 뒤에 깔린 그늘과 화면 전체")]
        [SerializeField] private CanvasGroup words;
        [Tooltip("이름의 글자들. O 자리에는 구슬이 있다")]
        [SerializeField] private CanvasGroup[] letters;
        [SerializeField] private RectTransform orb;
        [SerializeField] private RectTransform line;
        [SerializeField] private CanvasGroup prompt;
        [Tooltip("처음에 화면을 덮은 막")]
        [SerializeField] private CanvasGroup veil;
        [Tooltip("배경을 흐리는 볼륨")]
        [SerializeField] private Volume blur;

        /// <summary>아무 키나 누를 때까지 머물다가 전체 지도로 넘어간다.</summary>
        public IEnumerator Play()
        {
            Sequence intro = Appear();
            yield return new WaitUntil(IsPressed);

            intro.Kill();
            SoundPlayer.Play(Sound.Accept);
            Leave();
            if (blur.profile.TryGet(out DepthOfField depth))
                DOVirtual.Float(depth.focalLength.value, SharpFocal, ClearTime, focal => depth.focalLength.value = focal).SetEase(Ease.OutSine).SetLink(gameObject);
            yield return islandCamera.LeaveTitle(shot);
            Destroy(gameObject);
        }

        private Sequence Appear()
        {
            Sequence intro = DOTween.Sequence().SetLink(gameObject);
            veil.alpha = 1f;
            intro.Insert(0f, veil.DOFade(0f, DawnTime).SetEase(Ease.InOutSine));
            for (int i = 0; i < letters.Length; i++)
            {
                var place = (RectTransform)letters[i].transform;
                float height = place.anchoredPosition.y, start = LetterDelay + i * LetterGap;
                letters[i].alpha = 0f;
                place.anchoredPosition += Vector2.down * LetterRise;
                intro.Insert(start, letters[i].DOFade(1f, LetterTime).SetEase(Ease.InOutSine));
                intro.Insert(start, place.DOAnchorPosY(height, LetterTime).SetEase(Ease.OutCubic));
            }

            float after = LetterDelay + letters.Length * LetterGap + LetterTime * 0.4f;
            line.localScale = new Vector3(0f, 1f, 1f);
            intro.Insert(after, line.DOScaleX(1f, LineTime).SetEase(Ease.OutCubic));
            prompt.alpha = 0f;
            intro.Insert(after + LineTime * 0.5f, prompt.DOFade(1f, PromptTime).SetEase(Ease.InOutSine));
            intro.OnComplete(() => prompt.DOFade(BreathLow, BreathTime).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(prompt.gameObject));

            orb.DOAnchorPosY(BobHeight, BobTime).SetRelative().SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(orb.gameObject);
            orb.localRotation = Quaternion.Euler(0f, 0f, -SwayAngle);
            orb.DOLocalRotate(Vector3.forward * SwayAngle, SwayTime).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(orb.gameObject);
            return intro;
        }

        // 글자가 차례로 위로 흩어지며 사라진다
        private void Leave()
        {
            veil.DOFade(0f, LeaveTime).SetLink(gameObject);
            prompt.DOKill();
            prompt.DOFade(0f, LeaveTime * 0.5f).SetLink(gameObject);
            line.DOScaleX(0f, LeaveTime).SetEase(Ease.InCubic).SetLink(gameObject);
            for (int i = 0; i < letters.Length; i++)
            {
                letters[i].DOFade(0f, LeaveTime).SetDelay(i * LeaveGap).SetEase(Ease.OutSine).SetLink(gameObject);
                ((RectTransform)letters[i].transform).DOAnchorPosY(LeaveRise, LeaveTime).SetRelative().SetDelay(i * LeaveGap).SetEase(Ease.InSine).SetLink(gameObject);
            }

            words.DOFade(0f, LeaveTime).SetDelay(letters.Length * LeaveGap).SetLink(gameObject);
        }

        // Esc는 설정창을 여는 키라 뺀다. 설정창을 닫는 데 쓴 입력으로 시작되지도 않게 한다
        private static bool IsPressed()
        {
            if (SettingsMenu.IsPaused) return false;
            Mouse mouse = Mouse.current;
            if (mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame)) return true;
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard.anyKey.wasPressedThisFrame && !keyboard.escapeKey.isPressed;
        }
    }
}
