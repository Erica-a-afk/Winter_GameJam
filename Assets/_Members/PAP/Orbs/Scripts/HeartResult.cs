using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 섬의 심장인 부서진 돌고리. 조각은 이음매 셋의 창살 우리에 나뉘어 갇혀 있다.
    /// 세 우리를 모두 열면 고리가 온전해지고, 섬에 어느 구슬이든 꽂혀 있는 동안 돈다.
    /// </summary>
    public class HeartResult : MonoBehaviour
    {
        private const int Parts = 3;
        private const float LiftHeight = 5f, LiftTime = 0.8f;
        private const float FallHeight = 7f, JoinTime = 1.2f, JoinGap = 0.2f;
        private const float SpinTime = 14f;

        [SerializeField] private MergeSite site;
        [Tooltip("다 맞춰진 자리에 놓인 채 저장된 조각들. 둘씩 한 우리에 갇혀 있다")]
        [SerializeField] private Transform[] pieces;
        [Tooltip("조각이 저마다 갇혀 있는 자리")]
        [SerializeField] private Transform[] fallen;
        [Tooltip("다 맞춰지면 도는 고리")]
        [SerializeField] private Transform ring;
        [SerializeField] private Cutscene scene;

        private Vector3[] places;
        private Quaternion[] turns;
        private int gathered;
        private Tween spin;

        /// <summary>어느 심장이든 깨어나거나 잠들 때</summary>
        public static event Action Changed;
        public bool IsAwake => gathered == Parts && site.Current != null;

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

        /// <summary>우리에서 풀려난 조각이 떠오른다.</summary>
        public IEnumerator Lift(int part)
        {
            for (int i = part; i < pieces.Length; i += Parts) pieces[i].DOMoveY(LiftHeight, LiftTime).SetRelative().SetEase(Ease.InCubic).SetLink(gameObject);
            yield return new WaitForSeconds(LiftTime);
        }

        /// <summary>떠오른 조각이 고리로 내려와 맞물린다.</summary>
        public IEnumerator Gather(int part) => scene.Play(Join(part));

        private IEnumerator Join(int part)
        {
            float delay = 0f;
            for (int i = part; i < pieces.Length; i += Parts, delay += JoinGap)
            {
                pieces[i].localPosition = places[i] + Vector3.up * FallHeight;
                pieces[i].DOLocalMove(places[i], JoinTime).SetDelay(delay).SetEase(Ease.InOutCubic).SetLink(gameObject);
                pieces[i].DOLocalRotateQuaternion(turns[i], JoinTime).SetDelay(delay).SetEase(Ease.InOutCubic).SetLink(gameObject);
            }

            yield return new WaitForSeconds(JoinTime + delay);
            gathered++;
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
