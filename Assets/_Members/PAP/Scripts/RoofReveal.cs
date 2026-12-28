using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>거북이가 건물 안에 들어오면 지붕이 흩어지듯 사라져 안이 보인다.</summary>
    public class RoofReveal : MonoBehaviour
    {
        private const float Duration = 0.6f;
        private static readonly int Dissolve = Shader.PropertyToID("_Dissolve");

        [SerializeField] private Renderer roof;

        private MaterialPropertyBlock block;
        private float amount;

        private void Awake() => block = new MaterialPropertyBlock();

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Turtle _)) Fade(1f);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out Turtle _)) Fade(0f);
        }

        private void Fade(float target)
        {
            DOTween.Kill(this);
            DOTween.To(() => amount, Apply, target, Duration).SetTarget(this).SetLink(gameObject);
        }

        private void Apply(float value)
        {
            amount = value;
            block.SetFloat(Dissolve, value);
            roof.SetPropertyBlock(block);
            roof.enabled = value < 0.99f;
        }
    }
}
