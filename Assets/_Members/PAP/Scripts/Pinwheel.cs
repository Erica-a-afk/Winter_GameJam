using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 나무 다리 위에 선 과녁. 항아리로 맞히면 정해진 시간 동안 돌며 옆의 돌우물에서 바람 기둥을 뿜는다.
    /// 끝나기 전에 느려지고, 받침 둘레의 불빛이 1초에 하나씩 꺼져 남은 시간을 알 수 있다.
    /// </summary>
    public class Pinwheel : MonoBehaviour, IHittable
    {
        private const float SpinTime = 8f;
        private const float SlowTime = 2f;
        private const float FullSpeed = 620f;
        private const float SlowSpeed = 150f;
        private const float StartTime = 0.35f;
        private const float StopTime = 0.8f;
        private const float GustSpeed = 380f;
        private const float GustTime = 2.6f;
        private const float BlockedTime = 2.2f;

        [SerializeField] private Transform blades;
        [SerializeField] private Updraft wind;
        [Tooltip("받침 둘레의 불빛. 1초에 하나씩 꺼진다")]
        [SerializeField] private GameObject[] lamps;
        [Tooltip("바람을 타야만 갈 수 있는 위쪽 구역")]
        [SerializeField] private WalkZone zone;
        [Tooltip("바람 없이 돌풍만 스칠 때 날리는 잎")]
        [SerializeField] private ParticleSystem gustLeaves;
        [Tooltip("바람 구멍을 막은 용암. 처음부터 뚫려 있으면 비워 둔다")]
        [SerializeField] private VentPlug plug;

        private float speed;
        private Coroutine spinning;

        /// <summary>항아리로 한 번이라도 맞혔는지</summary>
        public bool WasHit { get; private set; }

        private void Update()
        {
            if (speed > 0f) blades.Rotate(0f, 0f, -speed * Time.deltaTime, Space.Self);
        }

        /// <summary>도는 중에 다시 맞히면 처음부터 다시 센다.</summary>
        public void Hit(Vector3 from)
        {
            WasHit = true;
            if (spinning != null) StopCoroutine(spinning);
            spinning = StartCoroutine(Spin());
        }

        /// <summary>돌풍에 잠깐 돌기만 한다. 바람개비가 무엇을 하는지 처음 보여 줄 때 쓴다.</summary>
        public IEnumerator Gust()
        {
            SetSpeed(GustSpeed, StartTime);
            gustLeaves.Play();
            yield return new WaitForSeconds(GustTime);
            // 그사이 항아리에 맞았으면 도는 채로 둔다
            if (WasHit) yield break;
            SetSpeed(0f, StopTime);
            yield return new WaitForSeconds(StopTime);
        }

        private IEnumerator Spin()
        {
            SetSpeed(FullSpeed, StartTime);
            if (plug != null && !plug.IsOpen)
            {
                // 구멍이 막혀 있으면 날개만 헛돈다
                plug.Strain();
                yield return new WaitForSeconds(BlockedTime);
                SetSpeed(0f, StopTime);
                spinning = null;
                yield break;
            }

            wind.gameObject.SetActive(true);
            zone.SetWindy(true);
            foreach (GameObject lamp in lamps) lamp.SetActive(true);

            float step = SpinTime / lamps.Length;
            for (int i = 0; i < lamps.Length; i++)
            {
                if (SpinTime - i * step <= SlowTime) SetSpeed(SlowSpeed, step);
                yield return new WaitForSeconds(step);
                lamps[i].SetActive(false);
            }

            SetSpeed(0f, StopTime);
            wind.gameObject.SetActive(false);
            zone.SetWindy(false);
            spinning = null;
        }

        private void SetSpeed(float target, float duration)
        {
            DOTween.Kill(this);
            DOTween.To(() => speed, value => speed = value, target, duration).SetTarget(this).SetLink(gameObject);
        }
    }
}
