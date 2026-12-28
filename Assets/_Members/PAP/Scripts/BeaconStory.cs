using System.Collections;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 얼음 섬의 석판과 네 섬의 봉화를 잇는다. 석판의 얼음이 녹으면 봉화 네 개가 그려진 그림이 드러나고,
    /// 봉화가 켜질 때마다 그림 속 불꽃도 켜진다. 네 개가 모두 켜지면 거대 거북이가 깨어난다.
    /// </summary>
    public class BeaconStory : MonoBehaviour
    {
        private const float FlamePause = 0.9f;
        private const float TabletPause = 0.7f;

        [SerializeField] private Beacon[] beacons;
        [Tooltip("봉화마다 하나씩, 켜지는 모습을 비추는 카메라")]
        [SerializeField] private Cutscene[] beaconScenes;
        [SerializeField] private FrozenTablet tablet;
        [SerializeField] private Cutscene tabletScene;
        [SerializeField] private WorldTurtle worldTurtle;
        [Tooltip("다섯 섬이 모두 거북이 등 위라는 것이 보이는 먼 카메라")]
        [SerializeField] private Cutscene endingScene;
        [SerializeField] private IslandCamera islandCamera;

        private int litCount;

        private void Awake()
        {
            for (int i = 0; i < beacons.Length; i++)
            {
                int index = i;
                beacons[i].Lit += () => StartCoroutine(ShowBeacon(index));
            }

            tablet.Melting += () => StartCoroutine(tabletScene.Play(tablet.Melt()));
        }

        private IEnumerator ShowBeacon(int index)
        {
            litCount++;
            yield return beaconScenes[index].Play(Wait(FlamePause));

            // 그림을 아직 못 봤다면 얼음 속에서 조용히 켜 둔다. 녹였을 때 이미 켠 봉화가 한눈에 보인다
            if (tablet.IsRevealed) yield return tabletScene.Play(LightFlame(index));
            else tablet.LightFlame(index);

            if (litCount < beacons.Length) yield break;
            islandCamera.PrepareEnding();
            yield return endingScene.Hold(worldTurtle.Wake());
        }

        private IEnumerator LightFlame(int index)
        {
            tablet.LightFlame(index);
            yield return new WaitForSeconds(TabletPause);
        }

        private static IEnumerator Wait(float seconds)
        {
            yield return new WaitForSeconds(seconds);
        }
    }
}
