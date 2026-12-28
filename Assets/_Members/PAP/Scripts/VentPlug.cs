using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 용암이 차올라 막힌 바람 구멍. 바람개비를 돌려도 바람이 못 나온다.
    /// 얼음을 부어 굳힌 다음, 금 간 껍질을 항아리로 깨야 구멍이 뚫린다.
    /// </summary>
    public class VentPlug : MonoBehaviour, IPourTarget, IHittable
    {
        private const float CoolTime = 2.2f;
        private const float CoolRadius = 2.6f;
        private const float CrustTime = 0.5f;

        private static readonly int CoolId = Shader.PropertyToID("_Cool");

        [SerializeField] private Renderer lava;
        [SerializeField] private Collider lavaBody;
        [Tooltip("굳으면 나타나는 금 간 돌껍질")]
        [SerializeField] private Rubble crust;
        [SerializeField] private Collider gapBlocker;
        [SerializeField] private ParticleSystem steam;
        [Tooltip("막힌 바람이 용암을 밀어 올릴 때 튀는 불티")]
        [SerializeField] private ParticleSystem embers;
        [SerializeField] private Cutscene cutscene;

        private bool isCooled;
        private bool isCrusted;

        /// <summary>구멍이 뚫려 바람이 나올 수 있는지</summary>
        public bool IsOpen { get; private set; }

        public bool Accepts(JarContent content) => !isCooled && content == JarContent.Ice;

        public void Pour(JarContent content)
        {
            isCooled = true;
            steam.Play();
            StartCoroutine(cutscene.Play(Harden()));
        }

        public void Hit(Vector3 from)
        {
            if (!isCrusted || IsOpen) return;
            IsOpen = true;
            lava.gameObject.SetActive(false);
            gapBlocker.enabled = false;
            crust.Scatter(from);
        }

        /// <summary>막힌 채로 바람개비가 돌 때. 용암만 부글거린다.</summary>
        public void Strain()
        {
            if (!isCooled) embers.Play();
        }

        // 부은 자리부터 검게 식고, 다 식으면 갈라진 껍질이 솟는다
        private IEnumerator Harden()
        {
            Material skin = lava.material;
            Vector3 at = transform.position;
            yield return DOVirtual.Float(0f, CoolRadius, CoolTime, radius => skin.SetVector(CoolId, new Vector4(at.x, at.z, radius, 0f))).SetEase(Ease.OutQuad).SetLink(gameObject).WaitForCompletion();
            lavaBody.enabled = false;
            crust.gameObject.SetActive(true);
            yield return crust.transform.DOScaleY(0f, CrustTime).From().SetEase(Ease.OutBack).SetLink(gameObject).WaitForCompletion();
            isCrusted = true;
        }
    }
}
