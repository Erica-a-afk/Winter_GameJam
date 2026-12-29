using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>사막 구슬을 꽂으면 물이 말라 바닥이 드러나고, 빼면 다시 찬다. 마른 동안에만 바닥으로 내려갈 수 있다.</summary>
    public class LakeEffect : IslandEffect
    {
        private const float DrainTime = 3f;
        private const float DrainDepth = 1.9f;

        [Tooltip("수위가 오르내리는 물")]
        [SerializeField] private Transform[] pools;
        [Tooltip("마르면 끊기는 폭포와 물보라")]
        [SerializeField] private GameObject[] falls;
        [Tooltip("물이 있을 때와 마른 때의 거북이 벽")]
        [SerializeField] private GameObject wetWall;
        [SerializeField] private GameObject dryWall;

        private bool isDry;

        public override bool WillChange(OrbTheme? next) => (next == OrbTheme.Desert) != isDry;

        public override IEnumerator Change(OrbTheme? next)
        {
            isDry = next == OrbTheme.Desert;
            if (isDry) SetFalls(false);
            else
            {
                wetWall.SetActive(true);
                dryWall.SetActive(false);
                foreach (Transform pool in pools) pool.gameObject.SetActive(true);
            }

            foreach (Transform pool in pools) pool.DOLocalMoveY(isDry ? -DrainDepth : 0f, DrainTime).SetEase(Ease.InOutSine).SetLink(gameObject);
            yield return new WaitForSeconds(DrainTime);
            if (!isDry)
            {
                SetFalls(true);
                yield break;
            }

            foreach (Transform pool in pools) pool.gameObject.SetActive(false);
            dryWall.SetActive(true);
            wetWall.SetActive(false);
        }

        private void SetFalls(bool isFlowing)
        {
            foreach (GameObject fall in falls) fall.SetActive(isFlowing);
        }
    }
}
