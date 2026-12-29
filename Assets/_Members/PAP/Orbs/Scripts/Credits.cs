using System.Collections;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 마지막 장면 다음의 크레딧. 한 사람마다 섬 하나씩, 먼저 구슬 땅이 솟아 맞물리는 풍경에 이름이 뜨고, 이어서 그 섬에서 풀었던 판을 가까이 비춘다.
    /// 구슬은 이미 모두 심장에 들어가 있으므로 땅은 구슬 없이 저절로 솟는다.
    /// </summary>
    public class Credits : MonoBehaviour
    {
        private const float WideTime = 10f, CloseTime = 7.5f, LastTime = 9f;
        // 화면이 열리고 이만큼 지나 땅이 솟고, 땅이 떠오르는 동안 이름이 뜬다
        private const float RisePause = 0.8f, NamePause = 2.2f, LastPause = 1.2f;
        // 음악이 잦아드는 동안 검은 화면에 머문다
        private const float SilenceTime = 3f;
        // 비추는 동안 카메라가 도는 각도와 다가가는 정도. 섬마다 번갈아 반대로 돈다
        private const float WideTurn = 7f, WideCloser = 0.09f, CloseTurn = 5f, CloseCloser = 0.13f, LastTurn = 6f;
        private const float WideShadow = 220f, CloseShadow = 80f, LastShadow = 420f;
        // 넓은 풍경에서는 안개가 가까이서 짙어지지 않게 멀리 민다
        private const float WideAir = 6f, LastAir = 14f;
        private const float WideFov = 36f, LastFov = 40f;
        private const int ShotPriority = 60;

        [SerializeField] private IslandCamera islandCamera;
        [SerializeField] private CinemachineCamera shot;
        [SerializeField] private Soundscape soundscape;
        [SerializeField] private WorldAir air;
        [Tooltip("하늘과 글자. 크레딧이 나올 때만 켠다")]
        [SerializeField] private GameObject stage;
        [Tooltip("비추는 차례대로")]
        [SerializeField] private Island[] isles;
        [SerializeField] private MergeSite[] sites;
        [Tooltip("그 섬에서 푼 판이 없을 때 솟을 땅")]
        [SerializeField] private OrbTheme[] orbs;
        [Tooltip("섬마다 풍경을 비추는 카메라 자리")]
        [SerializeField] private Transform[] views;
        [SerializeField] private CreditCard[] cards;
        [SerializeField] private Transform lastView;
        [SerializeField] private CreditCard lastCard;

        private Tween drift;

        /// <summary>화면이 덮여 있을 때 부른다. 끝나면 다시 덮여 있다.</summary>
        public IEnumerator Play(ScreenFade fade)
        {
            stage.SetActive(true);
            for (int i = 0; i < isles.Length; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                OrbTheme orb = sites[i].FavoriteOf(orbs[i]);
                Vector3 middle = isles[i].transform.position;
                yield return Cut(isles[i], views[i], middle, WideFov, WideShadow, WideAir);
                Drift(middle, WideTurn * side, WideCloser, WideTime);
                yield return fade.Reveal();
                yield return new WaitForSeconds(RisePause);
                sites[i].Perform(orb);
                yield return new WaitForSeconds(NamePause);
                cards[i].Appear();
                yield return new WaitForSeconds(WideTime - RisePause - NamePause);
                yield return cards[i].Leave();
                yield return fade.Cover();

                Vector3 board = sites[i].ShowpieceOf(orb);
                CinemachineCamera close = isles[i].FindFacing(board).Shot;
                yield return Cut(isles[i], close.transform, board, close.Lens.FieldOfView, CloseShadow, 1f);
                Drift(board, -CloseTurn * side, CloseCloser, CloseTime);
                yield return fade.Reveal();
                yield return new WaitForSeconds(CloseTime);
                yield return fade.Cover();
            }

            Vector3 sea = lastView.position + lastView.forward * lastView.localScale.z;
            yield return Cut(null, lastView, sea, LastFov, LastShadow, LastAir);
            Drift(sea, LastTurn, 0f, LastTime);
            yield return fade.Reveal();
            yield return new WaitForSeconds(LastPause);
            lastCard.Appear();
            yield return new WaitForSeconds(LastTime - LastPause);
            soundscape.EndMusic();
            yield return lastCard.Leave();
            yield return fade.Cover();
            yield return new WaitForSeconds(SilenceTime);
        }

        // 덮인 동안 카메라와 소리와 공기를 다음 자리로 옮긴다
        private IEnumerator Cut(Island isle, Transform view, Vector3 middle, float fov, float shadow, float airReach)
        {
            drift?.Kill();
            shot.transform.SetPositionAndRotation(view.position, view.rotation);
            LensSettings lens = shot.Lens;
            lens.FieldOfView = fov;
            shot.Lens = lens;
            shot.Priority = ShotPriority;
            soundscape.Show(isle);
            air.Jump(middle, airReach);
            yield return islandCamera.Stage(shadow);
        }

        // 비추는 곳을 가운데 두고 천천히 돌며 다가간다. 화면이 덮이는 동안에도 멈추지 않게 조금 더 길게 움직인다
        private void Drift(Vector3 middle, float turn, float closer, float time)
        {
            Transform eye = shot.transform;
            Vector3 look = eye.eulerAngles;
            float distance = Vector3.Dot(middle - eye.position, eye.forward);
            Vector3 target = eye.position + eye.forward * distance;
            void Place(float t)
            {
                Quaternion turned = Quaternion.Euler(look.x, look.y + turn * (t - 0.5f), 0f);
                eye.SetPositionAndRotation(target - turned * Vector3.forward * (distance * (1f - closer * t)), turned);
            }

            Place(0f);
            drift = DOVirtual.Float(0f, 1f, time + 3f, Place).SetEase(Ease.Linear).SetLink(gameObject);
        }
    }
}
