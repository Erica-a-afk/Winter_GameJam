using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>샘에서 이어진 물길 칸을 가까운 것부터 채운다.</summary>
    public static class ChannelFlow
    {
        /// <summary>물이 한 칸 나아가는 데 걸리는 시간</summary>
        public const float Delay = 0.16f;

        // 북, 동, 남, 서. links의 비트 순서와 같다
        private static readonly Vector2Int[] Ways = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

        /// <summary>isPlugged인 칸에는 물이 들어가지도 넘치지도 않는다. 가장 먼 칸까지의 거리를 돌려준다.</summary>
        public static int Run(ChannelTile[] tiles, ChannelTile source, ChannelTile[] sinks, Func<Vector2Int, bool> isPlugged, out bool isLeaking)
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
                    if (next != null && isPlugged(next.Cell)) continue;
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
                tile.SetWet(isWet, depth * Delay);
                tile.Spill(ends.TryGetValue(tile, out Vector3 way) ? way : Vector3.zero);
            }

            return depths.Values.Max();
        }
    }
}
