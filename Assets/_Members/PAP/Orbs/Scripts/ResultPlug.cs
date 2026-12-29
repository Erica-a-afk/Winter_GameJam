using System.Collections;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>선로 끝의 돌 누름쇠. 바위를 실은 수레의 무게로만 눌리고, 눌리면 섬의 장치가 움직인다.</summary>
    public class ResultPlug : RailStop
    {
        [SerializeField] private PressStone press;
        [SerializeField] private YardResult[] results;

        public override IEnumerator Meet(Cart cart, Vector3 way, int rolled)
        {
            bool wasPressed = press.IsPressed;
            Outcome = cart.IsHeavy || wasPressed ? RailOutcome.Stay : RailOutcome.Bounce;
            yield return press.Take(cart, way);
            if (press.IsPressed && !wasPressed) yield return YardResult.PlayAll(results);
        }
    }
}
