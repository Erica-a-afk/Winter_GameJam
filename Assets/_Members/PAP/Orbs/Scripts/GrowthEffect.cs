using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>정해진 구슬을 꽂은 동안 섬 전체에 돋아나는 것. 벼랑에 걸친 뿌리처럼 밟고 오르는 길이 되기도 한다.</summary>
    public class GrowthEffect : IslandEffect
    {
        private const float PieceTime = 0.6f;
        private const float Spread = 2.2f;
        // 이만큼 돋을 때마다 바스락거린다
        private const int SoundStep = 9;

        [SerializeField] private OrbTheme theme;
        [Tooltip("돋는 차례대로")]
        [SerializeField] private Transform[] pieces;
        [Tooltip("뿌리를 밟고 오르는 바닥. 꾸미는 풀이면 비워 둔다")]
        [SerializeField] private Collider deck;
        [SerializeField] private Collider blocker;

        private Vector3[] sizes;
        private bool isGrown;

        private void Awake()
        {
            sizes = new Vector3[pieces.Length];
            for (int i = 0; i < pieces.Length; i++)
            {
                sizes[i] = pieces[i].localScale;
                pieces[i].gameObject.SetActive(false);
            }
        }

        public override bool WillChange(OrbTheme? next) => (next == theme) != isGrown;

        public override IEnumerator Change(OrbTheme? next)
        {
            isGrown = next == theme;
            if (deck != null && !isGrown) SetPath(false);
            for (int i = 0; i < pieces.Length; i++)
            {
                Transform piece = pieces[i];
                int order = isGrown ? i : pieces.Length - 1 - i;
                bool isShown = isGrown;
                piece.DOKill();
                if (i % SoundStep == 0) DOVirtual.DelayedCall(Spread * order / pieces.Length, () => SoundPlayer.Play(Sound.Grow, piece.position)).SetLink(gameObject);
                if (isShown)
                {
                    piece.localScale = sizes[i] * 0.01f;
                    piece.gameObject.SetActive(true);
                }

                piece.DOScale(isShown ? sizes[i] : sizes[i] * 0.01f, PieceTime).SetDelay(Spread * order / pieces.Length).SetEase(isShown ? Ease.OutBack : Ease.InSine)
                    .SetLink(gameObject).OnComplete(() => piece.gameObject.SetActive(isShown));
            }

            yield return new WaitForSeconds(Spread + PieceTime);
            if (deck != null && isGrown) SetPath(true);
        }

        private void SetPath(bool isOpen)
        {
            deck.enabled = isOpen;
            blocker.enabled = !isOpen;
        }
    }
}
