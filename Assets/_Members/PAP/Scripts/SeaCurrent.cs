using System.Collections.Generic;
using UnityEngine;

namespace PAP
{
    /// <summary>해협을 건너는 해류. 여기 빠진 항아리는 그대로 건너편 섬으로 떠내려간다.</summary>
    public class SeaCurrent : MonoBehaviour
    {
        private const float Radius = 10f;

        private static readonly List<SeaCurrent> Currents = new List<SeaCurrent>();

        [SerializeField] private Island destination;
        [Tooltip("건너편 섬에서 항아리가 떠밀려 닿는 물가")]
        [SerializeField] private Transform shore;

        public Island Destination => destination;
        public Vector3 Shore => shore.position;

        private void OnEnable() => Currents.Add(this);
        private void OnDisable() => Currents.Remove(this);

        public static SeaCurrent At(Vector3 point)
        {
            foreach (SeaCurrent current in Currents)
            {
                Vector3 offset = point - current.transform.position;
                if (offset.x * offset.x + offset.z * offset.z < Radius * Radius) return current;
            }

            return null;
        }
    }
}
