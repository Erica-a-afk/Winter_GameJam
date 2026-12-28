using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 도르래 한쪽에는 문, 다른 쪽에는 빈 물통이 매달려 있다. 물통이 무거워지면 내려가면서 문을 끌어 올린다.
    /// 구멍 난 물통에 물을 부으면 새어 나가 문이 도로 닫힌다. 새지 않는 얼음을 넣어야 열린 채로 남는다.
    /// </summary>
    public class BucketGate : MonoBehaviour, IPourTarget
    {
        private const float DoorLift = 1.7f;
        private const float BucketDrop = 1.25f;
        private const float OpenTime = 1.5f;
        private const float FillPause = 0.35f;

        // 새는 물통은 문을 거북이가 지나갈 수 없을 만큼만 잠깐 들었다 놓는다
        private const float LeakLift = 0.32f;
        private const float LeakOpenTime = 0.8f;
        private const float LeakTime = 2.2f;
        private const float LeakDepth = 0.5f;
        private const float SlamTime = 0.4f;

        [SerializeField] private Transform door;
        [SerializeField] private Transform bucket;
        [Tooltip("도르래에서 문과 물통까지 늘어지는 밧줄. 도르래가 원점이고 아래로 길이 1짜리다")]
        [SerializeField] private Transform doorRope;
        [SerializeField] private Transform bucketRope;
        [Tooltip("밧줄이 문과 물통에 묶인 자리")]
        [SerializeField] private Transform doorTie;
        [SerializeField] private Transform bucketTie;
        [SerializeField] private Transform water;
        [SerializeField] private GameObject ice;
        [Tooltip("구멍에서 새는 물줄기와 바닥의 웅덩이. 멀쩡한 물통은 비워 둔다")]
        [SerializeField] private GameObject leaks;
        [Tooltip("문 뒤의 구역")]
        [SerializeField] private WalkZone zone;
        [SerializeField] private ParticleSystem splash;
        [SerializeField] private ParticleSystem dust;
        [SerializeField] private Cutscene cutscene;

        private Vector3 doorClosed;
        private Vector3 bucketEmpty;
        private float waterLevel;
        private bool isBusy;

        private void Awake() => (doorClosed, bucketEmpty, waterLevel) = (door.localPosition, bucket.localPosition, water.localPosition.y);

        public bool Accepts(JarContent content) => !isBusy && (content == JarContent.Water || content == JarContent.Ice);

        public void Pour(JarContent content)
        {
            isBusy = true;
            bool isIce = content == JarContent.Ice;
            splash.Play();
            water.gameObject.SetActive(!isIce);
            ice.SetActive(isIce);
            StartCoroutine(cutscene.Play(leaks != null && !isIce ? LiftAndLeak() : Open()));
        }

        private void LateUpdate()
        {
            Stretch(doorRope, doorTie);
            Stretch(bucketRope, bucketTie);
        }

        private static void Stretch(Transform rope, Transform tie) => rope.localScale = new Vector3(1f, rope.position.y - tie.position.y, 1f);

        private IEnumerator Open()
        {
            yield return new WaitForSeconds(FillPause);
            zone.SetOpen(true);
            yield return Move(1f, OpenTime, Ease.InOutSine);
            dust.Play();
        }

        private IEnumerator LiftAndLeak()
        {
            yield return new WaitForSeconds(FillPause);
            leaks.SetActive(true);
            water.DOLocalMoveY(waterLevel - LeakDepth, LeakOpenTime + LeakTime).SetEase(Ease.Linear).SetLink(gameObject);
            yield return Move(LeakLift, LeakOpenTime, Ease.OutSine);
            yield return new WaitForSeconds(LeakTime);

            leaks.SetActive(false);
            water.gameObject.SetActive(false);
            water.localPosition = new Vector3(0f, waterLevel, 0f);
            yield return Move(0f, SlamTime, Ease.InQuad);
            dust.Play();
            isBusy = false;
        }

        // 문이 오르는 만큼 물통이 내려간다
        private YieldInstruction Move(float amount, float time, Ease ease) => DOTween.Sequence()
            .Append(door.DOLocalMove(doorClosed + Vector3.up * (DoorLift * amount), time).SetEase(ease))
            .Join(bucket.DOLocalMove(bucketEmpty + Vector3.down * (BucketDrop * amount), time).SetEase(ease))
            .SetLink(gameObject)
            .WaitForCompletion();
    }
}
