using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 얼음 틈 위에 매달린 짧은 고드름. 물을 부으면 얼어붙으며 굵게 자라고,
    /// 다 자란 뒤 항아리로 맞히면 떨어져 틈에 박혀 그 윗면을 밟고 건넌다.
    /// </summary>
    public class FallingIcicle : MonoBehaviour, IHittable, IPourTarget
    {
        private const float GrowTime = 2.6f;
        private const float ShakeTime = 0.55f;
        private const float ShakeAngle = 2.2f;
        private const float FallTime = 0.6f;
        private const float SettleDepth = 0.12f;
        private const float SettleTime = 0.16f;

        [SerializeField] private Transform icicle;
        [Tooltip("아치에 붙은 금 간 목. 부러지면 사라진다")]
        [SerializeField] private GameObject neck;
        [SerializeField] private Collider standing;
        [Tooltip("떨어진 뒤 걷는 면")]
        [SerializeField] private Collider deck;
        [SerializeField] private Collider gapBlocker;
        [Tooltip("틈 건너편 구역")]
        [SerializeField] private WalkZone zone;
        [SerializeField] private ParticleSystem shards;

        [Tooltip("부은 물이 튀는 물방울")]
        [SerializeField] private ParticleSystem splash;
        [SerializeField] private Cutscene cutscene;

        private bool isWatered;
        private bool isGrown;
        private bool isDown;

        public bool Accepts(JarContent content) => !isWatered && content == JarContent.Water;

        public void Pour(JarContent content)
        {
            isWatered = true;
            splash.Play();
            StartCoroutine(cutscene.Play(Grow()));
        }

        // 물이 타고 내리며 얼어 틈을 메울 만큼 굵어진다
        private IEnumerator Grow()
        {
            yield return icicle.DOScale(1f, GrowTime).SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
            isGrown = true;
        }

        public void Hit(Vector3 from)
        {
            if (isDown) return;
            // 아직 짧은 고드름은 떨어뜨려도 틈에 못 미친다. 흔들리기만 한다
            if (!isGrown)
            {
                if (!isWatered && !DOTween.IsTweening(icicle)) icicle.DOShakeRotation(ShakeTime, ShakeAngle, 22, 60f).SetLink(gameObject);
                return;
            }

            isDown = true;
            DOTween.Sequence()
                .Append(icicle.DOShakeRotation(ShakeTime, ShakeAngle, 22, 60f, false))
                .AppendCallback(Snap)
                .Append(icicle.DOLocalMoveY(0f, FallTime).SetEase(Ease.InQuad))
                .AppendCallback(Land)
                .Append(icicle.DOLocalMoveY(-SettleDepth, SettleTime).SetEase(Ease.OutQuad).SetLoops(2, LoopType.Yoyo))
                .SetLink(gameObject);
        }

        private void Snap()
        {
            neck.SetActive(false);
            standing.enabled = false;
        }

        private void Land()
        {
            shards.Play();
            deck.enabled = true;
            gapBlocker.enabled = false;
            zone.SetOpen(true);
        }
    }
}
