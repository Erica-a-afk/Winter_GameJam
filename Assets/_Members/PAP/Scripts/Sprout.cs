using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 길목을 막고 있는 시든 덤불. 눈앞에서 물을 부으면 물이 메마른 땅에 스미고,
    /// 젖은 자리부터 바깥으로 풀이 번진다. 덤불은 물을 빨아올려 푸르게 자라며 길 위로 비켜난다.
    /// </summary>
    public class Sprout : MonoBehaviour, IPourTarget
    {
        private const float PuddleTime = 0.8f;
        private const float SoakDelay = 3f;
        private const float SoakTime = 2.2f;
        private const float SoakDepth = 0.14f;

        // 물이 스며 나가는 빠르기. 멀리 있는 풀일수록 늦게 돋는다
        private const float SpreadDelay = 0.3f;
        private const float SecondsPerMeter = 0.34f;
        private const float GrassTime = 0.75f;
        private const float WitherTime = 0.45f;
        private const float GroundTime = 3f;

        private const float StemDelay = 0.9f;
        private const float StemStagger = 0.13f;
        private const float StemTime = 1.5f;
        private const float StemStartWidth = 0.35f;
        private const float DrinkAngle = 5f;
        private const float DrinkTime = 0.16f;
        private const int DrinkCount = 4;
        private const float FlowerTime = 0.6f;
        private const float FlowerStagger = 0.06f;
        private static readonly int Bloom = Shader.PropertyToID("_Bloom");

        [SerializeField] private Cutscene cutscene;
        [Tooltip("시든 줄기와, 그 자리에서 자라나는 푸른 줄기. 같은 순서로 짝을 이룬다")]
        [SerializeField] private Transform[] witheredStems;
        [SerializeField] private Transform[] livingStems;
        [Tooltip("줄기가 다 자란 뒤 피는 꽃")]
        [SerializeField] private Transform[] flowers;
        [SerializeField] private Transform[] dryGrass;
        [SerializeField] private Transform[] freshGrass;
        [SerializeField] private Transform puddle;
        [SerializeField] private Renderer terrain;
        [SerializeField] private ParticleSystem splash;
        [SerializeField] private ParticleSystem leaves;
        [SerializeField] private Collider blocker;
        [Tooltip("덤불이 막고 있던 구역")]
        [SerializeField] private WalkZone zone;

        private MaterialPropertyBlock block;
        private bool isDone;

        public bool Accepts(JarContent content) => !isDone && content == JarContent.Water;

        public void Pour()
        {
            isDone = true;
            // 물은 닿는 순간 튀어야 하므로 카메라가 옮겨 가기 전에 쏟는다
            splash.Play();
            puddle.gameObject.SetActive(true);
            puddle.DOScale(new Vector3(0f, 1f, 0f), PuddleTime).From().SetEase(Ease.OutCubic).SetLink(gameObject);
            StartCoroutine(cutscene.Play(Grow()));
        }

        private IEnumerator Grow()
        {
            block = new MaterialPropertyBlock();
            puddle.DOLocalMoveY(-SoakDepth, SoakTime).SetRelative().SetDelay(SoakDelay).SetEase(Ease.InSine).SetLink(gameObject);
            DOVirtual.Float(0f, 1f, GroundTime, SetBloom).SetEase(Ease.OutSine).SetLink(gameObject);
            foreach (Transform tuft in dryGrass) tuft.DOScale(0f, WitherTime).SetDelay(DelayAt(tuft)).SetEase(Ease.InSine).SetLink(gameObject);
            foreach (Transform tuft in freshGrass) Raise(tuft, Vector3.zero, GrassTime, DelayAt(tuft));

            yield return new WaitForSeconds(StemDelay);
            for (int i = 0; i < livingStems.Length; i++) Revive(witheredStems[i], livingStems[i], i * StemStagger);
            yield return new WaitForSeconds(livingStems.Length * StemStagger + StemTime);

            leaves.Play();
            blocker.enabled = false;
            zone.SetOpen(true);
            for (int i = 0; i < flowers.Length; i++) Raise(flowers[i], Vector3.zero, FlowerTime, i * FlowerStagger);
            yield return new WaitForSeconds(flowers.Length * FlowerStagger + FlowerTime);
        }

        // 시든 줄기가 물을 빨아올리며 떨다가 사그라들고, 그 곁에서 푸른 줄기가 위로 뻗는다
        private void Revive(Transform withered, Transform living, float delay)
        {
            float drinkTime = DrinkTime * DrinkCount;
            DOTween.Sequence()
                .AppendInterval(delay)
                .Append(withered.DOLocalRotateQuaternion(withered.localRotation * Quaternion.Euler(0f, 0f, DrinkAngle), DrinkTime).SetEase(Ease.InOutSine).SetLoops(DrinkCount, LoopType.Yoyo))
                .Append(withered.DOScale(new Vector3(0.4f, 0f, 0.4f), WitherTime).SetEase(Ease.InBack))
                .SetLink(gameObject);
            Raise(living, new Vector3(StemStartWidth, 0f, StemStartWidth), StemTime - drinkTime * 0.5f, delay + drinkTime * 0.5f);
        }

        private void Raise(Transform plant, Vector3 from, float duration, float delay)
        {
            Vector3 grown = plant.localScale;
            plant.localScale = from;
            plant.gameObject.SetActive(true);
            plant.DOScale(grown, duration).SetDelay(delay).SetEase(Ease.OutBack).SetLink(gameObject);
        }

        // 물이 고인 자리에서 멀수록 늦다
        private float DelayAt(Transform plant)
        {
            Vector3 offset = plant.localPosition - puddle.localPosition;
            return SpreadDelay + new Vector2(offset.x, offset.z).magnitude * SecondsPerMeter;
        }

        private void SetBloom(float value)
        {
            block.SetFloat(Bloom, value);
            terrain.SetPropertyBlock(block);
        }
    }
}
