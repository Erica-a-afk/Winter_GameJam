using System.Collections;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>퍼즐을 풀면 돌문이 열린다.</summary>
    public class GateResult : YardResult
    {
        [SerializeField] private OrbGate gate;

        public override void Restore() => gate.OpenNow();

        protected override IEnumerator Run() => gate.Open();
    }
}
