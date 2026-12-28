using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>건너편에 서 있는 바람개비로 내리는 도개교. 바람개비를 맞히면 줄이 풀리며 다리가 내려오고, 다시 올라가지 않는다.</summary>
    public class WindBridge : MonoBehaviour, IHittable
    {
        private const float FullSpeed = 620f;
        private const float StartTime = 0.35f;
        private const float LowerDelay = 0.7f;
        private const float LowerTime = 2.1f;
        private const float StopTime = 1.6f;
        private const float DrumRatio = 0.6f;

        [SerializeField] private Transform blades;
        [Tooltip("문틀 위에서 줄을 푸는 통")]
        [SerializeField] private Transform drum;
        [Tooltip("세워져 있다가 내려오는 다리. 눕혔을 때의 회전이 0이다")]
        [SerializeField] private Transform bridge;
        [Tooltip("문틀에서 다리 끝까지 이어진 줄. 앞(+z)으로 길이 1짜리다")]
        [SerializeField] private Transform[] ropes;
        [Tooltip("다리 끝에서 줄이 묶인 자리")]
        [SerializeField] private Transform[] ropeEnds;
        [SerializeField] private Collider deck;
        [SerializeField] private Collider gapBlocker;
        [Tooltip("다리 건너편 구역")]
        [SerializeField] private WalkZone zone;
        [SerializeField] private ParticleSystem dust;

        private float speed;
        private bool isDone;

        public void Hit(Vector3 from)
        {
            if (isDone) return;
            isDone = true;
            // 건너편에 떨어진 항아리가 다리가 내려오기도 전에 되돌아오지 않게 먼저 연다
            zone.SetOpen(true);
            StartCoroutine(Lower());
        }

        private void LateUpdate()
        {
            if (speed <= 0f) return;
            blades.Rotate(0f, 0f, -speed * Time.deltaTime, Space.Self);
            drum.Rotate(0f, 0f, speed * DrumRatio * Time.deltaTime, Space.Self);
            for (int i = 0; i < ropes.Length; i++)
            {
                Vector3 way = ropeEnds[i].position - ropes[i].position;
                ropes[i].rotation = Quaternion.LookRotation(way);
                ropes[i].localScale = new Vector3(1f, 1f, way.magnitude);
            }
        }

        private IEnumerator Lower()
        {
            SetSpeed(FullSpeed, StartTime);
            yield return new WaitForSeconds(LowerDelay);
            yield return bridge.DOLocalRotateQuaternion(Quaternion.identity, LowerTime).SetEase(Ease.OutBounce).SetLink(gameObject).WaitForCompletion();
            dust.Play();
            deck.enabled = true;
            gapBlocker.enabled = false;
            SetSpeed(0f, StopTime);
        }

        private void SetSpeed(float target, float duration)
        {
            DOTween.Kill(this);
            DOTween.To(() => speed, value => speed = value, target, duration).SetTarget(this).SetLink(gameObject);
        }
    }
}
