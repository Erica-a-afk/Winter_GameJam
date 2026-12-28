using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 밧줄로 도르래에 매단 모루. 밧줄이 묶인 화로에 용암을 부으면 밧줄이 타서 끊어지고,
    /// 모루가 바로 아래의 무거운 버튼으로 떨어진다.
    /// </summary>
    public class HangingAnvil : MonoBehaviour, IPourTarget, IFireSource
    {
        private const float BurnTime = 1.5f;
        private const float FallTime = 0.42f;
        private const float WhipTime = 0.5f;
        private const float WhipLength = 0.4f;
        private const float WhipAngle = 26f;
        private const float WhipLoops = 6f;
        private const float BounceHeight = 0.12f;
        private const float BounceTime = 0.22f;

        [SerializeField] private Transform anvil;
        [Tooltip("모루가 버튼 위에 놓이는 자리")]
        [SerializeField] private Transform rest;
        [Tooltip("도르래에서 모루까지의 밧줄. 도르래가 원점이고 아래로 뻗는다")]
        [SerializeField] private Transform hangingRope;
        [Tooltip("도르래에서 화로까지의 밧줄. 도르래가 원점이고 아래로 뻗는다")]
        [SerializeField] private Transform tiedRope;
        [SerializeField] private GameObject flame;
        [SerializeField] private ParticleSystem dust;
        [SerializeField] private HeavyPlate plate;
        [SerializeField] private Cutscene cutscene;

        private bool isBurnt;

        /// <summary>한 번 붙은 화로는 꺼지지 않는다.</summary>
        public bool IsLit => isBurnt;

        public bool Accepts(JarContent content) => !isBurnt && content == JarContent.Lava;

        public void Pour()
        {
            isBurnt = true;
            StartCoroutine(cutscene.Play(Drop()));
        }

        private IEnumerator Drop()
        {
            flame.SetActive(true);
            yield return new WaitForSeconds(BurnTime);

            // 묶인 쪽은 채찍처럼 튀어 올라 도르래에 매달리고, 모루 쪽은 떨어지는 만큼 풀려 나간다
            float stretch = (hangingRope.localPosition.y - rest.localPosition.y) / (hangingRope.localPosition.y - anvil.localPosition.y);
            tiedRope.DOScaleY(WhipLength, WhipTime).SetEase(Ease.OutQuad).SetLink(gameObject);
            tiedRope.DOLocalRotate(Vector3.zero, WhipTime).SetEase(Ease.OutQuad).SetLink(gameObject)
                .OnComplete(() => tiedRope.DOPunchRotation(Vector3.forward * WhipAngle, WhipTime * WhipLoops, 3).SetLink(gameObject));
            hangingRope.DOScaleY(stretch, FallTime).SetEase(Ease.InQuad).SetLink(gameObject);
            yield return anvil.DOLocalMove(rest.localPosition, FallTime).SetEase(Ease.InQuad).SetLink(gameObject).WaitForCompletion();

            dust.Play();
            plate.Crush();
            yield return anvil.DOLocalMoveY(BounceHeight, BounceTime).SetRelative().SetEase(Ease.OutQuad).SetLoops(2, LoopType.Yoyo).SetLink(gameObject).WaitForCompletion();
            anvil.SetParent(plate.Surface, true);
        }
    }
}
