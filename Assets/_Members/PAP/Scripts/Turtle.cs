using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PAP
{
    /// <summary>플레이어 거북이. WASD 이동, 스페이스로 물건 줍기·던지기, 바람 타고 떠오르기.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class Turtle : MonoBehaviour
    {
        private const float MoveSpeed = 6f;
        // 섬의 고리를 하나 완성할 때마다 처음 속도의 이만큼씩 빨라진다
        private const float QuickenStep = 0.08f;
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

        private const float PickUpRadius = 1.1f;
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
        private const float ClimbTime = 0.95f;
        private const int ClimbStrokes = 3;
        private const float ClimbSurge = 0.8f;
        private const float ClimbSlopeReach = 0.4f;
        private const float ClimbMaxSlope = 32f;

        private static readonly int ShowHidden = Shader.PropertyToID("_PAPShowHidden");

        private const float SinkDuration = 1.3f;
        private const float SinkDepth = 1.7f;
        private const float SinkTilt = 24f;
        private const float SinkDrift = 0.5f;

        // 얼음이 꺼져 떨어질 때
        private const float DropDepth = 6f;
        private const float DropDuration = 0.85f;
        private const float DropTilt = 50f;
        // 구멍으로 들어온 동굴 천장의 높이
        private const float DropInHeight = 7f;
        // 수레 앞 이만큼 안에 몸이 있으면 닿은 것으로 친다
        // 바짝 붙지 않아도 밀리도록 몸보다 조금 크게 앞을 더듬는다
        private const float PushReach = 0.27f, PushMargin = 0.06f;
        // 구르는 수레에 이만큼 넘게 파묻히면 옆으로 비켜난다
        private const float SquashDepth = 0.08f;
        private const float DodgeGap = 0.04f;
        private const float DodgeSpeed = 12f;
        private const float DodgeGround = 1f;

        private const float SlideTurnTime = 0.15f;
        private const float HopHeight = 2.4f;
        private const float HopTime = 0.75f;
        // 굴에 드나드는 시간과, 땅속을 지나는 시간. 고개를 숙이고 비탈진 굴을 따라 땅 밑까지 걸어 내려간다
        private const float CrawlTime = 0.75f, CrawlTurnTime = 0.15f, BurrowTime = 0.35f;
        // 몸이 다 묻히는 깊이. 업은 구슬의 높이만큼 더 내려간다
        private const float CrawlDepth = 1.7f, CrawlPitch = 30f;

        // 발소리 하나마다 걷는 거리. 이보다 오래 떠 있다가 닿으면 착지 소리를 낸다
        private const float StepLength = 2.1f, LandTime = 0.3f;
        // 이보다 낮으면 젖은 모래, 그 위로 조금은 마른 모래다
        private const float WetSand = 0.1f, DrySand = 0.45f;
        private const float SinkVolume = 0.6f, ClimbVolume = 0.8f, HopVolume = 0.6f;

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
        private Vector3 throwPosition;
        private Quaternion throwRotation;
        // 얇은 얼음 위에서 집었으면 집기 전으로 되돌린다
        private bool isPickedOnIce;
        private Vector3 pickPosition;
        private Vector3 pickedFrom;
        // 업은 차례대로 아래부터 쌓인다. 던질 때는 맨 위, 마지막에 업은 것부터 나간다
        private readonly List<Carryable> stack = new List<Carryable>();
        private float speed = MoveSpeed;
        private float walked;
        private Carryable marked;
        private Island island;
        private bool canControl;
        private bool waitForRelease;
        private bool isFloating;

        public bool IsCarrying => stack.Count > 0;
        private Carryable Held => IsCarrying ? stack[^1] : null;
        public bool IsInSea => canControl && transform.position.y < SeaHeight;

        public void SetControl(bool enabled) => canControl = enabled;
        public bool CanControl => canControl;

        /// <summary>걸음이 한 단계 빨라진다.</summary>
        public void Quicken() => speed += MoveSpeed * QuickenStep;

        /// <summary>누르고 있는 방향. 조작이 멈춘 동안에도 알 수 있다.</summary>
        public Vector3 MoveWish
        {
            get
            {
                Vector2 move = ReadMove();
                return new Vector3(move.x, 0f, move.y);
            }
        }

        /// <summary>얼음 위를 곧게 미끄러진다. 끝나도 조작은 돌려주지 않는다.</summary>
        public IEnumerator Slide(Vector3 end, float time)
        {
            canControl = false;
            controller.enabled = false;
            velocity = Vector3.zero;
            SoundPlayer.Play(Sound.IceSlide, end);
            transform.DORotateQuaternion(Quaternion.LookRotation(Flat(end - transform.position)), SlideTurnTime).SetLink(gameObject);
            yield return transform.DOMove(end, time).SetEase(Ease.OutSine).SetLink(gameObject).WaitForCompletion();
            controller.enabled = true;
        }

        /// <summary>폴짝 뛰어 다른 자리로 옮긴다. 끝나도 조작은 돌려주지 않는다.</summary>
        public IEnumerator HopTo(Vector3 end)
        {
            canControl = false;
            controller.enabled = false;
            velocity = Vector3.zero;
            SoundPlayer.Play(Sound.Throw, transform.position, HopVolume);
            yield return transform.DOJump(end, HopHeight, 1, HopTime).SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();
            controller.enabled = true;
            waitForRelease = true;
        }

        /// <summary>굴속으로 기어들어 가 다른 굴에서 나온다. 나온 뒤 조작까지 돌려준다.</summary>
        public IEnumerator Burrow(Vector3 inside, Vector3 from, Vector3 exit, Quaternion facing)
        {
            canControl = false;
            controller.enabled = false;
            velocity = Vector3.zero;
            SoundPlayer.Play(Sound.Burrow, inside);
            Vector3 depth = Vector3.down * (CrawlDepth + StackHeight());
            // 어귀에서는 앞으로 나아가고, 안으로 들수록 가파르게 내려간다
            yield return Crawl(inside + depth, Quaternion.LookRotation(Flat(inside - transform.position)), Ease.InQuad, CrawlPitch, Ease.OutQuad);
            transform.SetPositionAndRotation(from + depth, facing);
            body.DivePitch = -CrawlPitch;
            // 화면이 건너편에 거의 닿았을 때 머리를 내민다
            yield return new WaitForSeconds(BurrowTime);
            SoundPlayer.Play(Sound.Burrow, from);
            yield return Crawl(exit, facing, Ease.OutQuad, 0f, Ease.InQuad);
            Teleport(exit, facing);
            RememberDryPlace();
            waitForRelease = true;
            canControl = true;
        }

        private YieldInstruction Crawl(Vector3 to, Quaternion facing, Ease fall, float pitch, Ease nod) => DOTween.Sequence()
            .Append(transform.DOMoveX(to.x, CrawlTime).SetEase(Ease.Linear))
            .Join(transform.DOMoveZ(to.z, CrawlTime).SetEase(Ease.Linear))
            .Join(transform.DOMoveY(to.y, CrawlTime).SetEase(fall))
            .Join(transform.DORotateQuaternion(facing, CrawlTurnTime))
            .Join(DOTween.To(() => body.DivePitch, value => body.DivePitch = value, pitch, CrawlTime).SetEase(nod))
            .SetLink(gameObject).WaitForCompletion();

        private float StackHeight()
        {
            float height = 0f;
            foreach (Carryable item in stack) height += item.StackHeight;
            return height;
        }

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

        /// <summary>마지막으로 딛고 있던 마른 땅. 저장에 쓴다</summary>
        public Vector3 DryPosition => dryPosition;
        public Quaternion DryRotation => dryRotation;
        /// <summary>업은 것의 밑에서부터의 차례. 업지 않았으면 -1</summary>
        public int OrderOf(Carryable item) => stack.IndexOf(item);

        /// <summary>저장해 둔 자리에 바로 선다. 조작은 아직 돌려주지 않는다.</summary>
        public void WakeAt(Island home, Vector3 place, Quaternion facing)
        {
            ripples.Stop();
            transform.localScale = Vector3.one;
            body.SetSwimming(false, true);
            island = home;
            island.Visit(transform);
            Teleport(place, facing);
            RememberDryPlace();
        }

        /// <summary>기어 올라오는 모습 없이 그 섬 해변에 바로 선다. 업은 것은 그대로 업고 있다.</summary>
        public void WakeAtBeach(Island home)
        {
            WakeAt(home, home.SpawnPoint.position, Quaternion.LookRotation(Flat(home.SpawnPoint.position) - Flat(home.ShorePoint.position)));
            waitForRelease = true;
        }

        /// <summary>업고 있던 것을 다시 업는다.</summary>
        public void Take(Carryable item) => Hold(item);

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
                .InsertCallback(DiveSplash, () => Splash(Sound.Dive))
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
            Splash(Sound.ShakeOff);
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
                .InsertCallback(SurfaceSplash, () => Splash(Sound.Surface))
                .SetLink(gameObject)
                .WaitForCompletion();
        }

        // 한 번 당길 때마다 쑥 나아갔다가 멈칫하고, 몸은 늘 모래 높이와 기울기를 따른다
        private IEnumerator ClimbBeach(Island target, Vector3 start, Vector3 end, Vector3 inland)
        {
            int strokes = 0;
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
                if (stroke > strokes * Mathf.PI)
                {
                    strokes++;
                    SoundPlayer.Play(isFloating ? Sound.StepWater : Sound.StepSand, at, ClimbVolume);
                }

                yield return null;
            }

            body.SetSwimming(false);
        }

        private void Splash(Sound sound, float volume = 1f)
        {
            bubbles.Play();
            SoundPlayer.Play(sound, transform.position, volume);
        }

        private static Vector3 Flat(Vector3 position) => new Vector3(position.x, 0f, position.z);

        /// <summary>가라앉는 연출. 돌을 들고 있으면 돌도 함께 가라앉는다.</summary>
        public IEnumerator Sink()
        {
            canControl = false;
            controller.enabled = false;
            Splash(Sound.Dive, SinkVolume);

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

        /// <summary>발밑이 꺼져 들고 있던 것과 함께 떨어진다.</summary>
        public IEnumerator Drop()
        {
            canControl = false;
            controller.enabled = false;
            yield return DOTween.Sequence()
                .Append(transform.DOMoveY(-DropDepth, DropDuration).SetRelative().SetEase(Ease.InQuad))
                .Join(transform.DOLocalRotate(new Vector3(DropTilt, 0f, DropTilt * 0.4f), DropDuration, RotateMode.LocalAxisAdd))
                .SetLink(gameObject)
                .WaitForCompletion();
        }

        /// <summary>떨어지기 직전으로 되돌린다. 얇은 얼음 위에서 집다가 빠졌으면 집기 전으로 돌아간다.</summary>
        public void RollBackDrop()
        {
            if (!isPickedOnIce)
            {
                RollBackToDryPlace();
                return;
            }

            isPickedOnIce = false;
            stack[^1].PutBack(pickedFrom);
            stack.RemoveAt(stack.Count - 1);
            Teleport(pickPosition, transform.rotation);
            transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            waitForRelease = true;
        }

        /// <summary>던지기 전 자리로 돌아가 던진 것을 다시 들고 선다.</summary>
        public void TakeBack(Carryable item)
        {
            Teleport(throwPosition, throwRotation);
            Hold(item);
            waitForRelease = true;
        }

        /// <summary>계단이나 구멍을 지나 다른 곳에 나타난다. 구멍이면 위에서 떨어진다.</summary>
        public void Arrive(Island destination, Transform point, bool isDrop)
        {
            island.Visit(null);
            island = destination;
            island.Visit(transform);
            foreach (Carryable item in stack) item.MoveTo(destination);
            Teleport(point.position, point.rotation);
            RememberDryPlace();
            if (isDrop) Teleport(point.position + Vector3.up * DropInHeight, point.rotation);
            waitForRelease = true;
        }

        private void Update()
        {
            if (SettingsMenu.IsPaused) return;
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

            DodgeCart();
            var direction = new Vector3(input.x, 0f, input.y);
            Move(direction);
            if (input != Vector2.zero) PushCart(direction.normalized);
            body.Animate(new Vector2(velocity.x, velocity.z).magnitude / speed, IsCarrying);
            if (canControl && Keyboard.current.spaceKey.wasPressedThisFrame) UseHands();
            MarkReachable();
            bool isOnThinIce = StandOnThinIce();
            if (controller.isGrounded && transform.position.y > DryHeight && !isOnThinIce) RememberDryPlace();
        }

        // 항아리를 들고 밟은 얇은 얼음은 바로 깨진다
        private bool StandOnThinIce()
        {
            if (!FindGround(out RaycastHit ground)) return false;
            if (ground.collider.TryGetComponent(out IceTile tile))
            {
                if (IsCarrying && canControl) tile.Break(null, transform.position);
                return true;
            }

            isPickedOnIce = false;
            if (IsCarrying && ground.collider.TryGetComponent(out ThinFloor floor)) floor.Break(transform.position);
            return false;
        }

        private Vector3 BodyCenter => transform.position + controller.center;

        // 수레 쪽으로 계속 걸으면 민다. 부딪힌 면의 각도 대신 서 있는 자리와 걷는 방향만 본다
        private void PushCart(Vector3 direction)
        {
            int count = Physics.OverlapSphereNonAlloc(BodyCenter + direction * PushReach, controller.radius + PushMargin, nearby, ~0, QueryTriggerInteraction.Ignore);
            IPushable best = null;
            Vector3 bestWay = Vector3.zero;
            float bestSide = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (!nearby[i].TryGetComponent(out IPushable thing) || !thing.TryFindPush(transform.position, direction, out Vector3 way)) continue;
                // 여럿이 닿으면 가장 정면에 있는 것만 민다
                float side = Mathf.Abs(Vector3.Dot(nearby[i].transform.position - transform.position, Vector3.Cross(Vector3.up, way)));
                if (side >= bestSide) continue;
                (best, bestWay, bestSide) = (thing, way, side);
            }

            best?.Lean(bestWay);
        }

        // 굴러오는 수레는 거북이를 빈 옆자리로 밀어낸다
        private void DodgeCart()
        {
            int count = Physics.OverlapSphereNonAlloc(BodyCenter, controller.radius - SquashDepth, nearby, ~0, QueryTriggerInteraction.Ignore);
            Cart cart = null;
            for (int i = 0; i < count && cart == null; i++) nearby[i].TryGetComponent(out cart);
            if (cart == null) return;

            foreach (Vector3 spot in cart.FindWaysOut(transform.position, controller.radius + DodgeGap))
            {
                if (!IsFree(spot, cart)) continue;
                controller.enabled = false;
                transform.position = Vector3.MoveTowards(transform.position, spot, DodgeSpeed * Time.deltaTime);
                controller.enabled = true;
                return;
            }
        }

        private bool IsFree(Vector3 spot, Cart ignored)
        {
            int mask = ~(1 << gameObject.layer);
            if (!Physics.Raycast(spot + Vector3.up * 0.5f, Vector3.down, DodgeGround, mask, QueryTriggerInteraction.Ignore)) return false;
            int count = Physics.OverlapSphereNonAlloc(spot + Vector3.up * (controller.center.y + 0.05f), controller.radius - 0.02f, nearby, mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (nearby[i].transform != ignored.transform && !nearby[i].transform.IsChildOf(holdPoint)) return false;
            return true;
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

            velocity = Vector3.MoveTowards(velocity, direction * speed, acceleration * Time.deltaTime);
            Updraft wind = !IsCarrying || Held.IsLight ? Updraft.At(transform.position) : null;
            isFloating = wind != null || (isFloating && !controller.isGrounded);
            body.SetFloating(isFloating);
            if (controller.isGrounded)
            {
                if (airTime > LandTime) Step();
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
            if (airTime < StepTime) Walk(Flat(transform.position - before).magnitude);
            float t = 1f - Mathf.Exp(-TurnSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), t);
        }

        private void Walk(float distance)
        {
            walked += distance;
            // 걸음이 빨라져도 발소리는 잦아지지 않게 보폭을 함께 늘린다
            if (walked > StepLength * speed / MoveSpeed) Step();
        }

        private void Step()
        {
            walked = 0f;
            SoundPlayer.Play(FindStep(), transform.position);
        }

        // 섬의 땅은 꽂힌 구슬에 따라 다른 소리를 내고, 따로 놓인 다리나 판은 돌 소리를 낸다
        private Sound FindStep()
        {
            if (!FindGround(out RaycastHit hit)) return Sound.StepStone;
            if (hit.collider.TryGetComponent(out IceSurface _) || hit.collider.TryGetComponent(out IceTile _)) return Sound.StepIce;
            if (!hit.collider.TryGetComponent(out IStepSound earth)) return Sound.StepStone;
            if (hit.point.y < WetSand) return Sound.StepWater;
            return hit.point.y < DrySand && earth.Step == Sound.StepGrass ? Sound.StepSand : earth.Step;
        }

        private bool IsOnIce() => FindGround(out RaycastHit hit) && hit.collider.TryGetComponent(out IceSurface _);

        private bool FindGround(out RaycastHit hit) =>
            Physics.Raycast(new Ray(transform.position + Vector3.up * 0.3f, Vector3.down), out hit, 0.6f, ~(1 << gameObject.layer), QueryTriggerInteraction.Ignore);

        // 손 닿는 곳에 더 업을 것이 있으면 업고, 없으면 맨 위의 것부터 던진다
        private void UseHands()
        {
            Carryable item = FindReachable();
            if (item == null)
            {
                if (IsCarrying) ThrowTop();
                return;
            }

            isPickedOnIce = FindGround(out RaycastHit ground) && ground.collider.TryGetComponent(out IceTile _);
            pickPosition = transform.position;
            pickedFrom = item.transform.position;
            Hold(item);
            SoundPlayer.Play(Sound.PickUp, transform.position);
            body.Grab();
        }

        private Carryable FindReachable() => FindNearest<Carryable>(item => item.CanPickUp && (!IsCarrying || (item.CanStack && Held.CanStack)));

        private void Hold(Carryable item)
        {
            item.PickUp(holdPoint, island, StackHeight());
            stack.Add(item);
        }

        private void ThrowTop()
        {
            throwPosition = transform.position;
            throwRotation = transform.rotation;
            Carryable top = Held;
            stack.RemoveAt(stack.Count - 1);
            top.Throw(transform.forward * ThrowForwardImpulse + Vector3.up * ThrowUpImpulse, controller);
            body.Throw();
            SoundPlayer.Play(Sound.Throw, transform.position);
        }

        // 지금 스페이스를 누르면 집히는 물건에만 흰 선을 두른다
        private void MarkReachable()
        {
            Carryable item = canControl && controller.enabled ? FindReachable() : null;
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
