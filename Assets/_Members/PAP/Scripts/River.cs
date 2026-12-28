using UnityEngine;

namespace PAP
{
    /// <summary>강 표면. 빠진 돌이 따라 흘러갈 물길과 강 끝에서 나올 자리를 가진다.</summary>
    public class River : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private Transform landing;

        public Vector3 Landing => landing.position;

        /// <summary>돌이 빠진 곳에서 강 끝까지 이어지는 물길.</summary>
        public Vector3[] GetPathFrom(Vector3 position)
        {
            int nearest = 0;
            float nearestDistance = float.MaxValue;
            for (int i = 0; i < waypoints.Length; i++)
            {
                Vector3 offset = waypoints[i].position - position;
                offset.y = 0f;
                if (offset.sqrMagnitude >= nearestDistance) continue;
                nearestDistance = offset.sqrMagnitude;
                nearest = i;
            }

            int first = Mathf.Min(nearest + 1, waypoints.Length - 1);
            var path = new Vector3[waypoints.Length - first];
            for (int i = 0; i < path.Length; i++) path[i] = waypoints[first + i].position;
            return path;
        }
    }
}
