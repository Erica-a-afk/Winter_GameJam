using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 거북이가 들고 던지는 물건. 날아가는 거리는 Rigidbody의 mass(무게)로 정해진다.
    /// 물·용암에 빠지면 가까운 땅으로 튀어나오고, 못 가는 곳에 멈추면 던진 자리로 되돌아온다.
    /// 다른 섬으로 던진 것은 해안 바위나 바다에 걸려도 건너편 땅으로 올라간다.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public abstract class Carryable : MonoBehaviour
    {
        private const float SeaHeight = -0.15f;
        private const float PopDelay = 0.5f;
        private const float HopDuration = 0.55f;
        private const float HopHeight = 1.7f;
        private const float HopStartScale = 0.35f;
        private const float PickUpDuration = 0.25f;
        private const float PickUpHeight = 0.5f;
        private const float ThrowerIgnoreTime = 0.6f;
        // 등딱지에 살짝 파묻혀야 떠 보이지 않는다
        private const float SettleDepth = 0.05f;
        private const float ThrowLift = 0.32f;
        private const float SettleTime = 0.22f;

        private const float SandSinkDepth = 0.9f;
        private const float SandSinkDuration = 1.6f;

        private const float FlowSpeed = 3.2f;
        private const float FlowBobHeight = 0.06f;
        private const float FlowBobDuration = 0.45f;
        private const float FlowSpinDuration = 3f;

        // 틈 너머나 나무 위처럼 거북이가 못 가는 곳에 멈췄을 때 되돌아오는 조건
        private const float StuckTime = 0.5f;
        private const float RestSpeed = 0.15f;
        // 가까운 땅이 이보다 멀면 길이 막힌 곳에 빠진 것이므로 던진 자리로 보낸다
        private const float MaxHopDistance = 12f;

        private const float WindRiseSpeed = 5f;

        private const float PlungeDepth = 6f;
        private const float PlungeTime = 0.8f;
        private const float DropInHeight = 6f;

        private const float OutlineTime = 0.14f;
        private static readonly int GrowId = Shader.PropertyToID("_Grow");

        [SerializeField] private Rigidbody body;
        [SerializeField] private SphereCollider sphere;
        [SerializeField] private Transform model;
        [SerializeField] private ParticleSystem bubbles;
        [SerializeField] private ParticleSystem embers;
        [Tooltip("물건 중심에서 바닥까지의 거리. 모델에서 재서 넣는다")]
        [SerializeField, HideInInspector] private float restHeight;
        [Tooltip("집을 수 있을 만큼 가까울 때 두르는 흰 선")]
        [SerializeField] private Renderer outline;

        private MaterialPropertyBlock outlineBlock;
        private Tween outlineTween;
        private float outlineGrow;
        private bool isHighlighted;
        private Island thrownIsland;
        private Transform holder;
        private bool isBusy;
        private bool wasThrown;
        private float stuckTimer;
        private Vector3 thrownFrom;

        protected Island Island { get; private set; }
        protected Transform Model => model;

        public bool IsHeld => holder != null;
        /// <summary>거북이가 한 번이라도 던졌는지</summary>
        public bool WasThrown => wasThrown;
        /// <summary>다른 물건을 업은 채로 그 위에 더 쌓을 수 있는지</summary>
        public virtual bool CanStack => false;
        /// <summary>업혔을 때 위에 얹힌 것이 올라가는 높이</summary>
        public float StackHeight => (restHeight - SettleDepth) * 2f;
        /// <summary>업힐 때 등으로 뛰어오르는 높이와 시간</summary>
        protected virtual (float Height, float Time) PickUpJump => (PickUpHeight, PickUpDuration);
        public virtual bool CanPickUp => holder == null && !isBusy;
        /// <summary>바람을 탈 만큼 가벼운지. 들고 있는 거북이도 함께 뜰 수 있다.</summary>
        public virtual bool IsLight => true;

        /// <summary>집을 수 있다는 표시로 흰 선을 두르거나 거둔다.</summary>
        public void SetHighlighted(bool highlighted)
        {
            if (isHighlighted == highlighted) return;
            isHighlighted = highlighted;
            outlineTween?.Kill();
            outlineTween = DOVirtual.Float(outlineGrow, highlighted ? 1f : 0f, OutlineTime, GrowOutline).SetEase(Ease.OutQuad).SetLink(gameObject);
        }

        private void GrowOutline(float grow)
        {
            outlineBlock ??= new MaterialPropertyBlock();
            outlineGrow = grow;
            outlineBlock.SetFloat(GrowId, grow);
            outline.SetPropertyBlock(outlineBlock);
            outline.enabled = grow > 0f;
        }

        /// <summary>등에 업힌다. lift는 먼저 업힌 것들 위로 올라가는 높이다.</summary>
        public virtual void PickUp(Transform holdPoint, Island currentIsland, float lift = 0f)
        {
            isBusy = false;
            holder = holdPoint;
            Island = currentIsland;
            SetPhysics(false);
            transform.DOKill();
            model.DOKill();
            model.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            model.localScale = Vector3.one;

            // 물건마다 키가 달라서 바닥이 등딱지에 닿는 높이로 올린다
            transform.SetParent(holdPoint, true);
            (float height, float time) = PickUpJump;
            transform.DOLocalJump(Vector3.up * (lift + restHeight - SettleDepth), height, 1, time).SetLink(gameObject);
            transform.DOLocalRotate(Vector3.zero, time).SetLink(gameObject);
            transform.DOScale(1f, time).SetLink(gameObject);
        }

        /// <summary>밑에 있던 것이 던져져 한 칸 내려앉는다.</summary>
        public void SettleTo(float lift)
        {
            transform.DOKill();
            transform.localScale = Vector3.one;
            transform.DOLocalMove(Vector3.up * (lift + restHeight - SettleDepth), SettleTime).SetEase(Ease.InQuad).SetLink(gameObject);
            transform.DOLocalRotate(Vector3.zero, SettleTime).SetLink(gameObject);
        }

        /// <summary>던지지 않고 등에서 떼어 낸다. 어디로 갈지는 부른 쪽이 정하고, 물리로는 움직이지 않는다.</summary>
        protected void Release()
        {
            transform.DOKill();
            transform.SetParent(null, true);
            holder = null;
            sphere.enabled = true;
        }

        public virtual void Throw(Vector3 impulse, Collider thrower)
        {
            transform.DOKill();
            transform.SetParent(null, true);
            transform.position = holder.position + Vector3.up * ThrowLift;
            transform.localScale = Vector3.one;
            thrownFrom = thrower.transform.position;
            thrownIsland = Island;
            holder = null;
            wasThrown = true;
            SetPhysics(true);
            body.AddForce(impulse, ForceMode.Impulse);
            body.AddTorque(Vector3.Cross(Vector3.up, impulse) * 0.1f, ForceMode.Impulse);
            StartCoroutine(IgnoreThrower(thrower));
        }

        /// <summary>깨진 얼음이나 지하 틈으로 떨어진다. 다시 들려질 때까지 아무것에도 반응하지 않는다.</summary>
        public void Plunge()
        {
            BeginBusy();
            transform.DOMoveY(-PlungeDepth, PlungeTime).SetRelative().SetEase(Ease.InQuad).SetLink(gameObject);
        }

        /// <summary>들기 전 자리에 도로 놓는다.</summary>
        public void PutBack(Vector3 place)
        {
            transform.DOKill();
            transform.SetParent(null, true);
            transform.SetPositionAndRotation(place, Quaternion.identity);
            transform.localScale = Vector3.one;
            holder = null;
            SetPhysics(true);
        }

        /// <summary>들고 있던 거북이가 지하나 다른 섬으로 넘어갔다. 이제 그곳의 땅에서 던져진다.</summary>
        public void MoveTo(Island destination) => Island = destination;

        /// <summary>구멍으로 떨어져 다른 곳의 천장에서 나온다.</summary>
        public void SendTo(Island destination, Vector3 place)
        {
            Island = thrownIsland = destination;
            thrownFrom = place;
            BeginBusy();
            transform.position = place + Vector3.up * DropInHeight;
            EndBusy();
        }

        /// <summary>땅이나 장치에 부딪혔을 때.</summary>
        protected virtual void OnHit(Collision collision) { }

        /// <summary>무언가에 닿거나 감지 구역에 들어갔을 때. 여기서 처리를 끝냈으면 true.</summary>
        protected virtual bool OnTouch(Collider other) => false;

        /// <summary>물에 잠겼을 때. 강과 사막의 민물이면 isFresh, 바닷물이면 false.</summary>
        protected virtual void OnWet(bool isFresh) { }

        /// <summary>용암에 잠겼을 때.</summary>
        protected virtual void OnBurn() { }

        /// <summary>무거울수록 가까이 떨어진다.</summary>
        protected void SetWeight(float mass) => body.mass = mass;

        /// <summary>던진 거북이 옆으로 되돌아온다.</summary>
        protected void ReturnToThrower() => StartCoroutine(HopBack());

        private void FixedUpdate()
        {
            if (holder != null || isBusy) return;

            if (body.position.y < SeaHeight)
            {
                OnWet(false);
                if (wasThrown) Island = FindCatcher() ?? thrownIsland;
                StartCoroutine(PopOut(bubbles));
                return;
            }

            if (IsLight && Updraft.At(body.position) is { } wind)
            {
                RideWind(wind);
                return;
            }

            // 잠긴 구역에 처음부터 놓여 있는 물건은 그대로 두고, 던져진 뒤에만 살핀다
            bool isStuck = wasThrown && Island != null && body.linearVelocity.magnitude < RestSpeed && !Island.IsReachable(body.position);
            stuckTimer = isStuck ? stuckTimer + Time.fixedDeltaTime : 0f;
            if (stuckTimer > StuckTime) StartCoroutine(HopOut());
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (holder != null || isBusy) return;
            if (collision.collider.TryGetComponent(out IceTile tile))
            {
                tile.Break(this, transform.position);
                return;
            }

            if (collision.collider.TryGetComponent(out ThinFloor floor)) floor.Break(transform.position);

            Island touched = collision.collider.GetComponentInParent<Island>();
            if (touched != null) Island = touched;

            if (OnTouch(collision.collider)) return;
            if (collision.collider.TryGetComponent(out River river)) StartCoroutine(FlowDown(river));
            else if (collision.collider.TryGetComponent(out FreshWater _))
            {
                OnWet(true);
                StartCoroutine(PopOut(bubbles));
            }
            else if (collision.collider.TryGetComponent(out LavaSurface _))
            {
                OnBurn();
                StartCoroutine(PopOut(embers));
            }
            else if (collision.collider.TryGetComponent(out SinkingSand _)) StartCoroutine(SinkInSand());
            else OnHit(collision);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (holder == null && !isBusy) OnTouch(other);
        }

        // 거품(또는 불티)과 함께 가라앉았다가 가까운 땅으로 뿅 나온다
        private IEnumerator PopOut(ParticleSystem effect)
        {
            BeginBusy();
            model.gameObject.SetActive(false);
            effect.Play();
            yield return new WaitForSeconds(PopDelay);
            model.gameObject.SetActive(true);
            yield return Hop(FindLanding());
        }

        private IEnumerator SinkInSand()
        {
            BeginBusy();
            yield return transform.DOMoveY(transform.position.y - SandSinkDepth, SandSinkDuration).SetEase(Ease.InSine).SetLink(gameObject).WaitForCompletion();
            yield return Hop(FindLanding());
        }

        private Island FindCatcher() => thrownIsland.FindCatcher(body.position, thrownFrom);

        // 건너편 섬의 해안 바위에 걸렸으면 그 섬으로, 아니면 던진 자리로 간다
        private IEnumerator HopOut()
        {
            Island catcher = FindCatcher();
            if (catcher == null)
            {
                yield return HopBack();
                yield break;
            }

            BeginBusy();
            Island = catcher;
            yield return Hop(catcher.FindLanding(transform.position));
        }

        private IEnumerator HopBack()
        {
            BeginBusy();
            yield return Hop(FindThrower());
        }

        private Vector3 FindLanding()
        {
            Vector3 landing = Island.FindLanding(transform.position);
            return wasThrown && Vector3.Distance(landing, transform.position) > MaxHopDistance ? FindThrower() : landing;
        }

        // 해협 너머로 던졌더라도 던진 섬으로 돌아온다
        private Vector3 FindThrower()
        {
            Island = thrownIsland;
            return Island.FindLanding(thrownFrom);
        }

        // 바람을 타고 오르다가 꼭대기에 이르면 위쪽 땅에 내려앉는다
        private void RideWind(Updraft wind)
        {
            stuckTimer = 0f;
            if (body.position.y > wind.Top.y)
            {
                BeginBusy();
                StartCoroutine(Hop(wind.Landing));
                return;
            }

            Vector3 inward = wind.Top - body.position;
            body.linearVelocity = new Vector3(inward.x, WindRiseSpeed, inward.z);
        }

        private IEnumerator FlowDown(River river)
        {
            BeginBusy();
            OnWet(true);
            bubbles.Play();

            // 몸체는 물길을 따라가고, 모델은 그 위에서 까딱이며 돈다
            Tween bob = model.DOLocalMoveY(FlowBobHeight, FlowBobDuration).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
            Tween spin = model.DOLocalRotate(new Vector3(0f, 360f, 0f), FlowSpinDuration, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear).SetLoops(-1).SetLink(gameObject);

            yield return transform.DOPath(river.GetPathFrom(transform.position), FlowSpeed, PathType.CatmullRom)
                .SetSpeedBased().SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();

            bob.Kill();
            spin.Kill();
            model.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            bubbles.Play();
            yield return Hop(river.Landing);
        }

        private IEnumerator Hop(Vector3 ground)
        {
            Vector3 end = ground + Vector3.up * (sphere.radius + 0.02f);
            model.localScale = Vector3.one * HopStartScale;
            model.DOScale(1f, HopDuration * 0.6f).SetEase(Ease.OutBack).SetLink(gameObject);
            yield return transform.DOJump(end, HopHeight, 1, HopDuration).SetEase(Ease.Linear).SetLink(gameObject).WaitForCompletion();
            EndBusy();
        }

        private void BeginBusy()
        {
            isBusy = true;
            SetPhysics(false);
        }

        private void EndBusy()
        {
            isBusy = false;
            stuckTimer = 0f;
            SetPhysics(true);
        }

        private void SetPhysics(bool enabled)
        {
            if (!enabled && !body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            // 보간이 켜져 있으면 물리 위치로 끌려가서 등 위에 붙어 있지 못한다
            body.interpolation = enabled ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None;
            body.isKinematic = !enabled;
            sphere.enabled = enabled;
        }

        private IEnumerator IgnoreThrower(Collider thrower)
        {
            Physics.IgnoreCollision(sphere, thrower, true);
            yield return new WaitForSeconds(ThrowerIgnoreTime);
            Physics.IgnoreCollision(sphere, thrower, false);
        }
    }

    /// <summary>던진 항아리에 맞으면 반응하는 것.</summary>
    public interface IHittable
    {
        void Hit(Vector3 from);
    }
}
