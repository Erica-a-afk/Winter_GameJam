using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 물통이 비어 가벼워진 탓에 끝이 물에 처박힌 나무다리. 물통을 채우면 그 무게가 굴대를 돌려 다리를 끌어 올리고,
    /// 추위에 물이 그대로 얼어 다시는 내려가지 않는다.
    /// </summary>
    public class BucketBridge : MonoBehaviour, IPourTarget
    {
        private const float FillPause = 0.4f;
        private const float RaiseTime = 2.4f;
        private const float FreezePause = 0.35f;
        private const float AxleRadius = 0.16f;

        [Tooltip("눕혔을 때의 회전이 0인 다리")]
        [SerializeField] private Transform bridge;
        [Tooltip("다리 줄과 물통 줄이 함께 감긴 굴대")]
        [SerializeField] private Transform axle;
        [Tooltip("굴대에서 다리 끝까지 이어진 줄. 앞(+z)으로 길이 1짜리다")]
        [SerializeField] private Transform[] ropes;
        [SerializeField] private Transform[] ropeEnds;
        [SerializeField] private Transform bucket;
        [Tooltip("굴대에서 물통까지 늘어지는 줄. 아래로 길이 1짜리다")]
        [SerializeField] private Transform bucketRope;
        [SerializeField] private Transform bucketTie;
        [SerializeField] private GameObject water;
        [SerializeField] private GameObject ice;
        [SerializeField] private Collider deck;
        [SerializeField] private Collider gapBlocker;
        [Tooltip("다리 건너편 구역")]
        [SerializeField] private WalkZone zone;
        [SerializeField] private ParticleSystem splash;
        [SerializeField] private ParticleSystem frost;
        [SerializeField] private ParticleSystem dust;
        [SerializeField] private Cutscene cutscene;

        private bool isFilled;

        public bool Accepts(JarContent content) => !isFilled && (content == JarContent.Water || content == JarContent.Ice);

        public void Pour(JarContent content)
        {
            isFilled = true;
            splash.Play();
            water.SetActive(content == JarContent.Water);
            ice.SetActive(content == JarContent.Ice);
            StartCoroutine(cutscene.Play(Raise()));
        }

        private IEnumerator Raise()
        {
            yield return new WaitForSeconds(FillPause);
            // 다리 줄이 감긴 길이만큼 물통 줄이 풀린다
            float start = RopeLength(), top = bucket.localPosition.y;
            yield return bridge.DOLocalRotateQuaternion(Quaternion.identity, RaiseTime).SetEase(Ease.InOutSine).SetLink(gameObject)
                .OnUpdate(() =>
                {
                    float wound = start - RopeLength();
                    bucket.localPosition = new Vector3(bucket.localPosition.x, top - wound, bucket.localPosition.z);
                    axle.localRotation = Quaternion.Euler(-wound / AxleRadius * Mathf.Rad2Deg, 0f, 0f);
                    Stretch();
                })
                .WaitForCompletion();

            dust.Play();
            deck.enabled = true;
            gapBlocker.enabled = false;
            zone.SetOpen(true);
            yield return new WaitForSeconds(FreezePause);
            frost.Play();
            water.SetActive(false);
            ice.SetActive(true);
        }

        private float RopeLength() => Vector3.Distance(ropes[0].position, ropeEnds[0].position);

        private void Stretch()
        {
            for (int i = 0; i < ropes.Length; i++)
            {
                Vector3 way = ropeEnds[i].position - ropes[i].position;
                ropes[i].rotation = Quaternion.LookRotation(way);
                ropes[i].localScale = new Vector3(1f, 1f, way.magnitude);
            }

            bucketRope.localScale = new Vector3(1f, bucketRope.position.y - bucketTie.position.y, 1f);
        }
    }
}
