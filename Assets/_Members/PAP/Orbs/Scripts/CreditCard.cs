using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>크레딧에 한 번 떴다가 사라지는 이름. 메인화면의 이름처럼 한 글자씩 떠오른다.</summary>
    public class CreditCard : MonoBehaviour
    {
        private const float LetterGap = 0.13f, LetterTime = 1.1f, LetterRise = 18f;
        private const float LineTime = 1.2f, HeadTime = 1f, LeaveTime = 0.9f;

        [SerializeField] private CanvasGroup whole;
        [Tooltip("이름 위에 작게 뜨는 맡은 일")]
        [SerializeField] private CanvasGroup head;
        [SerializeField] private RectTransform line;
        [SerializeField] private CanvasGroup[] letters;

        private void Awake() => whole.alpha = 0f;

        public void Appear()
        {
            whole.alpha = 1f;
            head.alpha = 0f;
            head.DOFade(1f, HeadTime).SetEase(Ease.InOutSine).SetLink(gameObject);
            line.localScale = new Vector3(0f, 1f, 1f);
            line.DOScaleX(1f, LineTime).SetEase(Ease.OutCubic).SetLink(gameObject);
            for (int i = 0; i < letters.Length; i++)
            {
                var place = (RectTransform)letters[i].transform;
                float height = place.anchoredPosition.y, delay = HeadTime * 0.5f + i * LetterGap;
                letters[i].alpha = 0f;
                place.anchoredPosition += Vector2.down * LetterRise;
                letters[i].DOFade(1f, LetterTime).SetDelay(delay).SetEase(Ease.InOutSine).SetLink(gameObject);
                place.DOAnchorPosY(height, LetterTime).SetDelay(delay).SetEase(Ease.OutCubic).SetLink(gameObject);
            }
        }

        public YieldInstruction Leave() => whole.DOFade(0f, LeaveTime).SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
    }
}
