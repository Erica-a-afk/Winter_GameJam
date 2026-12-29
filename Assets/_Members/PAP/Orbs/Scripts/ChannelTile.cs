using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>돌 수로 한 칸. 밀면 오른쪽으로 90도 돌고, 물이 닿으면 차오른다. 박혀 있는 칸은 돌지 않는다.</summary>
    public class ChannelTile : MonoBehaviour, IPushable
    {
        private const float LeanTime = 0.2f;
        private const float LeanGap = 0.15f;
        private const float RepeatPause = 0.7f;
        private const float TurnTime = 0.45f;
        private const float FillTime = 0.28f;
        private const float DryLevel = -0.24f;
        private const float EdgeReach = 1.05f;
        private const float WheelTime = 2.6f;

        [SerializeField] private GridYard yard;
        [SerializeField] private Vector2Int cell;
        [Tooltip("이어진 방향. 북 1, 동 2, 남 4, 서 8")]
        [SerializeField] private int links;
        [SerializeField] private bool isFixed;
        [Tooltip("물 대신 용암이 흐르는 칸")]
        [SerializeField] private bool isLava;
        [SerializeField] private Transform model;
        [SerializeField] private Transform water;
        [Tooltip("물이 흐를 짙은 홈. 판이 맞물려 있는 동안에만 보인다")]
        [SerializeField] private Transform bed;
        [Tooltip("이어지지 않은 끝에서 넘치는 물")]
        [SerializeField] private ParticleSystem spill;
        [Tooltip("물길 끝의 물레바퀴. 물이 닿으면 돈다. 끝이 아닌 칸은 비워 둔다")]
        [SerializeField] private Transform wheel;

        private float leanTimer;
        private float lastLean;
        private int turns;

        public Vector2Int Cell => cell;
        public bool IsFixed => isFixed;
        public bool IsWet { get; private set; }
        /// <summary>지금 돌아가 있는 대로의 이어진 방향</summary>
        public int Links => ((links << turns) | (links >> (4 - turns))) & 15;

        public bool TryFindPush(Vector3 from, Vector3 move, out Vector3 way) => Cart.TryFindPush(from - transform.position, yard.transform, move, out way);

        public void Lean(Vector3 way)
        {
            leanTimer = Time.time - lastLean < LeanGap ? leanTimer + Time.deltaTime : 0f;
            lastLean = Time.time;
            if (isFixed || leanTimer < LeanTime) return;
            leanTimer = -RepeatPause;
            yard.Turn(this);
        }

        public int Turns => turns;

        /// <summary>저장해 둔 만큼 곧바로 돌려 놓는다.</summary>
        public void SetTurns(int count)
        {
            turns = count % 4;
            model.localRotation = Quaternion.Euler(0f, turns * 90f, 0f);
        }

        public Tween Turn()
        {
            turns = (turns + 1) % 4;
            SoundPlayer.Play(Sound.TileTurn, transform.position);
            return model.DOLocalRotate(Vector3.up * (turns == 0 ? 360f : turns * 90f), TurnTime).SetEase(Ease.InOutSine).SetLink(gameObject);
        }

        public void Snap()
        {
            model.DOKill();
            turns = 0;
            model.localRotation = Quaternion.identity;
            SetWet(false, 0f);
            Spill(Vector3.zero);
        }

        /// <summary>판이 맞물리면 물길이 파여 나온다.</summary>
        public void Open()
        {
            bed.DOKill();
            bed.localPosition = Vector3.up * DryLevel;
            bed.gameObject.SetActive(true);
            bed.DOLocalMoveY(0f, FillTime).SetLink(gameObject);
        }

        /// <summary>판이 갈라지면 물이 빠지고 물길도 사라진다. 돌려 둔 방향은 그대로다.</summary>
        public void Close()
        {
            SetWet(false, 0f);
            Spill(Vector3.zero);
            bed.DOKill();
            bed.DOLocalMoveY(DryLevel, FillTime).SetLink(gameObject).OnComplete(() => bed.gameObject.SetActive(false));
        }

        public void SetWet(bool isWet, float delay)
        {
            if (IsWet == isWet) return;
            IsWet = isWet;
            water.DOKill();
            Roll(isWet, delay + FillTime);
            if (isWet)
            {
                SoundPlayer.Play(isLava ? Sound.LavaFill : Sound.WaterFill, transform.position, 1f, delay);
                water.localPosition = Vector3.up * DryLevel;
                water.gameObject.SetActive(true);
                water.DOLocalMoveY(0f, FillTime).SetDelay(delay).SetLink(gameObject);
            }
            else water.DOLocalMoveY(DryLevel, FillTime).SetLink(gameObject).OnComplete(() => water.gameObject.SetActive(false));
        }

        // 축은 로컬 x. 물이 그릇 안쪽으로 밀어 주는 쪽으로 돈다
        private void Roll(bool isRolling, float delay)
        {
            if (wheel == null) return;
            wheel.DOKill();
            if (isRolling) wheel.DOLocalRotate(Vector3.right * 360f, WheelTime, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1).SetDelay(delay).SetLink(gameObject);
        }

        /// <summary>way 쪽 끝에서 물이 넘친다. 0이면 멈춘다.</summary>
        public void Spill(Vector3 way)
        {
            if (way == Vector3.zero)
            {
                spill.Stop();
                return;
            }

            spill.transform.localPosition = way * EdgeReach + Vector3.up * spill.transform.localPosition.y;
            if (!spill.isPlaying) spill.Play();
        }
    }
}
