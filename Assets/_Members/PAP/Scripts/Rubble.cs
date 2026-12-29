using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>금을 따라 무너지는 돌. 맞은 자리의 조각이 먼저 튕겨 나가고, 받침을 잃은 둘레가 뒤이어 주저앉는다.</summary>
    public class Rubble : MonoBehaviour
    {
        private const float SpreadTime = 0.085f;
        private const float BlastReach = 1.6f;
        private const float BlastDistance = 3.4f;
        private const float SlumpDistance = 1.1f;
        private const float FlyHeight = 0.9f;
        private const float FallTime = 0.5f;
        private const float FallTimePerMeter = 0.11f;
        private const float RollTime = 0.35f;
        private const float RollDistance = 0.35f;

        // 무너진 돌은 잠시 쌓여 있다가 땅속으로 가라앉아 길을 비운다
        private const float RestTime = 1.1f;
        private const float SinkTime = 1.3f;
        private const float SinkDepth = 1.3f;

        [SerializeField] private Transform[] pieces;
        [SerializeField] private Collider[] blockers;
        [SerializeField] private ParticleSystem dust;

        public void Scatter(Vector3 from)
        {
            dust.Play();
            SoundPlayer.Play(Sound.GateBurst, transform.position);
            foreach (Collider blocker in blockers) blocker.enabled = false;
            foreach (Transform piece in pieces) Drop(piece, from);
        }

        private void Drop(Transform piece, Vector3 from)
        {
            Vector3 away = piece.position - from;
            float distance = away.magnitude, blast = Mathf.Clamp01(1f - distance / (BlastReach * 2f));
            away.y = 0f;
            // 벽은 두께 방향으로 넘어간다. 맞은 쪽의 반대로 밀리고, 옆으로는 조금만 흩어진다
            Vector3 push = transform.forward * Mathf.Sign(Vector3.Dot(transform.forward, transform.position - from));
            Vector3 way = (push + away.normalized * 0.5f + Random.insideUnitSphere * 0.35f) * (Mathf.Lerp(SlumpDistance, BlastDistance, blast) * Random.Range(0.5f, 1f));
            float height = piece.position.y - transform.position.y, fall = FallTime + height * FallTimePerMeter;
            Vector3 end = piece.position + way;
            end.y = transform.position.y + Random.Range(0f, 0.12f);
            Vector3 roll = end + way.normalized * RollDistance;
            roll.y = end.y;

            DOTween.Sequence()
                .AppendInterval(distance * SpreadTime)
                .Append(piece.DOJump(end, FlyHeight * blast + 0.1f, 1, fall).SetEase(Ease.InSine))
                .Join(piece.DORotate(Random.insideUnitSphere * 200f, fall, RotateMode.WorldAxisAdd).SetEase(Ease.InSine))
                .Append(piece.DOMove(roll, RollTime).SetEase(Ease.OutCubic))
                .Join(piece.DORotate(Random.insideUnitSphere * 45f, RollTime, RotateMode.WorldAxisAdd).SetEase(Ease.OutCubic))
                .AppendInterval(RestTime * Random.Range(0.7f, 1.3f))
                .Append(piece.DOMoveY(-SinkDepth, SinkTime).SetRelative().SetEase(Ease.InSine))
                .AppendCallback(() => piece.gameObject.SetActive(false))
                .SetLink(gameObject);
        }
    }
}
