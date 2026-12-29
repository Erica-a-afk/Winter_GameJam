using PAP.EditorTools;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PAP.Orbs.EditorTools
{
    /// <summary>첫 조작을 알리는 키 그림을 화면에 놓는다. 글자는 설정창과 같은 글꼴이다.</summary>
    public static class KeyGuideBuilder
    {
        // 1920 × 1080 화면에서 잰 크기
        private const float KeySize = 82f, KeyGap = 10f, Bottom = 120f, SpaceWidth = 250f, SpaceHeight = 74f;
        private const int LetterSize = 34, SpaceLetterSize = 26;
        // 키의 아래 두께만큼 글자를 윗면 가운데로 올린다
        private const float LetterLift = 5f;

        public static KeyGuide Build(Turtle turtle, WorldOrb orb, Camera view)
        {
            var holder = new GameObject("KeyGuideCanvas", typeof(Canvas), typeof(CanvasScaler));
            var canvas = holder.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            // 화면을 덮는 검은 막보다 아래
            canvas.sortingOrder = 5;
            var scaler = holder.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;

            var font = AssetDatabase.LoadAssetAtPath<Font>(SettingsMenuBuilder.FontPath);
            Sprite square = TextureFactory.KeyCap(BuildKit.Root + "/Textures/KeyCap.png", 1f), wide = TextureFactory.KeyCap(BuildKit.Root + "/Textures/KeyCapWide.png", SpaceWidth / SpaceHeight);

            CanvasGroup walk = Group("Walk", holder.transform);
            var bottom = (RectTransform)walk.transform;
            bottom.anchorMin = bottom.anchorMax = new Vector2(0.5f, 0f);
            bottom.anchoredPosition = new Vector2(0f, Bottom);
            const float step = KeySize + KeyGap;
            Vector2 size = Vector2.one * KeySize;
            var keys = new Object[] { Key("W", bottom, new Vector2(0f, step), size, square, font, LetterSize), Key("A", bottom, new Vector2(-step, 0f), size, square, font, LetterSize), Key("S", bottom, Vector2.zero, size, square, font, LetterSize), Key("D", bottom, new Vector2(step, 0f), size, square, font, LetterSize) };

            CanvasGroup grab = Group("Grab", holder.transform);
            RectTransform space = Key("Space", grab.transform, Vector2.zero, new Vector2(SpaceWidth, SpaceHeight), wide, font, SpaceLetterSize);

            var guide = holder.AddComponent<KeyGuide>();
            BuildKit.SetFields(guide, ("turtle", turtle), ("orb", orb), ("view", view), ("walk", walk), ("grab", grab), ("grabKey", space));
            BuildKit.SetArray(guide, "walkKeys", keys);
            return guide;
        }

        private static CanvasGroup Group(string name, Transform parent)
        {
            var group = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup)).GetComponent<CanvasGroup>();
            group.transform.SetParent(parent, false);
            ((RectTransform)group.transform).sizeDelta = Vector2.zero;
            group.alpha = 0f;
            group.interactable = group.blocksRaycasts = false;
            return group;
        }

        private static RectTransform Key(string word, Transform parent, Vector2 at, Vector2 size, Sprite cap, Font font, int letter)
        {
            Image key = SettingsMenuBuilder.Picture(parent, "Key_" + word, Color.white);
            key.sprite = cap;
            key.rectTransform.anchoredPosition = at;
            key.rectTransform.sizeDelta = size;
            Text text = SettingsMenuBuilder.Words(key.rectTransform, "Letter", word, font, TextAnchor.MiddleCenter);
            text.fontSize = letter;
            text.color = Color.white;
            text.rectTransform.anchoredPosition = Vector2.up * LetterLift;
            return key.rectTransform;
        }
    }
}
