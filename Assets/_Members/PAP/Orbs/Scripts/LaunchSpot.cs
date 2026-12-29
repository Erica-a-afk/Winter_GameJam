using System.Collections.Generic;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>해협 너머의 섬과 마주 보는 물가. 바다 쪽을 보고 던지면 바로 건너편 물가에 떨어진다. 건너편에도 똑같은 자리가 있어 되던질 수 있다. 거북이는 헤엄쳐 따라간다.</summary>
    public class LaunchSpot : MonoBehaviour
    {
        private const float Reach = 5.6f;
        private const float Facing = 0.2f;

        private static readonly List<LaunchSpot> Spots = new List<LaunchSpot>();

        [Tooltip("구슬이 떨어지는 자리")]
        [SerializeField] private Transform landing;

        public Transform Landing => landing;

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
