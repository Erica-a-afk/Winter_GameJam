using UnityEngine;

namespace PAP
{
    /// <summary>퍼즐을 풀어야 갈 수 있는 구역. 갈 수 없는 동안 물건이 들어가면 던진 자리로 되돌아온다.</summary>
    public class WalkZone : MonoBehaviour
    {
        [Tooltip("이 구역으로 들어오는 길목이 있는 구역. 처음부터 열린 땅이면 비워 둔다")]
        [SerializeField] private WalkZone parent;
        [Tooltip("걸어 들어가려면 함께 열려 있어야 하는 문. 없으면 비워 둔다")]
        [SerializeField] private WalkZone gateway;

        private bool isOpen;
        private bool isWindy;
        private bool hasShortcut;

        public void SetOpen(bool open) => isOpen = open;
        /// <summary>처음부터 열린 땅에서 곧장 들어오는 지름길이 생겼다. 원래 길목이 막혀 있어도 들어갈 수 있다.</summary>
        public void OpenShortcut() => hasShortcut = true;
        /// <summary>바람이 부는 동안에만 들어갈 수 있다.</summary>
        public void SetWindy(bool windy) => isWindy = windy;

        /// <summary>거북이가 start에 있을 때(null이면 처음부터 열린 땅) 여기까지 올 수 있는지. 나가는 길은 늘 열려 있다.</summary>
        public bool IsReachableFrom(WalkZone start)
        {
            for (WalkZone zone = start; zone != null; zone = zone.parent)
                if (zone == this) return true;

            bool isWalkable = isOpen && (gateway == null || gateway.isOpen);
            return hasShortcut || ((isWalkable || isWindy) && (parent == null || parent.IsReachableFrom(start)));
        }
    }
}
