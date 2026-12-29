using System.Collections;
using UnityEngine;

namespace PAP
{
    /// <summary>수레가 막힌 자리에 닿은 뒤에 벌어지는 일.</summary>
    public enum RailOutcome
    {
        /// <summary>그 앞에 멈춘다</summary>
        Stay,
        /// <summary>온 길로 튕겨 돌아간다</summary>
        Bounce,
        /// <summary>길이 뚫려 계속 굴러간다</summary>
        Continue,
        /// <summary>수레가 길의 일부가 되어 사라진다</summary>
        Used,
        /// <summary>헛되이 떨어져서 처음 자리로 돌아온다</summary>
        Lost
    }

    /// <summary>레일 위의 특별한 칸. 수레가 이 칸에 들어오려 할 때 무엇을 할지 정한다.</summary>
    public abstract class RailStop : MonoBehaviour
    {
        [SerializeField] private RailYard yard;
        [SerializeField] private Vector2Int cell;

        public Vector2Int Cell => cell;
        /// <summary>다 풀려서 이제 보통 레일처럼 지나가는지</summary>
        public bool IsPassed { get; protected set; }
        public RailOutcome Outcome { get; protected set; }

        protected Vector3 Place => yard.PlaceOf(cell);

        /// <summary>rolled는 이 앞까지 쉬지 않고 굴러온 칸 수.</summary>
        public abstract IEnumerator Meet(Cart cart, Vector3 way, int rolled);
    }
}
