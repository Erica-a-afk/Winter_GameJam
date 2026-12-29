using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>섬의 땅. 꽂힌 구슬에 따라 눈이 덮이거나 모래가 깔리므로 발소리도 함께 바뀐다.</summary>
    public class IsleGround : MonoBehaviour, IStepSound
    {
        // 차례는 OrbTheme과 같다
        private static readonly Sound[] Steps = { Sound.StepGrass, Sound.StepSand, Sound.StepGrass, Sound.StepSnow, Sound.StepAsh };

        [SerializeField] private OrbTheme theme;
        [SerializeField] private MergeSite site;

        public Sound Step => Steps[(int)(site.Current ?? theme)];
    }
}
