using PAP.EditorTools;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace PAP.Orbs.EditorTools
{
    /// <summary>메인화면을 만든다. 섬들 남쪽 바다의 물 위에 카메라를 두고, 글자는 설정창과 같은 글꼴을 쓴다.</summary>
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
        // 1920 × 1080 화면 한가운데에서 잰 높이
        private const float NameHeight = 150f, PromptHeight = -100f, NameThickness = 3f;
        private const int NameSize = 170, PromptSize = 44;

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
            Text name = Line(canvas.transform, "Name", "Worltle", NameHeight, NameSize);
            name.fontStyle = FontStyle.Bold;
            // 글꼴의 굵게만으로는 이름이 가늘어 같은 색 테두리로 더 두껍게 한다. 그림자보다 먼저 그려야 그림자를 덮지 않는다
            var thick = name.gameObject.AddComponent<Outline>();
            thick.effectColor = Color.white;
            thick.effectDistance = Vector2.one * NameThickness;
            UnityEditorInternal.ComponentUtility.MoveComponentUp(thick);
            Text prompt = Line(canvas.transform, "Prompt", "Press to Start", PromptHeight, PromptSize);

            var title = root.gameObject.AddComponent<TitleScreen>();
            BuildKit.SetFields(title, ("islandCamera", islandCamera), ("shot", shot), ("words", canvas.GetComponent<CanvasGroup>()), ("prompt", prompt), ("blur", blur));
            return title;
        }

        // 셰이더가 늘 카메라를 둘러싸게 그리므로 크기는 카메라가 떠오르는 동안 화면에서 빠지지 않을 만큼이면 된다
        private static void BuildSky(Transform root)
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

        private static Text Line(Transform canvas, string name, string words, float height, int size)
        {
            Text text = SettingsMenuBuilder.Words(canvas, name, words, TextAnchor.MiddleCenter, size);
            text.rectTransform.anchoredPosition = Vector2.up * height;
            return text;
        }
    }
}
