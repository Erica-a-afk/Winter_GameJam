using System.Collections;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace PAP.Orbs
{
    /// <summary>
    /// 메인화면. 흐린 해수면 위에 게임 이름을 띄우고 기다리다가, 아무 키나 누르면 화면이 또렷해지며
    /// 그대로 하늘로 떠올라 전체 지도가 된다.
    /// </summary>
    public class TitleScreen : MonoBehaviour
    {
        private const float WordsFade = 0.7f;
        private const float BreathTime = 1.6f;
        private const float BreathLow = 0.5f;
        // 바다를 떠나기 전에 먼저 또렷해져야 같은 바다에서 떠오르는 것이 보인다
        private const float ClearTime = 1.4f;
        private const float SharpFocal = 1f;

        [SerializeField] private IslandCamera islandCamera;
        [SerializeField] private CinemachineCamera shot;
        [SerializeField] private CanvasGroup words;
        [SerializeField] private Text prompt;
        [Tooltip("배경을 흐리는 볼륨")]
        [SerializeField] private Volume blur;

        /// <summary>아무 키나 누를 때까지 머물다가 전체 지도로 넘어간다.</summary>
        public IEnumerator Play()
        {
            prompt.DOFade(BreathLow, BreathTime).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(prompt.gameObject);
            yield return new WaitUntil(IsPressed);

            words.DOFade(0f, WordsFade).SetEase(Ease.OutSine).SetLink(gameObject);
            if (blur.profile.TryGet(out DepthOfField depth))
                DOVirtual.Float(depth.focalLength.value, SharpFocal, ClearTime, focal => depth.focalLength.value = focal).SetEase(Ease.OutSine).SetLink(gameObject);
            yield return islandCamera.LeaveTitle(shot);
            Destroy(gameObject);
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
