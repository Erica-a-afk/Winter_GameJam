using System;
using UnityEngine;

namespace PAP
{
    /// <summary>바닥이 보이지 않는 지하 틈. 여기 빠진 항아리는 던지기 전으로 되돌아간다.</summary>
    public class Abyss : MonoBehaviour
    {
        public static event Action<Carryable> Swallowed;

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Carryable item) && !item.IsHeld) Swallowed?.Invoke(item);
        }
    }
}
