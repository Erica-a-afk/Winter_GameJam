using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PAP.EditorTools;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PAP.Orbs.EditorTools
{
    /// <summary>메인화면을 만든다. 섬들 남쪽 바다의 물 위에 카메라를 두고, 이름의 O 자리에는 게임 속 구슬 다섯을 돌려 가며 찍은 그림을 놓는다.</summary>
    public static class TitleBuilder
    {
        // 전체 지도와 같은 북쪽을 본다. 그래야 넘어갈 때 화면이 옆으로 돌지 않고 곧게 떠오른다
        // 수평선이 한가운데에 와서 이름은 하늘에, 아래 글은 물 위에 놓이고, 먼 섬들은 그 사이에 가늘게 걸린다
        private const float South = 450f, EyeHeight = 1.3f, Pitch = 0f, Fov = 50f, FarPlane = 1600f;
        // 전체 지도(20)보다 위, 장면 연출(40)보다 아래
        private const int ShotPriority = 30;
        // 초점을 눈앞에 두어 바다와 하늘을 고르게 흐린다. 초점 거리(mm)가 클수록 더 흐리다
        private const float FocusDistance = 0.1f, Aperture = 1f, FocalLength = 82f;
        // 화면을 덮는 검은 막보다 위, 설정창(20)보다 아래
        private const int CanvasOrder = 15;
        // 1920 × 1080 화면 한가운데에서 잰 자리. 이름은 하늘에, 시작 글은 물 위 아래쪽에 놓인다
        private const float NameHeight = 178f, LineHeight = 62f, PromptHeight = -392f;
        private const int NameSize = 148, PromptSize = 25;
        // 글자 사이. 넓게 띄워야 가는 글자가 가볍게 보인다
        private const float NameTracking = 50f, PromptTracking = 11f;
        // 구슬의 지름과, 글줄 한가운데에서 대문자 한가운데까지
        private const float OrbSize = 134f, CapDrop = -0.075f;
        private const float LineWidth = 620f, LineThick = 2f;
        private const string Title = "WORTLE", Prompt = "PRESS TO START";
        private const char OrbLetter = 'O';
        private const string LightFont = BuildKit.Root + "/Fonts/NotoSansKR-DemiLight.otf";
        private static readonly Color Ink = new Color(0.98f, 0.97f, 0.94f), Shade = new Color(0.02f, 0.07f, 0.11f);
        // 구슬 사진. 다른 것이 찍히지 않게 잠깐 빈 층으로 옮긴다
        private const int PortraitSize = 256, PortraitLayer = 31;
        private const float PortraitPitch = 34f;

        public static TitleScreen Build(Vector3 center, IslandCamera islandCamera)
        {
            var root = new GameObject("Title").transform;
            root.position = new Vector3(center.x, 0f, center.z - South);

            CinemachineCamera shot = BuildKit.CreateVirtualCamera("CM Title", Fov, ShotPriority);
            shot.Lens.FarClipPlane = FarPlane;
            shot.transform.SetParent(root, false);
            shot.transform.SetLocalPositionAndRotation(Vector3.up * EyeHeight, Quaternion.Euler(Pitch, 0f, 0f));

            BuildSky(root);

            var blur = new GameObject("TitleBlur").AddComponent<Volume>();
            blur.transform.SetParent(root, false);
            blur.isGlobal = true;
            blur.priority = 1f;
            blur.sharedProfile = BlurProfile();

            Canvas canvas = SettingsMenuBuilder.CreateCanvas("TitleCanvas", CanvasOrder);
            canvas.transform.SetParent(root, false);
            canvas.GetComponent<CanvasGroup>().alpha = 1f;
            // 글자가 밝은 하늘과 구름 위에서도 읽히게 위아래를 옅게 눌러 준다
            Image shade = SettingsMenuBuilder.Picture(canvas.transform, "Shade", Color.white);
            SettingsMenuBuilder.Fill(shade.rectTransform);
            shade.sprite = Gradient("TitleShade", 4, 256, (x, y) => 0.62f * Mathf.Pow(1f - y, 2.2f) + 0.16f * Mathf.Pow(y, 1.6f), Shade);

            RectTransform name = Group("Name", canvas.transform, NameHeight);
            List<Object> letters = Spell(name, Title, NameSize, NameTracking);
            Image line = SettingsMenuBuilder.Picture(canvas.transform, "Line", Color.white);
            line.sprite = Gradient("TitleLine", 256, 4, (x, y) => 0.85f * Mathf.Pow(Mathf.Sin(x * Mathf.PI), 1.5f), Ink);
            line.rectTransform.sizeDelta = new Vector2(LineWidth, LineThick);
            line.rectTransform.anchoredPosition = Vector2.up * LineHeight;
            RectTransform prompt = Group("Prompt", canvas.transform, PromptHeight);
            Spell(prompt, Prompt, PromptSize, PromptTracking);

            Image veil = SettingsMenuBuilder.Picture(canvas.transform, "Veil", Color.black);
            SettingsMenuBuilder.Fill(veil.rectTransform);
            var cover = veil.gameObject.AddComponent<CanvasGroup>();
            cover.alpha = 0f;

            var title = root.gameObject.AddComponent<TitleScreen>();
            BuildKit.SetFields(title, ("islandCamera", islandCamera), ("shot", shot), ("words", canvas.GetComponent<CanvasGroup>()), ("prompt", prompt.GetComponent<CanvasGroup>()), ("orb", name.Find("Letter_O/Orb")), ("line", line.rectTransform), ("veil", cover), ("blur", blur));
            BuildKit.SetArray(title, "letters", letters);
            return title;
        }

        // 셰이더가 늘 카메라를 둘러싸게 그리므로 크기는 카메라가 떠오르는 동안 화면에서 빠지지 않을 만큼이면 된다
        internal static void BuildSky(Transform root)
        {
            var ball = new LowPolyMesh();
            ball.Blob(Vector3.zero, Vector3.one * FarPlane, Color.white, Color.white, 1, 0f, 3);
            GameObject sky = BuildKit.Part(root, "TitleSky", BuildKit.SaveMesh("Orb_TitleSky", ball.ToMesh()), BuildKit.GetMaterial("Orb_TitleSky", "PAP/TitleSky"));
            BuildKit.NoShadow(sky);
        }

        private static VolumeProfile BlurProfile()
        {
            string path = BuildKit.Root + "/Settings/PAP_Title_Blur.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }

            if (!profile.TryGet(out DepthOfField depth))
            {
                depth = profile.Add<DepthOfField>();
                depth.hideFlags = HideFlags.HideInHierarchy;
                AssetDatabase.AddObjectToAsset(depth, profile);
            }

            depth.mode.Override(DepthOfFieldMode.Bokeh);
            depth.focusDistance.Override(FocusDistance);
            depth.aperture.Override(Aperture);
            depth.focalLength.Override(FocalLength);
            EditorUtility.SetDirty(depth);
            EditorUtility.SetDirty(profile);
            return profile;
        }

        internal static RectTransform Group(string name, Transform parent, float height)
        {
            var area = (RectTransform)new GameObject(name, typeof(RectTransform), typeof(CanvasGroup)).transform;
            area.SetParent(parent, false);
            area.sizeDelta = Vector2.zero;
            area.anchoredPosition = Vector2.up * height;
            return area;
        }

        // 글자를 하나씩 따로 놓는다. 글자 사이를 띄우고, 이름은 한 글자씩 떠오르게 하려는 것이다
        internal static List<Object> Spell(RectTransform parent, string words, int size, float tracking)
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>(LightFont);
            font.RequestCharactersInTexture(words, size);
            // 글자를 놓는 동안 글꼴 그림이 다시 만들어지면 폭을 잃어버리므로 먼저 모두 적어 둔다
            var glyphs = new Dictionary<char, CharacterInfo>();
            foreach (char letter in words)
                if (font.GetCharacterInfo(letter, out CharacterInfo info, size)) glyphs[letter] = info;
            float WidthOf(char letter) => letter == OrbLetter && size == NameSize ? OrbSize : letter != ' ' ? glyphs[letter].glyphWidth : size * 0.3f;
            float whole = -tracking, at = 0f;
            foreach (char letter in words) whole += WidthOf(letter) + tracking;
            var letters = new List<Object>();
            foreach (char letter in words)
            {
                float width = WidthOf(letter);
                if (letter != ' ')
                {
                    RectTransform area = Group("Letter_" + letter, parent, 0f);
                    area.anchoredPosition = Vector2.right * (at + width * 0.5f - whole * 0.5f);
                    if (letter == OrbLetter && size == NameSize)
                    {
                        var orb = new GameObject("Orb", typeof(RawImage)).GetComponent<RawImage>();
                        orb.transform.SetParent(area, false);
                        orb.raycastTarget = false;
                        orb.material = BuildKit.GetMaterial("Orb_TitleOrb", "PAP/TitleOrb");
                        BuildKit.SetFields(orb.gameObject.AddComponent<TitleOrb>(), ("picture", orb));
                        orb.rectTransform.sizeDelta = Vector2.one * OrbSize;
                        orb.rectTransform.anchoredPosition = Vector2.up * (CapDrop * size);
                    }
                    else
                    {
                        Text text = SettingsMenuBuilder.Words(area, "Glyph", letter.ToString(), TextAnchor.MiddleCenter, size);
                        text.font = font;
                        text.color = Ink;
                        // 글자마다 다른 옆 여백을 빼고 보이는 모양끼리 같은 간격으로 놓는다
                        CharacterInfo glyph = glyphs[letter];
                        text.rectTransform.anchoredPosition = Vector2.right * ((glyph.advance - glyph.minX - glyph.maxX) * 0.5f);
                        text.GetComponent<Shadow>().effectColor = new Color(0f, 0.04f, 0.08f, 0.32f);
                    }

                    letters.Add(area.GetComponent<CanvasGroup>());
                }

                at += width + tracking;
            }

            return letters;
        }

        /// <summary>불을 켠 뒤에 부른다. 구슬마다 한 바퀴를 나눠 찍어 이름의 O 자리에서 돌게 한다.</summary>
        public static void TakePortraits(TitleScreen title, IEnumerable<WorldOrb> orbs)
        {
            // 메인화면의 흐림이 구슬까지 뭉개지 않게 잠깐 끈다
            title.gameObject.SetActive(false);
            List<Object> sheets = orbs.Select(orb => (Object)TakeTurn(orb)).ToList();
            title.gameObject.SetActive(true);
            var spinner = title.GetComponentInChildren<TitleOrb>();
            BuildKit.SetArray(spinner, "sheets", sheets);
            spinner.GetComponent<RawImage>().texture = (Texture2D)sheets[0];
        }

        // 유리는 셰이더가 따로 그리므로 속만 찍는다
        private static Texture2D TakeTurn(WorldOrb orb)
        {
            var layers = new List<(GameObject Part, int Layer)>();
            foreach (Transform part in orb.GetComponentsInChildren<Transform>(true))
            {
                layers.Add((part.gameObject, part.gameObject.layer));
                // 가려졌을 때 비치는 점무늬와 고를 때 뜨는 테두리도 뺀다
                if (part.name is not ("Glass" or "Silhouette" or "Outline")) part.gameObject.layer = PortraitLayer;
            }

            var glass = orb.GetComponent<SphereCollider>();
            var camera = new GameObject("Portrait").AddComponent<Camera>();
            camera.CopyFrom(Camera.main);
            camera.transform.rotation = Quaternion.Euler(PortraitPitch, 0f, 0f);
            camera.orthographic = true;
            camera.orthographicSize = glass.radius * orb.transform.lossyScale.x * 1.02f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 20f;
            camera.cullingMask = 1 << PortraitLayer;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.36f, 0.52f, 0.62f);
            var options = camera.GetUniversalAdditionalCameraData();
            options.renderPostProcessing = true;
            options.requiresColorTexture = options.requiresDepthTexture = true;
            var target = new RenderTexture(PortraitSize * 2, PortraitSize * 2, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            var small = new RenderTexture(PortraitSize, PortraitSize, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            camera.targetTexture = target;

            var sheet = new Texture2D(PortraitSize * TitleOrb.Columns, PortraitSize * TitleOrb.Rows, TextureFormat.RGB24, false);
            Quaternion facing = orb.transform.rotation;
            for (int i = 0; i < TitleOrb.Frames; i++)
            {
                // 앞쪽이 오른쪽으로 가게 돈다
                orb.transform.rotation = Quaternion.Euler(0f, -360f * i / TitleOrb.Frames, 0f);
                camera.transform.position = orb.transform.TransformPoint(glass.center) - camera.transform.forward * 6f;
                camera.Render();
                Graphics.Blit(target, small);
                RenderTexture.active = small;
                sheet.ReadPixels(new Rect(0f, 0f, PortraitSize, PortraitSize), i % TitleOrb.Columns * PortraitSize, i / TitleOrb.Columns * PortraitSize);
            }

            RenderTexture.active = null;
            orb.transform.rotation = facing;
            foreach ((GameObject part, int layer) in layers) part.layer = layer;
            Object.DestroyImmediate(camera.gameObject);
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(small);
            return SaveSheet($"{BuildKit.Root}/Textures/TitleOrb_{orb.Theme}.png", sheet);
        }

        private static Texture2D SaveSheet(string path, Texture2D picture)
        {
            File.WriteAllBytes(path, picture.EncodeToPNG());
            Object.DestroyImmediate(picture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaSource = TextureImporterAlphaSource.None;
            importer.mipmapEnabled = true;
            importer.maxTextureSize = PortraitSize * TitleOrb.Columns;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        internal static Sprite Gradient(string name, int width, int height, Func<float, float, float> alpha, Color color)
        {
            var picture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++) picture.SetPixel(x, y, new Color(color.r, color.g, color.b, alpha((x + 0.5f) / width, (y + 0.5f) / height)));
            return SaveSprite($"{BuildKit.Root}/Textures/{name}.png", picture);
        }

        private static Sprite SaveSprite(string path, Texture2D picture)
        {
            File.WriteAllBytes(path, picture.EncodeToPNG());
            Object.DestroyImmediate(picture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
