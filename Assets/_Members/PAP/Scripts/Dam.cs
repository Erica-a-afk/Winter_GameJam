using System;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>호숫물을 막은 금 간 둑. 항아리로 맞히면 무너져 물이 사막으로 쏟아지고 호수는 얕아진다.</summary>
    public class Dam : MonoBehaviour, IHittable
    {
        private const float DrainDepth = 0.5f;
        private const float DrainTime = 6f;
        private const float SpillTime = 9f;
        private const float StrainPause = 2.4f;
        private const float StrainTime = 0.5f;
        private const float StrainShake = 0.05f;

        [SerializeField] private Rubble rubble;
        [SerializeField] private Transform lakeWater;
        [SerializeField] private FlowFront spill;
        [Tooltip("금 간 틈으로 새어 나오는 물줄기")]
        [SerializeField] private GameObject leaks;
        [Tooltip("버티지 못하고 떨어지는 돌 부스러기")]
        [SerializeField] private ParticleSystem crumbs;

        private bool isBroken;
        private Tween strain;

        public event Action Broken;

        // 금방이라도 무너질 듯 이따금 들썩이며 부스러기를 흘린다
        private void Start() => strain = DOTween.Sequence()
            .AppendInterval(StrainPause)
            .AppendCallback(crumbs.Play)
            .Append(rubble.transform.DOShakePosition(StrainTime, StrainShake, 24))
            .SetLoops(-1)
            .SetLink(gameObject);

        public void Hit(Vector3 from)
        {
            if (isBroken) return;
            isBroken = true;
            strain.Kill();
            leaks.SetActive(false);
            rubble.Scatter(from);
            spill.Run(SpillTime);
            lakeWater.DOLocalMoveY(-DrainDepth, DrainTime).SetRelative().SetEase(Ease.InOutSine).SetLink(gameObject);
            Broken?.Invoke();
        }
    }
}
