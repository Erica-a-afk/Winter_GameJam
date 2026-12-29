using System.Collections;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>거북이 굴의 한쪽 입구. 창살이 걷힌 뒤 걸어 들어가면 짝인 입구로 곧바로 나온다. 업은 구슬도 함께 지나간다.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class Burrow : MonoBehaviour
    {
        [SerializeField] private Burrow other;
        [SerializeField] private OrbGate gate;
        [Tooltip("땅 밑으로 사라지는 안쪽. 땅 높이다")]
        [SerializeField] private Transform inside;
        [Tooltip("나와서 서는 자리. 밖을 바라본다")]
        [SerializeField] private Transform exit;

        private bool isUsed;

        private void OnTriggerStay(Collider touch)
        {
            if (isUsed || !gate.IsClear || !touch.TryGetComponent(out Turtle turtle) || turtle.MoveWish == Vector3.zero) return;
            StartCoroutine(Carry(turtle));
        }

        private IEnumerator Carry(Turtle turtle)
        {
            isUsed = other.isUsed = true;
            yield return turtle.Burrow(inside.position, other.inside.position, other.exit.position, other.exit.rotation);
            isUsed = other.isUsed = false;
        }
    }
}
