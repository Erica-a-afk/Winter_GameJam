using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 작은 세계가 담긴 유리구슬. 등에 업고 다니다가 스페이스로 놓는다.
    /// 꽂는 자리나 돌고리 앞이면 그 안에 들어앉고, 해협을 사이에 둔 물가에서 바다를 보면 바로 건너편 섬으로 넘어가고(어느 쪽에서든 던질 수 있다), 그 밖에서는 걸어갈 수 있는 바로 앞에 구른다.
    /// 그래서 잃어버리거나 못 가는 곳에 떨어지는 일이 없다.
    /// </summary>
    public class WorldOrb : Carryable
    {
        private const float Radius = 0.5f;
        private const float SeatScale = 1.5f;
        private const float SeatHeight = 1.1f;
        private const float SeatTime = 0.6f;
        private const float PopTime = 0.35f;
        // 돌고리에서 꺼낼 때 뽕 하고 솟았다가 등에 내려앉는 높이와 시간
        private const float PopHeight = 1.9f, PopUpTime = 0.55f;

        // 그냥 놓을 때: 앞으로 이만큼 안에서 걸어갈 수 있는 가장 먼 자리
        private const float TossReach = 3.4f;
        private const float TossStep = 0.25f;
        private const float TossHeight = 1.3f;
        private const float TossTime = 0.5f;
        private const float MaxStep = 0.3f;
        private const float BodyRadius = 0.42f;
        private const float RollDegrees = 360f;

        // 해협을 넘길 때. 섬 안에서 던질 때와 같은 손맛으로, 컷신 없이 바로 건너간다
        private const float FlyHeight = 3.2f;
        private const float FlySpeed = 11f;
        private const float FlySpin = 520f;
        private const float BounceHeight = 0.7f;
        private const float BounceTime = 0.35f;
        private const float SecondBounce = 0.45f;

        // 한곳에 여럿이 떨어질 때 차지하는 차례. 가운데, 위, 아래, 왼쪽, 오른쪽, 그리고 네 귀퉁이
        private static readonly Vector3[] Around =
        {
            Vector3.zero, Vector3.forward, Vector3.back, Vector3.left, Vector3.right,
            new Vector3(-1f, 0f, 1f), new Vector3(1f, 0f, 1f), new Vector3(-1f, 0f, -1f), new Vector3(1f, 0f, -1f)
        };
        private const float Spacing = 1.35f, SpotDrop = 0.4f;

        // 우리에 갇힌 동안에는 창살 너머로 잘 보이게 크게 떠 있다가, 열리면 돌단으로 내려앉는다
        private const float CagedScale = 1.8f;
        private const float CagedHeight = 0.85f;
        private const float CagedBob = 0.12f;
        private const float CagedBobTime = 1.8f;
        private const float FreeTime = 0.5f;
        // 돌단에 닿으면 유리가 통 하고 한 번 튄다
        private const float TapHeight = 0.13f;
        private const float TapTime = 0.26f;

        // 첫 장면에서 물결을 타고 와 해변을 또르르 굴러 오르는 시간과, 물에서 까딱이는 높이와 횟수
        private const float DriftTime = 1.7f;
        private const float DriftBob = 0.14f;
        private const int DriftWaves = 2;
        // 다 구르면 똑바로 서도록 360의 배수여야 한다
        private const float DriftRoll = 1440f;
        private const float DriftVolume = 0.6f;

        private static readonly List<WorldOrb> Orbs = new List<WorldOrb>();
        private static readonly Collider[] Touches = new Collider[16];

        [SerializeField] private OrbTheme theme;
        [Tooltip("땅에 떨어질 때 튀는 먼지")]
        [SerializeField] private ParticleSystem dust;
        [Tooltip("전체 지도에서 구슬이 있는 자리를 알리는 반짝임")]
        [SerializeField] private ParticleSystem glint;
        [Tooltip("구슬이 갇혀 있는 우리. 처음부터 나와 있으면 비워 둔다")]
        [SerializeField] private OrbGate cage;

        [Tooltip("나무나 벼랑에 가렸을 때 희고 검게 깜빡이며 비치는 모습")]
        [SerializeField] private Renderer silhouette;
        [Tooltip("돌고리 안에 높이 있을 때 밑에서도 손이 닿게 내려 둔 손잡이. 평소에는 꺼 둔다")]
        [SerializeField] private Collider handle;

        private bool isTravelling;
        // 날아가는 동안 내려앉기로 한 자리. 잇달아 던져도 같은 곳에 겹치지 않는다
        private Vector3? goal;
        // 마지막으로 놓였거나 놓일 땅. 저장에 쓴다
        private Vector3 rest;

        public static IReadOnlyList<WorldOrb> All => Orbs;
        public OrbTheme Theme => theme;
        public MergeSite Seat { get; private set; }
        // 이 구슬이 들어 있는 섬의 돌고리
        private HeartResult heart;
        private bool IsPlaced => Seat != null || heart != null;
        /// <summary>어디에도 꽂히지 않고 땅에 놓여 있는지</summary>
        public bool IsLoose => !IsHeld && !IsPlaced && !isTravelling && !IsCaged;
        // 우리에 갇힌 동안에는 땅이 바뀌어도 그 자리에 떠 있다
        private bool IsCaged => cage != null && !cage.IsOpen;
        public override bool CanStack => true;
        protected override (float Height, float Time) PickUpJump => heart != null ? (PopHeight, PopUpTime) : base.PickUpJump;
        public override bool CanPickUp => base.CanPickUp && !isTravelling && !IsCaged && (Seat == null || !Seat.IsBusy);

        private void OnEnable() => Orbs.Add(this);
        private void OnDisable() => Orbs.Remove(this);

        private IEnumerator Start()
        {
            rest = transform.position + Vector3.down * Radius;
            if (!IsCaged) yield break;
            silhouette.enabled = false;
            Vector3 home = transform.position;
            transform.localScale = Vector3.one * CagedScale;
            transform.position = home + Vector3.up * CagedHeight;
            transform.DOMoveY(transform.position.y + CagedBob, CagedBobTime).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
            yield return new WaitUntil(() => cage.IsOpen);
            isTravelling = true;
            silhouette.enabled = true;
            // 창살이 다 내려간 다음에 떨어져야 돌단에 닿는 것이 보인다
            yield return new WaitUntil(() => cage.IsClear);
            transform.DOKill();
            transform.DOScale(1f, FreeTime).SetEase(Ease.InQuad).SetLink(gameObject);
            yield return transform.DOMove(home, FreeTime).SetEase(Ease.InQuad).SetLink(gameObject).WaitForCompletion();
            Land();
            yield return transform.DOJump(home, TapHeight, 1, TapTime).SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();
            isTravelling = false;
        }

        public void ShowGlint(bool isShown)
        {
            if (isShown) glint.Play();
            else glint.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public override void PickUp(Transform holdPoint, Island currentIsland, float lift = 0f)
        {
            MergeSite left = Seat;
            HeartResult ring = heart;
            Seat = null;
            handle.enabled = false;
            // 고리 안에 있던 것은 base가 뽕 하고 높이 튀어나오게 한다
            base.PickUp(holdPoint, currentIsland, lift);
            heart = null;
            if (left == null && ring == null) return;
            SoundPlayer.Play(Sound.OrbLift, transform.position);
            if (left != null) left.Remove();
            else ring.Remove();
        }

        public override void Throw(Vector3 impulse, Collider thrower)
        {
            Vector3 from = thrower.transform.position, way = new Vector3(impulse.x, 0f, impulse.z).normalized;
            Release();
            MergeSite site = MergeSite.FindEmpty(from, way);
            LaunchSpot spot = LaunchSpot.Find(from, way);
            HeartResult ring = HeartResult.FindEmpty(from, way);
            if (ring != null && ring.Theme == theme)
            {
                StartCoroutine(Sit(ring));
                return;
            }

            if (ring != null) ring.Refuse();
            if (site != null) StartCoroutine(Sit(site));
            else if (spot != null) StartCoroutine(Fly(spot));
            else
            {
                Vector3 landing = rest = FindLanding(from, way, thrower);
                transform.DORotate(Vector3.Cross(Vector3.up, way) * RollDegrees, TossTime, RotateMode.WorldAxisAdd).SetLink(gameObject);
                transform.DOJump(landing + Vector3.up * Radius, TossHeight, 1, TossTime).SetEase(Ease.Linear).SetLink(gameObject).OnComplete(Rest);
            }
        }

        private void Land() => Land(1f);

        private void Land(float volume)
        {
            dust.Play();
            SoundPlayer.Play(Sound.OrbLand, transform.position, volume);
        }

        // 구슬 속 땅이 늘 똑바로 서게 한다
        private void Rest()
        {
            Land();
            transform.DORotate(Vector3.zero, PopTime).SetLink(gameObject);
        }

        /// <summary>발밑의 땅이 사라지기 전에 다른 자리로 폴짝 옮긴다.</summary>
        public void HopTo(Vector3 ground)
        {
            goal = rest = FindSpot(ground);
            transform.DOJump(goal.Value + Vector3.up * Radius, TossHeight * 2f, 1, SeatTime).SetEase(Ease.Linear).SetLink(gameObject).OnComplete(() =>
            {
                goal = null;
                Land();
            });
        }

        // center 둘레에서 다른 구슬이 없고 발밑에 땅이 이어진 첫 자리
        private Vector3 FindSpot(Vector3 center)
        {
            foreach (Vector3 offset in Around)
            {
                Vector3 at = center + offset * Spacing;
                if (IsTaken(at)) continue;
                if (offset == Vector3.zero) return center;
                if (Physics.Raycast(at + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 4f, ~0, QueryTriggerInteraction.Ignore) && Mathf.Abs(hit.point.y - center.y) < SpotDrop) return hit.point;
            }

            return center;
        }

        private bool IsTaken(Vector3 at) => Orbs.Exists(orb =>
        {
            if (orb == this || orb.IsHeld || orb.IsPlaced) return false;
            Vector3 gap = (orb.goal ?? orb.transform.position) - at;
            gap.y = 0f;
            return gap.magnitude < Radius * 2f;
        });

        /// <summary>첫 장면. 물결에 실려 와 해변을 굴러 오르다 스르르 멈춘다.</summary>
        public IEnumerator DriftAshore(Vector3 from, Vector3 to)
        {
            isTravelling = true;
            rest = to;
            Vector3 start = from + Vector3.up * 0.12f, end = to + Vector3.up * Radius;
            Vector3 spin = Vector3.Cross(Vector3.up, end - start).normalized;
            yield return DOVirtual.Float(0f, 1f, DriftTime, t =>
            {
                Vector3 at = Vector3.Lerp(start, end, t);
                at.y = Mathf.Lerp(start.y, end.y, Mathf.SmoothStep(0f, 1f, t * 2f - 1f)) + Mathf.Sin(t * DriftWaves * Mathf.PI * 2f) * DriftBob * (1f - t);
                transform.SetPositionAndRotation(at, Quaternion.AngleAxis(t * DriftRoll, spin));
            }).SetEase(Ease.OutQuad).SetLink(gameObject).WaitForCompletion();
            SoundPlayer.Play(Sound.OrbLand, transform.position, DriftVolume);
            isTravelling = false;
        }

        // ---------------------------------------------------------------- 저장

        /// <summary>지금 있는 곳을 적는다.</summary>
        public OrbNote Note(MergeSite[] sites, HeartResult[] hearts, Turtle turtle)
        {
            if (Seat != null) return new OrbNote { place = OrbPlace.Seat, index = Array.IndexOf(sites, Seat) };
            if (heart != null && heart.IsFilled) return new OrbNote { place = OrbPlace.Heart, index = Array.IndexOf(hearts, heart) };
            // 고리로 날아가는 짧은 동안은 아직 업고 있는 것으로 친다
            if (IsHeld || heart != null) return new OrbNote { place = OrbPlace.Held, index = Mathf.Max(0, turtle.OrderOf(this)) };
            return new OrbNote { place = IsCaged ? OrbPlace.Caged : OrbPlace.Ground, ground = rest };
        }

        /// <summary>적어 둔 곳에 곧바로 놓는다. 업혀 있던 것은 거북이가 나타날 때 업힌다.</summary>
        public void Restore(OrbNote note, MergeSite[] sites, HeartResult[] hearts)
        {
            switch (note.place)
            {
                case OrbPlace.Seat:
                    Seat = sites[note.index];
                    SettleNow(Seat.SeatPoint);
                    Seat.Restore(theme);
                    break;
                case OrbPlace.Heart:
                    heart = hearts[note.index];
                    SettleNow(heart.CradlePoint);
                    handle.enabled = true;
                    heart.Reserve();
                    heart.Insert();
                    break;
                case OrbPlace.Ground:
                    rest = note.ground;
                    transform.position = rest + Vector3.up * Radius;
                    break;
            }
        }

        private void SettleNow(Vector3 place)
        {
            transform.SetPositionAndRotation(place, Quaternion.identity);
            transform.localScale = Vector3.one * SeatScale;
        }

        private IEnumerator Sit(MergeSite site)
        {
            Seat = site;
            site.Reserve();
            yield return Settle(site.SeatPoint);
            site.Insert(this);
        }

        private IEnumerator Sit(HeartResult ring)
        {
            heart = ring;
            ring.Reserve();
            yield return Settle(ring.CradlePoint);
            handle.enabled = true;
            ring.Insert();
        }

        private IEnumerator Settle(Vector3 place)
        {
            isTravelling = true;
            transform.DOScale(SeatScale, SeatTime).SetEase(Ease.OutBack).SetLink(gameObject);
            transform.DORotate(Vector3.zero, SeatTime).SetLink(gameObject);
            yield return transform.DOJump(place, SeatHeight, 1, SeatTime).SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();
            SoundPlayer.Play(Sound.OrbSeat, transform.position);
            isTravelling = false;
        }

        private IEnumerator Fly(LaunchSpot spot)
        {
            isTravelling = true;
            goal = rest = FindSpot(spot.Landing.position);
            yield return Soar(goal.Value);
            goal = null;
            isTravelling = false;
        }

        private IEnumerator Soar(Vector3 ground)
        {
            Vector3 way = ground - transform.position, end = ground + Vector3.up * Radius;
            float time = way.magnitude / FlySpeed;
            SoundPlayer.Play(Sound.OrbFly, transform.position);
            transform.DORotate(Vector3.Cross(Vector3.up, way).normalized * FlySpin, time, RotateMode.WorldAxisAdd).SetEase(Ease.Linear).SetLink(gameObject);
            yield return transform.DOJump(end, FlyHeight, 1, time).SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();
            Land();
            yield return transform.DOJump(end, BounceHeight, 1, BounceTime).SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();
            Land(SecondBounce);
            transform.DORotate(Vector3.zero, PopTime).SetLink(gameObject);
        }

        // 거북이가 걸어갈 수 있는 땅만 따라 앞으로 나아가 본다. 벼랑이나 벽을 만나면 그 앞에서 멈춘다
        private Vector3 FindLanding(Vector3 from, Vector3 way, Collider thrower)
        {
            int mask = ~(1 << thrower.gameObject.layer);
            Vector3 best = from;
            for (float reach = TossStep; reach <= TossReach; reach += TossStep)
            {
                Vector3 at = from + way * reach;
                if (!Physics.Raycast(new Vector3(at.x, best.y + 1f, at.z), Vector3.down, out RaycastHit hit, 2f, mask, QueryTriggerInteraction.Ignore)) break;
                if (Mathf.Abs(hit.point.y - best.y) > MaxStep || hit.point.y < 0.15f || IsBlocked(hit.point, mask)) break;
                best = hit.point;
            }

            return best;
        }

        private bool IsBlocked(Vector3 ground, int mask)
        {
            int count = Physics.OverlapSphereNonAlloc(ground + Vector3.up * (BodyRadius + 0.32f), BodyRadius, Touches, mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (Touches[i].transform != transform) return true;
            return false;
        }
    }
}
