using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>복합 판에서 모습이 바뀌는 칸. 용암 구덩이는 메워지고, 마른 웅덩이는 얼고, 얼음벽은 녹고, 용암은 굳는다.</summary>
    public class MixSpot : MonoBehaviour
    {
        private const float ChangeTime = 1f;
        private const float RiseDepth = 0.7f;
        private const float MeltDepth = 2f;

        [SerializeField] private Vector2Int cell;
        [Tooltip("막고 있는 동안 서 있는 것. 없으면 비워 둔다")]
        [SerializeField] private Transform closed;
        [Tooltip("지나갈 수 있게 되면 올라오는 바닥. 없으면 비워 둔다")]
        [SerializeField] private Transform opened;
        [SerializeField] private Collider blocker;

        public Vector2Int Cell => cell;
        public bool IsOpen { get; private set; }

        // 숨어 있던 판이 처음 나올 때 깨어난다. 그 전에 저장을 되돌리며 열어 둔 칸은 열린 채 둔다
        private void Awake() => Set(IsOpen, 0f);

        /// <summary>저장해 둔 대로 이미 바뀌어 있다.</summary>
        public void OpenNow() => Set(true, 0f);

        public void Open(float delay = 0f)
        {
            if (IsOpen) return;
            IsOpen = true;
            blocker.enabled = false;
            SoundPlayer.Play(Sound.SpotOpen, transform.position, 1f, delay);
            Move(ChangeTime, delay);
        }

        public void Close()
        {
            if (IsOpen) Set(false, 0f);
        }

        private void Set(bool isOpen, float time)
        {
            IsOpen = isOpen;
            blocker.enabled = !isOpen;
            Move(time, 0f);
        }

        private void Move(float time, float delay)
        {
            Slide(closed, IsOpen ? -MeltDepth : 0f, IsOpen, time, delay);
            Slide(opened, IsOpen ? 0f : -RiseDepth, !IsOpen, time, delay);
        }

        private void Slide(Transform part, float height, bool isHidden, float time, float delay)
        {
            if (part == null) return;
            part.DOKill();
            if (time <= 0f)
            {
                part.localPosition = Vector3.up * height;
                part.gameObject.SetActive(!isHidden);
                return;
            }

            part.gameObject.SetActive(true);
            part.DOLocalMoveY(height, time).SetDelay(delay).SetEase(Ease.InOutSine).SetLink(gameObject).OnComplete(() => part.gameObject.SetActive(!isHidden));
        }
    }
}
