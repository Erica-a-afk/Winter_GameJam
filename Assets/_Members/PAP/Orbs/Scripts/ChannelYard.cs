using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>강 구슬의 퍼즐. 돌 수로를 돌려 샘의 물을 모든 나가는 곳까지 잇는다. 새는 데가 하나라도 있으면 풀리지 않는다.</summary>
    public class ChannelYard : MergePuzzle
    {
        // 북, 동, 남, 서. links의 비트 순서와 같다
        private static readonly Vector2Int[] Ways = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
        private const float FlowDelay = 0.16f;
        private const float SolvePause = 0.7f;

        [SerializeField] private ChannelTile[] tiles;
        [Tooltip("물이 솟는 칸")]
        [SerializeField] private ChannelTile source;
        [Tooltip("물이 닿아야 하는 칸")]
        [SerializeField] private ChannelTile[] sinks;

        private bool isMoving;
        private bool isLeaking;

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

        public void Turn(ChannelTile tile)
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
                yield return new WaitForSeconds(depth * FlowDelay + SolvePause);
                Solve();
            }

            isMoving = false;
        }

        // 샘에서 이어진 칸을 가까운 것부터 채운다. 가장 먼 칸까지의 거리를 돌려준다
        private int Flow()
        {
            var depths = new Dictionary<ChannelTile, int> { [source] = 0 };
            var queue = new Queue<ChannelTile>();
            queue.Enqueue(source);
            var ends = new Dictionary<ChannelTile, Vector3>();
            while (queue.Count > 0)
            {
                ChannelTile tile = queue.Dequeue();
                for (int i = 0; i < 4; i++)
                {
                    if ((tile.Links & (1 << i)) == 0) continue;
                    ChannelTile next = tiles.FirstOrDefault(other => other.Cell == tile.Cell + Ways[i]);
                    if (next == null || (next.Links & (1 << ((i + 2) % 4))) == 0)
                    {
                        if (!sinks.Contains(tile) && tile != source) ends[tile] = new Vector3(Ways[i].x, 0f, Ways[i].y);
                        continue;
                    }

                    if (depths.ContainsKey(next)) continue;
                    depths[next] = depths[tile] + 1;
                    queue.Enqueue(next);
                }
            }

            isLeaking = ends.Count > 0;
            foreach (ChannelTile tile in tiles)
            {
                bool isWet = depths.TryGetValue(tile, out int depth);
                tile.SetWet(isWet, depth * FlowDelay);
                tile.Spill(ends.TryGetValue(tile, out Vector3 way) ? way : Vector3.zero);
            }

            return depths.Values.Max();
        }
    }
}
