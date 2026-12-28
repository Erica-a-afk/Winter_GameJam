using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>물을 부어 항아리를 비우는 마른 그릇. 부을 때마다 물이 찼다가 스며들고 둘레에 꽃이 핀다.</summary>
    public class DryBasin : MonoBehaviour, IPourTarget
    {
        private const float FillHeight = 0.32f;
        private const float FillTime = 0.5f;
        private const float SoakDelay = 2.5f;
        private const float SoakTime = 3f;
        private const float BloomTime = 0.9f;
        private const float BloomStagger = 0.07f;

        [SerializeField] private Transform water;
        [SerializeField] private Transform[] flowers;

        private bool hasBloomed;

        public bool Accepts(JarContent content) => content == JarContent.Water;

        public void Pour(JarContent content)
        {
            water.DOKill();
            DOTween.Sequence()
                .Append(water.DOLocalMoveY(FillHeight, FillTime).SetEase(Ease.OutSine))
                .AppendInterval(SoakDelay)
                .Append(water.DOLocalMoveY(0f, SoakTime).SetEase(Ease.InSine))
                .SetTarget(water)
                .SetLink(gameObject);
            if (hasBloomed) return;

            hasBloomed = true;
            for (int i = 0; i < flowers.Length; i++)
            {
                flowers[i].gameObject.SetActive(true);
                flowers[i].DOScale(0f, BloomTime).From().SetEase(Ease.OutBack).SetDelay(FillTime + i * BloomStagger).SetLink(gameObject);
            }
        }
    }
}
