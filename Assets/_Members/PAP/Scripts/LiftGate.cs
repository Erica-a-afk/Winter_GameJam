using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>땅속으로 내려가며 열리는 문. 뒤쪽 구역의 열림 상태도 함께 바꾼다.</summary>
    public class LiftGate : MonoBehaviour
    {
        private const float OpenDepth = 3.1f;
        private const float Duration = 0.9f;

        [SerializeField] private Transform door;
        [SerializeField] private WalkZone zone;
        [SerializeField] private ParticleSystem dust;

        private bool isOpen;

        public void SetOpen(bool open)
        {
            if (isOpen == open) return;
            isOpen = open;
            zone.SetOpen(open);
            dust.Play();
            door.DOKill();
            door.DOLocalMoveY(open ? -OpenDepth : 0f, Duration).SetEase(Ease.InOutSine).SetLink(gameObject);
        }
    }
}
