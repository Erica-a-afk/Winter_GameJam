using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 이 세계에 하나뿐인 물건. 절대 깨지지 않는다.
    /// 던져서 벽을 부수고 바람개비를 돌리며, 강과 사막의 민물을 뜨고, 얼음 호수에서 얼고, 용암을 담는다.
    /// 담긴 것은 알맞은 곳에 부어야만 비워진다.
    /// </summary>
    public class Jar : Carryable
    {
        private const float HitSpeed = 2.5f;
        // 빈 항아리는 약 6.7m, 무언가 든 항아리는 약 5m 날아간다
        private const float EmptyWeight = 2f;
        private const float FilledWeight = 2.35f;

        [SerializeField] private GameObject water;
        [SerializeField] private GameObject ice;
        [SerializeField] private GameObject lava;
        [SerializeField] private ParticleSystem steam;

        private JarContent content;

        public override bool IsLight => content == JarContent.Empty;

        private void Awake() => Fill(JarContent.Empty);

        protected override void OnHit(Collision collision)
        {
            if (collision.relativeVelocity.magnitude < HitSpeed) return;
            collision.collider.GetComponentInParent<IHittable>()?.Hit(transform.position);
        }

        protected override bool OnTouch(Collider other)
        {
            var target = other.GetComponentInParent<IPourTarget>();
            if (target != null && target.Accepts(content))
            {
                steam.Play();
                JarContent poured = content;
                Fill(JarContent.Empty);
                target.Pour(poured);
                ReturnToThrower();
                return true;
            }

            if (IsLight && target is IFireSource { IsLit: true })
            {
                Fill(JarContent.Lava);
                ReturnToThrower();
                return true;
            }

            if (content != JarContent.Water) return false;
            if (other.TryGetComponent(out IceSurface _)) Fill(JarContent.Ice);
            // 용암에 바로 빠진 물은 OnBurn에서 날아간다. 여기서 비우면 그 자리에서 용암이 담겨 버린다
            else if (!other.isTrigger && !other.TryGetComponent(out LavaSurface _) && other.GetComponentInParent<HotGround>() != null) Evaporate();
            return false;
        }

        // 물은 민물에서만 차고 바닷물은 담기지 않는다. 용암은 어느 물에서나 식고, 얼음은 물속에서도 그대로다
        protected override void OnWet(bool isFresh)
        {
            if (content == JarContent.Lava) Evaporate();
            if (isFresh && content == JarContent.Empty) Fill(JarContent.Water);
        }

        protected override void OnBurn()
        {
            if (content == JarContent.Water || content == JarContent.Ice) Evaporate();
            else Fill(JarContent.Lava);
        }

        private void Evaporate()
        {
            steam.Play();
            Fill(JarContent.Empty);
        }

        private void Fill(JarContent next)
        {
            content = next;
            SetWeight(IsLight ? EmptyWeight : FilledWeight);
            water.SetActive(next == JarContent.Water);
            ice.SetActive(next == JarContent.Ice);
            lava.SetActive(next == JarContent.Lava);
        }
    }
}
