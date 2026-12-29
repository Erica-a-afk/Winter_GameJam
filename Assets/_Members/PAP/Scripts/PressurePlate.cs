using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>한 번 밟으면 눌린 채로 남아 문을 열어 두는 발판.</summary>
    public class PressurePlate : MonoBehaviour
    {
        private const float PressDepth = 0.11f;
        private const float PressDuration = 0.18f;

        [SerializeField] private BoxCollider sensor;
        [SerializeField] private Transform plate;
        [SerializeField] private LiftGate gate;

        // 방 전체를 살피므로 벽과 바닥까지 모두 담을 만큼 넉넉해야 한다
        private static readonly Collider[] Found = new Collider[64];
        private bool isPressed;

        private void FixedUpdate()
        {
            if (isPressed || !HasWeight(sensor)) return;
            isPressed = true;
            plate.DOLocalMoveY(-PressDepth, PressDuration).SetLink(gameObject);
            gate.SetOpen(true);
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
