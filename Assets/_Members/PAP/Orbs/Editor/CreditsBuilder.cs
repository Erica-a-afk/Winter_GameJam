using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace PAP.Orbs.EditorTools
{
    /// <summary>크레딧을 만든다. 이름과 맡은 일, 섬마다 풍경을 비추는 자리가 여기 있다.</summary>
    public static class CreditsBuilder
    {
        // 섬, 솟을 땅, 맡은 일, 이름, 풍경의 거리·각도·방향. 섬과 땅이 겹치지 않게 짝지어 다섯 구슬이 한 번씩 나온다
        private static readonly (string Isle, OrbTheme Orb, string Role, string Name, float Distance, float Pitch, float Yaw)[] People =
        {
            ("Plain", OrbTheme.Ice, "총괄 / 개발", "임태헌", 88f, 15f, -35f),
            ("Desert", OrbTheme.River, "개발", "이윤건", 88f, 16f, -28f),
            ("River", OrbTheme.Volcano, "개발", "당효민", 92f, 17f, 4f),
            ("Ice", OrbTheme.Plain, "기획", "권혁주", 88f, 15f, -33f),
            ("Volcano", OrbTheme.Desert, "아트", "황선우", 88f, 16f, 30f)
        };

        private const string LastHead = "WORTLE", LastWords = "플레이해 주셔서 감사합니다";
        private const float LookHeight = 4f, FarPlane = 1600f;
        // 다섯 섬이 모두 들어오는 마지막 풍경
        private static readonly Vector3 LastTarget = new Vector3(80f, 0f, -36f);
        private const float LastDistance = 245f, LastPitch = 23f;
        // 화면을 덮는 검은 막(10)보다 위, 설정창(20)보다 아래
        private const int CanvasOrder = 12;
        // 1920 × 1080 화면 한가운데에서 잰 자리
        private static readonly Vector2 NamePlace = new Vector2(-610f, -370f), LastPlace = new Vector2(0f, -340f);
        private const int NameSize = 84, RoleSize = 29, LastSize = 52;
        private const float NameTracking = 24f, RoleTracking = 7f, LastTracking = 11f;
        private const float RoleHeight = 112f, LineHeight = 72f, LineWidth = 380f, LineThick = 2f;

        public static void Build(Island[] isles, IslandCamera islandCamera, WorldAir air)
        {
            var root = new GameObject("Credits").transform;
            CinemachineCamera shot = BuildKit.CreateVirtualCamera("CM Credits", 36f, -1);
            shot.transform.SetParent(root, false);
            shot.Lens.FarClipPlane = FarPlane;

            Transform View(string name, Vector3 target, float distance, float pitch, float yaw)
            {
                Transform view = BuildKit.Child(root, name, Vector3.zero);
                Quaternion turn = Quaternion.Euler(pitch, yaw, 0f);
                view.SetPositionAndRotation(target - turn * Vector3.forward * distance, turn);
                return view;
            }

            Transform stage = BuildKit.Child(root, "Stage", Vector3.zero);
            TitleBuilder.BuildSky(stage);
            Canvas canvas = SettingsMenuBuilder.CreateCanvas("CreditsCanvas", CanvasOrder);
            canvas.transform.SetParent(stage, false);

            Island[] order = People.Select(person => isles.First(isle => isle.name == "Isle_" + person.Isle)).ToArray();
            Transform last = View("View_Last", LastTarget, LastDistance, LastPitch, 0f);
            // 어디까지가 비추는 곳인지 크기에 적어 둔다
            last.localScale = new Vector3(1f, 1f, LastDistance);

            var credits = root.gameObject.AddComponent<Credits>();
            BuildKit.SetFields(credits, ("islandCamera", islandCamera), ("shot", shot), ("soundscape", Object.FindFirstObjectByType<Soundscape>()), ("air", air), ("stage", stage.gameObject),
                ("lastView", last), ("lastCard", Card(canvas.transform, LastHead, LastWords, LastPlace, LastSize, LastTracking)));
            BuildKit.SetArray(credits, "isles", order.Select(isle => (Object)isle).ToList());
            BuildKit.SetArray(credits, "sites", order.Select(isle => (Object)isle.GetComponentInChildren<MergeSite>()).ToList());
            BuildKit.SetArray(credits, "views", People.Select((person, i) => (Object)View("View_" + person.Isle, order[i].transform.position + Vector3.up * LookHeight, person.Distance, person.Pitch, person.Yaw)).ToList());
            BuildKit.SetArray(credits, "cards", People.Select(person => (Object)Card(canvas.transform, person.Role, person.Name, NamePlace, NameSize, NameTracking)).ToList());
            var serialized = new SerializedObject(credits);
            SerializedProperty orbs = serialized.FindProperty("orbs");
            orbs.arraySize = People.Length;
            for (int i = 0; i < People.Length; i++) orbs.GetArrayElementAtIndex(i).enumValueIndex = (int)People[i].Orb;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            BuildKit.SetFields(Object.FindFirstObjectByType<Ending>(), ("credits", credits), ("air", air));
            stage.gameObject.SetActive(false);
        }

        private static CreditCard Card(Transform canvas, string role, string name, Vector2 place, int size, float tracking)
        {
            RectTransform root = TitleBuilder.Group("Card_" + name, canvas, 0f);
            SettingsMenuBuilder.Fill(root);
            // 이름은 이름이 있는 쪽 아래에서만 어둡게 깔린 그늘 위에 뜬다
            Image shade = SettingsMenuBuilder.Picture(root, "Shade", Color.white);
            SettingsMenuBuilder.Fill(shade.rectTransform);
            bool isLeft = place.x < 0f;
            shade.sprite = TitleBuilder.Gradient(isLeft ? "CreditsShade" : "CreditsShadeWide", 128, 128,
                (x, y) => 0.78f * Mathf.Pow(1f - y, 2.4f) * (isLeft ? Mathf.Pow(1f - x, 1.1f) : 1f), new Color(0.01f, 0.04f, 0.07f));

            RectTransform head = TitleBuilder.Group("Role", root, place.y + RoleHeight);
            head.anchoredPosition = new Vector2(place.x, head.anchoredPosition.y);
            TitleBuilder.Spell(head, role, RoleSize, RoleTracking);
            Image line = SettingsMenuBuilder.Picture(root, "Line", Color.white);
            line.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BuildKit.Root + "/Textures/TitleLine.png");
            line.rectTransform.sizeDelta = new Vector2(LineWidth, LineThick);
            line.rectTransform.anchoredPosition = place + Vector2.up * LineHeight;
            RectTransform words = TitleBuilder.Group("Name", root, place.y);
            words.anchoredPosition = place;
            List<Object> letters = TitleBuilder.Spell(words, name, size, tracking);

            var card = root.gameObject.AddComponent<CreditCard>();
            root.GetComponent<CanvasGroup>().alpha = 0f;
            BuildKit.SetFields(card, ("whole", root.GetComponent<CanvasGroup>()), ("head", head.GetComponent<CanvasGroup>()), ("line", line.rectTransform));
            BuildKit.SetArray(card, "letters", letters);
            return card;
        }
    }
}
