using Unity.Cinemachine;
using UnityEngine;

namespace PAP
{
    /// <summary>고정 카메라 하나와 그 카메라가 맡은 구역.</summary>
    public class CameraArea : MonoBehaviour
    {
        private const float BodyHeight = 0.4f;

        [SerializeField] private BoxCollider area;
        [SerializeField] private CinemachineCamera shot;
        [Tooltip("벽에 둘러싸인 실내. 안에 있는 동안에는 늘 이 카메라를 쓴다")]
        [SerializeField] private bool isIndoor;

        public CinemachineCamera Shot => shot;
        public bool IsIndoor => isIndoor;

        /// <summary>구역 밖으로 벗어난 거리. 안에 있으면 0.</summary>
        public float DistanceTo(Vector3 point)
        {
            Bounds bounds = area.bounds;
            float x = Mathf.Max(0f, Mathf.Abs(point.x - bounds.center.x) - bounds.extents.x);
            float z = Mathf.Max(0f, Mathf.Abs(point.z - bounds.center.z) - bounds.extents.z);
            return new Vector2(x, z).magnitude;
        }

        /// <summary>이 카메라 화면에서 가장자리까지 남은 여유. 한가운데면 1, 가장자리면 0, 화면 밖이면 음수.</summary>
        public float GetMargin(Vector3 point, float aspect) => GetMargin(shot.transform.position, shot.transform.rotation, shot.Lens.FieldOfView, point, aspect);

        /// <summary>아직 놓지 않은 카메라의 여유도 잴 수 있게 위치와 각도로 계산한다.</summary>
        public static float GetMargin(Vector3 eye, Quaternion look, float fieldOfView, Vector3 point, float aspect)
        {
            Vector3 local = Quaternion.Inverse(look) * (point + Vector3.up * BodyHeight - eye);
            if (local.z <= 0f) return -1f;
            float half = local.z * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad);
            return 1f - Mathf.Max(Mathf.Abs(local.x) / (half * aspect), Mathf.Abs(local.y) / half);
        }
    }
}
