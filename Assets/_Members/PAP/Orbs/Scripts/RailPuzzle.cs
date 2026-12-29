using System.Linq;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>사막 구슬의 퍼즐. 레일이 이어져 있는 동안에만 수레가 구른다.</summary>
    public class RailPuzzle : MergePuzzle
    {
        [SerializeField] private RailYard yard;
        [SerializeField] private Cart[] carts;
        [Tooltip("선로 끝의 누름쇠. 결과는 이것이 일으킨다")]
        [SerializeField] private ResultPlug plug;

        protected override Transform[] Pieces => carts.Select(cart => cart.transform).ToArray();

        // 수레는 처음 자리에서 다시 시작하고, 눌린 누름쇠만 남는다
        public override int[] Note() => new[] { plug.IsPressed ? 1 : 0 };

        protected override void Recall(int[] note)
        {
            if (note[0] == 1) plug.PressNow();
        }

        protected override void OnMerged() => yard.enabled = true;

        // 꺼지면 남은 수레가 처음 자리로 돌아간다
        protected override void OnParted() => yard.enabled = false;
    }
}
