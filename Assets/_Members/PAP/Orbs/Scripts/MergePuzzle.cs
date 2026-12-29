using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 섬에 부서진 채 남아 있다가 구슬을 꽂아야 온전해지는 퍼즐. 판의 바깥 반쪽은 섬에 흩어져 있고, 나머지는 구슬 속 땅에 딸려 솟는다.
    /// 구슬이 없는 동안에는 손대도 움직이지 않는다. 풀고 나면 결과가 섬에 남는다.
    /// </summary>
    public abstract class MergePuzzle : MonoBehaviour
    {
        // 섬 둘레의 조각이 거의 다 붙었을 때 판의 조각들도 맞물린다
        private const float JoinDelay = 2.4f;
        private const float JoinTime = 0.9f;
        private const float JoinSpread = 0.8f;
        private const float JoinHop = 0.7f;
        private const float BreakTime = 0.7f;
        // 제 차례가 아닌 판이 땅속에 숨는 깊이와 오르내리는 시간
        private const float HideDepth = 4f, HideTime = 1.1f;
        // 땅을 찾는 광선의 높이와, 땅 위에 놓였다고 보는 높이 차이
        private const float SkyHeight = 30f, GroundDrop = 1.5f;

        [Tooltip("이 판이 온전해지는 구슬")]
        [SerializeField] private OrbTheme theme;
        [Tooltip("구슬이 없을 때 이음매에 부서진 채 보이는, 그 섬 장치만의 판인지. 나머지 판은 제 구슬이 꽂힐 때만 나온다")]
        [SerializeField] private bool isResident;
        [Tooltip("구슬 속 땅. 잘린 자리 위에 있는 부품은 이것과 함께 솟고 가라앉는다")]
        [SerializeField] private Transform world;
        [Tooltip("섬에 흩어져 있는 부서진 조각. 부서진 자세로 저장되어 있다")]
        [SerializeField] private Transform[] shards;
        [Tooltip("조각마다 맞물렸을 때의 자세")]
        [SerializeField, HideInInspector] private Vector3[] wholePlaces;
        [SerializeField, HideInInspector] private Quaternion[] wholeTurns;
        [Tooltip("풀었을 때 섬에서 차례로 일어나는 일")]
        [SerializeField] private YardResult[] results;
        [Tooltip("구슬을 꽂기 전의 섬 땅. 부품이 섬에 놓였는지 가린다")]
        [SerializeField] private Collider terrain;

        private Vector3[] brokenPlaces;
        private Quaternion[] brokenTurns;
        private float home;
        private bool isShown;

        public OrbTheme Theme => theme;
        public bool IsMerged { get; private set; }
        public bool IsSolved { get; private set; }
        /// <summary>움직이는 부품이 없어 지금 모습을 적어도 되는지</summary>
        public virtual bool IsStill => true;

        /// <summary>자리를 옮겨 다니는 부품. 없으면 빈 배열</summary>
        protected abstract Transform[] Pieces { get; }

        public bool IsResident => isResident;

        // 다른 스크립트가 켜지기 전에 부서진 자세와 높이를 적어 둔다
        private void OnEnable() => Remember();

        /// <summary>판의 섬 쪽 반을 켜거나 끈다.</summary>
        public void Show(bool isShown)
        {
            this.isShown = isShown;
            foreach (Transform child in transform) child.gameObject.SetActive(isShown);
        }

        /// <summary>다른 구슬의 판에 자리를 내주고 땅속으로 내려간다.</summary>
        public void Withdraw()
        {
            Remember();
            transform.DOKill();
            transform.DOLocalMoveY(home - HideDepth, HideTime).SetEase(Ease.InSine).SetLink(gameObject).OnComplete(() => Show(false));
        }

        /// <summary>땅속에서 다시 올라온다.</summary>
        public void Emerge()
        {
            Remember();
            transform.DOKill();
            Vector3 at = transform.localPosition;
            transform.localPosition = new Vector3(at.x, home - HideDepth, at.z);
            Show(true);
            transform.DOLocalMoveY(home, HideTime).SetEase(Ease.OutSine).SetLink(gameObject);
        }

        /// <summary>흩어진 조각들이 제자리로 날아가 맞물린다.</summary>
        public IEnumerator Join()
        {
            Remember();
            if (!isResident) DOVirtual.DelayedCall(JoinDelay - HideTime, Emerge).SetLink(gameObject);
            for (int i = 0; i < shards.Length; i++)
            {
                float delay = JoinDelay + JoinSpread * i / shards.Length;
                Transform shard = shards[i];
                shards[i].DOKill();
                shards[i].DOLocalJump(wholePlaces[i], JoinHop, 1, JoinTime).SetDelay(delay).SetEase(Ease.InOutSine).SetLink(gameObject)
                    .OnComplete(() => SoundPlayer.Play(Sound.ShardJoin, shard.position));
                shards[i].DOLocalRotateQuaternion(wholeTurns[i], JoinTime).SetDelay(delay).SetEase(Ease.InOutSine).SetLink(gameObject);
            }

            yield return new WaitForSeconds(JoinDelay + JoinSpread + JoinTime);
        }

        /// <summary>구슬 속 땅이 다 솟고 조각이 모두 맞물렸다.</summary>
        public void Merge()
        {
            IsMerged = true;
            OnMerged();
        }

        /// <summary>구슬을 뺐다. 다 풀지 못한 퍼즐은 처음으로 돌아가고 조각은 다시 흩어진다.</summary>
        public void Part()
        {
            IsMerged = false;
            StopAllCoroutines();
            OnParted();
            TakeHome();
            Remember();
            for (int i = 0; i < shards.Length; i++)
            {
                shards[i].DOKill();
                shards[i].DOLocalMove(brokenPlaces[i], BreakTime).SetEase(Ease.InOutSine).SetLink(gameObject);
                shards[i].DOLocalRotateQuaternion(brokenTurns[i], BreakTime).SetEase(Ease.InOutSine).SetLink(gameObject);
            }

            if (!isResident) Withdraw();
        }

        // 섬 땅 위의 부품은 섬에, 구슬 속 땅 위의 부품은 그 땅에 딸린다
        private void TakeHome()
        {
            foreach (Transform piece in Pieces)
            {
                if (piece == null) continue;
                bool isOnIsle = IsOnIsle(terrain, piece.position);
                piece.SetParent(isOnIsle ? transform : world, true);
                // 숨은 판으로 옮긴 돌은 함께 숨고, 구슬 속 땅으로 옮긴 돌은 그 땅이 나올 때 보인다
                piece.gameObject.SetActive(!isOnIsle || isShown);
            }
        }

        private void Remember()
        {
            if (brokenPlaces != null) return;
            home = transform.localPosition.y;
            // 제 구슬이 있어야 나오는 판은 숨은 채로 저장되어 있다
            isShown = isResident;
            brokenPlaces = new Vector3[shards.Length];
            brokenTurns = new Quaternion[shards.Length];
            for (int i = 0; i < shards.Length; i++) (brokenPlaces[i], brokenTurns[i]) = (shards[i].localPosition, shards[i].localRotation);
        }

        /// <summary>그 자리 밑에 구슬을 빼도 남는 섬 땅이 있는지.</summary>
        public static bool IsOnIsle(Collider terrain, Vector3 at) =>
            terrain.Raycast(new Ray(at + Vector3.up * SkyHeight, Vector3.down), out RaycastHit hit, SkyHeight * 2f) && hit.point.y > at.y - GroundDrop;

        /// <summary>저장할, 부품이 놓인 모습.</summary>
        public virtual int[] Note() => System.Array.Empty<int>();

        /// <summary>저장한 모습대로 부품을 놓는다. 이때 판은 아직 제 높이에 있다.</summary>
        protected virtual void Recall(int[] note) { }

        /// <summary>저장해 둔 진행으로 되돌린다. 풀었던 판이면 그 결과도 연출 없이 바로 일어나 있다.</summary>
        public void Restore(bool isSolved, int[] note)
        {
            Remember();
            IsSolved = isSolved;
            // 판이 바뀐 뒤의 옛 저장이면 놓인 모습은 버리고 풀었다는 것만 지킨다
            if (note != null && note.Length == Note().Length) Recall(note);
            TakeHome();
            if (!isSolved) return;
            foreach (YardResult result in results) result.Restore();
        }

        protected virtual void OnMerged() { }
        protected virtual void OnParted() { }

        protected void Solve()
        {
            if (IsSolved) return;
            IsSolved = true;
            SoundPlayer.Play(Sound.Solve, transform.position);
            // 구슬을 빼도 끊기지 않도록 결과 쪽에서 돌린다
            if (results.Length > 0) results[0].StartCoroutine(YardResult.PlayAll(results));
        }

        /// <summary>그 상자 안에 들어온 거북이. 없으면 null</summary>
        protected static Turtle FindTurtle(BoxCollider box)
        {
            foreach (Collider touch in Physics.OverlapBox(box.transform.TransformPoint(box.center), box.size * 0.5f, box.transform.rotation))
                if (touch.TryGetComponent(out Turtle turtle)) return turtle;
            return null;
        }
    }
}
