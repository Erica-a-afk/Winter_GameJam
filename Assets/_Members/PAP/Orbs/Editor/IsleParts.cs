using System.Collections.Generic;
using UnityEngine;

namespace PAP.Orbs.EditorTools
{
    /// <summary>섬 하나를 다 짓고 나서 씬에서 서로 이어야 하는 것들.</summary>
    public class IsleParts
    {
        /// <summary>구슬 순서대로. 구슬을 꽂으면 솟는 땅과, 섬에 부서져 있다가 온전해지는 퍼즐</summary>
        public readonly OrbWorlds[] Worlds = new OrbWorlds[5];
        public readonly MergePuzzle[] Puzzles = new MergePuzzle[5];
        public readonly List<IslandEffect> Effects = new List<IslandEffect>();
        /// <summary>던지는 곳과 건너편 섬의 이름</summary>
        public readonly List<(LaunchSpot Spot, string Target)> Launches = new List<(LaunchSpot, string)>();
        public Transform Seat, Refuge, Nest;
        /// <summary>정해진 섬에서 날아온 구슬만 받는 둥지. 섬 이름으로 찾고, 없으면 Nest로 떨어진다</summary>
        public readonly Dictionary<string, Transform> Nests = new Dictionary<string, Transform>();
        /// <summary>처음부터 이 섬에 놓여 있는 구슬의 자리. 없으면 null</summary>
        public Transform Treasure;
        /// <summary>짝이 되는 구슬의 퍼즐로 깨우는 섬의 심장</summary>
        public HeartResult Heart;
    }
}
