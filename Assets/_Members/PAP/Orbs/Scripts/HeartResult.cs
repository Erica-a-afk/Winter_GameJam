using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>섬의 심장인 부서진 돌고리. 짝이 되는 구슬의 퍼즐을 풀면 조각이 맞춰지고, 그 구슬이 꽂혀 있는 동안 돈다.</summary>
    public class HeartResult : YardResult
    {
        private const float JoinTime = 1.1f;
        private const float JoinGap = 0.16f;
        private const float SpinTime = 14f;

        [SerializeField] private MergeSite site;
        [SerializeField] private OrbTheme theme;
        [Tooltip("다 맞춰진 자리에 놓인 채 저장된 조각들")]
        [SerializeField] private Transform[] pieces;
        [Tooltip("조각이 저마다 떨어져 있던 자리")]
        [SerializeField] private Transform[] fallen;
        [Tooltip("다 맞춰지면 도는 고리")]
        [SerializeField] private Transform ring;

        private Vector3[] places;
        private Quaternion[] turns;
        private bool isWhole;
        private Tween spin;

        /// <summary>어느 심장이든 깨어나거나 잠들 때</summary>
        public static event Action Changed;
        public bool IsAwake => isWhole && site.Current == theme;

        private void Awake()
        {
            places = new Vector3[pieces.Length];
            turns = new Quaternion[pieces.Length];
            for (int i = 0; i < pieces.Length; i++)
            {
                (places[i], turns[i]) = (pieces[i].localPosition, pieces[i].localRotation);
                pieces[i].SetPositionAndRotation(fallen[i].position, fallen[i].rotation);
            }

            site.Changed += Refresh;
        }

        protected override IEnumerator Run()
        {
            for (int i = 0; i < pieces.Length; i++)
            {
                pieces[i].DOLocalMove(places[i], JoinTime).SetDelay(i * JoinGap).SetEase(Ease.InOutCubic).SetLink(gameObject);
                pieces[i].DOLocalRotateQuaternion(turns[i], JoinTime).SetDelay(i * JoinGap).SetEase(Ease.InOutCubic).SetLink(gameObject);
            }

            yield return new WaitForSeconds(JoinTime + pieces.Length * JoinGap);
            isWhole = true;
            Refresh();
        }

        private void Refresh()
        {
            if (IsAwake) spin ??= ring.DOLocalRotate(new Vector3(0f, 360f, 0f), SpinTime, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1).SetLink(gameObject);
            else
            {
                spin?.Kill();
                spin = null;
            }

            Changed?.Invoke();
        }
    }
}
