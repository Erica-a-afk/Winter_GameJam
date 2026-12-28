using System.Collections;
using UnityEngine;

namespace PAP
{
    /// <summary>강의 둑이 무너지면 사막에 물이 밀려드는 장면으로 이어 준다.</summary>
    public class FloodStory : MonoBehaviour
    {
        private const float SpillPause = 2.4f;

        [SerializeField] private Dam dam;
        [SerializeField] private DesertBloom bloom;
        [SerializeField] private Cutscene damScene;
        [SerializeField] private Cutscene desertScene;

        private void OnEnable() => dam.Broken += Begin;
        private void OnDisable() => dam.Broken -= Begin;

        private void Begin() => StartCoroutine(Play());

        private IEnumerator Play()
        {
            yield return damScene.Play(Wait());
            yield return desertScene.Play(bloom.Play());
        }

        private static IEnumerator Wait()
        {
            yield return new WaitForSeconds(SpillPause);
        }
    }
}
