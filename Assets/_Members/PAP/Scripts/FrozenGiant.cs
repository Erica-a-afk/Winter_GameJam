using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>빙벽 뒤에 얼어 있는 돌거북. 깨어나면 온 세계를 업은 거대 거북이도 함께 깨어난다.</summary>
    public class FrozenGiant : MonoBehaviour
    {
        private const float MeltTime = 2.4f;
        private const float ShakeTime = 1.1f;
        private const float ShakeAngle = 5f;
        private const float StretchHeight = 0.5f;
        private const float StretchTime = 0.9f;

        [SerializeField] private Transform ice;
        [SerializeField] private Transform giant;
        [SerializeField] private ParticleSystem steam;

        public IEnumerator Wake()
        {
            steam.Play();
            yield return ice.DOScale(new Vector3(1.1f, 0f, 1.1f), MeltTime).SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
            ice.gameObject.SetActive(false);
            yield return DOTween.Sequence()
                .Append(giant.DOShakeRotation(ShakeTime, new Vector3(0f, ShakeAngle, ShakeAngle), 14, 60f))
                .Append(giant.DOLocalMoveY(StretchHeight, StretchTime).SetRelative().SetEase(Ease.InOutSine).SetLoops(2, LoopType.Yoyo))
                .SetLink(gameObject)
                .WaitForCompletion();
        }
    }
}
