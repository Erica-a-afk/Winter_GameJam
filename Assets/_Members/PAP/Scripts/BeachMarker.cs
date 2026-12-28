using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace PAP
{
    /// <summary>
    /// 섬에서 나가는 해변 표시. 해변이 보이면 그 위에 핀과 이름표가 떠 있고,
    /// 화면 밖이면 가장자리에 작은 배지로 붙어 화살촉으로 방향을 알려준다.
    /// </summary>
    public class BeachMarker : MonoBehaviour
    {
        private const float HeightAboveBeach = 1.4f;
        // 표시 크기(1080p 기준)만큼 화면 안쪽으로 들인다
        private const float EdgeInset = 84f;
        private const float BadgeScale = 0.78f;
        private const float ShapeTime = 0.22f;

        private const float ShowTime = 0.45f;
        private const float BobHeight = 9f;
        private const float BobTime = 0.95f;
        private const float RingTime = 1.7f;
        private const float RingScale = 1.75f;
        private const float RingAlpha = 0.6f;

        // 거북이가 해변에 다가오면 앞을 가리지 않게 옅어진다
        private const float NearDistance = 3.5f;
        private const float FarDistance = 8f;
        private const float NearAlpha = 0.25f;

        [SerializeField] private Camera view;
        [SerializeField] private Canvas canvas;
        [SerializeField] private RectTransform marker;
        [SerializeField] private CanvasGroup group;
        [Tooltip("위아래로 까딱이는 부분")]
        [SerializeField] private RectTransform pin;
        [SerializeField] private Image ring;
        [Tooltip("화면 안에 있을 때만 보이는 꼬리와 이름표")]
        [SerializeField] private CanvasGroup onScreen;
        [Tooltip("화면 밖에 있을 때만 보이는 화살촉")]
        [SerializeField] private CanvasGroup arrow;

        private Transform beach;
        private Transform visitor;
        private bool isOutside;

        public void Show(Island island, Transform turtle)
        {
            beach = island.ShorePoint;
            visitor = turtle;
            marker.gameObject.SetActive(true);
            Place(out isOutside);
            onScreen.alpha = isOutside ? 0f : 1f;
            arrow.alpha = isOutside ? 1f : 0f;

            StopMotion();
            marker.localScale = Vector3.zero;
            marker.DOScale(isOutside ? BadgeScale : 1f, ShowTime).SetEase(Ease.OutBack).SetLink(gameObject);
            pin.anchoredPosition = Vector2.zero;
            pin.DOAnchorPosY(BobHeight, BobTime).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
            ring.rectTransform.localScale = Vector3.one;
            ring.rectTransform.DOScale(RingScale, RingTime).SetEase(Ease.OutCubic).SetLoops(-1).SetLink(gameObject);
            SetRingAlpha(RingAlpha);
            ring.DOFade(0f, RingTime).SetEase(Ease.OutQuad).SetLoops(-1).SetLink(gameObject);
        }

        public void Hide()
        {
            beach = null;
            StopMotion();
            marker.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (beach == null) return;

            Place(out bool nowOutside);
            if (nowOutside != isOutside) SwitchShape(nowOutside);

            Vector3 gap = visitor.position - beach.position;
            gap.y = 0f;
            group.alpha = isOutside ? 1f : Mathf.Lerp(NearAlpha, 1f, Mathf.InverseLerp(NearDistance, FarDistance, gap.magnitude));
        }

        private void Place(out bool outside)
        {
            var size = new Vector2(Screen.width, Screen.height);
            Vector3 seen = view.WorldToViewportPoint(beach.position + Vector3.up * HeightAboveBeach);
            Vector2 offset = Vector2.Scale(new Vector2(seen.x - 0.5f, seen.y - 0.5f), size);
            if (seen.z < 0f) offset = -offset;

            Vector2 limit = size * 0.5f - Vector2.one * (EdgeInset * canvas.scaleFactor);
            float reach = Mathf.Max(Mathf.Abs(offset.x) / limit.x, Mathf.Abs(offset.y) / limit.y);
            outside = seen.z < 0f || reach > 1f;
            if (outside) offset /= Mathf.Max(reach, 0.001f);
            marker.position = offset + size * 0.5f;
            arrow.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg);
        }

        private void SwitchShape(bool outside)
        {
            isOutside = outside;
            marker.DOKill();
            marker.DOScale(outside ? BadgeScale : 1f, ShapeTime).SetEase(Ease.OutBack).SetLink(gameObject);
            onScreen.DOKill();
            onScreen.DOFade(outside ? 0f : 1f, ShapeTime).SetLink(gameObject);
            arrow.DOKill();
            arrow.DOFade(outside ? 1f : 0f, ShapeTime).SetLink(gameObject);
        }

        private void StopMotion()
        {
            marker.DOKill();
            pin.DOKill();
            ring.DOKill();
            ring.rectTransform.DOKill();
            onScreen.DOKill();
            arrow.DOKill();
        }

        private void SetRingAlpha(float alpha)
        {
            Color color = ring.color;
            color.a = alpha;
            ring.color = color;
        }
    }
}
