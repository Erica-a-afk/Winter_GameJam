using System.Collections.Generic;
using UnityEngine;

namespace PAP.Orbs.EditorTools
{
    /// <summary>섬 하나를 다 짓고 나서 씬에서 서로 이어야 하는 것들.</summary>
    public class IsleParts
    {
        /// <summary>구슬 순서대로, 꽂으면 솟는 땅</summary>
        public readonly OrbWorlds[] Worlds = new OrbWorlds[5];
        /// <summary>판 열다섯. 저마다 어느 구슬의 것인지 스스로 안다</summary>
        public readonly List<MergePuzzle> Puzzles = new List<MergePuzzle>();
        public readonly List<IslandEffect> Effects = new List<IslandEffect>();
        /// <summary>던지는 곳과 건너편 섬의 이름</summary>
        public readonly List<(LaunchSpot Spot, string Target)> Launches = new List<(LaunchSpot, string)>();
        public Transform Seat, Refuge;
        /// <summary>날아온 구슬을 받는 둥지. 던진 섬의 이름으로 찾는다</summary>
        public readonly Dictionary<string, Transform> Nests = new Dictionary<string, Transform>();
        /// <summary>처음부터 이 섬에 놓여 있는 구슬의 자리. 없으면 null</summary>
        public Transform Treasure;
        /// <summary>그 구슬을 가둔 우리. 없으면 null</summary>
        public OrbGate Cage;
        /// <summary>조각 셋을 모아 깨우는 섬의 심장</summary>
        public HeartResult Heart;
    }
}
