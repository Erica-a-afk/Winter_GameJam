using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>복합 판 위의 수레가 밀리면 판에 알린다.</summary>
    public class MixCarts : CartYard
    {
        [SerializeField] private MixYard yard;

        public override void Push(Cart cart, Vector3 way) => yard.Push(cart, way);
    }
}
