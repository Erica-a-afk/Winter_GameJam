using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace PAP.EditorTools
{
    /// <summary>설정창을 만든다. 상자나 단추 그림 없이 화면 왼쪽 아래에 글자만 놓고, 뒤에는 화면 전체를 덮는 옅은 막을 깐다.</summary>
    public static class SettingsMenuBuilder
    {
        // 영어와 숫자는 Open Sans, 거기 없는 한글은 글꼴 설정에 이어 둔 Noto Sans KR로 나온다
        internal const string FontPath = BuildKit.Root + "/Fonts/OpenSans-Regular.ttf";
        // 1920 × 1080 화면에서 잰 자리
        private const float Left = 200f, Bottom = 100f, Width = 580f, RowHeight = 56f, MarkerSize = 40f, MarkerGap = 48f;
        private const int FontSize = 34, TabSize = 40, QuestionSize = 46, WarningSize = 26;

        private static readonly Color VeilColor = new Color(0.07f, 0.15f, 0.2f, 0.7f);
        // 눈이나 모래처럼 밝은 화면에서도 글자가 읽히게 하는 그림자
        private static readonly Color ShadeColor = new Color(0f, 0.04f, 0.07f, 0.75f);
        private static readonly Vector2 ShadeOffset = new Vector2(2f, -2f);

        // SettingsPage의 차례와 같다
        private static readonly string[] Pages = { "그래픽", "음악", "게임" };
        private const float TabWidth = 130f, TabGap = 34f, TabLine = 3f;
        // 늘 보이는 줄과 갈래, 갈래와 그 이름 사이의 틈. 줄 높이의 몇 배인지로 적는다
        private const float PageGap = 0.7f, TabRise = 0.45f;

        private static readonly (GameOption Option, string Name)[] Rows =
        {
            (GameOption.ScreenSize, "화면 크기"),
            (GameOption.FullScreen, "전체 화면"),
            (GameOption.Sharpness, "선명도"),
            (GameOption.Shadows, "그림자"),
            (GameOption.VSync, "수직 동기화"),
            (GameOption.Volume, "전체 소리"),
            (GameOption.Music, "배경음악"),
            (GameOption.Nature, "자연 소리"),
            (GameOption.Effects, "효과음"),
            (GameOption.QuickShow, "빠르게 연출보기"),
            (GameOption.ShowSpeed, "연출 배속"),
            (GameOption.Resume, "계속하기"),
            (GameOption.Rescue, "끼였을 때 시작 지점으로"),
            (GameOption.Restart, "처음부터"),
            (GameOption.Quit, "게임 끝내기")
        };

        public static void Build(Light sun, AudioMixer mixer)
        {
            // 화면을 덮는 검은 막보다 위
            GameObject holder = CreateCanvas("SettingsCanvas", 20).gameObject;
            var group = holder.GetComponent<CanvasGroup>();
            group.alpha = 0f;

            Image veil = Picture(holder.transform, "Veil", VeilColor);
            Fill(veil.rectTransform);

            CanvasGroup list = Sheet("List", holder.transform), question = Sheet("Question", holder.transform);
            question.alpha = 0f;
            var rows = new List<Object>();
            // 늘 보이는 줄은 맨 아래에, 갈래들은 그 위 같은 자리에 윗줄을 맞춰 겹쳐 둔다
            ILookup<SettingsPage, (GameOption Option, string Name)> pages = Rows.ToLookup(row => GameOptions.PageOf(row.Option));
            int always = pages[SettingsPage.Always].Count(), tallest = pages.Where(page => page.Key != SettingsPage.Always).Max(page => page.Count());
            foreach (IGrouping<SettingsPage, (GameOption Option, string Name)> page in pages)
            {
                float top = page.Key == SettingsPage.Always ? always - 1 : always + PageGap + tallest - 1;
                foreach ((GameOption option, string name) in page) rows.Add(Row(list.transform, name, top--, option));
            }

            SettingsTabs tabs = Tabs(list.transform, always + PageGap + tallest + TabRise);

            // 처음부터를 고르면 줄들 대신 같은 자리에 물음이 뜬다
            RectTransform asked = Place("Asked", question.transform, new Vector2(Left, Bottom + RowHeight * 3.4f), new Vector2(Width, RowHeight));
            Words(asked, "Words", "다시 시작하시겠습니까?", TextAnchor.MiddleLeft, QuestionSize);
            RectTransform warned = Place("Warned", question.transform, new Vector2(Left, Bottom + RowHeight * 2.5f), new Vector2(Width, RowHeight));
            Words(warned, "Words", "지금까지의 진행은 모두 지워집니다.", TextAnchor.MiddleLeft, WarningSize).color = new Color(1f, 1f, 1f, 0.8f);
            var answers = new List<Object> { Row(question.transform, "아니요", 1, GameOption.Resume), Row(question.transform, "예", 0, GameOption.Restart) };
            RectTransform marker = Marker(list.transform), answerMarker = Marker(question.transform);

            var menu = holder.AddComponent<SettingsMenu>();
            BuildKit.SetFields(menu, ("group", group), ("marker", marker), ("sun", sun), ("mixer", mixer), ("tabs", tabs), ("list", list), ("question", question), ("answerMarker", answerMarker));
            BuildKit.SetArray(menu, "answers", answers);
            BuildKit.SetArray(menu, "rows", rows);
        }

        private static CanvasGroup Sheet(string name, Transform parent)
        {
            RectTransform area = Place(name, parent, Vector2.zero, Vector2.zero);
            return area.gameObject.AddComponent<CanvasGroup>();
        }

        private static SettingsTabs Tabs(Transform parent, float line)
        {
            RectTransform area = Place("Tabs", parent, new Vector2(Left, Bottom + line * RowHeight), new Vector2(Width, RowHeight));
            var names = new List<Object>();
            var lines = new List<Object>();
            for (int i = 0; i < Pages.Length; i++)
            {
                RectTransform tab = Place(Pages[i], area, new Vector2(i * (TabWidth + TabGap), 0f), new Vector2(TabWidth, RowHeight));
                names.Add(Words(tab, "Name", Pages[i], TextAnchor.MiddleLeft, TabSize));
                Image under = Picture(tab, "Line", Color.white);
                under.rectTransform.anchorMin = under.rectTransform.anchorMax = under.rectTransform.pivot = Vector2.zero;
                under.rectTransform.sizeDelta = new Vector2(TabWidth, TabLine);
                lines.Add(under);
            }

            var tabs = area.gameObject.AddComponent<SettingsTabs>();
            BuildKit.SetArray(tabs, "names", names);
            BuildKit.SetArray(tabs, "lines", lines);
            return tabs;
        }

        // line은 밑에서부터의 줄 차례
        private static SettingsRow Row(Transform parent, string name, float line, GameOption option)
        {
            RectTransform area = Place(name, parent, new Vector2(Left, Bottom + line * RowHeight), new Vector2(Width, RowHeight));
            var row = area.gameObject.AddComponent<SettingsRow>();
            BuildKit.SetFields(row, ("label", Words(area, "Name", name, TextAnchor.MiddleLeft, FontSize)), ("value", Words(area, "Value", "", TextAnchor.MiddleRight, FontSize)));
            BuildKit.SetChoice(row, "option", (int)option);
            return row;
        }

        // 고른 줄 앞의 세모. 위를 보는 화살촉을 눕혀 쓴다
        private static RectTransform Marker(Transform parent)
        {
            RectTransform marker = Place("Marker", parent, new Vector2(Left - MarkerGap, Bottom), new Vector2(MarkerSize, RowHeight));
            Image arrow = Picture(marker, "Arrow", Color.white);
            arrow.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BuildKit.Root + "/Textures/ArrowMark.png");
            arrow.rectTransform.sizeDelta = Vector2.one * MarkerSize;
            arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -90f);
            return marker;
        }

        /// <summary>1920 × 1080을 기준으로 화면 높이에 맞춰 커지는 글자 화면. 메인화면도 함께 쓴다.</summary>
        internal static Canvas CreateCanvas(string name, int order)
        {
            var holder = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
            var canvas = holder.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = holder.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;
            var group = holder.GetComponent<CanvasGroup>();
            group.interactable = group.blocksRaycasts = false;
            return canvas;
        }

        internal static RectTransform Place(string name, Transform parent, Vector2 corner, Vector2 size)
        {
            var area = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            area.SetParent(parent, false);
            area.anchorMin = area.anchorMax = area.pivot = Vector2.zero;
            area.anchoredPosition = corner;
            area.sizeDelta = size;
            return area;
        }

        internal static void Fill(RectTransform area)
        {
            area.anchorMin = Vector2.zero;
            area.anchorMax = Vector2.one;
            area.sizeDelta = Vector2.zero;
        }

        internal static Image Picture(Transform parent, string name, Color color)
        {
            var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        internal static Text Words(Transform parent, string name, string words, TextAnchor side, int size)
        {
            var text = new GameObject(name, typeof(Text)).GetComponent<Text>();
            text.transform.SetParent(parent, false);
            Fill(text.rectTransform);
            text.font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            text.fontSize = size;
            text.alignment = side;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            text.text = words;
            var shade = text.gameObject.AddComponent<Shadow>();
            shade.effectColor = ShadeColor;
            shade.effectDistance = ShadeOffset;
            return text;
        }
    }
}
