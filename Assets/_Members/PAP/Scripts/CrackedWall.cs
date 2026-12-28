using UnityEngine;

namespace PAP
{
    /// <summary>금 간 벽. 항아리로 맞히면 무너져 길이 열린다.</summary>
    public class CrackedWall : MonoBehaviour, IHittable
    {
        [SerializeField] private Rubble rubble;
        [SerializeField] private WalkZone zone;

        private bool isBroken;

        public void Hit(Vector3 from)
        {
            if (isBroken) return;
            isBroken = true;
            zone.SetOpen(true);
            rubble.Scatter(from);
        }
    }
}
