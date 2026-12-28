using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 거대 거북이를 가둔 빙벽. 벽 앞의 등잔 네 개가 봉화 네 개를 가리킨다.
    /// 네 봉화가 모두 켜진 뒤에야 용암으로 녹일 수 있다.
    /// </summary>
    public class GlacierWall : MonoBehaviour, IPourTarget
    {
        private const float MeltTime = 2.6f;

        [SerializeField] private Transform model;
        [SerializeField] private Collider blocker;
        [SerializeField] private WalkZone zone;
        [SerializeField] private ParticleSystem steam;
        [Tooltip("봉화가 켜질 때마다 하나씩 불이 붙는 등잔")]
        [SerializeField] private GameObject[] lamps;

        private int litCount;
        private bool isMelting;

        public event Action Melting;

        public bool Accepts(JarContent content) => !isMelting && litCount == lamps.Length && content == JarContent.Lava;

        public void Pour()
        {
            isMelting = true;
            Melting?.Invoke();
        }

        public void LightLamp() => lamps[litCount++].SetActive(true);

        public IEnumerator Melt()
        {
            steam.Play();
            yield return model.DOScale(new Vector3(1.08f, 0f, 1.08f), MeltTime).SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
            model.gameObject.SetActive(false);
            blocker.enabled = false;
            zone.SetOpen(true);
        }
    }
}
