using System;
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
    /// 위쪽의 그래픽과 음악 가운데 하나만 펼쳐지고, 계속하기와 처음부터와 끝내기는 늘 아래에 있다.
    /// 위아래로 줄을 고르고 좌우나 Enter로 값을 바꾼다. Tab을 누르면 갈래가 바로 넘어간다. 마우스는 올리면 고르고 누르면 바꾼다.
    /// </summary>
    public class SettingsMenu : MonoBehaviour
    {
        private const float FadeTime = 0.3f;
        // 화면 크기는 넘겨 보는 동안 화면이 번쩍이지 않게, 손을 멈춘 뒤에 바꾼다
        private const float ScreenDelay = 0.7f;
        // 줄 대신 맨 위의 갈래를 고른 상태
        private const int OnTabs = -1;

        [SerializeField] private CanvasGroup group;
        [Tooltip("고른 줄 앞에 붙는 작은 세모")]
        [SerializeField] private RectTransform marker;
        [SerializeField] private SettingsTabs tabs;
        [SerializeField] private SettingsRow[] rows;
        [SerializeField] private Light sun;
        [SerializeField] private AudioMixer mixer;
        [Tooltip("설정 줄들을 담은 자리와, 처음부터를 고르면 그 대신 뜨는 물음")]
        [SerializeField] private CanvasGroup list;
        [SerializeField] private CanvasGroup question;
        [Tooltip("물음의 대답. 아니요, 예 차례")]
        [SerializeField] private SettingsRow[] answers;
        [SerializeField] private RectTransform answerMarker;

        private GameOptions options;
        private bool isOpen;
        private bool isQuitAsked;
        private bool isAsking;
        private int answer;
        private int chosen;
        private int page;
        private float screenTime = float.MaxValue;
        private Vector2 pointer;

        /// <summary>설정창이 게임을 멈춰 둔 동안인지. 닫는 데 쓴 입력이 게임에 닿지 않게 닫은 다음 프레임에 풀린다.</summary>
        public static bool IsPaused { get; private set; }
        /// <summary>처음부터 다시 시작하겠다고 대답했다.</summary>
        public static event Action Restarted;
        /// <summary>어딘가에 끼어서 지금 섬의 시작 지점으로 돌아가겠다고 했다.</summary>
        public static event Action Rescued;

        private void Awake()
        {
            options = new GameOptions(sun, mixer);
            group.alpha = 0f;
            ShowQuestion(false);
            Refresh();
        }

        // 믹서는 씬이 다 깨어난 다음에야 값을 받는다
        private void Start() => options.ApplySound();

        // 연 채로 씬이 끝나도 시간이 멈춰 있지 않게 한다
        private void OnDestroy()
        {
            options?.Restore();
            IsPaused = false;
            Pace.Reset();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (isAsking) ShowQuestion(false);
                else if (isOpen) Close();
                else Open();
                return;
            }

            if (!isOpen) return;
            if (Time.unscaledTime > screenTime) ApplyScreen();
            int move = Pressed(keyboard.downArrowKey, keyboard.sKey) - Pressed(keyboard.upArrowKey, keyboard.wKey);
            int turn = Pressed(keyboard.rightArrowKey, keyboard.dKey) - Pressed(keyboard.leftArrowKey, keyboard.aKey);
            if (isAsking)
            {
                Ask(move, turn);
                return;
            }

            if (move != 0) Choose(FindOpenRow(move));
            if (turn != 0) Change(turn);
            if (keyboard.tabKey.wasPressedThisFrame) TurnPage(1);
            if (Pressed(keyboard.enterKey, keyboard.spaceKey) > 0) Confirm();
            if (isOpen) UsePointer();
        }

        private static int Pressed(KeyControl key, KeyControl other) => key.wasPressedThisFrame || other.wasPressedThisFrame ? 1 : 0;

        private void Open()
        {
            isOpen = IsPaused = true;
            Pace.Stop();
            pointer = Mouse.current.position.ReadValue();
            Choose(Array.FindIndex(rows, row => row.Option == GameOption.Resume));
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
            Pace.Go();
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
            int tab = tabs.FindAt(now);
            if (tab >= 0)
            {
                if (chosen != OnTabs) Choose(OnTabs);
                if (isClicked && tab != page) TurnPage(tab - page);
                return;
            }

            for (int i = 0; i < rows.Length; i++)
            {
                if (!IsOpenRow(i) || !RectTransformUtility.RectangleContainsScreenPoint(rows[i].Area, now)) continue;
                if (i != chosen) Choose(i);
                if (isClicked) Confirm();
                return;
            }
        }

        // ---------------------------------------------------------------- 처음부터

        // 잘못 눌러 진행을 잃지 않게, 늘 아니요를 먼저 고른 채 묻는다
        private void ShowQuestion(bool isShown)
        {
            isAsking = isShown;
            list.alpha = isShown ? 0f : 1f;
            question.alpha = isShown ? 1f : 0f;
            pointer = Mouse.current.position.ReadValue();
            ChooseAnswer(0);
            if (isOpen) SoundPlayer.Play(Sound.Tick);
        }

        private void ChooseAnswer(int next)
        {
            answer = next;
            for (int i = 0; i < answers.Length; i++) answers[i].Show("", i == answer, false);
            answerMarker.anchoredPosition = new Vector2(answerMarker.anchoredPosition.x, answers[answer].Area.anchoredPosition.y);
        }

        private void Ask(int move, int turn)
        {
            if (move != 0 || turn != 0)
            {
                ChooseAnswer(1 - answer);
                SoundPlayer.Play(Sound.Tick);
            }

            bool isDone = Pressed(Keyboard.current.enterKey, Keyboard.current.spaceKey) > 0, isClicked = Mouse.current.leftButton.wasPressedThisFrame;
            Vector2 now = Mouse.current.position.ReadValue();
            if (now != pointer || isClicked)
            {
                pointer = now;
                int pointed = Array.FindIndex(answers, row => RectTransformUtility.RectangleContainsScreenPoint(row.Area, now));
                if (pointed >= 0 && pointed != answer) ChooseAnswer(pointed);
                isDone |= isClicked && pointed >= 0;
            }

            if (!isDone) return;
            if (answer == 0)
            {
                ShowQuestion(false);
                return;
            }

            SoundPlayer.Play(Sound.Accept);
            options.Save();
            Restarted?.Invoke();
        }

        private int FindOpenRow(int way)
        {
            // 갈래까지 한 바퀴로 돈다
            int next = chosen, count = rows.Length + 1;
            do next = (next + 1 + way + count) % count - 1;
            while (next != OnTabs && !IsOpenRow(next));
            return next;
        }

        private bool IsShown(SettingsRow row) => GameOptions.PageOf(row.Option) is var own && (own == SettingsPage.Always || (int)own == page);
        private bool IsOpenRow(int row) => IsShown(rows[row]) && GameOptions.CanChange(rows[row].Option);

        private void TurnPage(int way)
        {
            page = (page + way + tabs.Count) % tabs.Count;
            SoundPlayer.Play(Sound.Accept);
            // 접힌 갈래의 줄을 고르고 있었으면 갈래로 올라간다
            if (chosen != OnTabs && !IsShown(rows[chosen])) chosen = OnTabs;
            isQuitAsked = false;
            Refresh();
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
            if (chosen == OnTabs)
            {
                TurnPage(1);
                return;
            }

            switch (rows[chosen].Option)
            {
                case GameOption.Resume:
                    Close();
                    break;
                case GameOption.Quit:
                    Quit();
                    break;
                case GameOption.Rescue:
                    Close();
                    Rescued?.Invoke();
                    break;
                case GameOption.Restart:
                    ShowQuestion(true);
                    break;
                default:
                    Change(1);
                    break;
            }
        }

        private void Change(int way)
        {
            if (chosen == OnTabs)
            {
                TurnPage(way);
                return;
            }

            GameOption option = rows[chosen].Option;
            if (option is GameOption.Resume or GameOption.Rescue or GameOption.Restart or GameOption.Quit) return;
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

        // 진행은 저장되지만, 잘못 눌러 꺼지지 않게 한 번 더 확인한다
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
            tabs.Show(page);
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i].gameObject.SetActive(IsShown(rows[i]));
                GameOption option = rows[i].Option;
                string text = option == GameOption.Quit && isQuitAsked ? "한 번 더 누르면 꺼짐" : options.ValueOf(option);
                rows[i].Show(text, i == chosen, !GameOptions.CanChange(option));
            }

            marker.anchoredPosition = new Vector2(marker.anchoredPosition.x, (chosen == OnTabs ? tabs.Area : rows[chosen].Area).anchoredPosition.y);
        }
    }
}
