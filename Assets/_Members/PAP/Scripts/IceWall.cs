using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>거북이가 던져도 닿지 않는 굴 입구의 얼음벽. 용암을 실은 수레가 대신 가서 녹인다.</summary>
    public class IceWall : RailStop
    {
        private const float MeltTime = 2.8f;
        private static readonly int MeltId = Shader.PropertyToID("_Melt");

        [SerializeField] private Renderer ice;
        [SerializeField] private Collider blocker;
        [SerializeField] private ParticleSystem steam;
        [SerializeField] private WalkZone zone;

        public override IEnumerator Meet(Cart cart, Vector3 way, int rolled)
        {
            if (cart.Content != JarContent.Lava)
            {
                cart.Bump(way);
                Outcome = RailOutcome.Stay;
                yield break;
            }

            yield return cart.Tip(way);
            steam.Play();
            var block = new MaterialPropertyBlock();
            yield return DOVirtual.Float(0f, 1f, MeltTime, melt =>
            {
                block.SetFloat(MeltId, melt);
                ice.SetPropertyBlock(block);
            }).SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
            ice.gameObject.SetActive(false);
            blocker.enabled = false;
            zone.OpenShortcut();
            IsPassed = true;
            Outcome = RailOutcome.Continue;
        }
    }
}
