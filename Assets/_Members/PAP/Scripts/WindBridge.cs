using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 건너편 바람개비가 도는 동안만 내려와 있는 도개교. 바람이 그치면 도로 올라간다.
    /// 그 안에 건너가 걸쇠 발판을 밟으면 다리가 고정되어 지름길로 남는다.
    /// </summary>
    public class WindBridge : MonoBehaviour, IHittable
    {
        private const float SpinTime = 8f;
        private const float SlowTime = 2f;
        private const float FullSpeed = 620f;
        private const float SlowSpeed = 150f;
        private const float StartTime = 0.35f;
        private const float StopTime = 1.2f;
        private const float LowerDelay = 0.4f;
        private const float LowerTime = 1.6f;
        private const float RaiseTime = 1.3f;
        private const float DrumRatio = 0.6f;
        private const float PressDepth = 0.11f;
        private const float PressTime = 0.18f;

        [SerializeField] private Transform blades;
        [Tooltip("문틀 위에서 줄을 푸는 통")]
        [SerializeField] private Transform drum;
        [Tooltip("세워져 있다가 내려오는 다리. 눕혔을 때의 회전이 0이다")]
        [SerializeField] private Transform bridge;
        [Tooltip("문틀에서 다리 끝까지 이어진 줄. 앞(+z)으로 길이 1짜리다")]
        [SerializeField] private Transform[] ropes;
        [Tooltip("다리 끝에서 줄이 묶인 자리")]
        [SerializeField] private Transform[] ropeEnds;
        [SerializeField] private Collider deck;
        [SerializeField] private Collider gapBlocker;
        [Tooltip("다리 위. 거북이가 여기 있으면 올리지 않는다")]
        [SerializeField] private BoxCollider onBridge;
        [Tooltip("건너편 걸쇠 발판의 감지 구역과 눌리는 판")]
        [SerializeField] private BoxCollider latch;
        [SerializeField] private Transform latchPlate;
        [Tooltip("다리 건너편 구역")]
        [SerializeField] private WalkZone zone;
        [SerializeField] private ParticleSystem dust;

        private Quaternion raised;
        private float speed;
        private bool isLocked;
        private Coroutine moving;

        private void Awake() => raised = bridge.localRotation;

        /// <summary>도는 중에 다시 맞히면 처음부터 다시 센다.</summary>
        public void Hit(Vector3 from)
        {
            if (!isLocked) Run(Swing());
        }

        private void FixedUpdate()
        {
            if (isLocked || !PressurePlate.HasTurtle(latch)) return;
            isLocked = true;
            zone.SetOpen(true);
            latchPlate.DOLocalMoveY(-PressDepth, PressTime).SetLink(gameObject);
            Run(Lock());
        }

        private void LateUpdate()
        {
            blades.Rotate(0f, 0f, -speed * Time.deltaTime, Space.Self);
            drum.Rotate(0f, 0f, speed * DrumRatio * Time.deltaTime, Space.Self);
            for (int i = 0; i < ropes.Length; i++)
            {
                Vector3 way = ropeEnds[i].position - ropes[i].position;
                ropes[i].rotation = Quaternion.LookRotation(way);
                ropes[i].localScale = new Vector3(1f, 1f, way.magnitude);
            }
        }

        private void Run(IEnumerator motion)
        {
            if (moving != null) StopCoroutine(moving);
            moving = StartCoroutine(motion);
        }

        private IEnumerator Swing()
        {
            float start = Time.time;
            SetSpeed(FullSpeed, StartTime);
            // 건너편에 떨어진 항아리가 다리가 내려오기도 전에 되돌아오지 않게 먼저 연다
            zone.SetWindy(true);
            yield return new WaitForSeconds(LowerDelay);
            yield return Lower();
            yield return new WaitForSeconds(start + SpinTime - SlowTime - Time.time);
            SetSpeed(SlowSpeed, SlowTime);
            yield return new WaitForSeconds(SlowTime);
            yield return new WaitWhile(() => PressurePlate.HasTurtle(onBridge));

            zone.SetWindy(false);
            deck.enabled = false;
            gapBlocker.enabled = true;
            SetSpeed(0f, StopTime);
            bridge.DOKill();
            yield return bridge.DOLocalRotateQuaternion(raised, RaiseTime).SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
        }

        private IEnumerator Lock()
        {
            yield return Lower();
            SetSpeed(0f, StopTime);
        }

        private IEnumerator Lower()
        {
            if (deck.enabled) yield break;
            bridge.DOKill();
            yield return bridge.DOLocalRotateQuaternion(Quaternion.identity, LowerTime).SetEase(Ease.OutBounce).SetLink(gameObject).WaitForCompletion();
            dust.Play();
            deck.enabled = true;
            gapBlocker.enabled = false;
        }

        private void SetSpeed(float target, float duration)
        {
            DOTween.Kill(this);
            DOTween.To(() => speed, value => speed = value, target, duration).SetTarget(this).SetLink(gameObject);
        }
    }
}
