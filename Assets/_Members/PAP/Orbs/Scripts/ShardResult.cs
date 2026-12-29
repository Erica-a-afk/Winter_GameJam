using System.Collections;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>판을 풀면 심장 조각 우리의 빗장이 하나 빠진다.</summary>
    public class ShardResult : YardResult
    {
        [SerializeField] private ShardCage cage;

        protected override bool HasWork => cage.IsShut;

        protected override IEnumerator Run() => cage.Release();

        protected override IEnumerator Finish() => cage.Deliver();
    }
}
