using UnityEngine;
using UnityEngine.UI;

namespace PAP
{
    /// <summary>던진 항아리가 화면 밖에 있으면, 그쪽 가장자리에 납작한 흰 항아리 그림과 방향을 가리키는 화살촉을 띄운다.</summary>
    public class JarIcon : MonoBehaviour
    {
        private const float EdgeMargin = 104f;
        private const float ArrowDistance = 62f;
        private const float FarthestView = 300f;

        [SerializeField] private IslandCamera islandCamera;
        [SerializeField] private Jar jar;
        [SerializeField] private RectTransform canvas;
        [SerializeField] private Image icon;
        [Tooltip("위를 보는 화살촉. 아이콘 둘레를 돌며 항아리 쪽을 가리킨다")]
        [SerializeField] private Image arrow;

        private bool isCutscene;

        private void OnEnable() => Cutscene.Changed += OnCutscene;
        private void OnDisable() => Cutscene.Changed -= OnCutscene;

        private void OnCutscene(bool isPlaying) => isCutscene = isPlaying;

        private void LateUpdate()
        {
            Vector3 view = islandCamera.View.WorldToViewportPoint(jar.transform.position);
            bool isVisible = view.z > 0f && view.x > 0f && view.x < 1f && view.y > 0f && view.y < 1f;
            // 거북이는 땅 위에 있고 항아리는 지하에 있으면(또는 반대면) 방향이 뜻이 없다
            bool isNear = Mathf.Abs(view.z) < FarthestView;
            icon.enabled = isNear && islandCamera.IsOnIsland && !isCutscene && jar.WasThrown && !jar.IsHeld && !isVisible;
            arrow.enabled = icon.enabled;
            if (!icon.enabled) return;

            // 화면 한가운데에서 항아리 쪽으로 뻗어 가장자리에 닿는 자리. 카메라 뒤에 있으면 방향이 뒤집혀 나온다
            Vector2 half = canvas.rect.size * 0.5f, way = Vector2.Scale(new Vector2(view.x - 0.5f, view.y - 0.5f), canvas.rect.size);
            if (view.z < 0f) way = -way;
            Vector2 edge = half - Vector2.one * EdgeMargin;
            float reach = Mathf.Min(edge.x / Mathf.Max(Mathf.Abs(way.x), 0.01f), edge.y / Mathf.Max(Mathf.Abs(way.y), 0.01f));
            icon.rectTransform.anchoredPosition = way * reach;
            arrow.rectTransform.anchoredPosition = way.normalized * ArrowDistance;
            arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.up, way));
        }
    }
}
