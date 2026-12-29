using System.Collections.Generic;
using UnityEngine;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 판마다 되돌리는 발판이 놓이는 자리. 섬의 이름과 판의 이름으로 찾는다.
    /// 씬의 실제 모형과 판의 카메라로 재서 고른 자리다. 돌을 밀려고 서는 둘레를 비우고, 길과 바위와 우리를 비키고, 앞이 가려지지 않는다.
    /// 판의 칸이나 길, 카메라를 바꾸면 다시 재야 한다.
    /// </summary>
    public static class ResetSpots
    {
        public static readonly Dictionary<string, Dictionary<string, Vector2>> All = new Dictionary<string, Dictionary<string, Vector2>>
        {
            ["Plain"] = new Dictionary<string, Vector2>
            {
                ["aP"] = new Vector2(-31f, -3f),
                ["bP"] = new Vector2(2.3f, -9.9f),
                ["cP"] = new Vector2(-37.3f, 24f),
                ["aD"] = new Vector2(-33f, -1.8f),
                ["bD"] = new Vector2(2.3f, -9.9f),
                ["cD"] = new Vector2(-37.3f, 23.8f),
                ["aR"] = new Vector2(-28f, -0.8f),
                ["bR"] = new Vector2(2.3f, -9.9f),
                ["cR"] = new Vector2(-37.3f, 23.8f),
                ["aI"] = new Vector2(-32.3f, -1.8f),
                ["bI"] = new Vector2(2.3f, -9.9f),
                ["cI"] = new Vector2(-37.3f, 28.3f),
                ["aV"] = new Vector2(-32.8f, -2.3f),
                ["bV"] = new Vector2(2.3f, -9.9f),
                ["cV"] = new Vector2(-37.3f, 24f)
            },
            ["Desert"] = new Dictionary<string, Vector2>
            {
                ["aP"] = new Vector2(-10.2f, -1f),
                ["bP"] = new Vector2(20.6f, -8.2f),
                ["cP"] = new Vector2(-35f, 1.4f),
                ["aD"] = new Vector2(-7f, -9f),
                ["bD"] = new Vector2(25f, -13f),
                ["cD"] = new Vector2(-33f, 15f),
                ["aR"] = new Vector2(5f, -13f),
                ["bR"] = new Vector2(29f, -13f),
                ["cR"] = new Vector2(-38.6f, 7.4f),
                ["aI"] = new Vector2(-7f, -7f),
                ["bI"] = new Vector2(23f, -13f),
                ["cI"] = new Vector2(-43f, 7f),
                ["aV"] = new Vector2(-7.8f, -7.4f),
                ["bV"] = new Vector2(24.2f, -5.4f),
                ["cV"] = new Vector2(-41f, 11f)
            },
            ["River"] = new Dictionary<string, Vector2>
            {
                ["aP"] = new Vector2(-9.4f, -8.6f),
                ["bP"] = new Vector2(23f, -11.8f),
                ["cP"] = new Vector2(-27.4f, 14.6f),
                ["aD"] = new Vector2(7f, -12.2f),
                ["bD"] = new Vector2(23f, -11.8f),
                ["cD"] = new Vector2(-23.8f, 22.6f),
                ["aI"] = new Vector2(-9.4f, -7f),
                ["bI"] = new Vector2(23f, -11.8f),
                ["cI"] = new Vector2(-27.4f, 14.6f),
                ["aV"] = new Vector2(-9.4f, -7.4f),
                ["bV"] = new Vector2(40.6f, -0.2f),
                ["cV"] = new Vector2(-11f, 15f)
            },
            ["Ice"] = new Dictionary<string, Vector2>
            {
                ["aP"] = new Vector2(13.4f, -12.6f),
                ["bP"] = new Vector2(-21f, -12.2f),
                ["cP"] = new Vector2(17.8f, 22.6f),
                ["aD"] = new Vector2(15f, -7f),
                ["bD"] = new Vector2(-37f, -1f),
                ["cD"] = new Vector2(19.8f, 23f),
                ["aR"] = new Vector2(13.4f, -12.6f),
                ["bR"] = new Vector2(-21f, -12.2f),
                ["cR"] = new Vector2(17.8f, 22.6f),
                ["aV"] = new Vector2(13.4f, -13f),
                ["bV"] = new Vector2(-21f, -12.2f),
                ["cV"] = new Vector2(17.8f, 22.6f)
            },
            ["Volcano"] = new Dictionary<string, Vector2>
            {
                ["aP"] = new Vector2(-3.8f, -18.4f),
                ["bP"] = new Vector2(-39.4f, 3.8f),
                ["cP"] = new Vector2(12.6f, 26.8f),
                ["aD"] = new Vector2(13f, -13.2f),
                ["bD"] = new Vector2(-26.6f, 5.8f),
                ["cD"] = new Vector2(16.2f, 25.6f),
                ["aR"] = new Vector2(12.6f, -3.2f),
                ["bR"] = new Vector2(-39.4f, 3.8f),
                ["cR"] = new Vector2(13.4f, 27.2f),
                ["aI"] = new Vector2(-3.8f, -18.4f),
                ["bI"] = new Vector2(-39.4f, 3.8f),
                ["cI"] = new Vector2(13.8f, 27.6f)
            }
        };
    }
}
