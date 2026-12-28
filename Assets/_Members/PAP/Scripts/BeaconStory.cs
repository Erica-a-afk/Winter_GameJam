using System.Collections;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 봉화가 켜질 때마다 빙벽의 등잔에 불이 옮겨붙는 것을 비춘다.
    /// 네 개가 모두 켜지고 빙벽이 녹으면 거대 거북이가 깨어나는 결말로 이어 준다.
    /// </summary>
    public class BeaconStory : MonoBehaviour
    {
        private const float FlamePause = 0.9f;
        private const float LampPause = 0.7f;

        [SerializeField] private Beacon[] beacons;
        [Tooltip("봉화마다 하나씩, 켜지는 모습을 비추는 카메라")]
        [SerializeField] private Cutscene[] beaconScenes;
        [SerializeField] private GlacierWall glacier;
        [SerializeField] private Cutscene glacierScene;
        [SerializeField] private FrozenGiant giant;
        [SerializeField] private Cutscene giantScene;
        [SerializeField] private WorldTurtle worldTurtle;
        [Tooltip("다섯 섬이 모두 거북이 등 위라는 것이 보이는 먼 카메라")]
        [SerializeField] private Cutscene endingScene;
        [SerializeField] private IslandCamera islandCamera;

        private void Awake()
        {
            for (int i = 0; i < beacons.Length; i++)
            {
                Cutscene scene = beaconScenes[i];
                beacons[i].Lit += () => StartCoroutine(ShowLamp(scene));
            }

            glacier.Melting += () => StartCoroutine(PlayEnding());
        }

        private IEnumerator ShowLamp(Cutscene beaconScene)
        {
            yield return beaconScene.Play(Wait(FlamePause));
            yield return glacierScene.Play(LightLamp());
        }

        private IEnumerator LightLamp()
        {
            glacier.LightLamp();
            yield return new WaitForSeconds(LampPause);
        }

        private IEnumerator PlayEnding()
        {
            yield return glacierScene.Play(glacier.Melt());
            yield return giantScene.Play(giant.Wake());
            islandCamera.PrepareEnding();
            yield return endingScene.Hold(worldTurtle.Wake());
        }

        private static IEnumerator Wait(float seconds)
        {
            yield return new WaitForSeconds(seconds);
        }
    }
}
