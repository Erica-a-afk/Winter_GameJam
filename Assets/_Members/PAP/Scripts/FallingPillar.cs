using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>금 간 돌기둥이나 밑동이 팬 죽은 나무. 항아리로 맞히면 앞(+z)으로 넘어져 건너는 길이 된다.</summary>
    public class FallingPillar : MonoBehaviour, IHittable
    {
        private const float BounceAngle = 2.5f;
        private const float BounceTime = 0.45f;
        private const float LeanAngle = 7f;
        private const float LeanTime = 0.5f;
        private const float FallTime = 0.9f;
        private const float FrontMargin = 0.7f;

        [SerializeField] private Transform pillar;
        [Tooltip("다 넘어졌을 때의 자세")]
        [SerializeField] private Transform fallen;
        [SerializeField] private Collider standing;
        [SerializeField] private Collider ramp;
        [SerializeField] private Collider gapBlocker;
        [Tooltip("지름길로 이어지는 구역. 양쪽 다 처음부터 열린 땅이면 비워 둔다")]
        [SerializeField] private WalkZone zone;
        [SerializeField] private ParticleSystem dust;

        private bool isDown;

        public void Hit(Vector3 from)
        {
            if (isDown) return;
            // 넘어질 쪽에서 맞히면 흔들리기만 한다. 퍼즐을 풀고 들어온 안쪽에서만 지름길을 낼 수 있다
            if (Vector3.Dot(transform.forward, transform.position - from) < -FrontMargin)
            {
                if (!DOTween.IsTweening(pillar)) pillar.DOPunchRotation(Vector3.left * BounceAngle, BounceTime, 3, 0.4f).SetLink(gameObject);
                return;
            }

            isDown = true;
            pillar.DOKill(true);
            standing.enabled = false;
            // 건너편에 떨어진 항아리가 다 넘어지기도 전에 되돌아오지 않게 먼저 연다
            if (zone != null) zone.OpenShortcut();
            DOTween.Sequence()
                .Append(pillar.DOLocalRotate(new Vector3(LeanAngle, 0f, 0f), LeanTime).SetEase(Ease.InOutSine))
                .Append(pillar.DOLocalRotateQuaternion(fallen.localRotation, FallTime).SetEase(Ease.InCubic))
                .AppendCallback(Land)
                .SetLink(gameObject);
        }

        private void Land()
        {
            dust.Play();
            ramp.enabled = true;
            gapBlocker.enabled = false;
            pillar.DOPunchRotation(Vector3.left * BounceAngle, BounceTime, 2, 0f).SetLink(gameObject);
        }
    }
}
