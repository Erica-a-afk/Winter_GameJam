using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>얇은 얼음을 이루는 조각들. 깨지면 맞은 자리부터 떨어지고, 되돌리면 제자리로 돌아온다.</summary>
    public class IceShards : MonoBehaviour
    {
        private const float SpreadTime = 0.05f;
        private const float FallDepth = 6f;
        private const float FallTime = 0.8f;
        private const float MaxTurn = 70f;
        private const float ShakeSize = 0.04f;

        [SerializeField] private Transform[] pieces;
        [SerializeField] private Collider floor;
        [SerializeField] private ParticleSystem dust;

        private Vector3[] places;
        private Quaternion[] turns;

        private void Awake()
        {
            places = System.Array.ConvertAll(pieces, piece => piece.localPosition);
            turns = System.Array.ConvertAll(pieces, piece => piece.localRotation);
        }

        /// <summary>떨어지기 전에 금이 벌어지며 들썩인다.</summary>
        public void Shake(float time)
        {
            foreach (Transform piece in pieces) piece.DOShakePosition(time, ShakeSize, 18, 90f, false, false).SetLink(gameObject);
        }

        public void Fall(Vector3 from)
        {
            floor.enabled = false;
            dust.Play();
            foreach (Transform piece in pieces)
            {
                float delay = Vector3.Distance(piece.position, from) * SpreadTime;
                piece.DOKill();
                piece.DOMoveY(-FallDepth, FallTime).SetRelative().SetEase(Ease.InQuad).SetDelay(delay).SetLink(gameObject)
                    .OnComplete(() => piece.gameObject.SetActive(false));
                piece.DORotate(Random.insideUnitSphere * MaxTurn, FallTime, RotateMode.WorldAxisAdd).SetDelay(delay).SetLink(gameObject);
            }
        }

        public void Restore()
        {
            for (int i = 0; i < pieces.Length; i++)
            {
                pieces[i].DOKill();
                pieces[i].SetLocalPositionAndRotation(places[i], turns[i]);
                pieces[i].gameObject.SetActive(true);
            }

            floor.enabled = true;
        }
    }
}
