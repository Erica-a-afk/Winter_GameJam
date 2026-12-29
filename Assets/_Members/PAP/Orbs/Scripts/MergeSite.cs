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
    /// 푼 결과는 섬 쪽에 남으므로 여기서는 합쳐진 땅과 섬의 변화만 다룬다.
    /// </summary>
    public class MergeSite : MonoBehaviour
    {
        private const float SeatReach = 2.9f;
        private const float SeatFacing = 0.2f;
        private const float SinkDepth = 16f;
        // 덩이 하나가 떠올라 맞물리는 시간과, 다음 덩이까지의 사이. 모두 붙는 데 걸리는 시간은 덩이 수와 상관없이 비슷하다
        private const float RiseTime = 1.7f, SpreadTime = 1.3f;
        private const float SinkTime = 1.3f, SinkSpread = 0.8f;
        // 바깥 덩이가 떨어져 있던 거리와, 맞물리며 눌렸다 돌아오는 깊이
        private const float Drift = 13f, Dip = 0.3f, DipTime = 0.4f;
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

        // 구슬 속 땅이 솟는 동안 섬 전체도 함께 바뀐다
        private IEnumerator Merge(OrbTheme theme)
        {
            foreach (MergePuzzle puzzle in Residents(theme)) puzzle.Withdraw();
            SoundPlayer.Play(Sound.IsleRise, seat.position);
            SoundPlayer.Play(MoodSounds[(int)theme], seat.position);
            yield return scene.Play(ChangeAll(theme, Rise((int)theme), PuzzlesOf(theme)));
            foreach (MergePuzzle puzzle in PuzzlesOf(theme)) puzzle.Merge();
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
            yield return scene.Play(ChangeAll(null, Sink(), PuzzlesOf(null)));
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
        }

        private IEnumerator Sink()
        {
            if (risen == null) yield break;
            holeWall.enabled = true;
            SoundPlayer.Play(Sound.IsleSink, seat.position);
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
