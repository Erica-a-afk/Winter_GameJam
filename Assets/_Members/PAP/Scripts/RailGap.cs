using System.Collections;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 레일이 끊긴 구덩이나 용암. 수레를 빠뜨려 메우면 그 위로 길이 난다.
    /// 필요한 것을 싣지 않은 수레는 헛되이 떨어졌다가 처음 자리로 돌아온다.
    /// </summary>
    public class RailGap : RailStop
    {
        [Tooltip("싣고 와야 하는 것. Empty면 아무 수레나 빠뜨리면 된다")]
        [SerializeField] private JarContent needed;
        [Tooltip("수레가 가라앉는 깊이")]
        [SerializeField] private float depth;
        [SerializeField] private RisingPath path;
        [Tooltip("길이 나는 것을 비추는 화면. 바로 눈앞이면 비워 둔다")]
        [SerializeField] private Cutscene cutscene;
        [Tooltip("용암 줄기가 끊기면 함께 식는 바람 구멍. 없으면 비워 둔다")]
        [SerializeField] private VentPlug vent;

        public override IEnumerator Meet(Cart cart, Vector3 way, int rolled)
        {
            yield return cart.Tumble(Place + Vector3.down * depth, way);
            // 바위 수레는 하나뿐이라 구덩이에 버리지 않는다
            if (cart.IsHeavy || (needed != JarContent.Empty && cart.Content != needed))
            {
                Outcome = RailOutcome.Lost;
                yield break;
            }

            yield return cutscene != null ? cutscene.Play(path.Rise()) : path.Rise();
            if (vent != null) yield return vent.Cool();
            IsPassed = true;
            Outcome = RailOutcome.Used;
        }
    }
}
