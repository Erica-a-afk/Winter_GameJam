using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 첫 조작을 키 그림으로 알린다. 뭍에 다 오르면 화면 아래에 WASD가, 첫 구슬 곁에 서면 구슬 위에 스페이스가 뜬다.
    /// 누르는 키는 그림도 함께 눌리고, 한 번 해 보면 사라져 다시 나오지 않는다.
    /// </summary>
    public class KeyGuide : MonoBehaviour
    {
        private const float FadeTime = 0.35f;
        // 이만큼 걸어 봐야 걷는 법을 안 것으로 친다
        private const float WalkTime = 1.6f;
        private const float OrbReach = 2.6f, OrbHeight = 1.15f;
        private const float PressScale = 0.88f, PressSpeed = 18f, PressPower = 0.5f;
        // 스페이스 그림은 눌러 보라고 스스로 눌렸다 올라온다
        private const float TapTime = 0.45f;

        [SerializeField] private Turtle turtle;
        [SerializeField] private WorldOrb orb;
        [SerializeField] private Camera view;
        [SerializeField] private CanvasGroup walk;
        [Tooltip("W, A, S, D 차례")]
        [SerializeField] private RectTransform[] walkKeys;
        [SerializeField] private CanvasGroup grab;
        [SerializeField] private RectTransform grabKey;

        private bool isStarted, isWalkKnown, isGrabKnown, isNear;
        private float walked;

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
            Vector3 wish = turtle.MoveWish;
            Press(walkKeys[0], wish.z > PressPower);
            Press(walkKeys[1], wish.x < -PressPower);
            Press(walkKeys[2], wish.z < -PressPower);
            Press(walkKeys[3], wish.x > PressPower);
            if (wish != Vector3.zero) walked += Time.deltaTime;
            if (walked < WalkTime) return;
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

            if (isNear) grab.transform.position = view.WorldToScreenPoint(orb.transform.position + Vector3.up * OrbHeight);
            // 업어 봤으면 다 안 것이다
            if (isPicked) isGrabKnown = true;
            if (isGrabKnown && isWalkKnown) enabled = false;
        }

        private static void Press(RectTransform key, bool isPressed) =>
            key.localScale = Vector3.one * Mathf.Lerp(key.localScale.x, isPressed ? PressScale : 1f, 1f - Mathf.Exp(-PressSpeed * Time.deltaTime));

        private void Fade(CanvasGroup group, bool isShown)
        {
            group.DOKill();
            group.DOFade(isShown ? 1f : 0f, FadeTime).SetEase(Ease.OutSine).SetLink(gameObject);
        }
    }
}
