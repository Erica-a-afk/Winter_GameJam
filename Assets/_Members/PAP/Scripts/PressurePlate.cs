using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>거북이나 물건이 올라가 있는 동안만 문을 여는 발판.</summary>
    public class PressurePlate : MonoBehaviour
    {
        private const float PressDepth = 0.11f;
        private const float PressDuration = 0.18f;

        [SerializeField] private BoxCollider sensor;
        [Tooltip("문이 오르내리는 자리. 거북이가 서 있으면 닫지 않는다")]
        [SerializeField] private BoxCollider doorway;
        [Tooltip("문 안쪽 방. 거북이나 항아리가 안에 있으면 갇히지 않게 닫지 않는다")]
        [SerializeField] private BoxCollider room;
        [SerializeField] private Transform plate;
        [SerializeField] private LiftGate gate;

        // 방 전체를 살피므로 벽과 바닥까지 모두 담을 만큼 넉넉해야 한다
        private static readonly Collider[] Found = new Collider[64];
        private bool isPressed;

        private void FixedUpdate()
        {
            bool pressed = HasWeight(sensor);
            if (pressed == isPressed || (!pressed && (HasWeight(doorway) || HasWeight(room)))) return;
            isPressed = pressed;
            plate.DOKill();
            plate.DOLocalMoveY(pressed ? -PressDepth : 0f, PressDuration).SetLink(gameObject);
            gate.SetOpen(pressed);
        }

        /// <summary>그 자리에 거북이나 물건이 있는지.</summary>
        public static bool HasWeight(BoxCollider area) => Has(area, true);

        /// <summary>그 자리에 거북이가 있는지. 항아리는 치지 않는다.</summary>
        public static bool HasTurtle(BoxCollider area) => Has(area, false);

        private static bool Has(BoxCollider area, bool countsItems)
        {
            Transform box = area.transform;
            int count = Physics.OverlapBoxNonAlloc(box.TransformPoint(area.center), area.size * 0.5f, Found, box.rotation);
            for (int i = 0; i < count; i++)
            {
                if (Found[i].TryGetComponent(out Turtle _) || (countsItems && Found[i].TryGetComponent(out Carryable _))) return true;
            }

            return false;
        }
    }
}
