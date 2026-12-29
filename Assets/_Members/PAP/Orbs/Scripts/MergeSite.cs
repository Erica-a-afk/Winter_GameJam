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
        [Tooltip("잘린 자리로 떨어지지 않게 두른 투명 벽")]
        [SerializeField] private Collider holeWall;
        [SerializeField] private float holeRadius;
        [SerializeField] private IslandEffect[] effects;
        [SerializeField] private Cutscene scene;
        [SerializeField] private ParticleSystem splash;
        [Tooltip("땅이 가라앉을 때 그 위의 구슬을 옮겨 놓는 자리")]
        [SerializeField] private Transform refuge;

        private Transform risen;
        private bool isReserved;

        public bool IsBusy { get; private set; }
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

        private IEnumerator Merge(OrbTheme theme)
        {
            yield return scene.Play(Rise(worlds[(int)theme]));
            foreach (IslandEffect effect in effects.Where(effect => effect.WillChange(theme)))
                yield return effect.Scene != null ? effect.Scene.Play(effect.Change(theme)) : effect.Change(theme);
        }

        // 뺄 때는 이미 본 변화를 되돌리는 것이라 따로 비추지 않고 한꺼번에 한다
        private IEnumerator Part()
        {
            RescueOrbs();
            List<Coroutine> changes = effects.Where(effect => effect.WillChange(null)).Select(effect => StartCoroutine(effect.Change(null))).ToList();
            yield return scene.Play(Sink());
            foreach (Coroutine change in changes) yield return change;
        }

        private IEnumerator Rise(Transform world)
        {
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
