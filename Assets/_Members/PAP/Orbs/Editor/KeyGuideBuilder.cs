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

        public static KeyGuide Build(Turtle turtle, WorldOrb orb)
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

            Sprite square = TextureFactory.KeyCap(BuildKit.Root + "/Textures/KeyFrame.png", 1f), wide = TextureFactory.KeyCap(BuildKit.Root + "/Textures/KeyFrameWide.png", SpaceWidth / SpaceHeight);

            CanvasGroup walk = Group("Walk", holder.transform);
            Transform bottom = walk.transform;
            const float step = KeySize + KeyGap;
            Vector2 size = Vector2.one * KeySize;
            Key("W", bottom, new Vector2(0f, step), size, square, LetterSize);
            Key("A", bottom, new Vector2(-step, 0f), size, square, LetterSize);
            Key("S", bottom, Vector2.zero, size, square, LetterSize);
            Key("D", bottom, new Vector2(step, 0f), size, square, LetterSize);

            CanvasGroup grab = Group("Grab", holder.transform);
            RectTransform space = Key("Space", grab.transform, Vector2.zero, new Vector2(SpaceWidth, SpaceHeight), wide, SpaceLetterSize);

            var guide = holder.AddComponent<KeyGuide>();
            BuildKit.SetFields(guide, ("turtle", turtle), ("orb", orb), ("walk", walk), ("grab", grab), ("grabKey", space));
            return guide;
        }

        private static CanvasGroup Group(string name, Transform parent)
        {
            var group = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup)).GetComponent<CanvasGroup>();
            group.transform.SetParent(parent, false);
            // 둘 다 화면 아래 가운데에 뜬다
            var area = (RectTransform)group.transform;
            area.anchorMin = area.anchorMax = new Vector2(0.5f, 0f);
            area.anchoredPosition = new Vector2(0f, Bottom);
            area.sizeDelta = Vector2.zero;
            group.alpha = 0f;
            group.interactable = group.blocksRaycasts = false;
            return group;
        }

        private static RectTransform Key(string word, Transform parent, Vector2 at, Vector2 size, Sprite cap, int letter)
        {
            Image key = SettingsMenuBuilder.Picture(parent, "Key_" + word, Color.white);
            key.sprite = cap;
            key.rectTransform.anchoredPosition = at;
            key.rectTransform.sizeDelta = size;
            Text text = SettingsMenuBuilder.Words(key.rectTransform, "Letter", word, TextAnchor.MiddleCenter, letter);
            text.color = Color.white;
            // 밝은 모래와 눈 위에서도 흰 테두리가 보인다
            var shade = key.gameObject.AddComponent<Shadow>();
            shade.effectColor = new Color(0f, 0f, 0f, 0.55f);
            shade.effectDistance = new Vector2(1.5f, -2f);
            return key.rectTransform;
        }
    }
}
