using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>돌그릇에 물을 부으면 수로를 따라 흘러가 피라미드 입구를 연다.</summary>
    public class WaterLock : MonoBehaviour, IPourTarget
    {
        private const float FillHeight = 0.36f;
        private const float FillTime = 0.7f;
        private const float FlowTime = 3.2f;
        private const float OpenDelay = 1.9f;
        private const float OpenPause = 1.2f;

        [Tooltip("그릇 바닥에 숨어 있다가 차오르는 물")]
        [SerializeField] private Transform water;
        [SerializeField] private FlowFront channel;
        [SerializeField] private LiftGate gate;
        [SerializeField] private Cutscene cutscene;

        private bool isDone;

        public bool Accepts(JarContent content) => !isDone && content == JarContent.Water;

        public void Pour(JarContent content)
        {
            isDone = true;
            StartCoroutine(cutscene.Play(Open()));
        }

        private IEnumerator Open()
        {
            yield return water.DOLocalMoveY(FillHeight, FillTime).SetEase(Ease.OutSine).SetLink(gameObject).WaitForCompletion();
            channel.Run(FlowTime);
            yield return new WaitForSeconds(OpenDelay);
            gate.SetOpen(true);
            yield return new WaitForSeconds(OpenPause);
        }
    }
}
