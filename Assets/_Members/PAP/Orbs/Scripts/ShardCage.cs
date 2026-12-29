using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 이음매 곁에서 심장 조각을 가둔 창살 우리. 그 이음매의 판을 하나 풀 때마다 빗장이 하나 빠지고,
    /// 다 빠지면 창살이 내려가 조각이 심장으로 날아간다. 빠진 자리에는 빈 걸쇠가 남아 몇 개 남았는지 보인다.
    /// </summary>
    public class ShardCage : MonoBehaviour
    {
        // 빗장이 걸쇠 안에서 덜그럭거리다가
        private const float StrainReach = 0.07f, StrainTime = 0.32f;
        // 걸쇠의 턱을 넘어 튀어나오고
        private const float HopHeight = 0.24f, HopReach = 0.3f, HopTime = 0.2f;
        // 앞 땅에 떨어져 한 번 튄다. 먼저 빠진 빗장과 겹치지 않게 차례마다 LieGap씩 더 멀리 눕는다
        private const float LieHeight = 0.12f, LieReach = 0.42f, LieGap = 0.4f, FallTime = 0.34f;
        private const float BounceHeight = 0.14f, BounceTime = 0.24f;
        private const float TiltAngle = 9f, LieAngle = 3f;
        private const int LandDust = 30;

        [SerializeField] private OrbGate gate;
        [SerializeField] private Transform[] bolts;
        [SerializeField] private HeartResult heart;
        [Tooltip("심장 조각의 차례. 이음매 a, b, c가 0, 1, 2다")]
        [SerializeField] private int part;

        private int released;

        public bool IsShut => released < bolts.Length;

        public IEnumerator Release()
        {
            int index = released++;
            Transform bolt = bolts[index];
            float side = index % 2 == 0 ? 1f : -1f;
            Vector3 hop = bolt.localPosition + new Vector3(0f, HopHeight, -HopReach), lie = FindRest(index);
            yield return DOTween.Sequence()
                .Append(bolt.DOPunchPosition(Vector3.right * StrainReach, StrainTime, 10, 0.8f))
                .AppendCallback(gate.Rattle)
                .Append(bolt.DOLocalMove(hop, HopTime).SetEase(Ease.OutQuad))
                .Join(bolt.DOLocalRotate(Vector3.forward * (side * TiltAngle), HopTime))
                .Append(bolt.DOLocalMove(lie, FallTime).SetEase(Ease.InQuad))
                .Join(bolt.DOLocalRotate(Vector3.up * (index * LieAngle), FallTime).SetEase(Ease.InQuad))
                .AppendCallback(() =>
                {
                    gate.Puff(new Vector3(bolt.position.x, transform.position.y, bolt.position.z), LandDust);
                    SoundPlayer.Play(Sound.BoltDrop, bolt.position);
                })
                .Append(bolt.DOLocalJump(lie, BounceHeight, 1, BounceTime).SetEase(Ease.Linear))
                .SetLink(gameObject).WaitForCompletion();
            if (IsShut) yield break;
            yield return gate.Open();
            yield return heart.Lift(part);
        }

        /// <summary>저장해 둔 대로 빗장이 이미 하나 빠져 있다. 마지막 빗장이면 조각도 고리에 가 있다.</summary>
        public void ReleaseNow()
        {
            int index = released++;
            bolts[index].SetLocalPositionAndRotation(FindRest(index), Quaternion.Euler(0f, index * LieAngle, 0f));
            if (IsShut) return;
            gate.OpenNow();
            heart.GatherNow(part);
        }

        // 빠진 빗장이 눕는 자리
        private Vector3 FindRest(int index)
        {
            Vector3 at = bolts[index].localPosition;
            return new Vector3(at.x, LieHeight, at.z - LieReach - index * LieGap);
        }

        /// <summary>우리에서 나온 조각이 심장에 가서 맞물린다.</summary>
        public IEnumerator Deliver()
        {
            if (!IsShut) yield return heart.Gather(part);
        }
    }
}
