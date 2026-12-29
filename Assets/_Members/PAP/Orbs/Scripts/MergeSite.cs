using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 섬의 잘린 자리들과 그 옆의 받침. 구슬을 꽂으면 구슬 속 땅의 덩이들이 받침 가까이부터 섬 끝까지 차례로 솟아,
    /// 바깥에서 밀려와 뜯긴 자리에 맞물린다. 빼면 먼 덩이부터 떨어져 나간다.
    /// 날아오는 것은 땅뿐이다. 그 위의 기믹과 구조물과 풀은 땅이 다 맞물린 다음에 제자리에서 하나씩 솟고, 뺄 때는 먼저 땅속으로 들어간다.
    /// 푼 결과는 섬 쪽에 남으므로 여기서는 합쳐진 땅과 섬의 변화만 다룬다.
    /// </summary>
    public class MergeSite : MonoBehaviour
    {
        private const float SeatReach = 2.9f;
        private const float SeatFacing = 0.2f;
        private const float SinkDepth = 16f;
        // 덩이 하나가 떠올라 맞물리는 시간과, 다음 덩이까지의 사이. 모두 붙는 데 걸리는 시간은 덩이 수와 상관없이 비슷하다
        private const float RiseTime = 1.5f, SpreadTime = 1f;
        private const float SinkTime = 1.3f, SinkSpread = 0.8f;
        // 바깥 덩이가 떨어져 있던 거리와, 맞물리며 눌렸다 돌아오는 깊이
        private const float Drift = 13f, Dip = 0.3f, DipTime = 0.4f;
        // 땅 위의 것들이 솟는 시간과, 받침에서 먼 것까지 다 솟기 시작하는 데 걸리는 시간. 높은 것은 바닥이 깔린 다음에 솟는다
        private const float GrowTime = 0.6f, GrowSpread = 0.9f, TallDelay = 0.35f, LowHeight = 0.6f;
        private const float DropTime = 0.4f, DropSpread = 0.35f;
        // 제 키보다 이만큼 더 깊은 데서 솟는다. 너무 큰 것은 다 묻지 않는다
        private const float BuryMargin = 0.25f, MostBury = 5f;
        // 이만큼 솟을 때마다 돌 맞물리는 소리를 내고, 키 큰 것 둘레에는 흙먼지가 인다
        private const int GrowSoundStep = 7, GrowDust = 5;
        private const float GrowVolume = 0.55f;
        // 이보다 낮은 땅에 놓인 구슬은 물이 다시 차기 전에 옮긴다
        private const float WetHeight = 2f;

        private static readonly List<MergeSite> Sites = new List<MergeSite>();

        // 차례는 OrbTheme과 같다
        private static readonly Sound[] MoodSounds = { Sound.MoodPlain, Sound.MoodDesert, Sound.MoodRiver, Sound.MoodIce, Sound.MoodVolcano };

        [SerializeField] private Island island;
        [SerializeField] private Transform seat;
        [Tooltip("구슬 순서대로, 꽂으면 솟는 땅. 아직 없는 구슬은 비워 둔다")]
        [SerializeField] private Transform[] worlds;
        [Tooltip("섬에 부서져 있다가 온전해지는 퍼즐들. 같은 구슬의 것은 한꺼번에 맞물린다")]
        [SerializeField] private MergePuzzle[] puzzles;
        [SerializeField] private OrbMood mood;
        [Tooltip("잘린 자리로 떨어지지 않게 두른 투명 벽")]
        [SerializeField] private Collider holeWall;
        [Tooltip("구슬을 꽂기 전의 섬 땅. 그 위에 있는지 가린다")]
        [SerializeField] private Collider terrain;
        [SerializeField] private IslandEffect[] effects;
        [Tooltip("섬 전체를 비추는 화면")]
        [SerializeField] private Cutscene scene;
        [Tooltip("덩이 차례대로, 물이 튀는 자리")]
        [SerializeField] private ParticleSystem[] splashes;
        [Tooltip("덩이 차례대로, 떨어져 나가는 쪽. 섬 안의 구멍은 0이라 곧게 솟는다")]
        [SerializeField] private Vector3[] ways;
        [Tooltip("땅에서 물건이 솟을 때 이는 흙먼지")]
        [SerializeField] private ParticleSystem dust;
        [Tooltip("땅이 가라앉을 때 그 위의 구슬을 옮겨 놓는 자리")]
        [SerializeField] private Transform refuge;

        private Transform risen;
        private bool isReserved;

        /// <summary>꽂힌 구슬이 바뀌었을 때</summary>
        public event Action Changed;
        public bool IsBusy { get; private set; }
        /// <summary>지금 합쳐져 있는 구슬. 비었으면 null</summary>
        public OrbTheme? Current { get; private set; }
        public Vector3 SeatPoint => seat.position;

        private void Awake()
        {
            foreach (Transform world in worlds)
                if (world != null) world.gameObject.SetActive(false);
        }

        private void OnEnable() => Sites.Add(this);
        private void OnDisable() => Sites.Remove(this);

        /// <summary>from에서 way를 보고 섰을 때 구슬을 꽂을 수 있는 빈 받침.</summary>
        public static MergeSite FindEmpty(Vector3 from, Vector3 way)
        {
            foreach (MergeSite site in Sites)
            {
                Vector3 offset = site.seat.position - from;
                offset.y = 0f;
                if (!site.isReserved && !site.IsBusy && offset.magnitude < SeatReach && Vector3.Dot(offset.normalized, way) > SeatFacing) return site;
            }

            return null;
        }

        public void Reserve() => isReserved = true;

        public void Insert(WorldOrb orb) => StartCoroutine(Run(Merge(orb.Theme)));

        /// <summary>저장해 둔 대로 구슬이 이미 꽂혀 있다. 땅은 바로 솟아 있고 풀과 조각만 조용히 따라온다.</summary>
        public void Restore(OrbTheme theme)
        {
            isReserved = true;
            StartCoroutine(Run(Revive(theme)));
        }

        private IEnumerator Revive(OrbTheme theme)
        {
            foreach (MergePuzzle puzzle in Residents(theme)) puzzle.Withdraw();
            risen = worlds[(int)theme];
            if (risen != null) risen.gameObject.SetActive(true);
            holeWall.enabled = false;
            yield return ChangeAll(theme, null, PuzzlesOf(theme));
            foreach (MergePuzzle puzzle in PuzzlesOf(theme)) puzzle.Merge();
            Current = theme;
            Changed?.Invoke();
        }

        public void Remove()
        {
            isReserved = false;
            StartCoroutine(Run(Part()));
        }

        private IEnumerator Run(IEnumerator action)
        {
            IsBusy = true;
            yield return action;
            IsBusy = false;
        }

        // 섬이 바뀌는 장면은 설정에서 고른 배속으로 흐른다. 거북이는 그동안 멈춰 있다
        private static IEnumerator Hurry(IEnumerator show)
        {
            Pace.IsHurried = true;
            yield return show;
            Pace.IsHurried = false;
        }

        // 구슬 속 땅이 솟는 동안 섬 전체도 함께 바뀐다
        private IEnumerator Merge(OrbTheme theme)
        {
            foreach (MergePuzzle puzzle in Residents(theme)) puzzle.Withdraw();
            SoundPlayer.Play(Sound.IsleRise, seat.position);
            SoundPlayer.Play(MoodSounds[(int)theme], seat.position);
            yield return Hurry(scene.Play(ChangeAll(theme, Rise((int)theme), PuzzlesOf(theme))));
            foreach (MergePuzzle puzzle in PuzzlesOf(theme)) puzzle.Merge();
            Current = theme;
            Changed?.Invoke();
        }

        // ---------------------------------------------------------------- 크레딧

        /// <summary>이 섬에서 판을 가장 많이 푼 구슬. 푼 수가 같거나 하나도 없으면 preferred를 고른다.</summary>
        public OrbTheme FavoriteOf(OrbTheme preferred)
        {
            if (Current != null) return Current.Value;
            return puzzles.Where(puzzle => puzzle.IsSolved).GroupBy(puzzle => puzzle.Theme).OrderByDescending(group => group.Count()).ThenBy(group => group.Key == preferred ? 0 : 1)
                .Select(group => group.Key).DefaultIfEmpty(preferred).First();
        }

        /// <summary>그 구슬의 판 가운데 푼 것의 한가운데. 푼 것이 없으면 아무 판이나 고른다.</summary>
        public Vector3 ShowpieceOf(OrbTheme theme)
        {
            MergePuzzle piece = PuzzlesOf(theme).OrderBy(puzzle => puzzle.IsSolved ? 0 : 1).First();
            // 멈춰 있는 먼지와 물보라는 엉뚱한 자리에 있다고 나오므로 눈에 보이는 부품만 잰다
            Renderer[] looks = piece.GetComponentsInChildren<MeshRenderer>();
            if (looks.Length == 0) return piece.transform.position;
            Bounds bounds = looks[0].bounds;
            foreach (Renderer look in looks) bounds.Encapsulate(look.bounds);
            return bounds.center;
        }

        /// <summary>구슬 없이, 화면도 옮기지 않고 땅만 솟게 한다.</summary>
        public void Perform(OrbTheme theme)
        {
            if (Current == theme) return;
            isReserved = true;
            StartCoroutine(Run(Stage(theme)));
        }

        private IEnumerator Stage(OrbTheme theme)
        {
            foreach (MergePuzzle puzzle in Residents(theme)) puzzle.Withdraw();
            SoundPlayer.Play(Sound.IsleRise, seat.position);
            yield return ChangeAll(theme, Rise((int)theme), PuzzlesOf(theme));
            Current = theme;
            Changed?.Invoke();
        }

        private IEnumerator Part()
        {
            OrbTheme? old = Current;
            Current = null;
            Changed?.Invoke();
            RescueOrbs();
            foreach (MergePuzzle puzzle in PuzzlesOf(old)) puzzle.Part();
            foreach (MergePuzzle puzzle in Residents(old)) puzzle.Emerge();
            yield return Hurry(scene.Play(ChangeAll(null, Sink(), PuzzlesOf(null))));
        }

        private IEnumerable<MergePuzzle> PuzzlesOf(OrbTheme? theme) => puzzles.Where(puzzle => puzzle.Theme == theme);

        // 그 구슬의 판이 나올 때 자리를 비켜야 하는, 섬에 늘 있는 판들
        private IEnumerable<MergePuzzle> Residents(OrbTheme? theme) => puzzles.Where(puzzle => puzzle.IsResident && puzzle.Theme != theme);

        private IEnumerator ChangeAll(OrbTheme? next, IEnumerator world, IEnumerable<MergePuzzle> joining)
        {
            mood.Spread(island.transform, seat.position, next);
            List<Coroutine> changes = effects.Where(effect => effect.WillChange(next)).Select(effect => StartCoroutine(effect.Change(next))).ToList();
            changes.AddRange(joining.Select(puzzle => StartCoroutine(puzzle.Join())));
            yield return world;
            foreach (Coroutine change in changes) yield return change;
        }

        private IEnumerator Rise(int index)
        {
            Transform world = worlds[index];
            if (world == null) yield break;
            risen = world;
            // 부품들이 제자리를 기억한 다음에 덩이를 떼어 놓는다
            world.gameObject.SetActive(true);
            List<Thing> things = FindThings(world);
            foreach (Thing thing in things) thing.Show(false);
            int[] order = Nearest();
            float gap = SpreadTime / order.Length;
            Sequence joining = DOTween.Sequence().SetLink(gameObject);
            for (int i = 0; i < order.Length; i++)
            {
                Transform piece = world.GetChild(order[i]);
                ParticleSystem splash = splashes[order[i]];
                Vector3 away = ways[order[i]] * Drift;
                float start = i * gap;
                piece.localPosition = away + Vector3.down * SinkDepth;
                joining.InsertCallback(start, () => Splash(splash));
                joining.InsertCallback(start + RiseTime, () => SoundPlayer.Play(Sound.LandJoin, splash.transform.position));
                joining.Insert(start, piece.DOLocalMoveY(0f, RiseTime * 0.7f).SetEase(Ease.OutCubic));
                joining.Insert(start, piece.DOLocalMoveX(0f, RiseTime).SetEase(Ease.InCubic));
                joining.Insert(start, piece.DOLocalMoveZ(0f, RiseTime).SetEase(Ease.InCubic));
                joining.Insert(start + RiseTime, piece.DOPunchPosition(Vector3.down * Dip, DipTime, 3, 0.4f));
            }

            yield return joining.WaitForCompletion();
            holeWall.enabled = false;
            yield return Grow(things);
        }

        // ---------------------------------------------------------------- 땅 위의 것들

        /// <summary>구슬 속 땅에 놓인 것 하나. 땅과 따로 솟고 가라앉는다.</summary>
        private class Thing
        {
            private readonly Transform part;
            private readonly Renderer[] looks;
            private readonly Vector3 place;

            /// <summary>땅속에 다 숨으려면 내려가야 하는 깊이</summary>
            public readonly float Depth;
            public readonly bool IsTall;
            public Vector3 Foot => part.position;

            public Thing(Transform part, Renderer[] looks)
            {
                (this.part, this.looks, place) = (part, looks, part.localPosition);
                float height = looks.OfType<MeshRenderer>().Select(look => look.bounds.size.y).DefaultIfEmpty(0f).Max();
                Depth = Mathf.Min(height + BuryMargin, MostBury);
                IsTall = height > LowHeight;
            }

            // 물건을 끄면 그 안의 장치가 멈추므로 그리는 것만 끈다
            public void Show(bool isShown)
            {
                foreach (Renderer look in looks) look.forceRenderingOff = !isShown;
            }

            public Tween Rise()
            {
                part.localPosition = place + Vector3.down * Depth;
                return part.DOLocalMove(place, GrowTime).SetEase(Ease.OutBack, 1.1f);
            }

            public Tween Bury() => part.DOLocalMove(place + Vector3.down * Depth, DropTime).SetEase(Ease.InCubic);

            public void Restore()
            {
                part.localPosition = place;
                Show(true);
            }
        }

        // 땅과 투명 벽을 뺀 모든 것. 받침에서 가까운 것부터 센다
        private List<Thing> FindThings(Transform world)
        {
            var things = new List<Thing>();
            foreach (Transform piece in world)
                foreach (Transform part in piece)
                {
                    if (part.TryGetComponent(out IsleGround _)) continue;
                    Renderer[] looks = part.GetComponentsInChildren<Renderer>(true);
                    if (looks.Length > 0) things.Add(new Thing(part, looks));
                }

            return things.OrderBy(thing => (thing.Foot - seat.position).sqrMagnitude).ToList();
        }

        private IEnumerator Grow(List<Thing> things)
        {
            Sequence growing = DOTween.Sequence().SetLink(gameObject);
            for (int i = 0; i < things.Count; i++)
            {
                Thing thing = things[i];
                bool isHeard = i % GrowSoundStep == 0;
                growing.InsertCallback(GrowSpread * i / things.Count + (thing.IsTall ? TallDelay : 0f), () =>
                {
                    thing.Rise().SetLink(gameObject);
                    thing.Show(true);
                    if (isHeard) SoundPlayer.Play(Sound.ShardJoin, thing.Foot, GrowVolume);
                    if (!thing.IsTall) return;
                    dust.transform.position = thing.Foot + Vector3.up * thing.Depth;
                    dust.Emit(GrowDust);
                });
            }

            yield return growing.WaitForCompletion();
            yield return new WaitForSeconds(GrowTime);
        }

        // 먼 것부터 땅속으로 들어간다
        private IEnumerator Bury(List<Thing> things)
        {
            Sequence burying = DOTween.Sequence().SetLink(gameObject);
            for (int i = 0; i < things.Count; i++)
            {
                Thing thing = things[things.Count - 1 - i];
                float start = DropSpread * i / things.Count;
                burying.Insert(start, thing.Bury());
                burying.InsertCallback(start + DropTime, () => thing.Show(false));
            }

            yield return burying.WaitForCompletion();
        }

        private IEnumerator Sink()
        {
            if (risen == null) yield break;
            holeWall.enabled = true;
            SoundPlayer.Play(Sound.IsleSink, seat.position);
            List<Thing> things = FindThings(risen);
            yield return Bury(things);
            int[] order = Nearest();
            float gap = SinkSpread / order.Length;
            Sequence parting = DOTween.Sequence().SetLink(gameObject);
            for (int i = 0; i < order.Length; i++)
            {
                int index = order[order.Length - 1 - i];
                Vector3 away = ways[index] * Drift + Vector3.down * SinkDepth;
                parting.Insert(i * gap, risen.GetChild(index).DOLocalMove(away, SinkTime).SetEase(Ease.InCubic));
                parting.InsertCallback(i * gap + SinkTime * 0.6f, () => Splash(splashes[index]));
            }

            yield return parting.WaitForCompletion();
            // 꺼지며 처음 자리를 되찾는 부품들이 제 높이로 가게 한다
            foreach (Transform piece in risen) piece.localPosition = Vector3.zero;
            foreach (Thing thing in things) thing.Restore();
            risen.gameObject.SetActive(false);
            risen = null;
        }

        private static void Splash(ParticleSystem splash)
        {
            splash.Play();
            SoundPlayer.Play(Sound.LandSplash, splash.transform.position);
        }

        // 받침에서 가까운 덩이부터 센 차례
        private int[] Nearest() =>
            Enumerable.Range(0, splashes.Length).OrderBy(i => (splashes[i].transform.position - seat.position).sqrMagnitude).ToArray();

        private void RescueOrbs()
        {
            foreach (WorldOrb orb in WorldOrb.All)
            {
                if (!orb.IsLoose || !island.Contains(orb.transform.position)) continue;
                bool isOnWorld = !MergePuzzle.IsOnIsle(terrain, orb.transform.position), isLow = orb.transform.position.y < WetHeight;
                if (isOnWorld || isLow) orb.HopTo(refuge.position);
            }
        }
    }
}
