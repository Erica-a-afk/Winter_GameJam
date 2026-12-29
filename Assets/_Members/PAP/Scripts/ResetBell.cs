using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>되돌리는 발판 뒤에 매달린 종. 판이 처음으로 돌아가면 좌우로 흔들리며 울린다.</summary>
    public class ResetBell : MonoBehaviour
    {
        // 소리는 종이 처음 한쪽 끝까지 흔들린 때에 한 번 울린다. 박자를 바꾸면 소리 파일도 함께 바꿔야 한다
        private const float Beat = 1.6f;
        private const float SwingTime = 2.4f, SwingAngle = 25f, Damping = 1.7f;
        // 추는 종보다 조금 늦게, 더 크게 흔들린다
        private const float ClapperLag = 0.09f, ClapperAngle = 17f;

        [Tooltip("들보에 매달린 축에서 도는 종")]
        [SerializeField] private Transform bell;
        [SerializeField] private Transform clapper;

        private Tween swinging;

        public void Ring()
        {
            swinging?.Kill();
            SoundPlayer.Play(Sound.Bell, transform.position);
            swinging = DOVirtual.Float(0f, SwingTime, SwingTime, Swing).SetEase(Ease.Linear).SetLink(gameObject).OnKill(() => Swing(SwingTime));
        }

        private void Swing(float time)
        {
            bell.localRotation = Quaternion.Euler(0f, 0f, SwingAngle * Sway(time));
            clapper.localRotation = Quaternion.Euler(0f, 0f, ClapperAngle * Sway(time - ClapperLag));
        }

        // 갈수록 잦아들다가 끝에서 딱 멈춘다
        private static float Sway(float time) =>
            time <= 0f ? 0f : Mathf.Sin(time * Beat * Mathf.PI * 2f) * Mathf.Exp(-time * Damping) * Mathf.Clamp01((SwingTime - time) * 3f);
    }
}
