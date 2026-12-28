using UnityEngine;
using UnityEngine.UI;

namespace PAP
{
    /// <summary>던진 항아리가 화면 밖에 있으면, 그쪽 화면 가장자리에 항아리 아이콘을 띄운다.</summary>
    public class JarIcon : MonoBehaviour
    {
        private const float EdgeMargin = 70f;

        [SerializeField] private IslandCamera islandCamera;
        [SerializeField] private Jar jar;
        [SerializeField] private RectTransform canvas;
        [SerializeField] private Image icon;

        private bool isCutscene;

        private void OnEnable() => Cutscene.Changed += OnCutscene;
        private void OnDisable() => Cutscene.Changed -= OnCutscene;

        private void OnCutscene(bool isPlaying) => isCutscene = isPlaying;

        private void LateUpdate()
        {
            Vector3 view = islandCamera.View.WorldToViewportPoint(jar.transform.position);
            bool isVisible = view.z > 0f && view.x > 0f && view.x < 1f && view.y > 0f && view.y < 1f;
            icon.enabled = islandCamera.IsOnIsland && !isCutscene && jar.WasThrown && !jar.IsHeld && !isVisible;
            if (!icon.enabled) return;

            // 화면 한가운데에서 항아리 쪽으로 뻗어 가장자리에 닿는 자리. 카메라 뒤에 있으면 방향이 뒤집혀 나온다
            Vector2 half = canvas.rect.size * 0.5f, way = Vector2.Scale(new Vector2(view.x - 0.5f, view.y - 0.5f), canvas.rect.size);
            if (view.z < 0f) way = -way;
            Vector2 edge = half - Vector2.one * EdgeMargin;
            float reach = Mathf.Min(edge.x / Mathf.Max(Mathf.Abs(way.x), 0.01f), edge.y / Mathf.Max(Mathf.Abs(way.y), 0.01f));
            icon.rectTransform.anchoredPosition = way * reach;
        }
    }
}
