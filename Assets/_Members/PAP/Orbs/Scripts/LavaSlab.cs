using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>용암에 뜬 굳은 판. 한 번 밟고 떠나면 가라앉는다.</summary>
    public class LavaSlab : MonoBehaviour
    {
        private const float DipDepth = 0.07f;
        private const float DipTime = 0.2f;
        private const float SinkDepth = 0.9f;
        private const float SinkTime = 0.9f;
        private const float RiseTime = 0.7f;
        private const float ShakeTime = 0.5f;

        [SerializeField] private Vector2Int cell;
        [SerializeField] private Transform model;
        [Tooltip("밟은 동안 판 틈으로 비치는 붉은 금")]
        [SerializeField] private GameObject cracks;
        [Tooltip("가라앉은 자리로 못 들어가게 막는 투명 벽")]
        [SerializeField] private Collider blocker;

        public Vector2Int Cell => cell;
        public bool IsGone { get; private set; }

        public void Step()
        {
            SoundPlayer.Play(Sound.LavaStep, transform.position);
            cracks.SetActive(true);
            model.DOKill();
            model.DOLocalMoveY(-DipDepth, DipTime).SetLink(gameObject);
        }

        public void Sink()
        {
            IsGone = true;
            SoundPlayer.Play(Sound.LavaSink, transform.position);
            blocker.enabled = true;
            model.DOKill();
            model.DOLocalMoveY(-SinkDepth, SinkTime).SetEase(Ease.InSine).SetLink(gameObject);
        }

        public void Rise()
        {
            IsGone = false;
            blocker.enabled = false;
            cracks.SetActive(false);
            model.DOKill(true);
            model.DOLocalMoveY(0f, RiseTime).SetEase(Ease.OutCubic).SetLink(gameObject);
        }

        /// <summary>아직 밟지 않은 판이라는 것을 알린다.</summary>
        public void Shake()
        {
            SoundPlayer.Play(Sound.Nudge, transform.position);
            cracks.SetActive(true);
            model.DOPunchPosition(Vector3.up * DipDepth * 2f, ShakeTime, 6, 0.5f).SetLink(gameObject);
        }

        public void Snap()
        {
            model.DOKill();
            model.localPosition = Vector3.zero;
            IsGone = false;
            blocker.enabled = false;
            cracks.SetActive(false);
        }
    }
}
