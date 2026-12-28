using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 얼음에 덮인 석판. 용암을 부으면 얼음이 녹아 네 섬의 봉화를 켜라는 그림이 드러난다.
    /// 봉화가 켜지면 그림 속 그 섬의 불꽃도 빛난다.
    /// </summary>
    public class FrozenTablet : MonoBehaviour, IPourTarget
    {
        private const float MeltTime = 3.2f;
        private static readonly int MeltId = Shader.PropertyToID("_Melt");

        [SerializeField] private Renderer ice;
        [SerializeField] private ParticleSystem steam;
        [Tooltip("그림 속 불꽃. 봉화와 같은 차례로 넣는다")]
        [SerializeField] private GameObject[] flames;

        public event Action Melting;

        /// <summary>얼음이 걷혀 그림이 보이는지.</summary>
        public bool IsRevealed { get; private set; }

        public bool Accepts(JarContent content) => !IsRevealed && content == JarContent.Lava;

        public void Pour(JarContent content)
        {
            IsRevealed = true;
            Melting?.Invoke();
        }

        public void LightFlame(int index) => flames[index].SetActive(true);

        public IEnumerator Melt()
        {
            steam.Play();
            var block = new MaterialPropertyBlock();
            yield return DOVirtual.Float(0f, 1f, MeltTime, melt =>
            {
                block.SetFloat(MeltId, melt);
                ice.SetPropertyBlock(block);
            }).SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
            ice.gameObject.SetActive(false);
        }
    }
}
