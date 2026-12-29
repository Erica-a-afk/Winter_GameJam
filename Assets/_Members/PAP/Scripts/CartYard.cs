using UnityEngine;

namespace PAP
{
    /// <summary>수레가 굴러다니는 판. 밀린 수레를 어디까지 보낼지 정한다.</summary>
    public abstract class CartYard : MonoBehaviour
    {
        /// <summary>월드 방향 way 쪽으로 수레를 민다.</summary>
        public abstract void Push(Cart cart, Vector3 way);
    }
}
