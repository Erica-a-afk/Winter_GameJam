using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 작은 세계가 담긴 유리구슬. 등에 업고 다니다가 스페이스로 놓는다.
    /// 꽂는 자리 앞이면 꽂히고, 던지는 곳에서 바다를 보면 건너편 섬까지 날아가고, 그 밖에서는 걸어갈 수 있는 바로 앞에 구른다.
    /// 그래서 잃어버리거나 못 가는 곳에 떨어지는 일이 없다.
    /// </summary>
    public class WorldOrb : Carryable
    {
        private const float Radius = 0.5f;
        private const float SeatScale = 1.5f;
        private const float SeatHeight = 1.1f;
        private const float SeatTime = 0.6f;
        private const float PopTime = 0.35f;

        // 그냥 놓을 때: 앞으로 이만큼 안에서 걸어갈 수 있는 가장 먼 자리
        private const float TossReach = 3.4f;
        private const float TossStep = 0.25f;
        private const float TossHeight = 1.3f;
        private const float TossTime = 0.5f;
        private const float MaxStep = 0.3f;
        private const float BodyRadius = 0.42f;
        private const float RollDegrees = 360f;

        // 이만큼 떨어진 섬까지의 높이와 시간. 더 멀면 거리에 맞춰 높고 길어진다
        private const float FlyDistance = 70f;
        private const float FlyHeight = 17f;
        private const float FlyTime = 3f;
        private const float FlySpin = 520f;
        private const float BounceHeight = 1.4f;
        private const float BounceTime = 0.55f;

        private const float DriftTime = 4.2f;
        private const float DriftBob = 0.16f;
        private const int DriftWaves = 5;

        private static readonly List<WorldOrb> Orbs = new List<WorldOrb>();
        private static readonly Collider[] Touches = new Collider[16];

        [SerializeField] private OrbTheme theme;
        [Tooltip("땅에 떨어질 때 튀는 먼지")]
        [SerializeField] private ParticleSystem dust;
        [Tooltip("전체 지도에서 구슬이 있는 자리를 알리는 반짝임")]
        [SerializeField] private ParticleSystem glint;

        private bool isTravelling;

        public static IReadOnlyList<WorldOrb> All => Orbs;
        public OrbTheme Theme => theme;
        public MergeSite Seat { get; private set; }
        /// <summary>어디에도 꽂히지 않고 땅에 놓여 있는지</summary>
        public bool IsLoose => !IsHeld && Seat == null && !isTravelling;
        public override bool CanPickUp => base.CanPickUp && !isTravelling && (Seat == null || !Seat.IsBusy);

        private void OnEnable() => Orbs.Add(this);
        private void OnDisable() => Orbs.Remove(this);

        public void ShowGlint(bool isShown)
        {
            if (isShown) glint.Play();
            else glint.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public override void PickUp(Transform holdPoint, Island currentIsland)
        {
            MergeSite left = Seat;
            Seat = null;
            base.PickUp(holdPoint, currentIsland);
            if (left != null) left.Remove();
        }

        public override void Throw(Vector3 impulse, Collider thrower)
        {
            Vector3 from = thrower.transform.position, way = new Vector3(impulse.x, 0f, impulse.z).normalized;
            Release();
            MergeSite site = MergeSite.FindEmpty(from, way);
            LaunchSpot spot = LaunchSpot.Find(from, way);
            if (site != null) StartCoroutine(Sit(site));
            else if (spot != null) StartCoroutine(Fly(spot));
            else
            {
                Vector3 landing = FindLanding(from, way, thrower);
                transform.DORotate(Vector3.Cross(Vector3.up, way) * RollDegrees, TossTime, RotateMode.WorldAxisAdd).SetLink(gameObject);
                transform.DOJump(landing + Vector3.up * Radius, TossHeight, 1, TossTime).SetEase(Ease.Linear).SetLink(gameObject).OnComplete(Rest);
            }
        }

        // 구슬 속 땅이 늘 똑바로 서게 한다
        private void Rest()
        {
            dust.Play();
            transform.DORotate(Vector3.zero, PopTime).SetLink(gameObject);
        }

        /// <summary>발밑의 땅이 사라지기 전에 다른 자리로 폴짝 옮긴다.</summary>
        public void HopTo(Vector3 ground) =>
            transform.DOJump(ground + Vector3.up * Radius, TossHeight * 2f, 1, SeatTime).SetEase(Ease.Linear).SetLink(gameObject).OnComplete(dust.Play);

        /// <summary>첫 장면. 물결에 떠밀려 해변으로 올라온다.</summary>
        public IEnumerator DriftAshore(Vector3 from, Vector3 to)
        {
            isTravelling = true;
            Vector3 start = from + Vector3.up * 0.12f, end = to + Vector3.up * Radius;
            Vector3 spin = Vector3.Cross(Vector3.up, end - start).normalized;
            yield return DOVirtual.Float(0f, 1f, DriftTime, t =>
            {
                // 파도가 밀 때 쑥 나아가고 빠질 때 멈칫한다
                float push = t - Mathf.Sin(t * DriftWaves * Mathf.PI * 2f) / (DriftWaves * Mathf.PI * 2f) * 0.8f;
                Vector3 at = Vector3.Lerp(start, end, push);
                at.y = Mathf.Lerp(start.y, end.y, Mathf.SmoothStep(0f, 1f, push * 2f - 1f)) + Mathf.Sin(t * DriftWaves * Mathf.PI * 2f) * DriftBob * (1f - t);
                transform.SetPositionAndRotation(at, Quaternion.AngleAxis(push * 720f, spin));
            }).SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();
            transform.DORotate(Vector3.zero, TossTime).SetLink(gameObject);
            isTravelling = false;
        }

        private IEnumerator Sit(MergeSite site)
        {
            Seat = site;
            isTravelling = true;
            site.Reserve();
            transform.DOScale(SeatScale, SeatTime).SetEase(Ease.OutBack).SetLink(gameObject);
            transform.DORotate(Vector3.zero, SeatTime).SetLink(gameObject);
            yield return transform.DOJump(site.SeatPoint, SeatHeight, 1, SeatTime).SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();
            isTravelling = false;
            site.Insert(this);
        }

        private IEnumerator Fly(LaunchSpot spot)
        {
            isTravelling = true;
            // 둥지에 먼저 온 구슬이 있으면 그 옆에 떨어진다
            Vector3 landing = spot.Landing.position;
            while (Orbs.Exists(orb => orb.IsLoose && Vector3.Distance(orb.transform.position, landing) < Radius * 2f)) landing += spot.Landing.right * (Radius * 2.6f);
            yield return spot.Scene.Play(Soar(landing));
            isTravelling = false;
        }

        private IEnumerator Soar(Vector3 ground)
        {
            Vector3 way = ground - transform.position, end = ground + Vector3.up * Radius;
            float far = Mathf.Max(1f, way.magnitude / FlyDistance), time = FlyTime * Mathf.Sqrt(far);
            transform.DORotate(Vector3.Cross(Vector3.up, way).normalized * FlySpin, time, RotateMode.WorldAxisAdd).SetEase(Ease.Linear).SetLink(gameObject);
            yield return transform.DOJump(end, FlyHeight * far, 1, time).SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();
            dust.Play();
            yield return transform.DOJump(end, BounceHeight, 1, BounceTime).SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();
            dust.Play();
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
