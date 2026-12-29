using System.Collections;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>퍼즐을 풀면 돌문이 열린다.</summary>
    public class GateResult : YardResult
    {
        [SerializeField] private OrbGate gate;

        protected override IEnumerator Run() => gate.Open();
    }
}
