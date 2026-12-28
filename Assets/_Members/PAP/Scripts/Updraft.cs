using System.Collections.Generic;
using UnityEngine;

namespace PAP
{
    /// <summary>바람개비에서 위로 부는 바람 기둥. 켜져 있는 동안 거북이와 빈 항아리를 띄운다.</summary>
    public class Updraft : MonoBehaviour
    {
        private const float Radius = 2.1f;
        private const float BaseMargin = 0.6f;
        private const float TopMargin = 1.5f;

        private static readonly List<Updraft> Blowing = new List<Updraft>();

        [Tooltip("바람을 타고 오를 수 있는 가장 높은 자리")]
        [SerializeField] private Transform top;
        [Tooltip("빈 항아리만 바람에 던졌을 때 내려앉는 위쪽 땅")]
        [SerializeField] private Transform landing;

        public Vector3 Top => top.position;
        public Vector3 Landing => landing.position;

        private void OnEnable() => Blowing.Add(this);
        private void OnDisable() => Blowing.Remove(this);

        /// <summary>그 자리에 불고 있는 바람. 없으면 null.</summary>
        public static Updraft At(Vector3 point)
        {
            foreach (Updraft wind in Blowing)
            {
                Vector3 offset = point - wind.transform.position;
                if (offset.y < -BaseMargin || point.y > wind.Top.y + TopMargin) continue;
                if (offset.x * offset.x + offset.z * offset.z < Radius * Radius) return wind;
            }

            return null;
        }
    }
}
