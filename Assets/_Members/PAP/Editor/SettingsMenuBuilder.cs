using System.Collections.Generic;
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
        private const int FontSize = 34;

        private static readonly Color VeilColor = new Color(0.07f, 0.15f, 0.2f, 0.7f);
        // 눈이나 모래처럼 밝은 화면에서도 글자가 읽히게 하는 그림자
        private static readonly Color ShadeColor = new Color(0f, 0.04f, 0.07f, 0.75f);
        private static readonly Vector2 ShadeOffset = new Vector2(2f, -2f);

        private static readonly (GameOption Option, string Name)[] Rows =
        {
            (GameOption.Resume, "계속하기"),
            (GameOption.ScreenSize, "화면 크기"),
            (GameOption.FullScreen, "전체 화면"),
            (GameOption.Sharpness, "선명도"),
            (GameOption.Shadows, "그림자"),
            (GameOption.VSync, "수직 동기화"),
            (GameOption.Volume, "전체 소리"),
            (GameOption.Music, "배경음악"),
            (GameOption.Nature, "자연 소리"),
            (GameOption.Effects, "효과음"),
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

            var rows = new List<Object>();
            for (int i = 0; i < Rows.Length; i++)
            {
                RectTransform area = Place(Rows[i].Option.ToString(), holder.transform, new Vector2(Left, Bottom + (Rows.Length - 1 - i) * RowHeight), new Vector2(Width, RowHeight));
                var row = area.gameObject.AddComponent<SettingsRow>();
                BuildKit.SetFields(row, ("label", Words(area, "Name", Rows[i].Name, TextAnchor.MiddleLeft, FontSize)), ("value", Words(area, "Value", "", TextAnchor.MiddleRight, FontSize)));
                BuildKit.SetChoice(row, "option", (int)Rows[i].Option);
                rows.Add(row);
            }

            // 위를 보는 화살촉을 눕혀 쓴다
            RectTransform marker = Place("Marker", holder.transform, new Vector2(Left - MarkerGap, Bottom), new Vector2(MarkerSize, RowHeight));
            Image arrow = Picture(marker, "Arrow", Color.white);
            arrow.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BuildKit.Root + "/Textures/ArrowMark.png");
            arrow.rectTransform.sizeDelta = Vector2.one * MarkerSize;
            arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -90f);

            var menu = holder.AddComponent<SettingsMenu>();
            BuildKit.SetFields(menu, ("group", group), ("marker", marker), ("sun", sun), ("mixer", mixer));
            BuildKit.SetArray(menu, "rows", rows);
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
