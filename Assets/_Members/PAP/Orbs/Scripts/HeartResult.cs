using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 섬의 심장인 부서진 돌고리. 조각은 이음매 셋의 창살 우리에 나뉘어 갇혀 있다.
    /// 세 우리를 모두 열면 고리가 온전해지고, 섬에 어느 구슬이든 꽂혀 있는 동안 돈다.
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

        [SerializeField] private MergeSite site;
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
        private Tween spin, spinUp;

        /// <summary>어느 심장이든 깨어나거나 잠들 때</summary>
        public static event Action Changed;
        /// <summary>조각이 다 모여 고리 하나가 온전해졌을 때</summary>
        public static event Action Completed;
        public bool IsAwake => gathered == Parts && site.Current != null;

        private void Awake()
        {
            places = new Vector3[pieces.Length];
            turns = new Quaternion[pieces.Length];
            for (int i = 0; i < pieces.Length; i++)
            {
                (places[i], turns[i]) = (pieces[i].localPosition, pieces[i].localRotation);
                pieces[i].SetPositionAndRotation(fallen[i].position, fallen[i].rotation);
            }

            site.Changed += Refresh;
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
            if (IsAwake) yield return new WaitForSeconds(SpinRest);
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
