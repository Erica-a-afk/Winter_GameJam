using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace PAP
{
    /// <summary>
    /// Esc로 여닫는 글자 설정창. 여는 동안 시간이 멈추고 게임 화면은 옅은 막 뒤로 물러난다.
    /// 위아래로 줄을 고르고 좌우나 Enter로 값을 바꾼다. 마우스는 올리면 고르고 누르면 바꾼다.
    /// </summary>
    public class SettingsMenu : MonoBehaviour
    {
        private const float FadeTime = 0.3f;
        // 화면 크기는 넘겨 보는 동안 화면이 번쩍이지 않게, 손을 멈춘 뒤에 바꾼다
        private const float ScreenDelay = 0.7f;

        [SerializeField] private CanvasGroup group;
        [Tooltip("고른 줄 앞에 붙는 작은 세모")]
        [SerializeField] private RectTransform marker;
        [SerializeField] private SettingsRow[] rows;
        [SerializeField] private Light sun;
        [SerializeField] private AudioMixer mixer;

        private GameOptions options;
        private bool isOpen;
        private bool isQuitAsked;
        private int chosen;
        private float screenTime = float.MaxValue;
        private Vector2 pointer;

        /// <summary>설정창이 게임을 멈춰 둔 동안인지. 닫는 데 쓴 입력이 게임에 닿지 않게 닫은 다음 프레임에 풀린다.</summary>
        public static bool IsPaused { get; private set; }

        private void Awake()
        {
            options = new GameOptions(sun, mixer);
            group.alpha = 0f;
            Refresh();
        }

        // 믹서는 씬이 다 깨어난 다음에야 값을 받는다
        private void Start() => options.ApplySound();

        // 연 채로 씬이 끝나도 시간이 멈춰 있지 않게 한다
        private void OnDestroy()
        {
            options?.Restore();
            if (!IsPaused) return;
            IsPaused = false;
            Time.timeScale = 1f;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (isOpen) Close();
                else Open();
                return;
            }

            if (!isOpen) return;
            if (Time.unscaledTime > screenTime) ApplyScreen();
            int move = Pressed(keyboard.downArrowKey, keyboard.sKey) - Pressed(keyboard.upArrowKey, keyboard.wKey);
            int turn = Pressed(keyboard.rightArrowKey, keyboard.dKey) - Pressed(keyboard.leftArrowKey, keyboard.aKey);
            if (move != 0) Choose(FindOpenRow(move));
            if (turn != 0) Change(turn);
            if (Pressed(keyboard.enterKey, keyboard.spaceKey) > 0) Confirm();
            if (isOpen) UsePointer();
        }

        private static int Pressed(KeyControl key, KeyControl other) => key.wasPressedThisFrame || other.wasPressedThisFrame ? 1 : 0;

        private void Open()
        {
            isOpen = IsPaused = true;
            Time.timeScale = 0f;
            pointer = Mouse.current.position.ReadValue();
            Choose(0);
            Fade(1f);
        }

        private void Close()
        {
            SoundPlayer.Play(Sound.Accept);
            isOpen = false;
            if (screenTime < float.MaxValue) ApplyScreen();
            options.Save();
            Fade(0f);
            StartCoroutine(Release());
        }

        private IEnumerator Release()
        {
            yield return null;
            if (isOpen) yield break;
            IsPaused = false;
            Time.timeScale = 1f;
        }

        private void Fade(float alpha)
        {
            group.DOKill();
            group.DOFade(alpha, FadeTime).SetEase(Ease.OutSine).SetUpdate(true).SetLink(gameObject);
        }

        // 마우스를 움직일 때만 줄을 고쳐 골라, 가만히 둔 마우스가 키보드를 방해하지 않는다
        private void UsePointer()
        {
            Vector2 now = Mouse.current.position.ReadValue();
            bool isClicked = Mouse.current.leftButton.wasPressedThisFrame;
            if (now == pointer && !isClicked) return;
            pointer = now;
            for (int i = 0; i < rows.Length; i++)
            {
                if (!GameOptions.CanChange(rows[i].Option) || !RectTransformUtility.RectangleContainsScreenPoint(rows[i].Area, now)) continue;
                if (i != chosen) Choose(i);
                if (isClicked) Confirm();
                return;
            }
        }

        private int FindOpenRow(int way)
        {
            int next = chosen;
            do next = (next + way + rows.Length) % rows.Length;
            while (!GameOptions.CanChange(rows[next].Option));
            return next;
        }

        private void Choose(int row)
        {
            chosen = row;
            SoundPlayer.Play(Sound.Tick);
            isQuitAsked = false;
            Refresh();
        }

        private void Confirm()
        {
            switch (rows[chosen].Option)
            {
                case GameOption.Resume:
                    Close();
                    break;
                case GameOption.Quit:
                    Quit();
                    break;
                default:
                    Change(1);
                    break;
            }
        }

        private void Change(int way)
        {
            GameOption option = rows[chosen].Option;
            if (option is GameOption.Resume or GameOption.Quit) return;
            options.Step(option, way);
            SoundPlayer.Play(Sound.Accept);
            if (option is GameOption.ScreenSize or GameOption.FullScreen) screenTime = Time.unscaledTime + ScreenDelay;
            Refresh();
        }

        private void ApplyScreen()
        {
            screenTime = float.MaxValue;
            options.ApplyScreen();
        }

        // 진행이 저장되지 않으므로 한 번 더 확인한다
        private void Quit()
        {
            if (isQuitAsked)
            {
                options.Save();
                Application.Quit();
            }

            isQuitAsked = true;
            Refresh();
        }

        private void Refresh()
        {
            for (int i = 0; i < rows.Length; i++)
            {
                GameOption option = rows[i].Option;
                string text = option == GameOption.Quit && isQuitAsked ? "한 번 더 누르면 꺼짐" : options.ValueOf(option);
                rows[i].Show(text, i == chosen, !GameOptions.CanChange(option));
            }

            marker.anchoredPosition = new Vector2(marker.anchoredPosition.x, rows[chosen].Area.anchoredPosition.y);
        }
    }
}
