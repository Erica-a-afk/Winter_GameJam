using System.Collections;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>구슬을 꽂은 동안 섬 전체에 생기는 변화. 합쳐지는 장면과 함께 일어난다.</summary>
    public abstract class IslandEffect : MonoBehaviour
    {
        /// <summary>구슬이 바뀔 때 실제로 달라지는 것이 있는지</summary>
        public abstract bool WillChange(OrbTheme? next);
        public abstract IEnumerator Change(OrbTheme? next);
    }
}
