using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>다섯 섬을 등에 업고 잠들어 있던 거대 거북이. 마지막에 바다에서 떠올라 눈을 뜬다.</summary>
    public class WorldTurtle : MonoBehaviour
    {
        private const float SleepDepth = 26f;
        private const float RiseTime = 6f;
        private const float EyeTime = 0.9f;
        private const float EyePause = 0.5f;
        private const float HeadTurn = 7f;
        private const float HeadTime = 4.5f;
        private const float PaddleAngle = 9f;
        private const float PaddleTime = 3.2f;

        [SerializeField] private Transform head;
        [Tooltip("눈을 덮고 있는 눈꺼풀")]
        [SerializeField] private Transform[] lids;
        [Tooltip("왼쪽과 오른쪽이 번갈아 오는 지느러미")]
        [SerializeField] private Transform[] flippers;

        public IEnumerator Wake()
        {
            gameObject.SetActive(true);
            yield return transform.DOLocalMoveY(-SleepDepth, RiseTime).From().SetEase(Ease.OutCubic).SetLink(gameObject).WaitForCompletion();
            yield return new WaitForSeconds(EyePause);

            foreach (Transform lid in lids) lid.DOScale(new Vector3(1f, 0f, 1f), EyeTime).SetEase(Ease.InOutSine).SetLink(gameObject);
            yield return new WaitForSeconds(EyeTime);

            head.DOLocalRotate(new Vector3(0f, HeadTurn, 0f), HeadTime).SetRelative().SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
            for (int i = 0; i < flippers.Length; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                flippers[i].DOLocalRotate(new Vector3(0f, side * PaddleAngle, 0f), PaddleTime).SetRelative().SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
            }
        }
    }
}
