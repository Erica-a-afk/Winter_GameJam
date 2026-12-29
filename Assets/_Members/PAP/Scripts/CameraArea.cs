using Unity.Cinemachine;
using UnityEngine;

namespace PAP
{
    /// <summary>고정 카메라 하나와 그 카메라가 맡은 구역.</summary>
    public class CameraArea : MonoBehaviour
    {
        private const float BodyHeight = 0.4f;
        // 등에 업은 것까지 보여야 한다. 몸에 붙은 물건은 가린 것으로 치지 않는다
        private const float ShellHeight = 0.9f, BodyRoom = 0.8f;

        [SerializeField] private BoxCollider area;
        [SerializeField] private CinemachineCamera shot;
        [Tooltip("실내나 퍼즐 판. 안에 있는 동안에는 늘 이 카메라를 쓴다")]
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

        /// <summary>벼랑이나 문이 가리지 않고 거북이가 보이는지.</summary>
        public bool Sees(Vector3 point) => Sees(shot.transform.position, point);

        public static bool Sees(Vector3 eye, Vector3 point)
        {
            Vector3 way = point + Vector3.up * ShellHeight - eye;
            return !Physics.Raycast(eye, way, way.magnitude - BodyRoom, 1, QueryTriggerInteraction.Ignore);
        }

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
