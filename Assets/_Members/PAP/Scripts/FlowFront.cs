using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 마른 물길로 밀려드는 물. 물머리가 앞장서 부서지고, 지나간 자리는 바닥부터 원래 수면까지 차오른다.
    /// 수면의 높이는 PAPStream 셰이더가 물머리와의 거리로 정한다.
    /// </summary>
    public class FlowFront : MonoBehaviour
    {
        // 물머리가 끝에 닿은 뒤에도 뒤쪽 물이 마저 차오를 거리
        private const float Overrun = 40f;
        private const float StartGap = 2f;
        private const float SprayHeight = 0.5f;
        // 가장자리가 늦게 오므로 한가운데 물마루 바로 뒤에서 튀게 한다
        private const float SprayLag = 1.6f;
        private static readonly int Front = Shader.PropertyToID("_Front");
        private static readonly int Rush = Shader.PropertyToID("_Rush");

        [SerializeField] private Renderer[] waters;
        [Tooltip("물머리를 따라다니며 튀는 물보라")]
        [SerializeField] private ParticleSystem spray;
        [Tooltip("1m마다 물머리가 지나는 자리. w는 물길의 반폭")]
        [SerializeField, HideInInspector] private Vector4[] route;

        private MaterialPropertyBlock block;

        /// <summary>처음에 세차게 밀려들고 끝으로 갈수록 느려진다.</summary>
        public void Run(float duration)
        {
            block = new MaterialPropertyBlock();
            SetFront(-StartGap);
            gameObject.SetActive(true);
            spray.Play();
            DOVirtual.Float(-StartGap, route.Length - 1 + Overrun, duration, SetFront).SetEase(Ease.OutQuad).SetLink(gameObject);
        }

        private void SetFront(float distance)
        {
            block.SetFloat(Front, distance);
            block.SetFloat(Rush, distance);
            foreach (Renderer water in waters) water.SetPropertyBlock(block);

            if (distance < route.Length - 1) MoveSpray(Mathf.Max(0f, distance - SprayLag));
            else if (spray.isEmitting) spray.Stop();
        }

        private void MoveSpray(float distance)
        {
            int index = Mathf.Min((int)distance, route.Length - 2);
            Vector4 from = route[index], to = route[index + 1], at = Vector4.Lerp(from, to, distance - index);
            spray.transform.localPosition = (Vector3)at + Vector3.up * SprayHeight;
            spray.transform.localRotation = Quaternion.LookRotation((Vector3)(to - from));
            ParticleSystem.ShapeModule shape = spray.shape;
            shape.scale = new Vector3(at.w * 1.6f, 0.3f, 0.6f);
        }
    }
}
