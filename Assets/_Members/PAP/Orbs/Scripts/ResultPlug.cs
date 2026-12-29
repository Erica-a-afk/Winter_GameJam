using System.Collections;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>선로 끝의 돌 누름쇠. 바위를 실은 수레의 무게로만 눌리고, 눌리면 섬의 장치가 움직인다.</summary>
    public class ResultPlug : RailStop
    {
        [SerializeField] private YardResult[] results;

        public override IEnumerator Meet(Cart cart, Vector3 way, int rolled)
        {
            cart.Bump(way);
            if (!cart.IsHeavy)
            {
                Outcome = RailOutcome.Bounce;
                yield break;
            }

            IsPassed = true;
            Outcome = RailOutcome.Stay;
            yield return YardResult.PlayAll(results);
        }
    }
}
