using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬 다섯의 층, 비탈, 판 일흔다섯, 길. task/tools/layout의 계산 도구가 적은 파일이라 손으로 고치지 않는다.
    /// 층 F는 바닷가의 낮은 땅이다. 판의 이름은 이음매(a, b, c)와 구슬이고, 맨 뒤의 이름은 풀면 열리는 것이다. g1~g3과 s는 비탈의 문, orb는 새 구슬의 우리, shard는 심장 조각의 우리다.
    /// </summary>
    public static class Layouts
    {
        public static readonly Dictionary<string, IsleLayout> All = new Dictionary<string, IsleLayout>
        {
            ["Plain"] = new IsleLayout
            {
                Seat = V(-14.2f, 0.4f), Heart = V(-43.5f, 17f), HasSecondBurrow = false, HasLatches = false,
                Shards = new[] { V(-12.6f, -15.3f), V(15f, -5.5f), V(-37.5f, 18f) },
                Land = new[] { new Vector3(-25f, -10.5f, 16.5f), new Vector3(-8f, -2f, 15f), new Vector3(-36f, 8f, 17f), new Vector3(-44f, 18f, 13f), new Vector3(-26f, 21f, 13f), new Vector3(8f, -10f, 16f), new Vector3(4f, -28f, 11f), new Vector3(8f, 14f, 13f), new Vector3(-1f, 12f, 9.5f), new Vector3(16f, 20f, 8f), new Vector3(-41.5f, -7f, 9.5f), new Vector3(-9f, -24.5f, 6.5f) },
                Levels = new[]
                {
                    new Level("U", 8.6f, V(-70f, 8.8f), V(-40f, 8.6f), V(-16f, 9f), V(-15.6f, 20f), V(-16f, 50f), V(-70f, 50f)),
                    new Level("M", 5.4f, V(-5.6f, -16f), V(-5.6f, -6f), V(-5.4f, 3f), V(10f, 4f), V(40f, 5f), V(40f, -24.6f), V(14f, -24.4f), V(-5.6f, -24f))
                },
                Steps = new[]
                {
                    new Step("g1", "F", "M", V(-13f, -9f), V(-4f, -9f), 0.28f),
                    new Step("g2", "F", "U", V(-23f, -1.4f), V(-23f, 11.6f), 0.25f),
                    new Step("g3", "F", "M", V(3.6f, -26f), V(3.6f, -16.5f), 0.72f),
                    new Step("s", "F", "U", V(-3.5f, 14.4f), V(-17f, 14.4f), 0.78f)
                },
                Boards = new[]
                {
                    new Board("aP", BoardKind.Stones, OrbTheme.Plain, "F", new Rect(-30f, -14f, 14f, 10f), "g1") { Rows = new[] { " ..P..P", " ..S  .", ". .. ..", ".......", "....G  " } },
                    new Board("aD", BoardKind.Mix, OrbTheme.Desert, "F", new Rect(-30f, -14f, 14f, 10f), "shard") { Pair = "PD", Rows = new[] { ".......", ".......", ".......", ". .....", "......." }, Links = new[] { 2, 3, 7, 3, 3, 10, 4, 3, 10, 5, 3, 10, 6, 3, 8, 2, 4, 4, 2, 2, 7, 2, 1, 15, 2, 0, 1, 3, 2, 8, 3, 1, 8, 1, 1, 10, 0, 1, 2 }, Stones = new[] { new Vector2Int(5, 3) }, Carts = new[] { new Vector2Int(3, 1) }, Goal = new Vector2Int(6, 3) },
                    new Board("aR", BoardKind.Mix, OrbTheme.River, "F", new Rect(-30f, -14f, 14f, 10f), "shard") { Pair = "PR", Rows = new[] { ".......", ".......", ".......", ".... ..", ".... .." }, Stones = new[] { new Vector2Int(4, 1), new Vector2Int(5, 4) }, Cells = new[] { 0, 2, 2, 0, 1, 2, 13, 0, 1, 1, 9, 0, 0, 1, 6, 0, 0, 0, 3, 0, 1, 0, 10, 0, 2, 0, 11, 0, 3, 0, 8, 0, 2, 1, 6, 0, 3, 1, 9, 0, 3, 2, 6, 0, 4, 2, 10, 0, 1, 3, 3, 1, 0, 3, 3, 0, 0, 4, 6, 0, 1, 4, 9, 0 }, Spots = new[] { new Vector2Int(3, 0) } },
                    new Board("aI", BoardKind.Mix, OrbTheme.Ice, "F", new Rect(-30f, -14f, 14f, 10f), "shard") { Pair = "PI", Rows = new[] { "ii..#.G", " i.i#ii", "ii.. ..", "....iii", "...#iiG" }, Stones = new[] { new Vector2Int(2, 0), new Vector2Int(3, 1) } },
                    new Board("aV", BoardKind.Mix, OrbTheme.Volcano, "F", new Rect(-30f, -14f, 14f, 10f), "g2") { Pair = "PV", Rows = new[] { ".. o. .", ".Go. ..", "..o....", "..o....", "..o ..." }, Stones = new[] { new Vector2Int(5, 1), new Vector2Int(5, 2) } },
                    new Board("bP", BoardKind.Stones, OrbTheme.Plain, "M", new Rect(8f, -19.6f, 14f, 10f), "g3") { Rows = new[] { ". . ...", "S....G.", "..P ...", "..S.PG.", "...... " } },
                    new Board("bD", BoardKind.Mix, OrbTheme.Desert, "M", new Rect(8f, -19.6f, 14f, 10f), "shard") { Pair = "PD", Rows = new[] { ".......", ".......", " ......", ". .....", "......." }, Links = new[] { 0, 1, 2, 1, 1, 10, 2, 1, 10, 3, 1, 10, 4, 1, 10, 5, 1, 15, 6, 1, 8, 5, 2, 13, 5, 3, 5, 5, 4, 4, 4, 2, 10, 3, 2, 2, 5, 0, 1 }, Stones = new[] { new Vector2Int(0, 3) }, Carts = new[] { new Vector2Int(4, 2) }, Goal = new Vector2Int(6, 1) },
                    new Board("bR", BoardKind.Mix, OrbTheme.River, "M", new Rect(8f, -19.6f, 14f, 10f), "shard") { Pair = "PR", Rows = new[] { ".......", ".......", ".......", ".......", "......." }, Stones = new[] { new Vector2Int(1, 0), new Vector2Int(0, 0) }, Cells = new[] { 6, 4, 8, 0, 5, 4, 10, 0, 4, 4, 6, 0, 4, 3, 3, 0, 5, 3, 14, 0, 5, 2, 13, 0, 4, 2, 6, 0, 4, 1, 1, 0, 6, 3, 12, 0, 6, 2, 5, 0, 5, 1, 5, 0, 5, 0, 5, 0 }, Spots = new[] { new Vector2Int(4, 1) } },
                    new Board("bI", BoardKind.Mix, OrbTheme.Ice, "M", new Rect(8f, -19.6f, 14f, 10f), "shard") { Pair = "PI", Rows = new[] { " iiii..", "...i#..", ". .#Gii", ".#G iii", "....iii" }, Stones = new[] { new Vector2Int(2, 2), new Vector2Int(0, 2) } },
                    new Board("bV", BoardKind.Mix, OrbTheme.Volcano, "M", new Rect(8f, -19.6f, 14f, 10f), "shard") { Pair = "PV", Rows = new[] { ".... ..", "....o..", "....o. ", ".. .o.G", "... o.." }, Stones = new[] { new Vector2Int(0, 3), new Vector2Int(3, 1) } },
                    new Board("cP", BoardKind.Stones, OrbTheme.Plain, "U", new Rect(-34f, 18f, 14f, 10f), "shard") { Rows = new[] { ".......", "...... ", "... S.P", ".GH G .", ".. T.S." } },
                    new Board("cD", BoardKind.Mix, OrbTheme.Desert, "U", new Rect(-34f, 18f, 14f, 10f), "shard") { Pair = "PD", Rows = new[] { ".. ....", ".......", ".......", ".......", "......." }, Links = new[] { 1, 2, 7, 2, 2, 10, 3, 2, 10, 4, 2, 10, 5, 2, 14, 6, 2, 8, 1, 3, 15, 2, 3, 10, 3, 3, 10, 4, 3, 10, 5, 3, 8, 5, 1, 5, 5, 0, 1, 1, 4, 4, 0, 3, 2, 1, 1, 1 }, Stones = new[] { new Vector2Int(2, 1), new Vector2Int(5, 2) }, Carts = new[] { new Vector2Int(2, 3) }, Goal = new Vector2Int(6, 2) },
                    new Board("cR", BoardKind.Mix, OrbTheme.River, "U", new Rect(-34f, 18f, 14f, 10f), "shard") { Pair = "PR", Rows = new[] { ".......", "..... .", ".......", ".......", "......." }, Stones = new[] { new Vector2Int(0, 0) }, Cells = new[] { 0, 3, 2, 0, 1, 3, 10, 0, 2, 3, 5, 1, 3, 3, 11, 0, 3, 4, 3, 1, 2, 4, 10, 0, 1, 4, 2, 0, 4, 3, 9, 0, 4, 4, 6, 0, 5, 4, 12, 0 }, Spots = new[] { new Vector2Int(1, 4) } },
                    new Board("cI", BoardKind.Mix, OrbTheme.Ice, "U", new Rect(-34f, 18f, 14f, 10f), "shard") { Pair = "PI", Rows = new[] { ".G.....", "....## ", "..ii...", " .ii#..", "..i G.." }, Stones = new[] { new Vector2Int(5, 0), new Vector2Int(3, 1) } },
                    new Board("cV", BoardKind.Mix, OrbTheme.Volcano, "U", new Rect(-34f, 18f, 14f, 10f), "s") { Pair = "PV", Rows = new[] { "...o...", ".G.o..#", "...o ..", "...o...", "..Go. ." }, Stones = new[] { new Vector2Int(4, 1), new Vector2Int(5, 2), new Vector2Int(6, 0) } }
                },
                Trails = new[]
                {
                    new[] { V(-24f, -25f), V(-25f, -23f), V(-21f, -22f), V(-14f, -15f), V(-15f, -12f), V(-14.2f, -2f) },
                    new[] { V(23.07f, 21.73f), V(15f, 22f), V(9f, 16f), V(3f, 16f), V(-14.2f, -2f) },
                    new[] { V(-14.2f, -2f), V(-15f, -7f), V(-13f, -9f) },
                    new[] { V(-14.2f, -2f), V(-20f, -3f), V(-23f, -1.4f) },
                    new[] { V(-14.2f, -2f), V(-15f, -6f), V(-14f, -15f), V(-16f, -17f), V(-15f, -19f), V(-7f, -27f), V(2f, -28f), V(3.6f, -26f) },
                    new[] { V(-4f, -9f), V(3.6f, -16.5f) },
                    new[] { V(-14.2f, -2f), V(-1f, 12f), V(-3.5f, 14.4f) },
                    new[] { V(-23f, 11.6f), V(-19f, 16f), V(-17f, 14.4f) },
                    new[] { V(-23f, 11.6f), V(-25f, 14f), V(-43.5f, 14f) },
                    new[] { V(-14.2f, -2f), V(-15f, -6f), V(-14f, -15f), V(-16f, -17f), V(-15f, -19f), V(-7f, -27f), V(2f, -28f), V(2f, -35f), V(4.78f, -37.78f) },
                    new[] { V(-14.2f, -2f), V(-15f, -12f), V(-14f, -14f), V(-12f, -14f) },
                    new[] { V(-4f, -9f), V(2f, -13f), V(7f, -8f), V(12f, -8f), V(15f, -5.5f) },
                    new[] { V(-23f, 11.6f), V(-25f, 14f), V(-37f, 14f), V(-37.5f, 18f) },
                    new[] { V(-4f, -9f), V(2f, -13f), V(6.5f, -8f) },
                    new[] { V(-23f, 11.6f), V(-18.5f, 17.5f) }
                },
                Drops = new Vector2[][] { new[] { V(-28f, 10.6f), V(-28f, 5.4f) } },
                Brooks = new Brook[0],
                Ponds = new[] { new Vector3(13f, 11f, 3.4f) }
            },
            ["Desert"] = new IsleLayout
            {
                Seat = V(7.6f, 1.4f), Heart = V(-35f, -7.5f), Treasure = V(31f, -0.4f),
                Shards = new[] { V(-1f, -1.4f), V(24f, 0.6f), V(-31f, 1.6f) },
                Land = new[] { new Vector3(0f, -9f, 15f), new Vector3(-21f, -8f, 13f), new Vector3(-36f, -3f, 15f), new Vector3(-36f, 12f, 13f), new Vector3(20f, -5f, 15f), new Vector3(33f, 1f, 14f), new Vector3(46f, -4f, 9f), new Vector3(0f, 10f, 17f), new Vector3(-1f, 18f, 11f), new Vector3(19f, 12.5f, 6.5f), new Vector3(27f, 13f, 6.5f), new Vector3(38f, 12f, 6.5f), new Vector3(47f, 6.5f, 6.5f) },
                Levels = new[]
                {
                    new Level("U", 9f, V(-23f, -40f), V(-22.6f, 0f), V(-23f, 14f), V(-23f, 50f), V(-70f, 50f), V(-70f, -40f)),
                    new Level("M", 5.8f, V(16.6f, -40f), V(16.8f, 0f), V(17f, 8.4f), V(33f, 8.6f), V(42.6f, 8f), V(45.4f, 3f), V(48.4f, -1f), V(49f, -40f))
                },
                Steps = new[]
                {
                    new Step("g1", "F", "M", V(9.6f, -4.4f), V(18.6f, -4.4f), 0.28f),
                    new Step("g2", "F", "U", V(-11f, -5f), V(-24.5f, -5f), 0.25f),
                    new Step("g3", "F", "M", V(50f, -5f), V(41f, -5f), 0.72f),
                    new Step("s", "F", "U", V(-11f, 11.5f), V(-24.5f, 11.5f), 0.78f)
                },
                Boards = new[]
                {
                    new Board("aP", BoardKind.Mix, OrbTheme.Plain, "F", new Rect(-8f, -14f, 14f, 10f), "g1") { Pair = "PD", Rows = new[] { " . ....", ".......", ".......", ".......", "......." }, Links = new[] { 3, 3, 2, 4, 3, 15, 5, 3, 10, 6, 3, 8, 4, 2, 5, 4, 1, 5, 4, 0, 1, 4, 4, 14, 3, 4, 10, 2, 4, 10, 1, 4, 10, 0, 4, 2, 5, 4, 8 }, Stones = new[] { new Vector2Int(2, 2), new Vector2Int(0, 2) }, Carts = new[] { new Vector2Int(1, 4) }, Goal = new Vector2Int(6, 3) },
                    new Board("aD", BoardKind.Rails, OrbTheme.Desert, "F", new Rect(-8f, -14f, 14f, 10f), "g2") { Cells = new[] { 2, 0, 6, 0, 5, 0, 5, 4, 5, 0, 5, 1, 5, 3, 2, 3 }, Spots = new[] { new Vector2Int(2, 3), new Vector2Int(4, 3) }, Goal = new Vector2Int(6, 0) },
                    new Board("aR", BoardKind.Mix, OrbTheme.River, "F", new Rect(-8f, -14f, 14f, 10f), "shard") { Pair = "DR", Rows = new[] { "       ", "       ", "       ", "       ", "       " }, Links = new[] { 4, 4, 12, 4, 3, 5, 4, 2, 5, 4, 1, 1, 1, 4, 2, 2, 4, 10, 3, 4, 10 }, Carts = new[] { new Vector2Int(4, 3), new Vector2Int(4, 4) }, Cells = new[] { 0, 0, 2, 0, 1, 0, 9, 0, 1, 1, 12, 0, 0, 1, 3, 0, 0, 2, 12, 1, 1, 2, 11, 0, 1, 3, 12, 0, 0, 3, 2, 0, 2, 2, 10, 0, 3, 2, 6, 1, 3, 1, 3, 0, 4, 1, 10, 0 }, Spots = new[] { new Vector2Int(0, 3) } },
                    new Board("aI", BoardKind.Mix, OrbTheme.Ice, "F", new Rect(-8f, -14f, 14f, 10f), "shard") { Pair = "DI", Rows = new[] { "    ii ", "   iii ", "   #ii ", "       ", "       " }, Links = new[] { 6, 2, 8, 5, 3, 5, 5, 4, 12, 4, 4, 10, 3, 4, 10, 2, 4, 2 }, Carts = new[] { new Vector2Int(3, 4), new Vector2Int(5, 4) }, Goal = new Vector2Int(6, 2) },
                    new Board("aV", BoardKind.Mix, OrbTheme.Volcano, "F", new Rect(-8f, -14f, 14f, 10f), "shard") { Pair = "DV", Rows = new[] { "       ", "  o  o ", "       ", "       ", "       " }, Links = new[] { 2, 1, 11, 3, 1, 11, 4, 1, 10, 5, 1, 10, 6, 1, 8, 3, 2, 4, 2, 2, 5, 2, 3, 7, 2, 4, 4, 3, 3, 8, 1, 1, 2 }, Carts = new[] { new Vector2Int(2, 2), new Vector2Int(2, 3), new Vector2Int(3, 2) }, Goal = new Vector2Int(6, 1) },
                    new Board("bP", BoardKind.Mix, OrbTheme.Plain, "M", new Rect(24f, -14f, 14f, 10f), "orb") { Pair = "PD", Rows = new[] { ".......", ".......", ".......", ".......", "......." }, Links = new[] { 1, 2, 7, 2, 2, 10, 3, 2, 10, 4, 2, 10, 5, 2, 10, 6, 2, 8, 1, 3, 5, 1, 4, 14, 1, 1, 5, 1, 0, 1, 2, 4, 10, 3, 4, 10, 4, 4, 10, 5, 4, 8, 0, 4, 2 }, Stones = new[] { new Vector2Int(4, 1), new Vector2Int(5, 0) }, Carts = new[] { new Vector2Int(3, 4) }, Goal = new Vector2Int(6, 2) },
                    new Board("bD", BoardKind.Rails, OrbTheme.Desert, "M", new Rect(24f, -14f, 14f, 10f), "g3") { Cells = new[] { 2, 1, 6, 1, 4, 1, 4, 4, 5, 1, 4, 1, 4, 3, 3, 3, 3, 1, 4, 1 }, Spots = new[] { new Vector2Int(4, 3), new Vector2Int(4, 4), new Vector2Int(4, 2) }, Goal = new Vector2Int(6, 1) },
                    new Board("bR", BoardKind.Mix, OrbTheme.River, "M", new Rect(24f, -14f, 14f, 10f), "shard") { Pair = "DR", Rows = new[] { "       ", "       ", "       ", "       ", "       " }, Links = new[] { 5, 1, 1, 5, 2, 5, 5, 3, 5, 5, 4, 14, 2, 4, 2, 3, 4, 10, 4, 4, 10, 6, 4, 8 }, Carts = new[] { new Vector2Int(2, 4), new Vector2Int(6, 4), new Vector2Int(4, 4) }, Cells = new[] { 6, 0, 8, 0, 5, 0, 3, 0, 5, 1, 13, 0, 5, 2, 6, 0, 6, 2, 13, 0, 6, 1, 1, 0, 4, 1, 3, 0, 4, 2, 5, 0, 4, 3, 9, 1, 6, 3, 3, 1, 5, 3, 3, 0 }, Spots = new[] { new Vector2Int(6, 1) } },
                    new Board("bI", BoardKind.Mix, OrbTheme.Ice, "M", new Rect(24f, -14f, 14f, 10f), "shard") { Pair = "DI", Rows = new[] { "       ", " ii i# ", " ii ii ", " ii ii ", "       " }, Links = new[] { 3, 3, 10, 6, 3, 8, 4, 4, 12, 3, 4, 10, 2, 4, 2 }, Carts = new[] { new Vector2Int(2, 4), new Vector2Int(4, 4) }, Goal = new Vector2Int(6, 3) },
                    new Board("bV", BoardKind.Mix, OrbTheme.Volcano, "M", new Rect(24f, -14f, 14f, 10f), "shard") { Pair = "DV", Rows = new[] { "    o  ", "       ", "   o   ", "       ", "       " }, Links = new[] { 3, 2, 2, 4, 2, 14, 5, 2, 10, 6, 2, 8, 4, 1, 13, 4, 0, 1, 3, 1, 10, 2, 1, 10, 1, 1, 11, 0, 1, 2, 1, 2, 4 }, Carts = new[] { new Vector2Int(0, 1), new Vector2Int(1, 2), new Vector2Int(3, 1) }, Goal = new Vector2Int(6, 2) },
                    new Board("cP", BoardKind.Mix, OrbTheme.Plain, "U", new Rect(-42f, 6f, 14f, 10f), "s") { Pair = "PD", Rows = new[] { ".......", ".......", ".......", ".  ....", "......." }, Links = new[] { 3, 1, 2, 4, 1, 10, 5, 1, 15, 6, 1, 8, 5, 0, 9, 4, 0, 10, 3, 0, 2, 5, 2, 5, 5, 3, 4 }, Stones = new[] { new Vector2Int(0, 4) }, Carts = new[] { new Vector2Int(5, 2) }, Goal = new Vector2Int(6, 1) },
                    new Board("cD", BoardKind.Rails, OrbTheme.Desert, "U", new Rect(-42f, 6f, 14f, 10f), "shard") { Cells = new[] { 2, 0, 6, 0, 2, 0, 3, 0, 2, 0, 2, 3, 2, 1, 5, 1 }, Spots = new[] { new Vector2Int(4, 1), new Vector2Int(3, 0), new Vector2Int(2, 1) }, Goal = new Vector2Int(6, 0) },
                    new Board("cR", BoardKind.Mix, OrbTheme.River, "U", new Rect(-42f, 6f, 14f, 10f), "shard") { Pair = "DR", Rows = new[] { "       ", "       ", "       ", "       ", "       " }, Links = new[] { 5, 3, 13, 4, 3, 10, 3, 3, 10, 2, 3, 2, 5, 2, 11, 5, 4, 4, 4, 2, 2, 6, 2, 8 }, Carts = new[] { new Vector2Int(5, 2), new Vector2Int(6, 2) }, Cells = new[] { 6, 4, 8, 0, 5, 4, 10, 0, 4, 4, 11, 1, 3, 4, 10, 0, 2, 4, 5, 1, 1, 4, 10, 0, 0, 4, 2, 0, 4, 3, 5, 0, 4, 2, 9, 0, 3, 2, 10, 0 }, Spots = new[] { new Vector2Int(0, 4) } },
                    new Board("cI", BoardKind.Mix, OrbTheme.Ice, "U", new Rect(-42f, 6f, 14f, 10f), "shard") { Pair = "DI", Rows = new[] { "       ", " #iii  ", " iiii  ", " i     ", "       " }, Links = new[] { 3, 3, 2, 4, 3, 11, 5, 3, 15, 6, 3, 8, 5, 4, 4, 5, 2, 5, 5, 1, 13, 5, 0, 1, 4, 4, 4 }, Carts = new[] { new Vector2Int(5, 0), new Vector2Int(5, 1) }, Goal = new Vector2Int(6, 3) },
                    new Board("cV", BoardKind.Mix, OrbTheme.Volcano, "U", new Rect(-42f, 6f, 14f, 10f), "shard") { Pair = "DV", Rows = new[] { "       ", "       ", "     o ", "  o  o ", "       " }, Links = new[] { 2, 3, 2, 3, 3, 14, 4, 3, 10, 5, 3, 10, 6, 3, 8, 3, 2, 5, 3, 1, 7, 3, 0, 1, 4, 1, 8 }, Carts = new[] { new Vector2Int(3, 0), new Vector2Int(3, 1), new Vector2Int(4, 3) }, Goal = new Vector2Int(6, 3) }
                },
                Trails = new[]
                {
                    new[] { V(2f, -22f), V(12f, -16f), V(12f, -11f), V(8f, -7f), V(7.6f, -1f) },
                    new[] { V(-1.78f, 29.78f), V(-2f, 16f), V(0f, 14f), V(0f, 7f), V(7.6f, -1f) },
                    new[] { V(7.6f, -1f), V(8f, -4f), V(9.6f, -4.4f) },
                    new[] { V(7.6f, -1f), V(0f, 6f), V(-11f, -5f) },
                    new[] { V(7.6f, -1f), V(5f, 2f), V(13f, 10f), V(18f, 12f), V(45f, 11f), V(54f, -2f), V(50f, -5f) },
                    new[] { V(18.6f, -4.4f), V(23f, -2f), V(39f, -2f), V(41f, -5f) },
                    new[] { V(7.6f, -1f), V(0f, 7f), V(0f, 12f), V(-11f, 11.5f) },
                    new[] { V(-24.5f, -5f), V(-26f, -3f), V(-27f, 3f), V(-26f, 10f), V(-24.5f, 11.5f) },
                    new[] { V(18.6f, -4.4f), V(23f, -2f), V(31f, -2.4f) },
                    new[] { V(-24.5f, -5f), V(-26f, -3f), V(-33f, -10f), V(-35f, -10.5f) },
                    new[] { V(7.6f, -1f), V(5f, 2f), V(13f, 10f), V(18f, 12f), V(45f, 11f), V(54f, -2f), V(59f, -2f), V(62.24f, -4.86f) },
                    new[] { V(7.6f, -1f), V(4f, 3f), V(-1f, -1.4f) },
                    new[] { V(18.6f, -4.4f), V(24f, -2f), V(24f, 0.6f) },
                    new[] { V(-24.5f, -5f), V(-26f, -3f), V(-26f, 2f), V(-27f, 3f), V(-31f, 1.6f) },
                    new[] { V(7.6f, -1f), V(7.5f, -2.5f) },
                    new[] { V(18.6f, -4.4f), V(22.5f, -2.5f) },
                    new[] { V(-24.5f, -5f), V(-26f, -3f), V(-27f, 3f), V(-26.5f, 4.5f) }
                },
                Drops = new Vector2[][] { new[] { V(-24.6f, 0f), V(-19.4f, 0f) } },
                Brooks = new Brook[0],
                Ponds = new[] { new Vector3(5f, 9f, 3.6f) }
            },
            ["River"] = new IsleLayout
            {
                Seat = V(6f, 0f), Heart = V(1.5f, 20.5f), Treasure = V(22.6f, -3f),
                Shards = new[] { V(11f, -3f), V(25.6f, 4f), V(-6.6f, 17f) },
                Land = new[] { new Vector3(0f, -9f, 15f), new Vector3(-21f, -8f, 15f), new Vector3(-30f, -8f, 10f), new Vector3(16f, -12f, 13f), new Vector3(30f, -4f, 13f), new Vector3(32f, 14f, 11f), new Vector3(0f, 13f, 15f), new Vector3(-20f, 14f, 14f), new Vector3(-32f, 8f, 11f), new Vector3(3f, 22f, 9f), new Vector3(-10f, -2f, 13f), new Vector3(17.5f, 4f, 6.5f), new Vector3(18.5f, 13f, 6.5f), new Vector3(21f, 19f, 6.5f) },
                Levels = new[]
                {
                    new Level("U", 8.4f, V(-70f, 9f), V(-28f, 8.8f), V(0f, 9f), V(11.6f, 9f), V(13.4f, 13f), V(13.4f, 30f), V(13.4f, 50f), V(-70f, 50f)),
                    new Level("M", 5.2f, V(18.8f, -40f), V(18.6f, -9f), V(19.6f, -5f), V(21.4f, 0f), V(21.6f, 11f), V(34f, 10.8f), V(60f, 11f), V(60f, -40f))
                },
                Steps = new[]
                {
                    new Step("g1", "F", "M", V(11f, -9f), V(20f, -9f), 0.28f),
                    new Step("g2", "F", "U", V(1f, -1.4f), V(1f, 11.6f), 0.25f),
                    new Step("g3", "F", "M", V(31.4f, 12.4f), V(31.4f, 3f), 0.72f),
                    new Step("s", "F", "U", V(-27.6f, -3f), V(-27.6f, 10.5f), 0.78f)
                },
                Boards = new[]
                {
                    new Board("aP", BoardKind.Mix, OrbTheme.Plain, "F", new Rect(-6f, -14f, 14f, 10f), "shard") { Pair = "PR", Rows = new[] { "...... ", "... ...", ".......", ".......", "......." }, Stones = new[] { new Vector2Int(0, 1), new Vector2Int(1, 0) }, Cells = new[] { 6, 2, 8, 0, 5, 2, 6, 0, 5, 1, 6, 1, 4, 1, 3, 0, 4, 2, 13, 0, 3, 2, 11, 0, 2, 2, 3, 0, 2, 3, 12, 0, 1, 3, 2, 0, 4, 3, 6, 0, 5, 3, 10, 0, 6, 3, 9, 0, 3, 3, 5, 0, 3, 4, 6, 0, 4, 4, 10, 0 }, Spots = new[] { new Vector2Int(1, 3) } },
                    new Board("aD", BoardKind.Mix, OrbTheme.Desert, "F", new Rect(-6f, -14f, 14f, 10f), "g1") { Pair = "DR", Rows = new[] { "       ", "       ", "       ", "       ", "       " }, Links = new[] { 2, 3, 15, 2, 2, 5, 2, 1, 1, 2, 4, 4, 5, 3, 8, 4, 3, 10, 3, 3, 14, 1, 3, 10, 0, 3, 2, 3, 0, 1, 3, 1, 5, 3, 2, 5 }, Carts = new[] { new Vector2Int(5, 3), new Vector2Int(3, 0) }, Cells = new[] { 0, 4, 2, 0, 1, 4, 5, 1, 2, 4, 10, 0, 3, 4, 9, 1, 3, 3, 9, 0, 2, 3, 14, 0, 1, 3, 6, 0, 1, 2, 1, 0, 2, 2, 5, 0, 2, 1, 3, 0, 3, 1, 10, 0 }, Spots = new[] { new Vector2Int(1, 2) } },
                    new Board("aR", BoardKind.Water, OrbTheme.River, "F", new Rect(-6f, -14f, 14f, 10f), "g2") { Cells = new[] { 0, 1, 2, 0, 1, 1, 3, 1, 1, 2, 5, 0, 1, 3, 12, 1, 2, 3, 7, 1, 2, 4, 9, 1, 1, 4, 10, 0, 0, 4, 6, 0, 0, 3, 5, 0, 0, 2, 1, 0, 3, 3, 12, 0, 3, 2, 9, 0, 2, 2, 6, 0, 2, 1, 6, 1, 3, 1, 8, 0 }, Spots = new[] { new Vector2Int(0, 2), new Vector2Int(3, 1) } },
                    new Board("aI", BoardKind.Mix, OrbTheme.Ice, "F", new Rect(-6f, -14f, 14f, 10f), "shard") { Pair = "RI", Rows = new[] { "Ga.....", "iaa....", "aaa....", "    ...", ".   ..#" }, Stones = new[] { new Vector2Int(6, 0) }, Cells = new[] { 0, 3, 2, 0, 1, 3, 6, 1, 1, 4, 12, 1, 2, 4, 12, 0, 2, 3, 3, 0, 3, 3, 6, 1, 3, 4, 4, 0 }, Spots = new[] { new Vector2Int(3, 4) }, Regions = "a" },
                    new Board("aV", BoardKind.Mix, OrbTheme.Volcano, "F", new Rect(-6f, -14f, 14f, 10f), "shard") { Pair = "RV", Rows = new[] { ".b...aa", "bEb.a  ", ".b...  ", "....   ", ".... .." }, Cells = new[] { 6, 3, 8, 0, 5, 3, 14, 0, 5, 2, 5, 0, 5, 1, 6, 1, 6, 1, 3, 1, 6, 2, 4, 0, 4, 3, 6, 1, 4, 4, 4, 0 }, Spots = new[] { new Vector2Int(6, 2), new Vector2Int(4, 4) }, Regions = "ab" },
                    new Board("bP", BoardKind.Mix, OrbTheme.Plain, "M", new Rect(26f, -10f, 14f, 10f), "orb") { Pair = "PR", Rows = new[] { ".......", ".......", ".......", ".......", "......." }, Stones = new[] { new Vector2Int(6, 1), new Vector2Int(4, 2) }, Cells = new[] { 0, 3, 2, 0, 1, 3, 12, 0, 1, 2, 5, 0, 1, 1, 11, 0, 2, 1, 10, 0, 3, 1, 13, 0, 3, 0, 1, 0, 3, 2, 12, 0, 2, 2, 3, 0, 2, 3, 5, 0, 2, 4, 6, 0, 0, 1, 3, 0, 0, 2, 12, 0 }, Spots = new[] { new Vector2Int(3, 0) } },
                    new Board("bD", BoardKind.Mix, OrbTheme.Desert, "M", new Rect(26f, -10f, 14f, 10f), "shard") { Pair = "DR", Rows = new[] { "       ", "       ", "       ", "       ", "       " }, Links = new[] { 5, 3, 13, 4, 3, 10, 3, 3, 10, 2, 3, 10, 1, 3, 2, 5, 1, 1, 5, 2, 5, 5, 4, 4 }, Carts = new[] { new Vector2Int(5, 4), new Vector2Int(5, 3) }, Cells = new[] { 0, 0, 2, 0, 1, 0, 9, 0, 1, 1, 14, 1, 2, 1, 5, 1, 3, 1, 9, 0, 3, 2, 14, 0, 2, 2, 2, 0, 1, 2, 5, 0, 1, 3, 6, 0, 2, 3, 10, 0, 4, 2, 10, 0, 5, 2, 9, 0 }, Spots = new[] { new Vector2Int(2, 2) } },
                    new Board("bR", BoardKind.Water, OrbTheme.River, "M", new Rect(26f, -10f, 14f, 10f), "g3") { Cells = new[] { 0, 3, 2, 0, 1, 3, 11, 0, 2, 3, 12, 0, 2, 2, 6, 1, 3, 2, 12, 0, 3, 1, 3, 1, 2, 1, 12, 1, 2, 0, 6, 1, 3, 0, 8, 0, 1, 4, 12, 1, 2, 4, 10, 0, 3, 4, 12, 0, 3, 3, 3, 0, 4, 3, 8, 0 }, Spots = new[] { new Vector2Int(3, 0), new Vector2Int(4, 3) } },
                    new Board("bI", BoardKind.Mix, OrbTheme.Ice, "M", new Rect(26f, -10f, 14f, 10f), "shard") { Pair = "RI", Rows = new[] { ".....ii", ".  ..i.", "   aaa#", ".. aa..", "....Gi." }, Stones = new[] { new Vector2Int(0, 0) }, Cells = new[] { 0, 2, 2, 0, 1, 2, 12, 0, 1, 1, 6, 1, 2, 1, 3, 1, 2, 2, 10, 1, 2, 3, 4, 0 }, Spots = new[] { new Vector2Int(2, 3) }, Regions = "a" },
                    new Board("bV", BoardKind.Mix, OrbTheme.Volcano, "M", new Rect(26f, -10f, 14f, 10f), "shard") { Pair = "RV", Rows = new[] { "    a b", "a  b   ", "    b  ", "   bEb ", "    b  " }, Cells = new[] { 0, 2, 2, 0, 1, 2, 9, 1, 1, 1, 14, 1, 2, 1, 9, 0, 2, 2, 5, 0, 2, 3, 12, 0, 1, 3, 2, 0, 1, 0, 3, 1, 0, 0, 2, 0 }, Spots = new[] { new Vector2Int(1, 3), new Vector2Int(0, 0) }, Regions = "ab" },
                    new Board("cP", BoardKind.Mix, OrbTheme.Plain, "U", new Rect(-24f, 14f, 14f, 10f), "shard") { Pair = "PR", Rows = new[] { ".......", ".......", "...... ", ".......", ". . ..." }, Stones = new[] { new Vector2Int(6, 3), new Vector2Int(6, 4) }, Cells = new[] { 6, 1, 8, 0, 5, 1, 14, 0, 4, 1, 11, 0, 4, 2, 5, 0, 4, 3, 12, 0, 3, 3, 6, 0, 3, 2, 9, 0, 2, 2, 2, 0, 5, 0, 3, 0, 6, 0, 10, 0, 3, 1, 6, 0, 3, 0, 9, 0, 2, 0, 9, 1, 2, 1, 9, 1 }, Spots = new[] { new Vector2Int(2, 2) } },
                    new Board("cD", BoardKind.Mix, OrbTheme.Desert, "U", new Rect(-24f, 14f, 14f, 10f), "s") { Pair = "DR", Rows = new[] { "       ", "       ", "       ", "       ", "       " }, Links = new[] { 2, 3, 7, 3, 3, 10, 4, 3, 10, 5, 3, 10, 6, 3, 8, 2, 4, 4, 2, 2, 5, 2, 1, 5, 2, 0, 1 }, Carts = new[] { new Vector2Int(2, 3), new Vector2Int(6, 3), new Vector2Int(3, 3) }, Cells = new[] { 6, 2, 8, 0, 5, 2, 11, 0, 4, 2, 10, 0, 3, 2, 14, 0, 3, 1, 6, 1, 2, 1, 6, 0, 2, 0, 9, 0, 1, 0, 2, 0, 5, 3, 12, 0, 4, 3, 3, 0, 4, 4, 12, 0, 3, 4, 3, 0, 2, 2, 10, 0, 1, 2, 6, 0, 1, 1, 9, 0 }, Spots = new[] { new Vector2Int(1, 0) } },
                    new Board("cR", BoardKind.Water, OrbTheme.River, "U", new Rect(-24f, 14f, 14f, 10f), "shard") { Cells = new[] { 0, 1, 2, 0, 1, 1, 10, 0, 2, 1, 13, 0, 2, 2, 12, 0, 1, 2, 10, 0, 0, 2, 6, 1, 0, 3, 14, 1, 1, 3, 10, 0, 2, 3, 9, 0, 2, 4, 9, 1, 3, 4, 8, 0, 0, 4, 6, 0, 1, 4, 8, 0, 2, 0, 6, 1, 3, 0, 3, 1, 3, 1, 9, 1, 4, 1, 8, 0 }, Spots = new[] { new Vector2Int(3, 4), new Vector2Int(1, 4), new Vector2Int(4, 1) } },
                    new Board("cI", BoardKind.Mix, OrbTheme.Ice, "U", new Rect(-24f, 14f, 14f, 10f), "shard") { Pair = "RI", Rows = new[] { "  .a...", "  .aa#.", "  .GaG#", ".....ii", ".ii..i." }, Stones = new[] { new Vector2Int(4, 0), new Vector2Int(5, 0) }, Cells = new[] { 0, 0, 2, 0, 1, 0, 9, 0, 1, 1, 12, 0, 0, 1, 12, 1, 0, 2, 3, 1, 1, 2, 8, 0 }, Spots = new[] { new Vector2Int(1, 2) }, Regions = "a" },
                    new Board("cV", BoardKind.Mix, OrbTheme.Volcano, "U", new Rect(-24f, 14f, 14f, 10f), "shard") { Pair = "RV", Rows = new[] { "       ", "       ", "       ", "   #Eb ", "b   b a" }, Cells = new[] { 0, 0, 2, 0, 1, 0, 5, 1, 2, 0, 10, 0, 3, 0, 3, 1, 3, 1, 7, 1, 2, 1, 2, 0, 3, 2, 6, 0, 4, 2, 9, 1, 4, 1, 1, 0 }, Spots = new[] { new Vector2Int(2, 1), new Vector2Int(4, 1) }, Regions = "ab" }
                },
                Trails = new[]
                {
                    new[] { V(-14f, -19.6f), V(-15f, -9f), V(-14f, -5f), V(-10f, -1f), V(-4f, -1f), V(-2f, -3f), V(6f, -2.4f) },
                    new[] { V(-40.24f, -8.14f), V(-16f, -8f), V(-15f, -9f), V(-14f, -5f), V(-10f, -1f), V(-4f, -1f), V(-2f, -3f), V(6f, -2.4f) },
                    new[] { V(6f, -2.4f), V(10f, -3f), V(9f, -6f), V(11f, -9f) },
                    new[] { V(6f, -2.4f), V(1f, -2f), V(1f, -1.4f) },
                    new[] { V(6f, -2.4f), V(9f, -2f), V(10f, -4f), V(16f, -3f), V(16f, 10f), V(22f, 17f), V(27f, 17f), V(31.4f, 12.4f) },
                    new[] { V(20f, -9f), V(23f, -6f), V(24f, 1f), V(25f, 2f), V(28f, 1f), V(31.4f, 3f) },
                    new[] { V(6f, -2.4f), V(-2f, -3f), V(-4f, -1f), V(-10f, -1f), V(-14f, -5f), V(-15f, -9f), V(-16f, -8f), V(-28f, -8f), V(-27.6f, -3f) },
                    new[] { V(1f, 11.6f), V(-1f, 14f), V(-7f, 14f), V(-9f, 12f), V(-27f, 12f), V(-27.6f, 10.5f) },
                    new[] { V(20f, -9f), V(22.6f, -5f) },
                    new[] { V(1f, 11.6f), V(-1f, 14f), V(1.5f, 17.5f) },
                    new[] { V(6f, -2.4f), V(9f, -2f), V(11f, -4f), V(16f, -3f), V(16f, 10f), V(22f, 17f), V(27f, 17f), V(30f, 21f), V(30.12f, 27.95f) },
                    new[] { V(6f, -2.4f), V(9f, -2f), V(11.5f, -5f) },
                    new[] { V(20f, -9f), V(23f, -6f), V(24f, 1f), V(26f, 2f), V(25.6f, 4f) },
                    new[] { V(1f, 11.6f), V(-1f, 14f), V(-7f, 14f), V(-6.6f, 17f) },
                    new[] { V(20f, -9f), V(23f, -6f), V(24.5f, 1.5f) },
                    new[] { V(1f, 11.6f), V(-1f, 14f), V(-8.5f, 12.5f) }
                },
                Drops = new Vector2[][] { new[] { V(-10f, 11.6f), V(-10f, 6.4f) } },
                Brooks = new[] { new Brook(1.2f, V(7f, 27f), V(9.4f, 22f), V(10.6f, 15f), V(11f, 10f), V(11.4f, 5f)) },
                Ponds = new[] { new Vector3(11.2f, 2.8f, 2.6f) }
            },
            ["Ice"] = new IsleLayout
            {
                Seat = V(-6f, 0f), Heart = V(7.5f, 21.5f), Treasure = V(-20f, -0.4f),
                Shards = new[] { V(1f, -0.8f), V(-20.6f, -5.2f), V(18.6f, 17f) },
                Land = new[] { new Vector3(4f, -10.5f, 16.5f), new Vector3(-14f, -20f, 13f), new Vector3(-20f, -7f, 14f), new Vector3(-30f, -3f, 12f), new Vector3(-30f, 14f, 11f), new Vector3(4f, 12f, 16f), new Vector3(20f, 13f, 15f), new Vector3(33f, 7f, 13f), new Vector3(40f, -5f, 9f), new Vector3(25f, -7f, 13f), new Vector3(8f, 25f, 9f), new Vector3(-12f, 9.5f, 7f), new Vector3(-16.5f, 14f, 6.5f) },
                Levels = new[]
                {
                    new Level("U", 8.8f, V(-8f, 50f), V(-8.4f, 9f), V(5f, 8.8f), V(40f, 9f), V(70f, 9f), V(70f, 50f)),
                    new Level("M", 5.6f, V(-14.8f, -16.4f), V(-14.6f, 0f), V(-15f, 11f), V(-30f, 10.8f), V(-60f, 11f), V(-60f, -16.8f), V(-34f, -16.2f))
                },
                Steps = new[]
                {
                    new Step("g1", "F", "M", V(-7f, -9f), V(-16f, -9f), 0.28f),
                    new Step("g2", "F", "U", V(5.4f, -1.4f), V(5.4f, 11.6f), 0.25f),
                    new Step("g3", "F", "M", V(-28.6f, 12.4f), V(-28.6f, 3f), 0.72f),
                    new Step("s", "F", "U", V(39.6f, -3f), V(39.6f, 10.5f), 0.78f)
                },
                Boards = new[]
                {
                    new Board("aP", BoardKind.Mix, OrbTheme.Plain, "F", new Rect(-4f, -14f, 14f, 10f), "shard") { Pair = "PI", Rows = new[] { "ii.....", "Gi#. ii", "..i#i# ", ". iiiii", "..G...." }, Stones = new[] { new Vector2Int(6, 0), new Vector2Int(4, 0) } },
                    new Board("aD", BoardKind.Mix, OrbTheme.Desert, "F", new Rect(-4f, -14f, 14f, 10f), "shard") { Pair = "DI", Rows = new[] { "       ", "   ii  ", "   #ii ", "   iii ", "       " }, Links = new[] { 2, 2, 6, 6, 2, 8, 3, 0, 9, 2, 0, 3, 2, 1, 5 }, Carts = new[] { new Vector2Int(2, 2), new Vector2Int(3, 0) }, Goal = new Vector2Int(6, 2) },
                    new Board("aR", BoardKind.Mix, OrbTheme.River, "F", new Rect(-4f, -14f, 14f, 10f), "g1") { Pair = "RI", Rows = new[] { ".a   ..", "#aaG .i", "..aa   ", "..a#...", "..a...." }, Stones = new[] { new Vector2Int(6, 3) }, Cells = new[] { 6, 2, 8, 0, 5, 2, 10, 0, 4, 2, 3, 1, 4, 1, 5, 0, 4, 0, 6, 1, 3, 0, 5, 1, 2, 0, 2, 0 }, Spots = new[] { new Vector2Int(2, 0) }, Regions = "a" },
                    new Board("aI", BoardKind.Ice, OrbTheme.Ice, "F", new Rect(-4f, -14f, 14f, 10f), "g2") { Rows = new[] { "..#....#", "....#...", "....#...", ".#...G..", "........", "...#...." }, Start = new Vector2Int(-1, 3) },
                    new Board("aV", BoardKind.Mix, OrbTheme.Volcano, "F", new Rect(-4f, -14f, 14f, 10f), "shard") { Pair = "IV", Rows = new[] { ".iiii  ", "iiiii i", "GiGii  ", "iiaaiii", "iiaaiii" }, Stones = new[] { new Vector2Int(4, 2), new Vector2Int(4, 0) }, Cells = new[] { 6, 2, 8, 0, 5, 2, 12, 1, 5, 1, 10, 1, 5, 0, 12, 1, 6, 0, 8, 0 }, Spots = new[] { new Vector2Int(6, 0) }, Regions = "a" },
                    new Board("bP", BoardKind.Mix, OrbTheme.Plain, "M", new Rect(-38f, -10f, 14f, 10f), "shard") { Pair = "PI", Rows = new[] { "iiii G.", "ii i#iG", "..#iii#", ".#iiiii", ".....ii" }, Stones = new[] { new Vector2Int(0, 0), new Vector2Int(3, 4) } },
                    new Board("bD", BoardKind.Mix, OrbTheme.Desert, "M", new Rect(-38f, -10f, 14f, 10f), "orb") { Pair = "DI", Rows = new[] { " i     ", " i     ", "   ii  ", "   ii  ", "   i#  " }, Links = new[] { 1, 2, 2, 2, 2, 10, 5, 2, 10, 6, 2, 8, 4, 1, 1, 3, 1, 5, 3, 0, 9, 2, 0, 10 }, Carts = new[] { new Vector2Int(2, 0), new Vector2Int(3, 1) }, Goal = new Vector2Int(6, 2) },
                    new Board("bR", BoardKind.Mix, OrbTheme.River, "M", new Rect(-38f, -10f, 14f, 10f), "shard") { Pair = "RI", Rows = new[] { "....#a.", ".  .aai", "   aaai", ".#.G...", "......G" }, Stones = new[] { new Vector2Int(6, 0), new Vector2Int(1, 0) }, Cells = new[] { 0, 2, 2, 0, 1, 2, 5, 1, 2, 2, 9, 1, 2, 1, 12, 1, 1, 1, 2, 0 }, Spots = new[] { new Vector2Int(1, 1) }, Regions = "a" },
                    new Board("bI", BoardKind.Ice, OrbTheme.Ice, "M", new Rect(-38f, -10f, 14f, 10f), "g3") { Rows = new[] { "..#.....", ".....#..", "....##..", "G#......", "........", "..#..#.." }, Start = new Vector2Int(8, 1) },
                    new Board("bV", BoardKind.Mix, OrbTheme.Volcano, "M", new Rect(-38f, -10f, 14f, 10f), "shard") { Pair = "IV", Rows = new[] { "iiiiiii", "  iiiii", ".  Giii", "i  iia.", "i..iiai" }, Stones = new[] { new Vector2Int(0, 4) }, Cells = new[] { 0, 1, 2, 0, 1, 1, 3, 1, 1, 2, 12, 1, 2, 2, 6, 1, 2, 3, 12, 0, 1, 3, 2, 0 }, Spots = new[] { new Vector2Int(1, 3) }, Regions = "a" },
                    new Board("cP", BoardKind.Mix, OrbTheme.Plain, "U", new Rect(22f, 14f, 14f, 10f), "shard") { Pair = "PI", Rows = new[] { "iiGiii#", "iiG #..", "ii i...", "... iii", "...iiii" }, Stones = new[] { new Vector2Int(3, 2), new Vector2Int(5, 2) } },
                    new Board("cD", BoardKind.Mix, OrbTheme.Desert, "U", new Rect(22f, 14f, 14f, 10f), "shard") { Pair = "DI", Rows = new[] { "       ", "   iii ", " ii    ", " #i    ", "       " }, Links = new[] { 3, 3, 14, 4, 3, 10, 5, 3, 10, 6, 3, 8, 3, 2, 9 }, Carts = new[] { new Vector2Int(3, 3), new Vector2Int(4, 3), new Vector2Int(3, 2) }, Goal = new Vector2Int(6, 3) },
                    new Board("cR", BoardKind.Mix, OrbTheme.River, "U", new Rect(22f, 14f, 14f, 10f), "s") { Pair = "RI", Rows = new[] { "..a....", "GGaaaa ", "iaa.   ", "i#..   ", "....i.#" }, Stones = new[] { new Vector2Int(6, 0), new Vector2Int(4, 0) }, Cells = new[] { 6, 3, 8, 0, 5, 3, 5, 1, 4, 3, 9, 1, 4, 2, 3, 0, 5, 2, 10, 0, 6, 2, 9, 1, 6, 1, 1, 0 }, Spots = new[] { new Vector2Int(6, 1) }, Regions = "a" },
                    new Board("cI", BoardKind.Ice, OrbTheme.Ice, "U", new Rect(22f, 14f, 14f, 10f), "shard") { Rows = new[] { "...#..G#", "........", "#.....#.", "..#.....", "........", ".......#" }, Start = new Vector2Int(2, 6) },
                    new Board("cV", BoardKind.Mix, OrbTheme.Volcano, "U", new Rect(22f, 14f, 14f, 10f), "shard") { Pair = "IV", Rows = new[] { "iiG#.ii", "iiiiiii", "ai.Gi  ", "aaiii  ", "iiiii  " }, Stones = new[] { new Vector2Int(2, 4), new Vector2Int(5, 1) }, Cells = new[] { 6, 2, 8, 0, 5, 2, 12, 1, 5, 3, 9, 1, 6, 3, 9, 0, 6, 4, 6, 1, 5, 4, 2, 0 }, Spots = new[] { new Vector2Int(5, 4) }, Regions = "a" }
                },
                Trails = new[]
                {
                    new[] { V(7f, -24f), V(6f, -22f), V(1f, -22f), V(-6f, -15f), V(-5f, -12f), V(-6f, -2.4f) },
                    new[] { V(-17.12f, -34.95f), V(-17f, -30f), V(-4f, -17f), V(-6f, -15f), V(-5f, -12f), V(-6f, -2.4f) },
                    new[] { V(-6f, -2.4f), V(-5f, -7f), V(-7f, -9f) },
                    new[] { V(-6f, -2.4f), V(4f, -2f), V(5.4f, -1.4f) },
                    new[] { V(-6f, -2.4f), V(-6f, 1f), V(-10f, 5f), V(-11f, 11f), V(-14f, 14f), V(-27f, 14f), V(-28.6f, 12.4f) },
                    new[] { V(-16f, -9f), V(-18f, -7f), V(-18f, -3f), V(-23f, 2f), V(-26f, 1f), V(-28.6f, 3f) },
                    new[] { V(-6f, -2.4f), V(-5f, -6f), V(-6f, -15f), V(1f, -22f), V(8f, -22f), V(15f, -19f), V(20f, -14f), V(29f, -14f), V(39.6f, -3f) },
                    new[] { V(5.4f, 11.6f), V(7f, 14f), V(19f, 14f), V(21f, 12f), V(33f, 12f), V(34f, 11f), V(39f, 12f), V(39.6f, 10.5f) },
                    new[] { V(-16f, -9f), V(-18f, -7f), V(-18f, -3f), V(-20f, -2.4f) },
                    new[] { V(5.4f, 11.6f), V(8f, 14f), V(7.5f, 18.5f) },
                    new[] { V(-6f, -2.4f), V(-6f, 1f), V(-10f, 5f), V(-11f, 11f), V(-14f, 14f), V(-29f, 13f), V(-40.6f, 24.96f) },
                    new[] { V(-6f, -2.4f), V(1f, -2f), V(1f, -0.8f) },
                    new[] { V(-16f, -9f), V(-18f, -5f), V(-20.6f, -5.2f) },
                    new[] { V(5.4f, 11.6f), V(7f, 14f), V(19f, 14f), V(18.6f, 17f) },
                    new[] { V(-6f, -2.4f), V(-5.5f, -2.5f) },
                    new[] { V(-16f, -9f), V(-18f, -7f), V(-22.5f, -9.5f) },
                    new[] { V(5.4f, 11.6f), V(7f, 14f), V(19f, 14f), V(21f, 12f), V(33f, 12f), V(34f, 11f), V(37.5f, 12.5f) }
                },
                Drops = new Vector2[][] { new[] { V(18f, 10.6f), V(18f, 5.4f) } },
                Brooks = new Brook[0],
                Ponds = new Vector3[0]
            },
            ["Volcano"] = new IsleLayout
            {
                Seat = V(1f, 1f), Heart = V(37f, 18.6f), Treasure = V(-18.6f, 2.6f),
                Shards = new[] { V(-6f, -14.2f), V(-22f, -6.9f), V(11.6f, 17.6f) },
                Land = new[] { new Vector3(4f, -9f, 15f), new Vector3(24f, -9f, 12f), new Vector3(32f, -13.5f, 9f), new Vector3(-18f, -5f, 13f), new Vector3(-30f, -1f, 13f), new Vector3(-28f, -18f, 11f), new Vector3(4f, 8f, 14f), new Vector3(0f, 28f, 16f), new Vector3(18f, 14f, 15f), new Vector3(34f, 13f, 14f), new Vector3(34f, 1f, 10f), new Vector3(-12f, -17.5f, 6.5f) },
                Levels = new[]
                {
                    new Level("U", 8.6f, V(-20f, 10.4f), V(6f, 10f), V(32f, 10f), V(70f, 10.4f), V(70f, 60f), V(-20f, 60f)),
                    new Level("M", 5.2f, V(-12.8f, -15f), V(-12.6f, 0f), V(-13f, 9.6f), V(-20f, 10f), V(-60f, 24f), V(-60f, -15f), V(-28f, -14.8f))
                },
                Steps = new[]
                {
                    new Step("g1", "F", "M", V(-5f, -8f), V(-14f, -8f), 0.28f),
                    new Step("g2", "F", "U", V(6f, -0.4f), V(6f, 12.4f), 0.25f),
                    new Step("g3", "F", "M", V(-28f, -16.4f), V(-28f, -7f), 0.72f),
                    new Step("s", "F", "U", V(33.4f, -2f), V(33.4f, 11.5f), 0.78f)
                },
                Boards = new[]
                {
                    new Board("aP", BoardKind.Mix, OrbTheme.Plain, "F", new Rect(-2f, -13f, 14f, 10f), "shard") { Pair = "PV", Rows = new[] { "...o...", "...o...", "...oo.#", "G ..o..", "..G.o.." }, Stones = new[] { new Vector2Int(6, 4), new Vector2Int(6, 3), new Vector2Int(5, 2) } },
                    new Board("aD", BoardKind.Mix, OrbTheme.Desert, "F", new Rect(-2f, -13f, 14f, 10f), "shard") { Pair = "DV", Rows = new[] { "       ", "       ", "       ", "   o   ", "       " }, Links = new[] { 1, 3, 2, 2, 3, 10, 3, 3, 10, 4, 3, 14, 5, 3, 10, 6, 3, 8, 4, 2, 5, 4, 1, 13, 4, 0, 1, 3, 1, 10, 2, 1, 10, 1, 1, 2 }, Carts = new[] { new Vector2Int(4, 1), new Vector2Int(2, 1) }, Goal = new Vector2Int(6, 3) },
                    new Board("aR", BoardKind.Mix, OrbTheme.River, "F", new Rect(-2f, -13f, 14f, 10f), "shard") { Pair = "RV", Rows = new[] { "       ", " a     ", " bb    ", " bEb   ", "  b    " }, Cells = new[] { 6, 2, 8, 0, 5, 2, 13, 1, 4, 2, 6, 0, 4, 1, 5, 0, 4, 0, 6, 1, 5, 0, 9, 0, 5, 1, 6, 0, 6, 1, 8, 0, 5, 3, 9, 1, 4, 3, 2, 0 }, Spots = new[] { new Vector2Int(6, 1), new Vector2Int(4, 3) }, Regions = "ab" },
                    new Board("aI", BoardKind.Mix, OrbTheme.Ice, "F", new Rect(-2f, -13f, 14f, 10f), "g1") { Pair = "IV", Rows = new[] { " i..i#i", "  .iGii", "  iii.i", "iiia#ii", "iiaa.ii" }, Stones = new[] { new Vector2Int(1, 4) }, Cells = new[] { 0, 2, 2, 0, 1, 2, 9, 1, 1, 1, 6, 1, 0, 1, 9, 1, 0, 0, 1, 0 }, Spots = new[] { new Vector2Int(0, 0) }, Regions = "a" },
                    new Board("aV", BoardKind.Slabs, OrbTheme.Volcano, "F", new Rect(-2f, -13f, 14f, 10f), "g2") { Rows = new[] { "ooo    ", "  oooo ", "  oo oo", "  oo  o", "  oo   " }, Start = new Vector2Int(-1, 0), Goal = new Vector2Int(7, 3) },
                    new Board("bP", BoardKind.Mix, OrbTheme.Plain, "M", new Rect(-36f, -4f, 14f, 10f), "shard") { Pair = "PV", Rows = new[] { "..oo...", ".. #...", "...ooGG", "...o#..", "#..o..." }, Stones = new[] { new Vector2Int(1, 3), new Vector2Int(2, 3), new Vector2Int(2, 4) } },
                    new Board("bD", BoardKind.Mix, OrbTheme.Desert, "M", new Rect(-36f, -4f, 14f, 10f), "shard") { Pair = "DV", Rows = new[] { "  o    ", "       ", "   oo  ", "       ", "       " }, Links = new[] { 0, 2, 6, 1, 2, 10, 2, 2, 14, 3, 2, 10, 4, 2, 10, 5, 2, 14, 6, 2, 8, 2, 1, 15, 2, 0, 1, 5, 1, 9, 4, 1, 10, 3, 1, 10, 1, 1, 2, 0, 1, 5, 0, 0, 1 }, Carts = new[] { new Vector2Int(0, 0), new Vector2Int(5, 2), new Vector2Int(2, 2), new Vector2Int(5, 1) }, Goal = new Vector2Int(6, 2) },
                    new Board("bR", BoardKind.Mix, OrbTheme.River, "M", new Rect(-36f, -4f, 14f, 10f), "orb") { Pair = "RV", Rows = new[] { "b....b.", ".....b.", "   .bE#", ".   .ba", ".   ..." }, Cells = new[] { 0, 2, 2, 0, 1, 2, 7, 1, 1, 3, 10, 1, 1, 4, 6, 0, 2, 4, 10, 0, 3, 4, 8, 0, 2, 2, 3, 1, 2, 3, 12, 1, 3, 3, 8, 0 }, Spots = new[] { new Vector2Int(3, 4), new Vector2Int(3, 3) }, Regions = "ab" },
                    new Board("bI", BoardKind.Mix, OrbTheme.Ice, "M", new Rect(-36f, -4f, 14f, 10f), "shard") { Pair = "IV", Rows = new[] { "     ii", "i.ii Gi", "ai.iii.", "aaiiiG.", "aiiiiii" }, Stones = new[] { new Vector2Int(1, 4), new Vector2Int(1, 2) }, Cells = new[] { 0, 0, 2, 0, 1, 0, 10, 0, 2, 0, 5, 1, 3, 0, 5, 1, 4, 0, 3, 1, 4, 1, 4, 0 }, Spots = new[] { new Vector2Int(4, 1) }, Regions = "a" },
                    new Board("bV", BoardKind.Lava, OrbTheme.Volcano, "M", new Rect(-36f, -4f, 14f, 10f), "g3") { Cells = new[] { 6, 3, 8, 0, 5, 3, 6, 0, 5, 2, 6, 1, 6, 2, 9, 1, 6, 1, 9, 0, 5, 1, 14, 0, 5, 0, 3, 0, 6, 0, 8, 0, 4, 1, 6, 1, 4, 2, 12, 0, 3, 2, 3, 0, 3, 3, 12, 1, 4, 3, 3, 1, 4, 4, 4, 0 }, Spots = new[] { new Vector2Int(6, 0), new Vector2Int(4, 4) } },
                    new Board("cP", BoardKind.Mix, OrbTheme.Plain, "U", new Rect(16f, 15f, 14f, 10f), "shard") { Pair = "PV", Rows = new[] { ".G.Go..", "...oo..", "..ooo..", ".oo ...", ".oo ..." }, Stones = new[] { new Vector2Int(5, 1), new Vector2Int(5, 3), new Vector2Int(6, 2), new Vector2Int(5, 2) } },
                    new Board("cD", BoardKind.Mix, OrbTheme.Desert, "U", new Rect(16f, 15f, 14f, 10f), "shard") { Pair = "DV", Rows = new[] { "       ", "o      ", "oo     ", "  o    ", "       " }, Links = new[] { 0, 2, 2, 1, 2, 10, 2, 2, 11, 3, 2, 10, 4, 2, 10, 5, 2, 11, 6, 2, 8, 2, 3, 15, 2, 4, 4, 5, 3, 12, 4, 3, 10, 3, 3, 10, 1, 3, 2 }, Carts = new[] { new Vector2Int(3, 3), new Vector2Int(3, 2), new Vector2Int(5, 2), new Vector2Int(2, 4), new Vector2Int(2, 2) }, Goal = new Vector2Int(6, 2) },
                    new Board("cR", BoardKind.Mix, OrbTheme.River, "U", new Rect(16f, 15f, 14f, 10f), "shard") { Pair = "RV", Rows = new[] { "ab...b.", "b.a.bEb", ".a  .b.", "    ...", "    ..." }, Cells = new[] { 0, 3, 2, 0, 1, 3, 10, 0, 2, 3, 11, 1, 2, 2, 6, 1, 3, 2, 9, 0, 3, 3, 5, 0, 3, 4, 4, 0, 2, 4, 9, 1, 1, 4, 5, 1, 0, 4, 2, 0 }, Spots = new[] { new Vector2Int(3, 4), new Vector2Int(0, 4) }, Regions = "ab" },
                    new Board("cI", BoardKind.Mix, OrbTheme.Ice, "U", new Rect(16f, 15f, 14f, 10f), "s") { Pair = "IV", Rows = new[] { "iiiiiii", "    iii", "GGa iii", "##aiiii", ".iiiiii" }, Stones = new[] { new Vector2Int(0, 4), new Vector2Int(2, 0) }, Cells = new[] { 0, 1, 2, 0, 1, 1, 10, 0, 2, 1, 5, 1, 3, 1, 3, 1, 3, 2, 4, 0 }, Spots = new[] { new Vector2Int(3, 2) }, Regions = "a" },
                    new Board("cV", BoardKind.Slabs, OrbTheme.Volcano, "U", new Rect(16f, 15f, 14f, 10f), "shard") { Rows = new[] { "oo     ", "oooo oo", "oooooo ", "ooooooo", " oo   o" }, Start = new Vector2Int(7, 4), Goal = new Vector2Int(7, 1) }
                },
                Trails = new[]
                {
                    new[] { V(6f, -22f), V(2f, -20f), V(-4f, -14f), V(-3f, -11f), V(-4f, -2f), V(1f, -1.4f) },
                    new[] { V(39.6f, -22.96f), V(34f, -23f), V(28f, -17f), V(24f, -17f), V(20f, -15f), V(11f, -19f), V(2f, -20f), V(-4f, -14f), V(-3f, -11f), V(-4f, -2f), V(1f, -1.4f) },
                    new[] { V(1f, -1.4f), V(-4f, -2f), V(-3f, -6f), V(-5f, -8f) },
                    new[] { V(1f, -1.4f), V(6f, -0.4f) },
                    new[] { V(1f, -1.4f), V(-4f, -2f), V(-3f, -11f), V(-4f, -13f), V(-7f, -13f), V(-11f, -18f), V(-26f, -18f), V(-28f, -16.4f) },
                    new[] { V(-14f, -8f), V(-22f, -8f), V(-25f, -5f), V(-28f, -7f) },
                    new[] { V(1f, -1.4f), V(-4f, -2f), V(-3f, -5f), V(-4f, -14f), V(2f, -20f), V(11f, -19f), V(21f, -15f), V(33.4f, -2f) },
                    new[] { V(6f, 12.4f), V(8f, 14f), V(32f, 13f), V(33.4f, 11.5f) },
                    new[] { V(-14f, -8f), V(-19f, -8f), V(-18.6f, 0.6f) },
                    new[] { V(6f, 12.4f), V(8f, 14f), V(32f, 13f), V(33f, 12f), V(37f, 15.6f) },
                    new[] { V(1f, -1.4f), V(-4f, -2f), V(-3f, -11f), V(-7f, -13f), V(-11f, -18f), V(-26f, -18f), V(-28f, -16f), V(-32f, -18f), V(-38.07f, -23.73f) },
                    new[] { V(1f, -1.4f), V(-4f, -2f), V(-3f, -6f), V(-6f, -12.5f) },
                    new[] { V(-14f, -8f), V(-22f, -8f), V(-25f, -5f), V(-32.5f, -8.5f) },
                    new[] { V(6f, 12.4f), V(8f, 14f), V(12f, 14f), V(11.6f, 17.6f) },
                    new[] { V(-14f, -8f), V(-18f, -8f), V(-20.5f, -5.5f) },
                    new[] { V(6f, 12.4f), V(8f, 14f), V(15f, 13f), V(32f, 13f), V(31.5f, 13.5f) }
                },
                Drops = new Vector2[][] { new[] { V(14f, 11.6f), V(14f, 6.4f) }, new[] { V(-15.6f, -2f), V(-10.4f, -2f) } },
                Brooks = new[] { new Brook(1.5f, V(-2f, 31f), V(-9f, 31f), V(-15f, 29f), V(-22f, 30f), V(-31f, 33f)) },
                Ponds = new Vector3[0]
            },
        };
    }
}
