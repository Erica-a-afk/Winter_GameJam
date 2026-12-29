using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 첫 조작을 키 그림으로 알린다. 뭍에 다 오르면 화면 아래에 WASD가, 첫 구슬 곁에 서면 같은 자리에 스페이스가 뜬다.
    /// 하나만 눌러 봐도 바로 사라져 다시 나오지 않는다.
    /// </summary>
    public class KeyGuide : MonoBehaviour
    {
        private const float FadeInTime = 0.35f, FadeOutTime = 0.12f;
        private const float OrbReach = 2.6f;
        private const float PressScale = 0.9f;
        // 스페이스 그림은 눌러 보라고 스스로 눌렸다 올라온다
        private const float TapTime = 0.45f;

        [SerializeField] private Turtle turtle;
        [SerializeField] private WorldOrb orb;
        [SerializeField] private CanvasGroup walk;
        [SerializeField] private CanvasGroup grab;
        [SerializeField] private RectTransform grabKey;

        private bool isStarted, isWalkKnown, isGrabKnown, isNear;

        private void Awake() => walk.alpha = grab.alpha = 0f;

        /// <summary>거북이가 뭍에 다 올라 움직일 수 있게 되었다.</summary>
        public void Begin()
        {
            isStarted = true;
            Fade(walk, true);
            grabKey.DOScale(PressScale, TapTime).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }

        private void LateUpdate()
        {
            if (!isStarted) return;
            ShowWalk();
            ShowGrab();
        }

        private void ShowWalk()
        {
            if (isWalkKnown) return;
            if (turtle.MoveWish == Vector3.zero) return;
            isWalkKnown = true;
            Fade(walk, false);
        }

        private void ShowGrab()
        {
            bool isPicked = turtle.IsCarrying;
            bool isClose = !isGrabKnown && !isPicked && orb.CanPickUp && Vector3.Distance(turtle.transform.position, orb.transform.position) < OrbReach;
            if (isClose != isNear)
            {
                isNear = isClose;
                Fade(grab, isNear);
            }

            // 업어 봤으면 다 안 것이다
            if (isPicked) isGrabKnown = true;
            if (isGrabKnown && isWalkKnown) enabled = false;
        }

        private void Fade(CanvasGroup group, bool isShown)
        {
            group.DOKill();
            group.DOFade(isShown ? 1f : 0f, isShown ? FadeInTime : FadeOutTime).SetEase(Ease.OutSine).SetLink(gameObject);
        }
    }
}
