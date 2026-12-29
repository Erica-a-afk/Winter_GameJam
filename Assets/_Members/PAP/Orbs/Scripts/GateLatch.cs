using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>안쪽에서만 풀리는 빗장. 다른 길로 돌아 올라와 문 안쪽에 서면 문이 열려, 그 뒤로는 지름길이 된다.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class GateLatch : MonoBehaviour
    {
        [SerializeField] private OrbGate gate;

        public bool IsOpen => gate.IsOpen;

        /// <summary>저장해 둔 대로 이미 열려 있다.</summary>
        public void OpenNow() => gate.OpenNow();

        private void OnTriggerEnter(Collider touch)
        {
            if (!gate.IsOpen && touch.TryGetComponent(out Turtle _)) gate.StartCoroutine(gate.Open());
        }
    }
}
