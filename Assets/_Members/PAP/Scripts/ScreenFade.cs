using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace PAP
{
    /// <summary>화면을 검게 덮었다가 다시 보여 준다. 떨어졌을 때와 지하를 오갈 때 쓴다.</summary>
    public class ScreenFade : MonoBehaviour
    {
        private const float CoverTime = 0.45f;
        private const float RevealTime = 0.6f;

        [SerializeField] private Image cover;

        public YieldInstruction Cover()
        {
            cover.enabled = true;
            return cover.DOFade(1f, CoverTime).SetEase(Ease.InSine).SetLink(gameObject).WaitForCompletion();
        }

        public YieldInstruction Reveal() =>
            cover.DOFade(0f, RevealTime).SetEase(Ease.OutSine).SetLink(gameObject).OnComplete(() => cover.enabled = false).WaitForCompletion();
    }
}
