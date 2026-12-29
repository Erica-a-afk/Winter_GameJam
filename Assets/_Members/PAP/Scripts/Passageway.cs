using System;
using UnityEngine;

namespace PAP
{
    /// <summary>땅 위와 지하를 잇는 계단이나 구멍. 거북이가 들어서면 건너편으로 옮겨 가고, 빠진 항아리도 그리로 떨어진다.</summary>
    public class Passageway : MonoBehaviour
    {
        public static event Action<Passageway> Entered;

        [SerializeField] private Island destination;
        [Tooltip("건너편에서 거북이가 나타나는 자리")]
        [SerializeField] private Transform arrival;
        [Tooltip("계단이 아니라 구멍이라 위에서 떨어진다")]
        [SerializeField] private bool isDrop;
        [Tooltip("낮은 굴이라 맨몸으로만 기어든다. 항아리는 들고도 던져서도 못 넣는다")]
        [SerializeField] private bool isNarrow;

        public Island Destination => destination;
        public Transform Arrival => arrival;
        public bool IsDrop => isDrop;

        private void OnTriggerEnter(Collider other)
        {
            if (isNarrow) return;
            if (other.TryGetComponent(out Turtle _)) Entered?.Invoke(this);
            else if (other.TryGetComponent(out Carryable item) && !item.IsHeld) item.SendTo(destination, arrival.position);
        }

        // 굴 앞에서 항아리를 내려놓아도 바로 들어갈 수 있게 머무는 동안 계속 본다
        private void OnTriggerStay(Collider other)
        {
            if (isNarrow && other.TryGetComponent(out Turtle turtle) && !turtle.IsCarrying) Entered?.Invoke(this);
        }
    }
}
