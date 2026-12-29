using System.Linq;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>사막 구슬의 퍼즐. 레일이 이어져 있는 동안에만 수레가 구른다.</summary>
    public class RailPuzzle : MergePuzzle
    {
        [SerializeField] private RailYard yard;
        [SerializeField] private Cart[] carts;

        protected override Transform[] Pieces => carts.Select(cart => cart.transform).ToArray();

        protected override void OnMerged() => yard.enabled = true;

        // 꺼지면 남은 수레가 처음 자리로 돌아간다
        protected override void OnParted() => yard.enabled = false;
    }
}
