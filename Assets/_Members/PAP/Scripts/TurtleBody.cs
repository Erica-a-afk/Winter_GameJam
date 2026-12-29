using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 거북이 몸 움직임. 걷기, 헤엄, 잠수, 줍기, 던지기는 뼈대 애니메이션이 맡고,
    /// 여기서는 그 위에 땅 기울기 맞추기, 해변 기어오르기, 바람에 뜬 자세를 더한다.
    /// </summary>
    public class TurtleBody : MonoBehaviour
    {
        // 최고 속도로 달릴 때 걷기 동작을 돌리는 빠르기와, 헤엄칠 때의 빠르기
        private const float WalkPace = 2.3f;
        private const float SpeedDamping = 0.08f;
        private const float ActionFade = 0.08f;
        // 동작은 몸통과 다리 두 층에서 함께 튼다. 걷고 있으면 다리 층을 꺼서 발은 계속 걷게 한다
        private const int BodyLayer = 1;
        private const int LegLayer = 2;
        private const float StrideThreshold = 0.05f;
        private const float StrideBlendTime = 0.12f;
        private const float HeadBlend = 8f;
        private const float CarryHeadDip = 8f;

        // 네 발 밑과 가운데의 땅을 재서 몸을 그 면에 붙인다
        private const float FootSide = 0.32f;
        private const float FootLength = 0.36f;
        private const float ProbeHeight = 0.7f;
        private const float ProbeDepth = 0.8f;
        // 발 하나만 벼랑 밖에 나가 있을 때 몸이 확 꺾이지 않게 한다
        private const float MaxFootDrop = 0.45f;
        private const float MaxLift = 0.12f;
        private const float MaxTilt = 40f;
        private const float GroundBlend = 16f;

        // 물에서는 몸을 세워 머리만 물 밖으로 나온다
        private const float SwimTilt = -52f;
        private const float SwimBob = 0.045f;
        private const float SwimBobSpeed = 2.2f;
        private const float PoseBlendTime = 0.3f;

        // 기어오르기: 앞발로 번갈아 당기며 배를 끌어올린다
        private const float ClimbFrontReach = 44f;
        private const float ClimbBackPush = 24f;
        private const float ClimbHeave = 0.07f;
        private const float ClimbRoll = 8f;
        private const float ClimbYaw = 8f;
        private const float ClimbHeadLift = -16f;

        // 바람에 뜨면 네 발을 휘저으며 뒤뚱거린다
        private const float FloatPaddle = 24f;
        private const float FloatWobble = 7f;
        private const float FloatWobbleSpeed = 3.4f;

        // 뭍에 올라 물기를 턴다
        private const float ShakeDuration = 0.7f;
        private const float ShakeAngle = 11f;
        private const float ShakeSpeed = 44f;

        // 고개만 좌우로 젓는다
        private const float NoTime = 0.6f;
        private const float NoAngle = 24f;
        private const float NoTurns = 2f;

        private static readonly int SpeedId = Animator.StringToHash("Speed"), PaceId = Animator.StringToHash("Pace"), SwimId = Animator.StringToHash("Swim");
        private static readonly int GrabState = Animator.StringToHash("Grab"), ThrowState = Animator.StringToHash("Throw"), DiveState = Animator.StringToHash("Dive"), ShakeState = Animator.StringToHash("Shake");

        [SerializeField] private Animator animator;
        [SerializeField] private Transform bodyBone;
        [SerializeField] private Transform head;
        [Tooltip("앞왼쪽, 앞오른쪽, 뒤왼쪽, 뒤오른쪽")]
        [SerializeField] private Transform[] legs;
        [Tooltip("항아리를 이는 자리. 몸통 뼈를 따라 움직인다")]
        [SerializeField] private Transform holdPoint;
        [SerializeField] private LayerMask ground;

        private readonly RaycastHit[] hits = new RaycastHit[8];
        private Vector3 holdOffset;
        private Quaternion holdTurn;
        private bool isStanding;
        private Vector3 groundNormal = Vector3.up;
        private float groundOffset;
        private float headPitch;
        private float stride;
        private bool isSwimming;
        private float swim;
        private bool isFloating;
        private float airborne;
        private float climb;
        private float climbPhase;
        private float slope;
        private float shakeTimer;
        private float headYaw;

        /// <summary>잠수할 때 고개를 숙이는 각도. 양수면 아래를 본다.</summary>
        public float DivePitch { get; set; }

        private void Awake()
        {
            holdOffset = bodyBone.InverseTransformPoint(holdPoint.position);
            holdTurn = Quaternion.Inverse(bodyBone.rotation) * holdPoint.rotation;
        }

        public void SetSwimming(bool swimming, bool isInstant = false)
        {
            isSwimming = swimming;
            if (isInstant) swim = swimming ? 1f : 0f;
        }

        /// <summary>바람을 타고 떠 있는 자세.</summary>
        public void SetFloating(bool floating) => isFloating = floating;

        /// <summary>땅을 딛고 있는 동안 몸을 땅의 높이와 기울기에 붙인다.</summary>
        public void StandOn(bool standing) => isStanding = standing;

        /// <summary>기어오르는 자세. weight 0이면 평소 걸음, strokePhase는 앞발 한 번 당기는 데 π.</summary>
        public void SetClimb(float weight, float strokePhase, float slopeAngle)
        {
            climb = weight;
            climbPhase = strokePhase;
            slope = slopeAngle;
        }

        public void Shake()
        {
            shakeTimer = ShakeDuration;
            Play(ShakeState);
        }

        /// <summary>할 수 없다고 고개를 젓는다.</summary>
        public YieldInstruction ShakeHead() =>
            DOVirtual.Float(0f, 1f, NoTime, t => headYaw = Mathf.Sin(t * NoTurns * Mathf.PI * 2f) * NoAngle * (1f - t)).SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();

        public void Grab() => Play(GrabState);
        public void Throw() => Play(ThrowState);
        public void Dive() => Play(DiveState);

        private void Play(int state)
        {
            animator.CrossFadeInFixedTime(state, ActionFade, BodyLayer, 0f);
            animator.CrossFadeInFixedTime(state, ActionFade, LegLayer, 0f);
        }

        public void Animate(float speedRatio, bool isCarrying)
        {
            swim = Mathf.MoveTowards(swim, isSwimming ? 1f : 0f, Time.deltaTime / PoseBlendTime);
            airborne = Mathf.MoveTowards(airborne, isFloating ? 1f : 0f, Time.deltaTime / PoseBlendTime);
            headPitch = Mathf.Lerp(headPitch, isCarrying ? CarryHeadDip : 0f, 1f - Mathf.Exp(-HeadBlend * Time.deltaTime));
            if (animator.isActiveAndEnabled)
            {
                float walk = speedRatio * (1f - climb) * (1f - airborne);
                animator.SetFloat(SpeedId, Mathf.Clamp01(walk * 1.5f), SpeedDamping, Time.deltaTime);
                animator.SetFloat(PaceId, Mathf.Max(walk * WalkPace, 0.4f));
                animator.SetBool(SwimId, isSwimming);
                bool isWalking = isStanding && !isSwimming && walk > StrideThreshold;
                stride = Mathf.MoveTowards(stride, isWalking ? 1f : 0f, Time.deltaTime / StrideBlendTime);
                animator.SetLayerWeight(LegLayer, 1f - stride);
            }

            float shake = 0f;
            if (shakeTimer > 0f)
            {
                shakeTimer -= Time.deltaTime;
                shake = Mathf.Sin(shakeTimer * ShakeSpeed) * ShakeAngle * Mathf.Clamp01(shakeTimer / ShakeDuration);
            }

            float pull = Mathf.Sin(climbPhase) * climb, wobble = FloatWobble * airborne;
            float bob = Mathf.Sin(Time.time * SwimBobSpeed) * SwimBob * swim + Mathf.Abs(pull) * ClimbHeave;
            var pose = Quaternion.Euler(SwimTilt * swim + DivePitch - slope * climb + Mathf.Cos(Time.time * FloatWobbleSpeed) * wobble, pull * ClimbYaw, pull * ClimbRoll + shake + Mathf.Sin(Time.time * FloatWobbleSpeed) * wobble);
            transform.localRotation = FitGround(1f - Mathf.Exp(-GroundBlend * Time.deltaTime)) * pose;
            transform.localPosition = Vector3.up * (bob + groundOffset);
        }

        // 뼈대 애니메이션이 자세를 정한 뒤에 덧붙인다
        private void LateUpdate()
        {
            head.localRotation = Quaternion.Euler(headPitch - SwimTilt * 0.7f * swim + ClimbHeadLift * climb - DivePitch * 0.25f, headYaw - Mathf.Sin(climbPhase) * climb * 12f, 0f) * head.localRotation;
            for (int i = 0; i < legs.Length; i++)
            {
                // 대각선 발끼리 같이 젓는다. 왼발은 오른쪽으로, 오른발은 왼쪽으로 돌려야 앞으로 나간다
                float beat = i == 0 || i == 3 ? 1f : -1f, side = i % 2 == 0 ? 1f : -1f;
                float reach = Mathf.Sin(climbPhase) * climb * (i < 2 ? ClimbFrontReach : ClimbBackPush) + Mathf.Sin(Time.time * FloatWobbleSpeed * 2f) * airborne * FloatPaddle;
                legs[i].localRotation = Quaternion.Euler(0f, reach * beat * side, 0f) * legs[i].localRotation;
            }

            holdPoint.SetPositionAndRotation(bodyBone.TransformPoint(holdOffset), bodyBone.rotation * holdTurn);
        }

        // 네 발 밑 땅에 맞춘 기울기. 높이 차이는 groundOffset에 남긴다
        private Quaternion FitGround(float blend)
        {
            Transform root = transform.parent;
            Vector3 normal = Vector3.up;
            float offset = 0f;
            if (isStanding && Probe(root.position, out float center))
            {
                float front = Foot(root.forward * FootLength), back = Foot(root.forward * -FootLength);
                float right = Foot(root.right * FootSide), left = Foot(root.right * -FootSide);
                Vector3 along = root.forward * (FootLength * 2f) + Vector3.up * (front - back), across = root.right * (FootSide * 2f) + Vector3.up * (right - left);
                normal = Vector3.RotateTowards(Vector3.up, Vector3.Cross(along, across).normalized, MaxTilt * Mathf.Deg2Rad, 0f);
                offset = Mathf.Clamp(Mathf.Max(center, (front + back + left + right) * 0.25f) - root.position.y, -MaxFootDrop, MaxLift);

                float Foot(Vector3 reach) => Probe(root.position + reach, out float height) && Mathf.Abs(height - center) < MaxFootDrop ? height : center;
            }

            groundNormal = Vector3.Slerp(groundNormal, normal, blend).normalized;
            groundOffset = Mathf.Lerp(groundOffset, offset, blend);
            return Quaternion.FromToRotation(Vector3.up, root.InverseTransformDirection(groundNormal));
        }

        // 항아리처럼 굴러다니는 것은 땅으로 치지 않는다
        private bool Probe(Vector3 at, out float height)
        {
            height = float.MinValue;
            int count = Physics.RaycastNonAlloc(at + Vector3.up * ProbeHeight, Vector3.down, hits, ProbeHeight + ProbeDepth, ground, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (hits[i].rigidbody == null) height = Mathf.Max(height, hits[i].point.y);
            return height > float.MinValue;
        }
    }
}
