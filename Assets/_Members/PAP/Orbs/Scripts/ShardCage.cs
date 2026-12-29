using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 이음매 곁에서 심장 조각을 가둔 창살 우리. 그 이음매의 판을 하나 풀 때마다 빗장이 하나 빠지고,
    /// 다 빠지면 창살이 내려가 조각이 심장으로 날아간다.
    /// </summary>
    public class ShardCage : MonoBehaviour
    {
        private const float SlideLength = 0.9f, SlideTime = 0.7f, DropTime = 0.45f;

        [SerializeField] private OrbGate gate;
        [SerializeField] private Transform[] bolts;
        [SerializeField] private HeartResult heart;
        [Tooltip("심장 조각의 차례. 이음매 a, b, c가 0, 1, 2다")]
        [SerializeField] private int part;

        private int released;

        public bool IsShut => released < bolts.Length;

        public IEnumerator Release()
        {
            Transform bolt = bolts[released++];
            yield return DOTween.Sequence()
                .Append(bolt.DOLocalMove(bolt.localPosition + bolt.localRotation * Vector3.right * SlideLength, SlideTime).SetEase(Ease.InOutSine))
                .Append(bolt.DOLocalMoveY(0.08f, DropTime).SetEase(Ease.OutBounce))
                .SetLink(gameObject).WaitForCompletion();
            if (IsShut) yield break;
            yield return gate.Open();
            yield return heart.Lift(part);
        }

        /// <summary>우리에서 나온 조각이 심장에 가서 맞물린다.</summary>
        public IEnumerator Deliver()
        {
            if (!IsShut) yield return heart.Gather(part);
        }
    }
}
