using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>돌문의 나무 문짝. 퍼즐을 풀면 땅속으로 내려가고, 바위 수레가 들이받으면 산산이 부서진다. 한 번 열리면 다시 닫히지 않는다.</summary>
    public class OrbGate : MonoBehaviour
    {
        private const float OpenDepth = 4.7f;
        private const float OpenTime = 2f;
        private const float BurstReach = 3.6f;
        private const float BurstHeight = 1.6f;
        private const float BurstTime = 0.75f;
        private const float LieTime = 0.8f;
        private const float FadeTime = 0.6f;

        [SerializeField] private Transform door;
        [SerializeField] private Transform[] planks;
        [SerializeField] private Collider blocker;
        [SerializeField] private ParticleSystem dust;

        private bool isOpen;

        public bool IsOpen => isOpen;

        public IEnumerator Open()
        {
            if (isOpen) yield break;
            isOpen = true;
            dust.Play();
            yield return door.DOLocalMoveY(-OpenDepth, OpenTime).SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
            blocker.enabled = false;
        }

        /// <summary>way 쪽으로 널빤지가 튀어 나간다.</summary>
        public IEnumerator Burst(Vector3 way)
        {
            if (isOpen) yield break;
            isOpen = true;
            blocker.enabled = false;
            dust.Play();
            Vector3 side = Vector3.Cross(Vector3.up, way);
            for (int i = 0; i < planks.Length; i++)
            {
                Transform plank = planks[i];
                float spread = (i * 7 % planks.Length + 0.5f) / planks.Length;
                Vector3 end = plank.position + way * (BurstReach * (0.5f + spread)) + side * ((spread - 0.5f) * 4f);
                end.y = transform.position.y + 0.1f;
                DOTween.Sequence()
                    .Append(plank.DOJump(end, BurstHeight * (0.6f + spread), 1, BurstTime).SetEase(Ease.Linear))
                    .Join(plank.DORotate(new Vector3(90f, spread * 300f, 40f), BurstTime, RotateMode.FastBeyond360))
                    .AppendInterval(LieTime + spread * 0.4f)
                    .Append(plank.DOScale(0f, FadeTime).SetEase(Ease.InBack))
                    .SetLink(gameObject);
            }

            yield return new WaitForSeconds(BurstTime + LieTime * 0.5f);
        }
    }
}
