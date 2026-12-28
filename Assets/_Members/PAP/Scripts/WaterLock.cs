using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>뜨거운 돌그릇에 얼음을 부으면 천천히 녹은 물이 수로를 따라 흘러가 피라미드 입구를 연다. 물은 닿자마자 말라 버린다.</summary>
    public class WaterLock : MonoBehaviour, IPourTarget
    {
        private const float MeltDelay = 0.8f;
        private const float MeltTime = 3.6f;
        private const float FlowTime = 3.2f;
        private const float OpenDelay = 1.9f;
        private const float OpenPause = 1.2f;

        [Tooltip("그릇에 담겨 녹는 얼음")]
        [SerializeField] private Transform ice;
        [SerializeField] private FlowFront channel;
        [SerializeField] private LiftGate gate;
        [SerializeField] private Cutscene cutscene;

        private bool isDone;

        public bool Accepts(JarContent content) => !isDone && content == JarContent.Ice;

        public void Pour(JarContent content)
        {
            isDone = true;
            StartCoroutine(cutscene.Play(Open()));
        }

        private IEnumerator Open()
        {
            ice.gameObject.SetActive(true);
            ice.DOScale(0f, MeltTime).SetEase(Ease.InSine).SetLink(gameObject);
            yield return new WaitForSeconds(MeltDelay);
            channel.Run(FlowTime);
            yield return new WaitForSeconds(OpenDelay);
            gate.SetOpen(true);
            yield return new WaitForSeconds(OpenPause);
        }
    }
}
