using System;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 한 칸짜리 얇은 얼음. 맨몸의 거북이는 버티지만, 항아리를 들고 밟거나 항아리가 닿으면 바로 깨진다.
    /// </summary>
    public class IceTile : MonoBehaviour
    {
        /// <summary>깨진 얼음판과 그것을 깬 항아리. 들고 밟은 거북이가 깼으면 항아리는 null.</summary>
        public static event Action<IceTile, Carryable> Broken;

        [SerializeField] private IceShards shards;

        private bool isBroken;

        public void Break(Carryable thrown, Vector3 from)
        {
            if (isBroken) return;
            isBroken = true;
            shards.Fall(from);
            Broken?.Invoke(this, thrown);
        }

        public void Restore()
        {
            isBroken = false;
            shards.Restore();
        }
    }
}
