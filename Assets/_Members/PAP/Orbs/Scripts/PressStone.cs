using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 선로 끝의 돌 누름쇠. 수레가 끝까지 달려와 들이받는다. 바위를 실은 수레면 금빛 머리가 돌 속으로 밀려 들어가 그대로 박히고,
    /// 빈 수레면 움찔했다가 도로 밀어낸다.
    /// </summary>
    public class PressStone : MonoBehaviour
    {
        /// <summary>선 칸에서 머리에 닿을 때까지 수레가 더 달리는 거리</summary>
        public const float Gap = 0.55f;
        /// <summary>머리가 돌 속으로 밀려 들어가는 깊이</summary>
        public const float Depth = 0.42f;

        private const float PressTime = 0.38f;
        private const float LightDepth = 0.1f, LightTime = 0.26f;
        private const float ShakeDepth = 0.07f, ShakeTime = 0.35f;
        // 눌린 것을 보고 나서 다음 화면으로 넘어가게 하는 틈
        private const float Hold = 0.55f;

        [Tooltip("밀려 들어가는 금빛 머리와 쇠막대")]
        [SerializeField] private Transform head;
        [Tooltip("들이받으면 흔들리는 돌틀")]
        [SerializeField] private Transform frame;
        [SerializeField] private ParticleSystem dust;

        public bool IsPressed { get; private set; }

        /// <summary>저장해 둔 대로 머리가 이미 박혀 있다.</summary>
        public void PressNow()
        {
            if (IsPressed) return;
            IsPressed = true;
            // 머리는 늘 제 오른쪽으로 밀려 들어간다
            head.position += transform.right * Depth;
        }

        /// <summary>수레가 way 쪽으로 들이받는다. 끝나면 IsPressed로 눌렸는지 안다.</summary>
        public IEnumerator Take(Cart cart, Vector3 way)
        {
            if (IsPressed)
            {
                cart.Bump(way);
                yield break;
            }

            yield return cart.Nose(way * Gap).WaitForCompletion();
            cart.Bump(way);
            dust.Play();
            if (!cart.IsHeavy)
            {
                head.DOPunchPosition(head.parent.InverseTransformDirection(way) * LightDepth, LightTime, 2, 0.4f).SetLink(gameObject);
                yield return new WaitForSeconds(LightTime);
                yield return cart.Nose(-way * Gap).WaitForCompletion();
                yield break;
            }

            IsPressed = true;
            SoundPlayer.Play(Sound.PressIn, transform.position);
            frame.DOPunchPosition(frame.parent.InverseTransformDirection(way) * ShakeDepth, ShakeTime, 8, 0.6f).SetLink(gameObject);
            head.DOMove(way * Depth, PressTime).SetRelative().SetEase(Ease.OutCubic).SetLink(gameObject);
            yield return cart.Shove(way * Depth, PressTime).WaitForCompletion();
            dust.Play();
            yield return new WaitForSeconds(Hold);
        }
    }
}
