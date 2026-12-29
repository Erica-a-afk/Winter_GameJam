using System;
using System.Collections;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>강 구슬의 퍼즐. 돌 수로를 돌려 샘의 물을 모든 나가는 곳까지 잇는다. 새는 데가 하나라도 있으면 풀리지 않는다.</summary>
    public class ChannelYard : GridYard
    {
        private const float SolvePause = 0.7f;

        [SerializeField] private ChannelTile[] tiles;
        [Tooltip("물이 솟는 칸")]
        [SerializeField] private ChannelTile source;
        [Tooltip("물이 닿아야 하는 칸")]
        [SerializeField] private ChannelTile[] sinks;

        private bool isMoving;
        private bool isLeaking;

        public override bool IsStill => !isMoving;
        public override int[] Note() => tiles.Select(tile => tile.Turns).ToArray();

        protected override void Recall(int[] note)
        {
            for (int i = 0; i < tiles.Length; i++) tiles[i].SetTurns(note[i]);
        }

        protected override Transform[] Pieces => Array.Empty<Transform>();

        protected override void OnMerged() => Flow();

        protected override void OnParted()
        {
            isMoving = false;
            foreach (ChannelTile tile in tiles)
            {
                if (IsSolved)
                {
                    tile.SetWet(false, 0f);
                    tile.Spill(Vector3.zero);
                }
                else tile.Snap();
            }
        }

        public override void Turn(ChannelTile tile)
        {
            if (IsMerged && !isMoving && !IsSolved) StartCoroutine(TurnAndFlow(tile));
        }

        private IEnumerator TurnAndFlow(ChannelTile tile)
        {
            isMoving = true;
            yield return tile.Turn().WaitForCompletion();
            int depth = Flow();
            if (!isLeaking && sinks.All(sink => sink.IsWet))
            {
                yield return new WaitForSeconds(depth * ChannelFlow.Delay + SolvePause);
                Solve();
            }

            isMoving = false;
        }

        private int Flow() => ChannelFlow.Run(tiles, source, sinks, _ => false, out isLeaking);
    }
}
