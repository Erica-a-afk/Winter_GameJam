using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>두 섬을 잇는 좁은 굴을 막은 금 간 덩이. 한쪽을 항아리로 깨면 건너편까지 함께 무너져 굴이 뚫린다.</summary>
    public class BurrowPlug : MonoBehaviour, IHittable
    {
        private const float ShakeTime = 0.35f;
        private const float ShakeDistance = 0.05f;

        [SerializeField] private Rubble rubble;
        [Tooltip("뚫린 뒤에 켜지는 굴 입구")]
        [SerializeField] private GameObject way;
        [Tooltip("굴 반대쪽 끝을 막은 덩이")]
        [SerializeField] private BurrowPlug other;

        [Tooltip("이쪽에서는 맞혀도 들썩이기만 하고, 반대쪽에서만 깨진다")]
        [SerializeField] private bool isFirm;

        private bool isOpen;

        public void Hit(Vector3 from)
        {
            if (isOpen) return;
            if (isFirm)
            {
                rubble.transform.DOComplete();
                rubble.transform.DOShakePosition(ShakeTime, ShakeDistance, 24).SetLink(gameObject);
                return;
            }

            Open(from);
            // 건너편 조각은 굴 안쪽에서 밀려 나온다
            other.Open(other.transform.position + other.transform.forward);
        }

        private void Open(Vector3 from)
        {
            isOpen = true;
            way.SetActive(true);
            rubble.Scatter(from);
        }
    }
}
