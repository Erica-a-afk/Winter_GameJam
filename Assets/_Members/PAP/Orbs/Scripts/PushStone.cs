using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>판 위에서 밀리는 선돌, 얼음덩이, 통나무. 제 짝인 받침에 들면 내려앉아 다시는 움직이지 않는다.</summary>
    public class PushStone : MonoBehaviour, IPushable
    {
        private const float LeanTime = 0.18f;
        private const float LeanGap = 0.15f;
        private const float RepeatPause = 0.35f;
        private const float SlideTime = 0.55f;
        // 여러 칸을 한 번에 미끄러질 때 칸마다 더 걸리는 시간
        private const float GlideTime = 0.16f;
        private const float SettleDepth = 0.16f;
        private const float SettleTime = 0.4f;
        private const float NudgeAngle = 2.4f;
        private const float NudgeTime = 0.28f;
        private const float ReturnTime = 0.3f;

        [SerializeField] private GridYard yard;
        [SerializeField] private Vector2Int start;
        [Tooltip("맞는 받침의 종류")]
        [SerializeField] private int kind;
        [SerializeField] private Transform model;
        [SerializeField] private ParticleSystem dust;

        private float leanTimer;
        private float lastLean;

        public int Kind => kind;
        public Vector2Int Cell { get; private set; }
        public bool IsSettled { get; private set; }

        public void Prepare() => Cell = start;

        public bool TryFindPush(Vector3 from, Vector3 move, out Vector3 way) => Cart.TryFindPush(from - transform.position, yard.transform, move, out way);

        public void Lean(Vector3 way)
        {
            leanTimer = Time.time - lastLean < LeanGap ? leanTimer + Time.deltaTime : 0f;
            lastLean = Time.time;
            if (IsSettled || leanTimer < LeanTime) return;
            leanTimer = -RepeatPause;
            yard.Push(this, way);
        }

        public Tween SlideTo(Vector2Int cell, int count)
        {
            Cell = cell;
            dust.Play();
            SoundPlayer.Play(Sound.StonePush, transform.position);
            return transform.DOMove(yard.PlaceOf(cell), SlideTime + (count - 1) * GlideTime).SetEase(Ease.InOutSine).SetLink(gameObject);
        }

        /// <summary>막혀서 꿈쩍도 하지 않는다.</summary>
        public void Nudge(Vector3 way)
        {
            SoundPlayer.Play(Sound.Nudge, transform.position);
            model.DOKill(true);
            model.DOPunchRotation(Vector3.Cross(Vector3.up, way) * NudgeAngle, NudgeTime, 6, 0.5f).SetLink(gameObject);
        }

        public Tween Settle()
        {
            IsSettled = true;
            dust.Play();
            SoundPlayer.Play(Sound.StoneSettle, transform.position);
            return transform.DOMoveY(yard.PlaceOf(Cell).y - SettleDepth, SettleTime).SetEase(Ease.OutBounce).SetLink(gameObject);
        }

        public void Snap()
        {
            transform.DOKill();
            transform.localScale = Vector3.one;
            Cell = start;
            IsSettled = false;
            transform.position = yard.PlaceOf(start);
        }

        /// <summary>저장해 둔 자리에 곧바로 놓는다.</summary>
        public void Place(Vector2Int cell, bool isSettled)
        {
            Cell = cell;
            IsSettled = isSettled;
            transform.position = yard.PlaceOf(cell) + Vector3.down * (isSettled ? SettleDepth : 0f);
        }

        public Tween Return() => DOTween.Sequence()
            .Append(transform.DOScale(0f, ReturnTime).SetEase(Ease.InBack))
            .AppendCallback(() =>
            {
                Cell = start;
                IsSettled = false;
                transform.position = yard.PlaceOf(start);
                dust.Play();
                SoundPlayer.Play(Sound.Nudge, transform.position);
            })
            .Append(transform.DOScale(1f, ReturnTime).SetEase(Ease.OutBack))
            .SetLink(gameObject);
    }
}
