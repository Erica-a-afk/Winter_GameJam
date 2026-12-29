using System.Collections;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 굴을 막은 언 돌무더기. 바위를 실은 무거운 수레가 멀리서 굴러와 들이받아야 무너지고, 가벼운 수레는 튕겨 돌아간다.
    /// 뚫리기 전에는 틈으로 찬 바람이 샌다.
    /// </summary>
    public class RailPlug : RailStop
    {
        private const int RunUp = 3;
        private const float BreakPause = 0.5f;

        [SerializeField] private Rubble rubble;
        [Tooltip("벽 틈에서 새어 나오는 찬 바람. 얼음 동굴 쪽 벽에만 있다")]
        [SerializeField] private ParticleSystem draft;
        [Tooltip("벽 너머 구역. 다른 길로 열리면 비워 둔다")]
        [SerializeField] private WalkZone zone;

        public override IEnumerator Meet(Cart cart, Vector3 way, int rolled)
        {
            cart.Bump(way);
            if (!cart.IsHeavy || rolled < RunUp)
            {
                Outcome = RailOutcome.Bounce;
                yield break;
            }

            IsPassed = true;
            Outcome = RailOutcome.Continue;
            if (draft != null) draft.Stop();
            if (zone != null) zone.OpenShortcut();
            rubble.Scatter(cart.transform.position);
            yield return new WaitForSeconds(BreakPause);
        }
    }
}
