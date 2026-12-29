using System.Collections;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>선로를 막은 나무 문. 바위를 실은 수레만 부술 수 있고, 가벼운 수레는 튕겨 돌아간다.</summary>
    public class GatePlug : RailStop
    {
        [SerializeField] private OrbGate gate;
        [Tooltip("멀리 있어서 따로 비춰야 하는 문에만 넣는다")]
        [SerializeField] private Cutscene scene;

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
            yield return scene != null ? scene.Play(gate.Burst(way)) : gate.Burst(way);
        }
    }
}
