using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 낭떠러지 건너편의 끊긴 돌수로. 수레가 얼음을 날라 틈을 메우면 물이 새지 않고 끝까지 흘러,
    /// 얼음 동굴의 깊은 구덩이를 채우고 그대로 얼어 건너는 길이 된다.
    /// </summary>
    public class BrokenChannel : RailStop
    {
        private const float PatchTime = 0.7f;
        private const float PatchPause = 0.6f;
        private const float FlowTime = 9f;
        private const float FlowPause = 2.2f;
        private const float FillTime = 3.2f;
        private const float FreezeTime = 1.8f;

        [Tooltip("틈에 끼는 얼음 덩이")]
        [SerializeField] private Transform patch;
        [Tooltip("틈으로 새어 떨어지던 물")]
        [SerializeField] private GameObject leak;
        [SerializeField] private FlowFront flow;
        [SerializeField] private Cutscene channelScene;
        [SerializeField] private Cutscene pitScene;
        [Tooltip("구덩이에 차오르는 물")]
        [SerializeField] private Transform pitWater;
        [Tooltip("다 차오른 뒤 덮는 두꺼운 얼음. 처음에는 꺼 둔다")]
        [SerializeField] private Transform pitIce;
        [SerializeField] private float fillHeight;
        [SerializeField] private Collider gapBlocker;
        [SerializeField] private WalkZone zone;

        // 메운 뒤에도 수로는 레일이 아니라서 수레가 들어가지 못한다
        private bool isPatched;

        public override IEnumerator Meet(Cart cart, Vector3 way, int rolled)
        {
            Outcome = RailOutcome.Stay;
            if (isPatched || cart.Content != JarContent.Ice)
            {
                cart.Bump(way);
                yield break;
            }

            yield return cart.Tip(way);
            isPatched = true;
            yield return channelScene.Play(Patch());
            yield return pitScene.Play(Freeze());
        }

        private IEnumerator Patch()
        {
            patch.gameObject.SetActive(true);
            yield return patch.DOScale(0f, PatchTime).From().SetEase(Ease.OutBack).SetLink(gameObject).WaitForCompletion();
            leak.SetActive(false);
            yield return new WaitForSeconds(PatchPause);
            flow.Run(FlowTime);
            yield return new WaitForSeconds(FlowPause);
        }

        private IEnumerator Freeze()
        {
            pitWater.gameObject.SetActive(true);
            yield return pitWater.DOLocalMoveY(fillHeight, FillTime).SetEase(Ease.OutSine).SetLink(gameObject).WaitForCompletion();
            // 물이 흘러든 북쪽부터 얼어 온다
            pitIce.gameObject.SetActive(true);
            yield return pitIce.DOScaleZ(0f, FreezeTime).From().SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
            pitWater.gameObject.SetActive(false);
            gapBlocker.enabled = false;
            zone.OpenShortcut();
        }
    }
}
