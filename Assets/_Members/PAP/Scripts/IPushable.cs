using UnityEngine;

namespace PAP
{
    /// <summary>거북이가 몸을 대고 미는 것. 수레와 선돌.</summary>
    public interface IPushable
    {
        /// <summary>from에서 move 쪽으로 걸을 때 밀릴 방향. 뒤에 서 있지 않으면 false.</summary>
        bool TryFindPush(Vector3 from, Vector3 move, out Vector3 way);

        /// <summary>거북이가 way 쪽으로 몸을 대고 있는 동안 프레임마다 부른다.</summary>
        void Lean(Vector3 way);
    }
}
