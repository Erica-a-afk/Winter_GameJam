using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 섬의 잘린 자리와 그 옆의 받침. 구슬을 꽂으면 구슬 속 땅이 솟아 섬과 하나가 되고, 빼면 다시 가라앉는다.
    /// 푼 결과는 섬 쪽에 남으므로 여기서는 합쳐진 땅과 섬의 변화만 다룬다.
    /// </summary>
    public class MergeSite : MonoBehaviour
    {
        private const float SeatReach = 2.7f;
        private const float SeatFacing = 0.35f;
        private const float SinkDepth = 9f;
        private const float RiseTime = 2.6f;
        private const float SinkTime = 1.9f;
        private const float RefugeGap = 1.3f;
        // 이보다 낮은 땅에 놓인 구슬은 물이 다시 차기 전에 옮긴다
        private const float WetHeight = 2f;

        private static readonly List<MergeSite> Sites = new List<MergeSite>();

        [SerializeField] private Island island;
        [SerializeField] private Transform seat;
        [Tooltip("구슬 순서대로, 꽂으면 솟는 땅. 아직 없는 구슬은 비워 둔다")]
        [SerializeField] private Transform[] worlds;
        [Tooltip("구슬 순서대로, 섬에 부서져 있다가 온전해지는 퍼즐")]
        [SerializeField] private MergePuzzle[] puzzles;
        [SerializeField] private OrbMood mood;
        [Tooltip("잘린 자리로 떨어지지 않게 두른 투명 벽")]
        [SerializeField] private Collider holeWall;
        [SerializeField] private float holeRadius;
        [SerializeField] private IslandEffect[] effects;
        [Tooltip("섬 전체를 비추는 화면")]
        [SerializeField] private Cutscene scene;
        [SerializeField] private ParticleSystem splash;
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
            MergePuzzle puzzle = puzzles[(int)theme];
            yield return scene.Play(ChangeAll(theme, Rise((int)theme), puzzle));
            if (puzzle != null) puzzle.Merge();
            Current = theme;
            Changed?.Invoke();
        }

        private IEnumerator Part()
        {
            OrbTheme? old = Current;
            Current = null;
            Changed?.Invoke();
            RescueOrbs();
            if (old != null && puzzles[(int)old.Value] != null) puzzles[(int)old.Value].Part();
            yield return scene.Play(ChangeAll(null, Sink(), null));
        }

        private IEnumerator ChangeAll(OrbTheme? next, IEnumerator world, MergePuzzle puzzle)
        {
            mood.Spread(island.transform, seat.position, next);
            List<Coroutine> changes = effects.Where(effect => effect.WillChange(next)).Select(effect => StartCoroutine(effect.Change(next))).ToList();
            if (puzzle != null) changes.Add(StartCoroutine(puzzle.Join()));
            yield return world;
            foreach (Coroutine change in changes) yield return change;
        }

        private IEnumerator Rise(int index)
        {
            Transform world = worlds[index];
            if (world == null) yield break;
            risen = world;
            world.localPosition = Vector3.down * SinkDepth;
            world.gameObject.SetActive(true);
            splash.Play();
            yield return world.DOLocalMoveY(0f, RiseTime).SetEase(Ease.OutCubic).SetLink(gameObject).WaitForCompletion();
            holeWall.enabled = false;
        }

        private IEnumerator Sink()
        {
            if (risen == null) yield break;
            holeWall.enabled = true;
            yield return risen.DOLocalMoveY(-SinkDepth, SinkTime).SetEase(Ease.InCubic).SetLink(gameObject).OnUpdate(() => { if (!splash.isPlaying && risen.localPosition.y < -SinkDepth * 0.3f) splash.Play(); }).WaitForCompletion();
            // 꺼지며 처음 자리를 되찾는 부품들이 제 높이로 가게 한다
            risen.localPosition = Vector3.zero;
            risen.gameObject.SetActive(false);
            risen = null;
        }

        private void RescueOrbs()
        {
            int count = 0;
            foreach (WorldOrb orb in WorldOrb.All)
            {
                if (!orb.IsLoose || !island.Contains(orb.transform.position)) continue;
                Vector3 offset = orb.transform.position - transform.position;
                bool isOnWorld = new Vector2(offset.x, offset.z).magnitude < holeRadius, isLow = orb.transform.position.y < WetHeight;
                if (isOnWorld || isLow) orb.HopTo(refuge.position + refuge.right * (count++ * RefugeGap));
            }
        }
    }
}
