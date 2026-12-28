using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 아주 무거운 것이 있어야 눌리는 버튼. 거북이나 항아리가 올라가면 살짝 들썩이기만 해서 무게가 모자란 것을 알 수 있다.
    /// </summary>
    public class HeavyPlate : MonoBehaviour
    {
        private const float BudgeDepth = 0.035f;
        private const float BudgeTime = 0.16f;
        private const float CrushDepth = 0.16f;
        private const float CrushTime = 0.08f;

        [SerializeField] private BoxCollider sensor;
        [SerializeField] private Transform surface;
        [SerializeField] private LiftGate gate;

        private bool isLoaded;
        private bool isCrushed;

        public Transform Surface => surface;

        /// <summary>끝까지 눌러 문을 연다. 다시 올라오지 않는다.</summary>
        public void Crush()
        {
            isCrushed = true;
            Sink(CrushDepth, CrushTime);
            gate.SetOpen(true);
        }

        private void FixedUpdate()
        {
            bool loaded = PressurePlate.HasWeight(sensor);
            if (isCrushed || loaded == isLoaded) return;
            isLoaded = loaded;
            Sink(loaded ? BudgeDepth : 0f, BudgeTime);
        }

        private void Sink(float depth, float time)
        {
            surface.DOKill();
            surface.DOLocalMoveY(-depth, time).SetLink(gameObject);
        }
    }
}
