using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>조각들이 차례로 제자리에 떠올라 거북이가 밟고 가는 길이 된다. 판자길, 얼음 다리, 굳은 용암길.</summary>
    public class RisingPath : MonoBehaviour
    {
        private const float RiseTime = 1.1f;
        private const float Stagger = 0.16f;
        private const float BobHeight = 0.035f;
        private const float BobTime = 1.5f;
        private const float FlowTime = 0.9f;
        private const float SoakTime = 0.5f;
        private const float CoolTime = 2.4f;

        private static readonly int CoolId = Shader.PropertyToID("_Cool");

        [SerializeField] private Transform[] pieces;
        [Tooltip("조각마다 떠오른 뒤의 자리")]
        [SerializeField] private Transform[] targets;
        [SerializeField] private Collider deck;
        [SerializeField] private Collider gapBlocker;
        [Tooltip("길이 열어 주는 구역. 없으면 비워 둔다")]
        [SerializeField] private WalkZone zone;
        [SerializeField] private ParticleSystem spray;
        [Tooltip("물 위에 떠서 계속 까딱이는 길")]
        [SerializeField] private bool isFloating;
        [Tooltip("부은 물이 건너편까지 흘러가는 물줄기. 얼음 다리에만 있다")]
        [SerializeField] private Transform flow;
        [Tooltip("돌길이 솟는 둘레가 검게 식는 용암. 용암 길에만 있다")]
        [SerializeField] private Renderer lava;
        [SerializeField] private float cooledRadius;

        public IEnumerator Rise()
        {
            if (flow != null) yield return flow.DOScaleX(1f, FlowTime).SetEase(Ease.InQuad).SetLink(gameObject).WaitForCompletion();
            spray.Play();
            if (lava != null) Cool();
            for (int i = 0; i < pieces.Length; i++)
            {
                DOTween.Sequence()
                    .AppendInterval(i * Stagger)
                    .Append(pieces[i].DOLocalMove(targets[i].localPosition, RiseTime).SetEase(Ease.OutBack))
                    .Join(pieces[i].DOScale(1f, RiseTime).SetEase(Ease.OutQuad))
                    .Join(pieces[i].DOLocalRotateQuaternion(targets[i].localRotation, RiseTime).SetEase(Ease.OutSine))
                    .SetLink(gameObject);
            }

            yield return new WaitForSeconds(pieces.Length * Stagger + RiseTime);
            deck.enabled = true;
            gapBlocker.enabled = false;
            if (zone != null) zone.SetOpen(true);
            if (flow != null) flow.DOScaleY(0f, SoakTime).SetLink(gameObject).OnComplete(() => flow.gameObject.SetActive(false));
            if (!isFloating) yield break;

            for (int i = 0; i < pieces.Length; i++)
                pieces[i].DOLocalMoveY(-BobHeight, BobTime).SetRelative().SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetDelay(i * Stagger).SetLink(gameObject);
        }

        // 얼음이 닿은 자리부터 검은 껍질이 번져 나간다
        private void Cool()
        {
            Material skin = lava.material;
            Vector3 at = transform.position;
            DOVirtual.Float(0f, cooledRadius, CoolTime, radius => skin.SetVector(CoolId, new Vector4(at.x, at.z, radius, 0f))).SetEase(Ease.OutQuad).SetLink(gameObject);
        }
    }
}
