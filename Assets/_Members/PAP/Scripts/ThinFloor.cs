using System.Collections;
using UnityEngine;

namespace PAP
{
    /// <summary>지하동굴을 덮은 넓은 얼음 바닥. 항아리 무게가 실리면 통째로 꺼지고, 그 구멍이 동굴로 내려가는 길이 된다.</summary>
    public class ThinFloor : MonoBehaviour
    {
        private const float CrackTime = 0.7f;

        [SerializeField] private IceShards shards;
        [Tooltip("바닥이 꺼진 뒤에 켜지는, 동굴로 떨어지는 구멍")]
        [SerializeField] private GameObject hole;

        private bool isBroken;

        public void Break(Vector3 from)
        {
            if (isBroken) return;
            isBroken = true;
            StartCoroutine(Collapse(from));
        }

        private IEnumerator Collapse(Vector3 from)
        {
            shards.Shake(CrackTime);
            yield return new WaitForSeconds(CrackTime);
            hole.SetActive(true);
            shards.Fall(from);
        }
    }
}
