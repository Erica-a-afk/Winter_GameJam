using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>용암이 고인 돌못을 막고 있는 금 간 마개. 항아리로 맞히면 용암이 물길을 따라 화로로 흘러가 밧줄을 태운다.</summary>
    public class LavaPlug : MonoBehaviour, IHittable
    {
        private const float FlowDelay = 0.35f;
        private const float FlowTime = 2.2f;
        private const float FillTime = 0.9f;
        private const float FillHeight = 0.2f;

        [SerializeField] private Rubble rubble;
        [Tooltip("틈으로 비치던 안쪽 용암")]
        [SerializeField] private GameObject seep;
        [Tooltip("물길을 흐르는 용암. 마개가 원점이고 앞(+z)으로 자란다")]
        [SerializeField] private Transform flow;
        [SerializeField] private Transform bowlLava;
        [SerializeField] private HangingAnvil hanger;

        private bool isBroken;

        public void Hit(Vector3 from)
        {
            if (isBroken) return;
            isBroken = true;
            seep.SetActive(false);
            rubble.Scatter(from);
            hanger.Burn(Fill());
        }

        private IEnumerator Fill()
        {
            yield return new WaitForSeconds(FlowDelay);
            flow.gameObject.SetActive(true);
            yield return flow.DOScaleZ(0.02f, FlowTime).From().SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
            bowlLava.gameObject.SetActive(true);
            yield return bowlLava.DOLocalMoveY(FillHeight, FillTime).SetRelative().SetEase(Ease.OutSine).SetLink(gameObject).WaitForCompletion();
        }
    }
}
