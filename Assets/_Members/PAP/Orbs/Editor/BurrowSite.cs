using System.Collections.Generic;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 거북이 굴 하나. 섬에서 가장 자주 오가는 먼 두 곳, 구슬 받침과 던지는 돌마루를 잇는다.
    /// 뒷문(g3)을 연 판은 그 뒷문에서 가까운 돌마루로, 지름길(s)을 연 판은 남은 돌마루로 통하는 굴을 함께 연다.
    /// </summary>
    public class BurrowSite
    {
        /// <summary>입구가 차지하는 둘레와, 드나드는 앞자리까지의 거리</summary>
        public const float Radius = 2.3f, Front = 2.8f;

        // 받침 곁, 돌마루 곁의 입구. 위에서 본 지도로 고른 자리다. 앞(남쪽)이 트이고, 길을 덮지 않고, 길에서 걸어 닿는다
        private static readonly Dictionary<string, BurrowSite[]> All = new Dictionary<string, BurrowSite[]>
        {
            ["Plain"] = new[] { new BurrowSite("g3", V(-11.7f, 6.4f), V(6.8f, -34.3f)) },
            ["Desert"] = new[] { new BurrowSite("g3", V(13.1f, 3.9f), V(54.6f, -6f)), new BurrowSite("s", V(11.1f, 13.4f), V(2.2f, 22.3f)) },
            ["River"] = new[] { new BurrowSite("g3", V(-4.5f, 3f), V(34.1f, 26.9f)), new BurrowSite("s", V(-11f, 3.5f), V(-36.7f, -4.1f)) },
            ["Ice"] = new[] { new BurrowSite("g3", V(-1.5f, 4f), V(-32.1f, 22f)), new BurrowSite("s", V(-10f, -14.5f), V(-17f, -25f)) },
            ["Volcano"] = new[] { new BurrowSite("g3", V(-4f, 4.5f), V(-28.5f, -22f)), new BurrowSite("s", V(-9.5f, 0.5f), V(38.6f, -19f)) }
        };

        public readonly string Opener;
        /// <summary>받침 곁, 돌마루 곁</summary>
        public readonly Vector2[] Mouths;

        private BurrowSite(string opener, params Vector2[] mouths) => (Opener, Mouths) = (opener, mouths);

        public static BurrowSite[] Of(IslandPlan plan) => All[Straits.NameOf(plan)];
    }
}
