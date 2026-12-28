using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PAP
{
    /// <summary>플레이어 거북이. WASD 이동, 스페이스로 항아리 줍기·던지기, 바람 타고 떠오르기.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class Turtle : MonoBehaviour
    {
        private const float MoveSpeed = 4.6f;
        private const float GroundAcceleration = 26f;
        private const float IceAcceleration = 3.2f;
        private const float IceBraking = 0.9f;
        private const float TurnSpeed = 9f;
        private const float Gravity = 20f;
        private const float GroundStick = 2f;
        // 내리막에서는 걷는 속도에 맞춰 더 세게 눌러야 발이 뜨지 않는다. 오를 수 있는 가장 가파른 비탈의 기울기다
        private const float SteepestSlope = 0.95f;

        // 바람 기둥에서는 꼭대기까지 떠올라 까딱이고, 바람이 끊기면 등딱지로 천천히 내려온다
        private const float WindRiseSpeed = 5f;
        private const float WindPull = 3f;
        private const float WindBobHeight = 0.12f;
        private const float WindBobSpeed = 2.6f;
        private const float WindFallSpeed = 1.8f;

        // 턱을 넘을 때 잠깐 뜨는 것은 땅에 있는 것으로 친다
        private const float StepTime = 0.12f;

        private const float SeaHeight = -0.04f;
        private const float DryHeight = 0.12f;

        private const float PickUpRadius = 0.95f;
        private const float PickUpForward = 0.35f;
        private const float ThrowForwardImpulse = 14f;
        private const float ThrowUpImpulse = 8f;

        // 바다에서는 머리만 내민다. 아주 높은 탑뷰에서 점으로 사라지지 않을 만큼만 키운다
        private const float MapScale = 2.6f;
        private const float SwimPace = 0.55f;
        private const float SwimDraft = 0.72f;

        // 섬이 아무리 멀어도 걸리는 시간이 같게, 그 자리에서 잠수했다가 목적지에서 뿅 나온다
        private const float DiveTime = 0.55f;
        private const float DiveReach = 1.3f;
        private const float DiveJump = 0.75f;
        private const float DiveDepth = 2.1f;
        private const float DivePitch = 95f;
        private const float DiveSplash = 0.3f;
        private const float SurfaceTime = 0.3f;
        private const float SurfaceSettleTime = 0.25f;
        private const float SurfaceHop = 0.45f;
        private const float SurfaceSplash = 0.08f;

        // 해변 기어오르기
        private const float ClimbStart = 3.2f;
        private const float ClimbTime = 1.6f;
        private const int ClimbStrokes = 5;
        private const float ClimbSurge = 0.8f;
        private const float ClimbSlopeReach = 0.4f;
        private const float ClimbMaxSlope = 32f;

        private static readonly int ShowHidden = Shader.PropertyToID("_PAPShowHidden");

        private const float SinkDuration = 1.3f;
        private const float SinkDepth = 1.7f;
        private const float SinkTilt = 24f;
        private const float SinkDrift = 0.5f;

        [SerializeField] private CharacterController controller;
        [SerializeField] private TurtleBody body;
        [SerializeField] private Transform holdPoint;
        [SerializeField] private ParticleSystem bubbles;
        [Tooltip("바다에 떠 있을 때 머리 둘레로 퍼지는 물결")]
        [SerializeField] private ParticleSystem ripples;

        private readonly Collider[] nearby = new Collider[32];
        private Vector3 velocity;
        private float fallSpeed;
        private float airTime;
        private Vector3 dryPosition;
        private Quaternion dryRotation;
        private Carryable held;
        private Carryable marked;
        private Island island;
        private bool canControl;
        private bool waitForRelease;
        private bool isFloating;

        public bool IsCarrying => held != null;
        public bool IsInSea => canControl && transform.position.y < SeaHeight;

        public void SetControl(bool enabled) => canControl = enabled;

        /// <summary>바다 한가운데에 머리만 내밀고 떠 있게 한다.</summary>
        public void FloatAt(Transform point)
        {
            canControl = false;
            controller.enabled = false;
            transform.SetPositionAndRotation(point.position + Vector3.down * (SwimDraft * MapScale), point.rotation);
            transform.localScale = Vector3.one * MapScale;
            body.SetSwimming(true, true);
            ripples.Play();
        }

        /// <summary>폴짝 뛰어 머리부터 물속으로 사라진다.</summary>
        public IEnumerator Dive(Vector3 direction)
        {
            canControl = false;
            controller.enabled = false;
            ripples.Stop();
            body.SetSwimming(false);
            body.Dive();

            float scale = transform.localScale.x;
            Vector3 forward = Flat(direction).normalized, end = transform.position + forward * (DiveReach * scale);
            end.y = -DiveDepth * scale;
            yield return DOTween.Sequence()
                .Append(transform.DOJump(end, DiveJump * scale, 1, DiveTime).SetEase(Ease.InSine))
                .Join(transform.DORotateQuaternion(Quaternion.LookRotation(forward), DiveTime * 0.4f))
                .Join(DOTween.To(() => body.DivePitch, value => body.DivePitch = value, DivePitch, DiveTime).SetEase(Ease.InQuad))
                .InsertCallback(DiveSplash, bubbles.Play)
                .SetLink(gameObject)
                .WaitForCompletion();
            body.gameObject.SetActive(false);
        }

        /// <summary>바다 한가운데에서 뿅 솟아 머리만 내밀고 기다린다.</summary>
        public IEnumerator SurfaceAt(Transform point)
        {
            yield return Surface(point.position, point.rotation, MapScale);
            ripples.Play();
        }

        /// <summary>섬 앞 물가에서 뿅 솟은 뒤 앞발로 번갈아 당기며 해변을 기어오른다.</summary>
        public IEnumerator ComeAshore(Island target)
        {
            Vector3 end = target.SpawnPoint.position, inland = (Flat(end) - Flat(target.ShorePoint.position)).normalized;
            Vector3 start = Flat(target.ShorePoint.position) - inland * ClimbStart;
            Quaternion facing = Quaternion.LookRotation(inland);
            yield return Surface(start, facing, 1f, target.GetGroundHeight(start));
            yield return ClimbBeach(target, start, end, inland);

            island = target;
            island.Visit(transform);
            Teleport(end, facing);
            RememberDryPlace();
            body.SetClimb(0f, 0f, 0f);
            body.Shake();
            bubbles.Play();
        }

        // 물가는 얕으므로 바닥보다 깊이 잠기지 않는다
        private IEnumerator Surface(Vector3 point, Quaternion rotation, float scale, float bottom = float.MinValue)
        {
            float level = Mathf.Max(-SwimDraft * scale, bottom);
            transform.SetPositionAndRotation(Flat(point) + Vector3.down * (DiveDepth * scale), rotation);
            transform.localScale = Vector3.one * scale;
            body.DivePitch = 0f;
            body.SetSwimming(true, true);
            body.gameObject.SetActive(true);
            yield return DOTween.Sequence()
                .Append(transform.DOMoveY(level + SurfaceHop * scale, SurfaceTime).SetEase(Ease.OutCubic))
                .Append(transform.DOMoveY(level, SurfaceSettleTime).SetEase(Ease.InOutSine))
                .InsertCallback(SurfaceSplash, bubbles.Play)
                .SetLink(gameObject)
                .WaitForCompletion();
        }

        // 한 번 당길 때마다 쑥 나아갔다가 멈칫하고, 몸은 늘 모래 높이와 기울기를 따른다
        private IEnumerator ClimbBeach(Island target, Vector3 start, Vector3 end, Vector3 inland)
        {
            for (float time = 0f; time < ClimbTime; time += Time.deltaTime)
            {
                float t = time / ClimbTime, stroke = t * ClimbStrokes * Mathf.PI;
                float progress = t - Mathf.Sin(stroke * 2f) / (ClimbStrokes * Mathf.PI * 2f) * ClimbSurge;
                Vector3 at = Vector3.Lerp(start, Flat(end), progress);
                float ground = target.GetGroundHeight(at);
                float rise = target.GetGroundHeight(at + inland * ClimbSlopeReach) - target.GetGroundHeight(at - inland * ClimbSlopeReach);
                float slope = Mathf.Clamp(Mathf.Atan2(rise, ClimbSlopeReach * 2f) * Mathf.Rad2Deg, 0f, ClimbMaxSlope);

                bool isFloating = ground < -SwimDraft;
                at.y = Mathf.Max(ground, -SwimDraft);
                transform.position = at;
                body.SetSwimming(isFloating);
                // 물에서 나오며 자세를 잡고, 다 올라오면 평소 걸음으로 돌아온다
                float weight = Mathf.Clamp01(t * 5f) * Mathf.Clamp01((1f - t) * 6f);
                body.SetClimb(weight, stroke, slope);
                yield return null;
            }

            body.SetSwimming(false);
        }

        private static Vector3 Flat(Vector3 position) => new Vector3(position.x, 0f, position.z);

        /// <summary>가라앉는 연출. 돌을 들고 있으면 돌도 함께 가라앉는다.</summary>
        public IEnumerator Sink()
        {
            canControl = false;
            controller.enabled = false;
            bubbles.Play();

            yield return DOTween.Sequence()
                .Append(transform.DOBlendableMoveBy(Vector3.down * SinkDepth, SinkDuration).SetEase(Ease.InQuad))
                .Join(transform.DOBlendableMoveBy(transform.forward * SinkDrift, SinkDuration))
                .Join(transform.DOBlendableLocalRotateBy(new Vector3(-SinkTilt, 0f, 0f), SinkDuration))
                .SetLink(gameObject)
                .WaitForCompletion();
        }

        /// <summary>바다에 닿기 직전의 자리와 방향으로 되돌린다. 들고 있던 돌은 그대로 들고 있다.</summary>
        public void RollBackToDryPlace()
        {
            Teleport(dryPosition, dryRotation);
            waitForRelease = true;
        }

        private void Update()
        {
            Vector2 input = canControl ? ReadMove() : Vector2.zero;

            // 되돌아온 직후 누르고 있던 키 때문에 곧바로 다시 빠지지 않게 한다
            if (waitForRelease)
            {
                if (input == Vector2.zero) waitForRelease = false;
                input = Vector2.zero;
            }

            // 나무나 건물에 가려진 몸은 땅 위에서만 검은 점무늬로 비춰 보인다
            Shader.SetGlobalFloat(ShowHidden, controller.enabled ? 1f : 0f);
            body.StandOn(controller.enabled && (controller.isGrounded || airTime < StepTime));
            if (!controller.enabled)
            {
                MarkReachable();
                body.Animate(SwimPace, IsCarrying);
                return;
            }

            Move(new Vector3(input.x, 0f, input.y));
            body.Animate(new Vector2(velocity.x, velocity.z).magnitude / MoveSpeed, IsCarrying);
            if (canControl && Keyboard.current.spaceKey.wasPressedThisFrame) UseHands();
            MarkReachable();
            if (controller.isGrounded && transform.position.y > DryHeight) RememberDryPlace();
        }

        private static Vector2 ReadMove()
        {
            Keyboard keyboard = Keyboard.current;
            var move = new Vector2(
                keyboard.dKey.ReadValue() - keyboard.aKey.ReadValue(),
                keyboard.wKey.ReadValue() - keyboard.sKey.ReadValue());
            return Vector2.ClampMagnitude(move, 1f);
        }

        private void Move(Vector3 direction)
        {
            bool hasInput = direction.sqrMagnitude > 0.01f;
            float acceleration = GroundAcceleration;
            if (IsOnIce()) acceleration = hasInput ? IceAcceleration : IceBraking;

            velocity = Vector3.MoveTowards(velocity, direction * MoveSpeed, acceleration * Time.deltaTime);
            Updraft wind = held == null || held.IsLight ? Updraft.At(transform.position) : null;
            isFloating = wind != null || (isFloating && !controller.isGrounded);
            body.SetFloating(isFloating);
            if (controller.isGrounded)
            {
                airTime = 0f;
                fallSpeed = GroundStick + new Vector2(velocity.x, velocity.z).magnitude * SteepestSlope;
            }
            else
            {
                // 벼랑에서 발을 떼는 순간에는 눌러 주던 힘을 빼야 처박히지 않는다
                fallSpeed = airTime == 0f ? GroundStick : fallSpeed + Gravity * Time.deltaTime;
                airTime += Time.deltaTime;
            }

            if (wind != null)
            {
                float height = wind.Top.y + Mathf.Sin(Time.time * WindBobSpeed) * WindBobHeight - transform.position.y;
                fallSpeed = -Mathf.Clamp(height * WindPull, -WindFallSpeed, WindRiseSpeed);
            }
            else if (isFloating) fallSpeed = Mathf.Min(fallSpeed, WindFallSpeed);

            Vector3 before = transform.position;
            controller.Move((velocity + Vector3.down * fallSpeed) * Time.deltaTime);

            // 벽에 막히면 그만큼 속도를 잃는다
            if ((controller.collisionFlags & CollisionFlags.Sides) != 0 && Time.deltaTime > 0f)
            {
                Vector3 moved = (transform.position - before) / Time.deltaTime;
                velocity = Vector3.ClampMagnitude(new Vector3(moved.x, 0f, moved.z), velocity.magnitude);
            }

            if (!hasInput) return;
            float t = 1f - Mathf.Exp(-TurnSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), t);
        }

        private bool IsOnIce()
        {
            var ray = new Ray(transform.position + Vector3.up * 0.3f, Vector3.down);
            return Physics.Raycast(ray, out RaycastHit hit, 0.6f, ~(1 << gameObject.layer), QueryTriggerInteraction.Ignore)
                   && hit.collider.TryGetComponent(out IceSurface _);
        }

        // 들고 있으면 던지고, 빈손이면 가까운 물건을 줍는다
        private void UseHands()
        {
            if (held != null)
            {
                held.Throw(transform.forward * ThrowForwardImpulse + Vector3.up * ThrowUpImpulse, controller);
                held = null;
                body.Throw();
                return;
            }

            Carryable item = FindNearest<Carryable>(candidate => candidate.CanPickUp);
            if (item == null) return;
            item.PickUp(holdPoint, island);
            held = item;
            body.Grab();
        }

        // 지금 스페이스를 누르면 집히는 물건에만 흰 선을 두른다
        private void MarkReachable()
        {
            bool canReach = canControl && controller.enabled && held == null;
            Carryable item = canReach ? FindNearest<Carryable>(candidate => candidate.CanPickUp) : null;
            if (item == marked) return;
            if (marked != null) marked.SetHighlighted(false);
            marked = item;
            if (marked != null) marked.SetHighlighted(true);
        }

        private T FindNearest<T>(System.Predicate<T> isUsable) where T : Component
        {
            Vector3 center = transform.position + transform.forward * PickUpForward + Vector3.up * 0.3f;
            int count = Physics.OverlapSphereNonAlloc(center, PickUpRadius, nearby);
            T nearest = null;
            float nearestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                T candidate = nearby[i].GetComponentInParent<T>();
                if (candidate == null || !isUsable(candidate)) continue;
                float distance = (nearby[i].ClosestPoint(center) - center).sqrMagnitude;
                if (distance >= nearestDistance) continue;
                nearestDistance = distance;
                nearest = candidate;
            }

            return nearest;
        }

        private void RememberDryPlace()
        {
            dryPosition = transform.position;
            dryRotation = transform.rotation;
        }

        private void Teleport(Vector3 position, Quaternion rotation)
        {
            controller.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            controller.enabled = true;
            velocity = Vector3.zero;
            fallSpeed = 0f;
            isFloating = false;
        }
    }
}
