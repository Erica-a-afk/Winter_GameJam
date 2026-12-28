using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>호숫물을 막은 금 간 둑. 항아리로 맞히면 무너져 물이 사막으로 쏟아지고, 호수 바닥의 돌길이 드러난다.</summary>
    public class Dam : MonoBehaviour, IHittable
    {
        private const float DrainDepth = 1.15f;
        private const float DrainTime = 6f;
        private const float SpillTime = 9f;

        [SerializeField] private Rubble rubble;
        [SerializeField] private Transform lakeWater;
        [SerializeField] private FlowFront spill;
        [Tooltip("물이 빠지기 전까지 호수 바닥 돌길을 막는 벽")]
        [SerializeField] private Collider[] causewayBlockers;
        [Tooltip("돌길로 갈 수 있게 되는 봉화섬과 동쪽 끝")]
        [SerializeField] private WalkZone[] zones;

        private bool isBroken;

        public event Action Broken;

        public void Hit(Vector3 from)
        {
            if (isBroken) return;
            isBroken = true;
            StartCoroutine(Drain(from));
            Broken?.Invoke();
        }

        private IEnumerator Drain(Vector3 from)
        {
            rubble.Scatter(from);
            spill.Run(SpillTime);
            yield return lakeWater.DOLocalMoveY(-DrainDepth, DrainTime).SetRelative().SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
            foreach (Collider blocker in causewayBlockers) blocker.enabled = false;
            foreach (WalkZone zone in zones) zone.SetOpen(true);
        }
    }
}
