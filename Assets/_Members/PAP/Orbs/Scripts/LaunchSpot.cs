using System.Collections.Generic;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>건너편 섬으로 구슬을 던지는 곳. 이 위에서 바다 쪽을 보고 놓기만 하면 건너편 풀밭에 떨어진다.</summary>
    public class LaunchSpot : MonoBehaviour
    {
        private const float Reach = 3.4f;
        private const float Facing = 0.2f;

        private static readonly List<LaunchSpot> Spots = new List<LaunchSpot>();

        [Tooltip("구슬이 떨어지는 자리")]
        [SerializeField] private Transform landing;
        [Tooltip("두 섬과 그 사이 바다를 함께 비추는 화면")]
        [SerializeField] private Cutscene scene;

        public Transform Landing => landing;
        public Cutscene Scene => scene;

        private void OnEnable() => Spots.Add(this);
        private void OnDisable() => Spots.Remove(this);

        /// <summary>from에서 way를 보고 던지면 쓰이는 곳. 건너편이 아직 없으면 쓰지 않는다.</summary>
        public static LaunchSpot Find(Vector3 from, Vector3 way)
        {
            foreach (LaunchSpot spot in Spots)
            {
                Vector3 offset = from - spot.transform.position;
                offset.y = 0f;
                if (spot.landing != null && offset.magnitude < Reach && Vector3.Dot(spot.transform.forward, way) > Facing) return spot;
            }

            return null;
        }
    }
}
