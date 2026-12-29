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
        private const float JoinDelay = 3.9f;
        private const float JoinTime = 0.9f;
        private const float JoinSpread = 0.8f;
        private const float JoinHop = 0.7f;
        private const float BreakTime = 0.7f;
        // 땅을 찾는 광선의 높이와, 땅 위에 놓였다고 보는 높이 차이
        private const float SkyHeight = 30f, GroundDrop = 1.5f;

        [Tooltip("이 판이 온전해지는 구슬")]
        [SerializeField] private OrbTheme theme;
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

        public OrbTheme Theme => theme;
        public bool IsMerged { get; private set; }
        public bool IsSolved { get; private set; }

        /// <summary>자리를 옮겨 다니는 부품. 없으면 빈 배열</summary>
        protected abstract Transform[] Pieces { get; }

        /// <summary>흩어진 조각들이 제자리로 날아가 맞물린다.</summary>
        public IEnumerator Join()
        {
            Remember();
            for (int i = 0; i < shards.Length; i++)
            {
                float delay = JoinDelay + JoinSpread * i / shards.Length;
                shards[i].DOKill();
                shards[i].DOLocalJump(wholePlaces[i], JoinHop, 1, JoinTime).SetDelay(delay).SetEase(Ease.InOutSine).SetLink(gameObject);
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
            foreach (Transform piece in Pieces)
            {
                if (piece == null) continue;
                piece.SetParent(IsOnIsle(terrain, piece.position) ? transform : world, true);
            }

            Remember();
            for (int i = 0; i < shards.Length; i++)
            {
                shards[i].DOKill();
                shards[i].DOLocalMove(brokenPlaces[i], BreakTime).SetEase(Ease.InOutSine).SetLink(gameObject);
                shards[i].DOLocalRotateQuaternion(brokenTurns[i], BreakTime).SetEase(Ease.InOutSine).SetLink(gameObject);
            }
        }

        private void Remember()
        {
            if (brokenPlaces != null) return;
            brokenPlaces = new Vector3[shards.Length];
            brokenTurns = new Quaternion[shards.Length];
            for (int i = 0; i < shards.Length; i++) (brokenPlaces[i], brokenTurns[i]) = (shards[i].localPosition, shards[i].localRotation);
        }

        /// <summary>그 자리 밑에 구슬을 빼도 남는 섬 땅이 있는지.</summary>
        public static bool IsOnIsle(Collider terrain, Vector3 at) =>
            terrain.Raycast(new Ray(at + Vector3.up * SkyHeight, Vector3.down), out RaycastHit hit, SkyHeight * 2f) && hit.point.y > at.y - GroundDrop;

        protected virtual void OnMerged() { }
        protected virtual void OnParted() { }

        protected void Solve()
        {
            if (IsSolved) return;
            IsSolved = true;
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
