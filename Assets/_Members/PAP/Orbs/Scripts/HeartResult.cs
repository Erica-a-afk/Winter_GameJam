using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 섬의 심장인 부서진 돌고리. 조각은 이음매 셋의 창살 우리에 나뉘어 갇혀 있다.
    /// 세 우리를 모두 열면 고리가 온전해지고, 그 한가운데 그릇에 이 섬의 구슬이 흐리게 비치며 둘레에 불꽃이 지지직거린다.
    /// 바로 그 구슬을 넣어 두는 동안에만 돈다.
    /// </summary>
    public class HeartResult : MonoBehaviour
    {
        private const int Parts = 3;
        private const float LiftHeight = 30f, LiftTime = 1.5f;
        private const float FallHeight = 7f, JoinTime = 1f, JoinGap = 0.2f;
        // 맞물리는 순간 조각은 바깥으로 튕겼다가 박히고, 마지막 조각은 고리째 눌러 흔든다
        private const float KickReach = 0.2f, KickTime = 0.34f, PressDepth = 0.13f;
        private const int JoinDust = 44;
        // 다 모이면 한 박자 쉬었다가 무겁게 돌기 시작한다
        private const float SpinTime = 14f, SpinRest = 0.6f, SpinUpTime = 1.8f;
        // 고리 앞에 이만큼 다가와 바라보고 놓으면 안으로 들어간다
        private const float CradleReach = 3.7f, CradleFacing = 0.35f;
        // 비치는 자리는 커졌다 작아지며 숨쉰다
        private const float GhostTime = 0.7f, GhostHold = 1.3f, GhostSmall = 0.94f, GhostBreath = 1.1f;
        private const float RefuseReach = 0.16f, RefuseTime = 0.4f;
        private const int RefuseSparks = 26, FillSparks = 60;

        private static readonly List<HeartResult> Hearts = new List<HeartResult>();

        [Tooltip("고리 한가운데, 구슬이 들어앉는 자리")]
        [SerializeField] private Transform cradle;
        [Tooltip("온전한 고리가 비어 있을 때 흐리게 비치는, 이 섬의 구슬")]
        [SerializeField] private Transform ghost;
        [Tooltip("구슬을 기다리는 동안 고리를 따라 지지직거리는 불꽃")]
        [SerializeField] private ParticleSystem sparks;
        [SerializeField] private OrbTheme theme;
        [Tooltip("다 맞춰진 자리에 놓인 채 저장된 조각들. 둘씩 한 우리에 갇혀 있다")]
        [SerializeField] private Transform[] pieces;
        [Tooltip("조각이 저마다 갇혀 있는 자리")]
        [SerializeField] private Transform[] fallen;
        [Tooltip("다 맞춰지면 도는 고리")]
        [SerializeField] private Transform ring;
        [SerializeField] private Cutscene scene;
        [Tooltip("조각이 맞물릴 때 이는 돌가루")]
        [SerializeField] private ParticleSystem dust;

        private Vector3[] places;
        private Quaternion[] turns;
        private int gathered;
        private bool isReserved, isFilled;
        private Tween spin, spinUp;

        /// <summary>어느 심장이든 깨어나거나 잠들 때</summary>
        public static event Action Changed;
        /// <summary>조각이 다 모여 고리 하나가 온전해졌을 때</summary>
        public static event Action Completed;
        public bool IsAwake => gathered == Parts && isFilled;
        public bool IsFilled => isFilled;
        /// <summary>이 고리에 들어가는 구슬</summary>
        public OrbTheme Theme => theme;
        public Vector3 CradlePoint => cradle.position;

        private void Awake()
        {
            places = new Vector3[pieces.Length];
            turns = new Quaternion[pieces.Length];
            for (int i = 0; i < pieces.Length; i++)
            {
                (places[i], turns[i]) = (pieces[i].localPosition, pieces[i].localRotation);
                pieces[i].SetPositionAndRotation(fallen[i].position, fallen[i].rotation);
            }

            ghost.gameObject.SetActive(false);
        }

        private void OnEnable() => Hearts.Add(this);
        private void OnDisable() => Hearts.Remove(this);

        /// <summary>from에서 way를 보고 섰을 때 구슬을 기다리는 온전한 고리.</summary>
        public static HeartResult FindEmpty(Vector3 from, Vector3 way)
        {
            foreach (HeartResult heart in Hearts)
            {
                Vector3 offset = heart.cradle.position - from;
                offset.y = 0f;
                if (heart.IsWaiting && offset.magnitude < CradleReach && Vector3.Dot(offset.normalized, way) > CradleFacing) return heart;
            }

            return null;
        }

        private bool IsWaiting => gathered == Parts && !isReserved;

        /// <summary>다른 섬의 구슬이라 받지 않는다. 비친 구슬이 도리질하고 불꽃이 튄다.</summary>
        public void Refuse()
        {
            SoundPlayer.Play(Sound.BoltRattle, cradle.position);
            sparks.Emit(RefuseSparks);
            ghost.DOComplete();
            ghost.position = cradle.position;
            ghost.DOPunchPosition(Vector3.right * RefuseReach, RefuseTime, 12, 0.6f).SetLink(gameObject);
        }

        /// <summary>구슬이 날아오기 시작했다.</summary>
        public void Reserve()
        {
            isReserved = true;
            ShowGhost();
        }

        /// <summary>구슬이 고리 안에 들어앉았다.</summary>
        public void Insert()
        {
            isFilled = true;
            ring.DOPunchPosition(Vector3.down * PressDepth, KickTime, 6, 0.5f).SetLink(gameObject);
            dust.transform.position = transform.position + Vector3.up;
            dust.Emit(JoinDust);
            sparks.Emit(FillSparks);
            Refresh();
        }

        public void Remove()
        {
            isReserved = isFilled = false;
            sparks.Emit(FillSparks);
            ShowGhost();
            Refresh();
        }

        // 고리는 온전한데 구슬이 없으면 들어갈 자리를 비춘다
        private void ShowGhost()
        {
            bool isShown = IsWaiting;
            if (ghost.gameObject.activeSelf == isShown) return;
            ghost.DOKill();
            ghost.gameObject.SetActive(isShown);
            if (isShown) sparks.Play();
            else sparks.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            if (!isShown) return;
            ghost.position = cradle.position;
            Vector3 full = cradle.localScale;
            ghost.localScale = Vector3.zero;
            DOTween.Sequence().SetTarget(ghost).SetLink(gameObject)
                .Append(ghost.DOScale(full, GhostTime).SetEase(Ease.OutBack))
                .AppendCallback(() => ghost.DOScale(full * GhostSmall, GhostBreath).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject));
        }

        /// <summary>우리에서 풀려난 조각이 점점 빠르게 솟아 화면 밖으로 사라진다.</summary>
        public IEnumerator Lift(int part)
        {
            SoundPlayer.Play(Sound.ShardLift, pieces[part].position);
            for (int i = part; i < pieces.Length; i += Parts) pieces[i].DOMoveY(LiftHeight, LiftTime).SetRelative().SetEase(Ease.InCubic).SetLink(gameObject);
            yield return new WaitForSeconds(LiftTime);
        }

        /// <summary>떠오른 조각이 고리로 내려와 맞물린다.</summary>
        public IEnumerator Gather(int part) => scene.Play(Join(part));

        /// <summary>저장해 둔 대로 조각이 이미 맞물려 있다.</summary>
        public void GatherNow(int part)
        {
            for (int i = part; i < pieces.Length; i += Parts) pieces[i].SetLocalPositionAndRotation(places[i], turns[i]);
            gathered++;
            if (gathered == Parts) Completed?.Invoke();
            Refresh();
            ShowGhost();
        }

        private IEnumerator Join(int part)
        {
            Sequence joining = DOTween.Sequence().SetLink(gameObject);
            float start = 0f;
            for (int i = part; i < pieces.Length; i += Parts, start += JoinGap)
            {
                Transform piece = pieces[i];
                bool isLast = i + Parts >= pieces.Length;
                piece.localPosition = places[i] + Vector3.up * FallHeight;
                // 떨어지면서 제 방향을 먼저 찾고, 마지막에 가장 빠르게 박힌다
                joining.Insert(start, piece.DOLocalMove(places[i], JoinTime).SetEase(Ease.InCubic));
                joining.Insert(start, piece.DOLocalRotateQuaternion(turns[i], JoinTime).SetEase(Ease.OutCubic));
                joining.InsertCallback(start + JoinTime, () => Hit(piece, isLast));
                joining.Insert(start + JoinTime, piece.DOPunchPosition(places[i].normalized * KickReach, KickTime, 6, 0.5f));
            }

            yield return joining.WaitForCompletion();
            gathered++;
            if (gathered == Parts)
            {
                SoundPlayer.Play(Sound.RingDone, ring.position);
                Completed?.Invoke();
            }

            Refresh();
            ShowGhost();
            if (gathered == Parts) yield return new WaitForSeconds(isFilled ? SpinRest : GhostHold);
        }

        private void Hit(Transform piece, bool isLast)
        {
            dust.transform.position = piece.position;
            dust.Emit(JoinDust);
            SoundPlayer.Play(Sound.RingHit, piece.position);
            if (isLast) ring.DOPunchPosition(Vector3.down * PressDepth, KickTime, 6, 0.5f).SetLink(gameObject);
        }

        private void Refresh()
        {
            if (IsAwake) StartSpin();
            else
            {
                spinUp?.Kill();
                spin?.Kill();
                spin = null;
            }

            Changed?.Invoke();
        }

        private void StartSpin()
        {
            if (spin != null) return;
            Tween turning = ring.DOLocalRotate(new Vector3(0f, 360f, 0f), SpinTime, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1).SetLink(gameObject);
            turning.timeScale = 0f;
            spin = turning;
            spinUp = DOTween.To(() => turning.timeScale, speed => turning.timeScale = speed, 1f, SpinUpTime).SetDelay(SpinRest).SetEase(Ease.InQuad).SetLink(gameObject);
        }
    }
}
