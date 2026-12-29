using System.Collections;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>퍼즐을 풀면 돌문이 열린다.</summary>
    public class GateResult : YardResult
    {
        [SerializeField] private OrbGate gate;

        // 안쪽에서 이미 연 문이면 비추지 않는다
        protected override bool HasWork => !gate.IsOpen;

        public override void Restore() => gate.OpenNow();

        protected override IEnumerator Run() => gate.Open();
    }
}
