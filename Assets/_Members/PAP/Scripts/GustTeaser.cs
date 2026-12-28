using System.Collections;
using UnityEngine;

namespace PAP
{
    /// <summary>한 번도 맞히지 않은 바람개비를 이따금 돌풍으로 돌린다. 지나가던 거북이가 잎이 위로 떠오르는 모습을 보게 된다.</summary>
    public class GustTeaser : MonoBehaviour
    {
        private const float Pause = 3f;

        [SerializeField] private Pinwheel pinwheel;

        private IEnumerator Start()
        {
            while (!pinwheel.WasHit)
            {
                yield return pinwheel.Gust();
                yield return new WaitForSeconds(Pause);
            }
        }
    }
}
