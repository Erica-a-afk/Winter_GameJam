using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 강물이 들어온 뒤 사막의 마른 오아시스가 차오르는 장면.
    /// 물머리가 메마른 강을 따라 밀려오고, 바닥에 묻혀 있던 판자들이 떠올라 남쪽으로 가는 길이 된다.
    /// </summary>
    public class DesertBloom : MonoBehaviour
    {
        private const float FloodTime = 15f;
        // 물머리가 오아시스에 닿을 때
        private const float GreenDelay = 3f;
        // 땅이 살짝 촉촉해 보이는 정도로만 물들인다
        private const float GreenAmount = 0.45f;
        private const float GreenTime = 3.5f;
        // 물머리가 오아시스를 다 지나 판자가 뜰 만큼 물이 찰 때까지
        private const float RaftDelay = 2.6f;
        private static readonly int Bloom = Shader.PropertyToID("_Bloom");

        [SerializeField] private FlowFront flood;
        [SerializeField] private RisingPath raft;
        [SerializeField] private Renderer terrain;

        private MaterialPropertyBlock block;

        private void Awake() => block = new MaterialPropertyBlock();

        public IEnumerator Play()
        {
            flood.Run(FloodTime);
            yield return new WaitForSeconds(GreenDelay);

            DOVirtual.Float(0f, GreenAmount, GreenTime, SetBloom).SetLink(gameObject);
            yield return new WaitForSeconds(RaftDelay);
            yield return raft.Rise();
        }

        private void SetBloom(float value)
        {
            block.SetFloat(Bloom, value);
            terrain.SetPropertyBlock(block);
        }
    }
}
