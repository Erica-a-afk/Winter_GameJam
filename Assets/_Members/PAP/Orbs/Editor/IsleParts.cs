using System.Collections.Generic;
using UnityEngine;

namespace PAP.Orbs.EditorTools
{
    /// <summary>섬 하나를 다 짓고 나서 씬에서 서로 이어야 하는 것들.</summary>
    public class IsleParts
    {
        /// <summary>구슬 순서대로. 아직 없는 짝은 null</summary>
        public readonly OrbWorlds[] Worlds = new OrbWorlds[5];
        public readonly List<IslandEffect> Effects = new List<IslandEffect>();
        /// <summary>던지는 곳과 건너편 섬의 이름</summary>
        public readonly List<(LaunchSpot Spot, string Target)> Launches = new List<(LaunchSpot, string)>();
        public Transform Seat, Refuge, Nest;
        /// <summary>처음부터 이 섬에 놓여 있는 구슬의 자리. 없으면 null</summary>
        public Transform Treasure;
    }
}
