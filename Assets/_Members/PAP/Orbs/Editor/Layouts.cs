using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬 다섯의 층, 비탈, 판 마흔다섯, 길. task/tools/layout의 계산 도구가 적은 파일이라 손으로 고치지 않는다.
    /// 층 F는 바닷가의 낮은 땅이다. 비탈과 판은 이름으로 짝이 맞는다. 판 t1을 풀면 비탈 t1의 문이 열린다.
    /// </summary>
    public static class Layouts
    {
        public static readonly Dictionary<string, IsleLayout> All = new Dictionary<string, IsleLayout>
        {
            ["Plain"] = new IsleLayout
            {
                Seat = V(-31f, -17f), Heart = V(11.5f, 53.5f),
                Land = new[] { new Vector3(-7f, -26f, 7f) },
                Levels = new[]
                {
                    new Level("Q", 5.2f, V(-68f, 19f), V(-50f, 17.5f), V(-36f, 17f), V(-22f, 18f), V(-17f, 30f), V(-17f, 45f), V(-18f, 78f), V(-78f, 78f), V(-74f, 30f)),
                    new Level("M", 5.4f, V(-19f, 17f), V(-8f, 14.5f), V(6f, 14.5f), V(19f, 15f), V(23.5f, 17f), V(23.5f, 46f), V(-3f, 46f), V(-5f, 52f), V(-2f, 70f), V(-22f, 70f), V(-20f, 45f), V(-19f, 30f)),
                    new Level("U", 8.8f, V(21.5f, 14f), V(34f, 15.5f), V(50f, 17f), V(54f, 26f), V(54f, 40f), V(52f, 62f), V(22f, 62f), V(21.5f, 44f)),
                    new Level("H", 10f, V(-6f, 43f), V(21f, 42f), V(21f, 64f), V(-8f, 64f)),
                    new Level("R", 7.6f, V(-56f, 1f), V(-56f, -13f), V(-66f, -14f), V(-95f, -20f), V(-95f, 1f)),
                    new Level("C", 7.4f, V(63f, -16.5f), V(72f, -17f), V(95f, -22f), V(95f, -55f), V(66f, -50f), V(61f, -32f), V(61f, -22f))
                },
                Steps = new[]
                {
                    new Step("t1", "F", "Q", V(-40f, 12.5f), V(-40f, 19.5f)),
                    new Step("t2", "F", "R", V(-51.5f, 4.5f), V(-60.5f, -5f)),
                    new Step("d1", "F", "M", V(8f, 7.6f), V(8f, 16f)),
                    new Step("d2", "M", "U", V(13f, 19f), V(23.4f, 19f)),
                    new Step("d3", "F", "C", V(53.5f, -11.5f), V(64f, -20.5f)),
                    new Step("h1", "M", "H", V(12f, 31.5f), V(12f, 43.6f)),
                    new Step("s1", "F", "U", V(27f, 1.6f), V(27f, 16.6f)),
                    new Step("s2", "F", "M", V(-13f, 8f), V(-13f, 17f))
                },
                Boards = new[]
                {
                    new Board("t1", BoardKind.Stones, OrbTheme.Plain, "F", new Rect(-37f, 5f, 10f, 8f)) { Rows = new[] { ".G.  ", " ... ", ". .. ", ".. .S" } },
                    new Board("t2", BoardKind.Stones, OrbTheme.Plain, "Q", new Rect(-54f, 22f, 12f, 10f)) { Rows = new[] { "S.  . ", "T.. ..", ". ..P.", "H  . .", "....G." } },
                    new Board("d1", BoardKind.Rails, OrbTheme.Desert, "F", new Rect(20f, -26f, 14f, 10f)) { Cells = new[] { 1, 2, 6, 2, 3, 2, 3, 3, 5, 2, 2, 2 }, Spots = new[] { new Vector2Int(1, 2), new Vector2Int(4, 2) }, Goal = new Vector2Int(6, 2) },
                    new Board("d2", BoardKind.Stones, OrbTheme.Desert, "M", new Rect(-17f, 20f, 10f, 8f)) { Rows = new[] { "..P .", ".S.. ", "PT...", ".G  H" } },
                    new Board("d3", BoardKind.Rails, OrbTheme.Desert, "U", new Rect(31f, 18f, 14f, 10f)) { Cells = new[] { 2, 3, 6, 3, 3, 3, 5, 3, 5, 3, 5, 1, 5, 3, 5, 0, 5, 1, 2, 1 }, Spots = new[] { new Vector2Int(2, 1), new Vector2Int(4, 1), new Vector2Int(4, 3) }, Goal = new Vector2Int(6, 3) },
                    new Board("h1", BoardKind.Ice, OrbTheme.Ice, "M", new Rect(-6f, 17.6f, 10f, 8f)) { Rows = new[] { "#G..#.", ".#....", ".....#", "...#..", "..#..." }, Start = new Vector2Int(-1, 1) },
                    new Board("h2", BoardKind.Stones, OrbTheme.Ice, "H", new Rect(-3f, 47f, 10f, 8f)) { Rows = new[] { "..T  ", "S .G.", " ....", ". . H" } },
                    new Board("s1", BoardKind.Water, OrbTheme.River, "F", new Rect(-13f, -30f, 12f, 12f)) { Cells = new[] { 0, 0, 2, 0, 1, 0, 9, 0, 1, 1, 6, 0, 2, 1, 12, 0, 2, 0, 6, 1, 3, 0, 9, 0, 3, 1, 6, 0, 4, 1, 3, 1, 4, 2, 12, 1, 5, 2, 9, 1, 5, 1, 1, 0 }, Spots = new[] { new Vector2Int(5, 1) } },
                    new Board("s2", BoardKind.Slabs, OrbTheme.Volcano, "F", new Rect(-49f, -32f, 10f, 8f)) { Rows = new[] { "o oo ", "o ooo", "ooo o", " oooo" }, Start = new Vector2Int(-1, 0), Goal = new Vector2Int(3, 4) }
                },
                Trails = new[]
                {
                    new[] { V(-27f, -34f), V(-27f, -23f), V(-31f, -19.4f) },
                    new[] { V(-70.73f, 12.37f), V(-63f, 12f), V(-60f, 10f), V(-54f, 10f), V(-49f, 15f), V(-46f, 15f), V(-43f, 11f), V(-37f, 11f), V(-34f, 15f), V(-26f, 15f), V(-20f, 4f), V(-20f, -8f), V(-31f, -19.4f) },
                    new[] { V(64.32f, 22.65f), V(58f, 20f), V(51f, 14f), V(43f, 13f), V(30f, 0f), V(12f, 0f), V(5f, 4f), V(-19f, 4f), V(-20f, 3f), V(-20f, -8f), V(-31f, -19.4f) },
                    new[] { V(-31f, -19.4f), V(-20f, -8f), V(-20f, 4f), V(-26f, 15f), V(-34f, 15f), V(-37f, 11f), V(-40f, 11f), V(-40f, 12.5f) },
                    new[] { V(-31f, -19.4f), V(-39f, -19f), V(-51f, -9f), V(-50f, -7f), V(-51.5f, 4.5f) },
                    new[] { V(-31f, -19.4f), V(-20f, -8f), V(-20f, 3f), V(-19f, 4f), V(5f, 4f), V(8f, 7.6f) },
                    new[] { V(8f, 16f), V(13f, 19f) },
                    new[] { V(-31f, -19.4f), V(-20f, -8f), V(-20f, 3f), V(-19f, 4f), V(5f, 4f), V(12f, 0f), V(30f, 0f), V(43f, 13f), V(47f, 14f), V(51f, 14f), V(53f, 9f), V(53f, -10f), V(53.5f, -11.5f) },
                    new[] { V(8f, 16f), V(11f, 18f), V(11f, 31f), V(12f, 31.5f) },
                    new[] { V(-31f, -19.4f), V(-20f, -8f), V(-20f, 3f), V(-19f, 4f), V(5f, 4f), V(12f, 0f), V(27f, 0f), V(27f, 1.6f) },
                    new[] { V(23.4f, 19f), V(27f, 16.6f) },
                    new[] { V(-31f, -19.4f), V(-20f, -8f), V(-20f, 3f), V(-13f, 4f), V(-13f, 8f) },
                    new[] { V(8f, 16f), V(6f, 18f), V(-8f, 17f), V(-10f, 19f), V(-13f, 17f) },
                    new[] { V(12f, 43.6f), V(11.5f, 50.5f) },
                    new[] { V(-60.5f, -5f), V(-73.85f, -5.25f) },
                    new[] { V(64f, -20.5f), V(70f, -26f), V(72f, -29f), V(73f, -35f), V(76.62f, -39.05f) },
                    new[] { V(-31f, -19.4f), V(-20f, -8f), V(-20f, 4f), V(-26f, 15f), V(-34f, 15f), V(-38.5f, 9.5f) },
                    new[] { V(-40f, 19.5f), V(-40.5f, 20.5f) },
                    new[] { V(-31f, -19.4f), V(-20f, -8f), V(-20f, 3f), V(-19f, 4f), V(5f, 4f), V(12f, 0f), V(17f, 0f), V(17f, -17f), V(18.5f, -19.5f) },
                    new[] { V(8f, 16f), V(6f, 18f), V(-5f, 17f), V(-5.5f, 18.5f) },
                    new[] { V(23.4f, 19f), V(27f, 17f), V(29.5f, 18.5f) },
                    new[] { V(8f, 16f), V(5.5f, 18f) },
                    new[] { V(12f, 43.6f), V(12f, 46f), V(8.5f, 45.5f) },
                    new[] { V(-31f, -19.4f), V(-22f, -10f), V(-14.5f, -19.5f) },
                    new[] { V(-31f, -19.4f), V(-36f, -19f), V(-37.5f, -22.5f) }
                },
                Brooks = new[] { new Brook(1.3f, V(16f, 48f), V(16.6f, 43.5f), V(17f, 37f), V(17f, 30f)) },
                Ponds = new[] { new Vector3(17f, 28.5f, 2.6f), new Vector3(4f, -7f, 8.5f) }
            },
            ["Desert"] = new IsleLayout
            {
                Seat = V(-1f, -19.5f), Heart = V(-13f, 51f), Treasure = V(-62f, 4f),
                Land = new[] { new Vector3(-3f, 51f, 8f) },
                Levels = new[]
                {
                    new Level("Q", 6.6f, V(-30f, -13f), V(-30f, 21f), V(-38f, 32f), V(-36f, 72f), V(-80f, 72f), V(-90f, 20f), V(-90f, -12f), V(-60f, -10f), V(-45f, -14f)),
                    new Level("R", 9.6f, V(-55f, -4f), V(-55f, 11f), V(-66f, 13f), V(-76f, 8f), V(-76f, -8f), V(-62f, -8f)),
                    new Level("M", 6f, V(-33f, 20f), V(-10f, 18.6f), V(12f, 18.6f), V(17.6f, 18.4f), V(22f, 20f), V(22f, 50f), V(14f, 76f), V(-8f, 76f), V(-6f, 56f), V(-20f, 45f), V(-26f, 72f), V(-34f, 72f)),
                    new Level("H", 9.4f, V(-32f, 43f), V(9f, 43f), V(10f, 58f), V(8f, 76f), V(-14f, 76f), V(-32f, 72f)),
                    new Level("U", 9f, V(20.6f, 17f), V(33f, 18.6f), V(52f, 18f), V(70f, 24f), V(80f, 40f), V(70f, 70f), V(24f, 70f), V(20.6f, 44f)),
                    new Level("C", 8f, V(57.5f, -3f), V(70f, -6f), V(95f, -10f), V(95f, 18f), V(60f, 15f), V(57f, 8f))
                },
                Steps = new[]
                {
                    new Step("t1", "F", "Q", V(-23.5f, -8f), V(-34f, -6f)),
                    new Step("t2", "Q", "R", V(-46.5f, 0f), V(-56f, 1f)),
                    new Step("d1", "F", "M", V(9f, 11f), V(9f, 20f)),
                    new Step("d2", "M", "U", V(12.5f, 22f), V(21.8f, 22f)),
                    new Step("d3", "F", "C", V(45.5f, -1f), V(59f, 2f)),
                    new Step("h1", "M", "H", V(-10f, 34.5f), V(-10f, 44.4f)),
                    new Step("s1", "F", "U", V(27f, 4f), V(27f, 18.4f)),
                    new Step("s2", "F", "M", V(-27.5f, 10f), V(-27.5f, 21f))
                },
                Boards = new[]
                {
                    new Board("t1", BoardKind.Stones, OrbTheme.Plain, "F", new Rect(-18f, -13f, 10f, 8f)) { Rows = new[] { "S  .G", ".G.. ", "... P", "S. . " } },
                    new Board("t2", BoardKind.Stones, OrbTheme.Plain, "Q", new Rect(-51f, 5f, 12f, 10f)) { Rows = new[] { "G.....", ".. ...", "S ..G.", ".S  . ", ".. . ." } },
                    new Board("d1", BoardKind.Rails, OrbTheme.Desert, "F", new Rect(4f, -2f, 14f, 10f)) { Cells = new[] { 2, 1, 6, 1, 5, 1, 5, 4, 5, 3, 3, 3, 3, 3, 2, 3 }, Spots = new[] { new Vector2Int(2, 3), new Vector2Int(4, 3) }, Goal = new Vector2Int(6, 1) },
                    new Board("d2", BoardKind.Rails, OrbTheme.Desert, "M", new Rect(2.5f, 29f, 14f, 10f)) { Cells = new[] { 2, 2, 6, 2, 5, 2, 5, 3, 5, 2, 5, 4, 5, 3, 2, 3, 3, 3, 3, 1, 3, 2, 4, 2, 3, 2, 2, 2 }, Spots = new[] { new Vector2Int(3, 3), new Vector2Int(2, 3) }, Goal = new Vector2Int(6, 2) },
                    new Board("d3", BoardKind.Rails, OrbTheme.Desert, "U", new Rect(26f, 25f, 14f, 10f)) { Cells = new[] { 2, 0, 6, 0, 4, 0, 4, 3, 4, 2, 5, 2 }, Spots = new[] { new Vector2Int(4, 0), new Vector2Int(4, 3), new Vector2Int(3, 0) }, Goal = new Vector2Int(6, 0) },
                    new Board("h1", BoardKind.Water, OrbTheme.River, "M", new Rect(-31.6f, 21.6f, 12f, 12f)) { Cells = new[] { 0, 5, 2, 0, 1, 5, 10, 0, 2, 5, 9, 1, 2, 4, 3, 1, 1, 4, 12, 1, 1, 3, 3, 0, 2, 3, 12, 0, 2, 2, 5, 0, 2, 1, 3, 1, 1, 1, 3, 0, 1, 2, 4, 0 }, Spots = new[] { new Vector2Int(1, 2) } },
                    new Board("h2", BoardKind.Logs, OrbTheme.River, "H", new Rect(-6f, 47f, 12f, 10f)) { Rows = new[] { "... ..", ".G....", "....PS", "S.G...", "..P..." } },
                    new Board("s1", BoardKind.Ice, OrbTheme.Ice, "F", new Rect(30f, -39f, 10f, 8f)) { Rows = new[] { "......", "#.#...", "..#..#", "...#.G", "##...." }, Start = new Vector2Int(2, -1) },
                    new Board("s2", BoardKind.Slabs, OrbTheme.Volcano, "F", new Rect(-18f, 8f, 10f, 8f)) { Rows = new[] { "oooo ", "oo oo", " oo o", "ooooo" }, Start = new Vector2Int(-1, 3), Goal = new Vector2Int(0, -1) }
                },
                Trails = new[]
                {
                    new[] { V(8f, -34f), V(8f, -31f), V(-1f, -21.9f) },
                    new[] { V(67.85f, -14.95f), V(60f, -15f), V(54f, -21f), V(37f, -21f), V(26f, -31f), V(8f, -31f), V(-1f, -21.9f) },
                    new[] { V(-1f, -21.9f), V(-4f, -22f), V(-11f, -15f), V(-19f, -15f), V(-20f, -11f), V(-23.5f, -8f) },
                    new[] { V(-34f, -6f), V(-40f, -6f), V(-46.5f, 0f) },
                    new[] { V(-1f, -21.9f), V(8f, -31f), V(26f, -31f), V(37f, -21f), V(37f, -14f), V(35f, -9f), V(23f, 3f), V(23f, 6f), V(19f, 10f), V(11f, 9f), V(9f, 11f) },
                    new[] { V(9f, 20f), V(12.5f, 22f) },
                    new[] { V(-1f, -21.9f), V(8f, -31f), V(26f, -31f), V(37f, -21f), V(37f, -14f), V(35f, -9f), V(39f, -8f), V(45.5f, -1f) },
                    new[] { V(9f, 20f), V(7f, 22f), V(4f, 22f), V(-10f, 34.5f) },
                    new[] { V(-1f, -21.9f), V(8f, -31f), V(28f, -30f), V(37f, -21f), V(37f, -14f), V(35f, -9f), V(25f, 1f), V(27f, 4f) },
                    new[] { V(21.8f, 22f), V(27f, 18.4f) },
                    new[] { V(-1f, -21.9f), V(-4f, -22f), V(-11f, -15f), V(-20f, -14f), V(-20f, -11f), V(-22f, -9f), V(-21f, 3f), V(-27.5f, 10f) },
                    new[] { V(9f, 20f), V(7f, 22f), V(4f, 22f), V(-7f, 32f), V(-19f, 20f), V(-27.5f, 21f) },
                    new[] { V(-56f, 1f), V(-62f, 2f) },
                    new[] { V(-10f, 44.4f), V(-13f, 48f) },
                    new[] { V(59f, 2f), V(66f, 2f), V(70.73f, 6.63f) },
                    new[] { V(-1f, -21.9f), V(-4f, -22f), V(-8f, -18f), V(-7.5f, -14.5f) },
                    new[] { V(-34f, -6f), V(-37f, -6f), V(-37.5f, 3.5f) },
                    new[] { V(-1f, -21.9f), V(8f, -31f), V(26f, -31f), V(37f, -21f), V(37f, -14f), V(35f, -9f), V(25f, 1f), V(19f, -4f), V(13.5f, -3.5f) },
                    new[] { V(9f, 20f), V(11f, 22f), V(11f, 25f), V(9f, 27.5f) },
                    new[] { V(21.8f, 22f), V(24f, 22f), V(24.5f, 23.5f) },
                    new[] { V(9f, 20f), V(7f, 22f), V(4f, 22f), V(-7f, 32f), V(-18f, 20f) },
                    new[] { V(-10f, 44.4f), V(-7.5f, 45.5f) },
                    new[] { V(-1f, -21.9f), V(8f, -31f), V(26f, -31f), V(28.5f, -29.5f) },
                    new[] { V(-1f, -21.9f), V(-4f, -22f), V(-11f, -15f), V(-19f, -15f), V(-22f, -9f), V(-21f, 3f), V(-16f, 3f), V(-13f, 6f), V(-6.5f, 6.5f) }
                },
                Brooks = new Brook[0],
                Ponds = new[] { new Vector3(24f, -24f, 5f) }
            },
            ["River"] = new IsleLayout
            {
                Seat = V(7f, -20f), Heart = V(-27f, -18f), Treasure = V(-15f, 38f),
                Land = new[] { new Vector3(42f, -21f, 7f) },
                Levels = new[]
                {
                    new Level("Q", 6f, V(-26f, 19.5f), V(-10f, 18.6f), V(10f, 18.6f), V(27f, 18.4f), V(31f, 40f), V(31f, 66f), V(-14f, 66f), V(-26f, 44f)),
                    new Level("R", 9.4f, V(-10f, 30f), V(-10f, 45f), V(-18f, 48f), V(-31f, 44f), V(-31f, 30f)),
                    new Level("M", 5.2f, V(27.5f, -60f), V(27.5f, 19.5f), V(95f, 19.5f), V(95f, -60f)),
                    new Level("U", 8.4f, V(29f, 16.5f), V(54f, 17f), V(54f, 68f), V(32f, 68f), V(29f, 40f)),
                    new Level("C", 11.2f, V(54f, 17.5f), V(74f, 14.5f), V(95f, 30f), V(95f, 70f), V(64f, 56f), V(54f, 40f)),
                    new Level("H", 5.6f, V(-46f, -7f), V(-28f, -9f), V(-19.5f, -14f), V(-20f, -42f), V(-34f, -64f), V(-90f, -64f), V(-90f, -10f))
                },
                Steps = new[]
                {
                    new Step("t1", "F", "Q", V(10f, 10.5f), V(10f, 20.4f)),
                    new Step("t2", "Q", "R", V(-2f, 37f), V(-11.8f, 38f)),
                    new Step("d1", "F", "M", V(19.5f, -7f), V(29.2f, -7f)),
                    new Step("d2", "M", "U", V(49.4f, 9.4f), V(49.4f, 18.6f)),
                    new Step("d3", "U", "C", V(47.5f, 24f), V(56f, 27f)),
                    new Step("h1", "F", "H", V(-19f, -5f), V(-26f, -11.6f)),
                    new Step("s1", "Q", "U", V(23f, 27f), V(31f, 27f)),
                    new Step("s2", "F", "M", V(19.5f, 7f), V(29.2f, 7f))
                },
                Boards = new[]
                {
                    new Board("t1", BoardKind.Rails, OrbTheme.Desert, "F", new Rect(4f, -3f, 14f, 10f)) { Cells = new[] { 2, 4, 6, 4, 5, 4, 5, 0, 5, 1, 2, 1 }, Spots = new[] { new Vector2Int(2, 1), new Vector2Int(4, 1) }, Goal = new Vector2Int(6, 4) },
                    new Board("t2", BoardKind.Water, OrbTheme.Desert, "Q", new Rect(9f, 30f, 12f, 12f)) { Cells = new[] { 0, 2, 2, 0, 1, 2, 7, 1, 2, 2, 12, 0, 2, 1, 9, 0, 1, 1, 12, 1, 1, 0, 9, 0, 0, 0, 3, 0, 0, 1, 4, 0, 1, 3, 9, 1, 2, 3, 3, 1, 2, 4, 5, 0, 2, 5, 12, 1, 3, 5, 8, 0 }, Spots = new[] { new Vector2Int(0, 1), new Vector2Int(3, 5) } },
                    new Board("d1", BoardKind.Water, OrbTheme.River, "F", new Rect(-9f, -17f, 12f, 12f)) { Cells = new[] { 0, 2, 2, 0, 1, 2, 11, 0, 2, 2, 12, 0, 2, 1, 3, 0, 3, 1, 12, 0, 3, 0, 3, 1, 2, 0, 10, 0, 1, 0, 12, 1, 1, 1, 12, 0, 0, 1, 12, 1, 0, 0, 1, 0, 1, 3, 12, 1, 2, 3, 3, 1, 2, 4, 4, 0 }, Spots = new[] { new Vector2Int(0, 0), new Vector2Int(2, 4) } },
                    new Board("d2", BoardKind.Logs, OrbTheme.River, "M", new Rect(35f, -27f, 12f, 10f)) { Rows = new[] { "P.S...", ".G..P.", "G.....", "......", "...S.." } },
                    new Board("d3", BoardKind.Water, OrbTheme.River, "U", new Rect(34.6f, 26f, 12f, 12f)) { Cells = new[] { 0, 4, 2, 0, 1, 4, 9, 1, 1, 3, 3, 0, 2, 3, 9, 0, 2, 4, 12, 1, 3, 4, 12, 0, 3, 3, 9, 1, 4, 3, 15, 0, 5, 3, 8, 0, 4, 4, 5, 0, 4, 5, 6, 0, 5, 5, 9, 1, 5, 4, 1, 0, 4, 2, 12, 1, 5, 2, 9, 1, 5, 1, 1, 0 }, Spots = new[] { new Vector2Int(5, 3), new Vector2Int(5, 4), new Vector2Int(5, 1) } },
                    new Board("h1", BoardKind.Slabs, OrbTheme.Volcano, "M", new Rect(35f, 3f, 10f, 8f)) { Rows = new[] { " ooo ", " oooo", "ooo o", "ooo o" }, Start = new Vector2Int(5, 3), Goal = new Vector2Int(3, -1) },
                    new Board("h2", BoardKind.Lava, OrbTheme.Volcano, "H", new Rect(-49f, -30f, 12f, 12f)) { Cells = new[] { 0, 4, 2, 0, 1, 4, 13, 1, 1, 3, 9, 0, 0, 3, 6, 0, 0, 2, 5, 0, 0, 1, 6, 1, 1, 1, 9, 1, 1, 0, 6, 1, 2, 0, 8, 0, 2, 4, 10, 0, 3, 4, 10, 0, 4, 4, 10, 0, 5, 4, 3, 1, 5, 3, 1, 0 }, Spots = new[] { new Vector2Int(2, 0), new Vector2Int(5, 3) } },
                    new Board("s1", BoardKind.Stones, OrbTheme.Plain, "F", new Rect(-33f, 5f, 10f, 8f)) { Rows = new[] { " .G  ", " ..SP", " . ..", "G.S.." } },
                    new Board("s2", BoardKind.Ice, OrbTheme.Ice, "F", new Rect(-11f, -34f, 10f, 8f)) { Rows = new[] { "....#.", "..#...", "...#..", "#....#", "..#G.#" }, Start = new Vector2Int(-1, 1) }
                },
                Trails = new[]
                {
                    new[] { V(8f, -31f), V(7f, -22.4f) },
                    new[] { V(-48.62f, 32.65f), V(-49f, 20f), V(-43f, 13f), V(-43f, 6f), V(-35f, -1f), V(-20f, -1f), V(-10f, 8f), V(-1f, 8f), V(5f, 10f), V(18f, 9f), V(19f, 8f), V(18f, 5f), V(19f, -3f), V(17f, -5f), V(17f, -17f), V(15f, -19f), V(12f, -19f), V(8f, -23f), V(7f, -22.4f) },
                    new[] { V(7f, -22.4f), V(8f, -23f), V(12f, -19f), V(15f, -19f), V(17f, -17f), V(17f, -5f), V(19f, -3f), V(18f, 4f), V(19f, 8f), V(10f, 9f), V(10f, 10.5f) },
                    new[] { V(10f, 20.4f), V(10f, 23f), V(0f, 33f), V(-2f, 37f) },
                    new[] { V(7f, -22.4f), V(8f, -23f), V(12f, -19f), V(15f, -19f), V(17f, -17f), V(17f, -7f), V(19.5f, -7f) },
                    new[] { V(29.2f, -7f), V(37f, -7f), V(47f, 2f), V(49.4f, 9.4f) },
                    new[] { V(49.4f, 18.6f), V(46f, 21f), V(47.5f, 24f) },
                    new[] { V(7f, -22.4f), V(-3f, -22f), V(-5f, -20f), V(-9f, -20f), V(-19f, -5f) },
                    new[] { V(10f, 20.4f), V(10f, 23f), V(20f, 24f), V(23f, 27f) },
                    new[] { V(49.4f, 18.6f), V(46f, 22f), V(37f, 22f), V(31f, 27f) },
                    new[] { V(7f, -22.4f), V(8f, -23f), V(12f, -19f), V(15f, -19f), V(17f, -17f), V(17f, -5f), V(19f, -3f), V(18f, 5f), V(19.5f, 7f) },
                    new[] { V(-11.8f, 38f), V(-15f, 36f) },
                    new[] { V(-26f, -11.6f), V(-27f, -21f) },
                    new[] { V(56f, 27f), V(65.22f, 36.96f) },
                    new[] { V(7f, -22.4f), V(8f, -23f), V(12f, -19f), V(15f, -19f), V(17f, -17f), V(17f, -5f), V(13.5f, -4.5f) },
                    new[] { V(10f, 20.4f), V(10f, 23f), V(8f, 25f), V(9.5f, 28.5f) },
                    new[] { V(7f, -22.4f), V(5f, -22f), V(4.5f, -18.5f) },
                    new[] { V(29.2f, -7f), V(34f, -7f), V(33.5f, -15.5f) },
                    new[] { V(49.4f, 18.6f), V(45f, 22f), V(45f, 24.5f) },
                    new[] { V(29.2f, -7f), V(37f, -7f), V(43f, -1f), V(41.5f, 1.5f) },
                    new[] { V(-26f, -11.6f), V(-26f, -16f), V(-35.5f, -16.5f) },
                    new[] { V(7f, -22.4f), V(8f, -23f), V(12f, -19f), V(15f, -19f), V(17f, -17f), V(17f, -5f), V(19f, -3f), V(18f, 4f), V(19f, 8f), V(18f, 9f), V(5f, 10f), V(-1f, 8f), V(-10f, 8f), V(-18f, 1f), V(-21.5f, 3.5f) },
                    new[] { V(7f, -22.4f), V(1f, -22f), V(0.5f, -24.5f) }
                },
                Brooks = new[] { new Brook(1.7f, V(-17f, 29f), V(-15.8f, 24.5f), V(-16.4f, 20f), V(-18.8f, 15.6f), V(-19.4f, 11.6f), V(-17.8f, 7f), V(-16.2f, 2f), V(-16.2f, -4f), V(-15.2f, -9.6f), V(-14f, -14.6f), V(-15f, -19.6f), V(-17f, -23.4f), V(-17.9f, -27.6f), V(-18f, -32.6f)), new Brook(1.1f, V(32.4f, 21f), V(32f, 15.5f), V(31.5f, 12f)) },
                Ponds = new[] { new Vector3(32f, 12f, 2f) }
            },
            ["Ice"] = new IsleLayout
            {
                Seat = V(-1f, -19f), Heart = V(49f, 3f), Treasure = V(36f, 41f),
                Land = new[] { new Vector3(-18f, 27f, 8f), new Vector3(-46f, -7f, 8f) },
                Levels = new[]
                {
                    new Level("M", 5.2f, V(-45f, -14f), V(-27f, -13f), V(-26f, -2f), V(-27f, 10f), V(-29f, 19f), V(-45f, 20f), V(-96f, 20f), V(-96f, -14f)),
                    new Level("U", 8.6f, V(-60f, 19f), V(-27f, 18.6f), V(-7f, 19.8f), V(-7f, 40f), V(-7f, 80f), V(-40f, 80f), V(-60f, 48f)),
                    new Level("C", 11.2f, V(-48.6f, 20f), V(-48f, 44f), V(-60f, 75f), V(-95f, 75f), V(-95f, 18f)),
                    new Level("Q", 6.6f, V(17f, 18.6f), V(43f, 18.6f), V(47f, 11f), V(90f, 11f), V(90f, 62f), V(40f, 62f), V(30f, 60f), V(18f, 40f)),
                    new Level("R", 9.6f, V(28f, 35f), V(44f, 35f), V(44f, 48f), V(28f, 48f)),
                    new Level("H", 5.4f, V(43f, -15.5f), V(43f, 13f), V(98f, 14f), V(98f, -16f), V(60f, -15f))
                },
                Steps = new[]
                {
                    new Step("t1", "F", "Q", V(24f, 8.6f), V(24f, 20f)),
                    new Step("t2", "Q", "R", V(33f, 26.6f), V(33f, 36f)),
                    new Step("d1", "F", "M", V(-18.6f, -5f), V(-28.6f, -5f)),
                    new Step("d2", "M", "U", V(-36.6f, 10.4f), V(-36.6f, 20.4f)),
                    new Step("d3", "U", "C", V(-40f, 29f), V(-50f, 32f)),
                    new Step("h1", "F", "H", V(33.5f, -10.5f), V(44.4f, -9f)),
                    new Step("s1", "F", "U", V(-20f, 5f), V(-20f, 20.4f)),
                    new Step("s2", "F", "H", V(36.5f, 9f), V(46.5f, 9f))
                },
                Boards = new[]
                {
                    new Board("t1", BoardKind.Water, OrbTheme.River, "F", new Rect(5f, -8f, 12f, 12f)) { Cells = new[] { 0, 5, 2, 0, 1, 5, 9, 1, 1, 4, 9, 0, 0, 4, 12, 1, 0, 3, 5, 0, 0, 2, 6, 1, 1, 2, 10, 0, 2, 2, 14, 1, 3, 2, 3, 1, 3, 3, 5, 0, 3, 4, 4, 0, 2, 3, 5, 0, 2, 4, 5, 0, 2, 5, 6, 0, 3, 5, 8, 0 }, Spots = new[] { new Vector2Int(3, 4), new Vector2Int(3, 5) } },
                    new Board("t2", BoardKind.Ice, OrbTheme.River, "Q", new Rect(38f, 22f, 10f, 8f)) { Rows = new[] { "...#..", "G#...#", "#.....", "....#.", "......" }, Start = new Vector2Int(4, 5) },
                    new Board("d1", BoardKind.Blocks, OrbTheme.Ice, "F", new Rect(-14f, 6.4f, 12f, 10f)) { Rows = new[] { "..SP..", "G.....", "......", "....P.", " ....." } },
                    new Board("d2", BoardKind.Blocks, OrbTheme.Ice, "M", new Rect(-52f, 1f, 12f, 10f)) { Rows = new[] { "..P. .", "......", "S.....", "GGS...", "...  ." } },
                    new Board("d3", BoardKind.Blocks, OrbTheme.Ice, "U", new Rect(-23f, 21.8f, 12f, 10f)) { Rows = new[] { "P....G", ".PPP.S", "...SG.", "...GS ", "... .." } },
                    new Board("h1", BoardKind.Stones, OrbTheme.Plain, "M", new Rect(-52f, -12f, 12f, 10f)) { Rows = new[] { "..S. G", " P .S.", ". ....", " .....", "G. . ." } },
                    new Board("h2", BoardKind.Blocks, OrbTheme.Plain, "H", new Rect(53f, -6f, 12f, 10f)) { Rows = new[] { "..G ..", "......", ".G....", "..S..P", ".S. .P" } },
                    new Board("s1", BoardKind.Rails, OrbTheme.Desert, "F", new Rect(-27f, -36f, 14f, 10f)) { Cells = new[] { 2, 4, 6, 4, 5, 4, 5, 1, 5, 2, 4, 2, 4, 2, 4, 1 }, Spots = new[] { new Vector2Int(4, 1), new Vector2Int(4, 2) }, Goal = new Vector2Int(6, 4) },
                    new Board("s2", BoardKind.Slabs, OrbTheme.Volcano, "F", new Rect(13.6f, -29f, 10f, 8f)) { Rows = new[] { "oo oo", "ooooo", "ooooo", " oooo" }, Start = new Vector2Int(5, 0), Goal = new Vector2Int(4, 4) }
                },
                Trails = new[]
                {
                    new[] { V(4f, -31f), V(4f, -26f), V(-1f, -21.4f) },
                    new[] { V(-53.22f, -30.96f), V(-45f, -30f), V(-38f, -23f), V(-3f, -23f), V(-1f, -21.4f) },
                    new[] { V(-1f, -21.4f), V(4f, -26f), V(6f, -26f), V(18f, -16f), V(19f, 4f), V(24f, 8.6f) },
                    new[] { V(24f, 20f), V(33f, 26.6f) },
                    new[] { V(-1f, -21.4f), V(-3f, -23f), V(-17f, -23f), V(-17f, -7f), V(-18.6f, -5f) },
                    new[] { V(-28.6f, -5f), V(-31f, -3f), V(-31f, 4f), V(-36.6f, 10.4f) },
                    new[] { V(-36.6f, 20.4f), V(-37f, 26f), V(-40f, 29f) },
                    new[] { V(-1f, -21.4f), V(4f, -26f), V(6f, -26f), V(18f, -16f), V(19f, -9f), V(33.5f, -10.5f) },
                    new[] { V(-1f, -21.4f), V(-3f, -23f), V(-16f, -23f), V(-17f, -22f), V(-17f, -7f), V(-19f, -5f), V(-17f, -3f), V(-17f, 2f), V(-20f, 5f) },
                    new[] { V(-36.6f, 20.4f), V(-37f, 22f), V(-23f, 22f), V(-20f, 20.4f) },
                    new[] { V(-1f, -21.4f), V(4f, -26f), V(6f, -26f), V(13f, -19f), V(15f, -19f), V(18f, -16f), V(19f, 4f), V(24f, 9f), V(26f, 7f), V(35f, 7f), V(36.5f, 9f) },
                    new[] { V(44.4f, -9f), V(46f, -7f), V(46f, 4f), V(48f, 6f), V(46.5f, 9f) },
                    new[] { V(33f, 36f), V(36f, 39f) },
                    new[] { V(44.4f, -9f), V(46f, -7f), V(46f, 0f), V(49f, 0f) },
                    new[] { V(-50f, 32f), V(-54f, 32f), V(-62.28f, 40.33f) },
                    new[] { V(-1f, -21.4f), V(4f, -26f), V(6f, -26f), V(18f, -16f), V(18f, -10f), V(15.5f, -9.5f) },
                    new[] { V(24f, 20f), V(31f, 25f), V(35f, 21f), V(36.5f, 20.5f) },
                    new[] { V(-1f, -21.4f), V(-3f, -23f), V(-16f, -23f), V(-17f, -22f), V(-17f, -7f), V(-19f, -5f), V(-17f, -3f), V(-17f, 3f), V(-15.5f, 5f) },
                    new[] { V(-28.6f, -5f), V(-31f, -3f), V(-31f, 0f), V(-38.5f, -0.5f) },
                    new[] { V(-36.6f, 20.4f), V(-36f, 22f), V(-25f, 22f), V(-24.5f, 20.5f) },
                    new[] { V(-28.6f, -5f), V(-31f, -3f), V(-36f, -3f), V(-38.5f, -5.5f) },
                    new[] { V(44.4f, -9f), V(46f, -7f), V(51.5f, -7.5f) },
                    new[] { V(-1f, -21.4f), V(-3f, -23f), V(-11f, -23f), V(-11.5f, -24.5f) },
                    new[] { V(-1f, -21.4f), V(4f, -26f), V(6f, -26f), V(12f, -21.5f) }
                },
                Brooks = new Brook[0],
                Ponds = new Vector3[0]
            },
            ["Volcano"] = new IsleLayout
            {
                Seat = V(3f, -20f), Heart = V(57f, 13.2f), Treasure = V(-25f, 28f),
                Land = new[] { new Vector3(53f, 39f, 9f), new Vector3(50f, 34f, 10f), new Vector3(58f, 31f, 8f) },
                Levels = new[]
                {
                    new Level("M", 5.2f, V(26f, 13f), V(100f, 13f), V(100f, 60f), V(23f, 60f), V(23f, 24f)),
                    new Level("H", 8f, V(48.5f, -10f), V(100f, -12f), V(100f, 16f), V(48.5f, 16f)),
                    new Level("U", 8.4f, V(-23.4f, 22f), V(0f, 20f), V(24.5f, 21f), V(25f, 60f), V(-23.4f, 60f)),
                    new Level("Q", 5.6f, V(-26f, -8f), V(-24.5f, 0f), V(-25f, 10f), V(-26.5f, 20f), V(-48f, 25f), V(-90f, 36f), V(-90f, -16f), V(-41f, -15.6f), V(-37f, -10f)),
                    new Level("R", 8.8f, V(-22f, 19.5f), V(-48f, 19.5f), V(-70f, 34f), V(-70f, 72f), V(-22f, 72f)),
                    new Level("C", 8f, V(-41.5f, -14f), V(-41.5f, -26f), V(-44f, -44f), V(-40f, -80f), V(-90f, -80f), V(-90f, -14f))
                },
                Steps = new[]
                {
                    new Step("t1", "F", "Q", V(-18f, 1f), V(-28f, 1f)),
                    new Step("t2", "Q", "R", V(-33f, 11.5f), V(-33f, 21f)),
                    new Step("d1", "F", "M", V(38f, 5f), V(38f, 14.6f)),
                    new Step("d2", "M", "U", V(33f, 29f), V(23f, 29f)),
                    new Step("d3", "F", "C", V(-28.5f, -20f), V(-43f, -21f)),
                    new Step("h1", "M", "H", V(43f, 24f), V(49.6f, 15f)),
                    new Step("s1", "F", "U", V(8f, 7f), V(8f, 22f)),
                    new Step("s2", "F", "Q", V(-19f, -11f), V(-28f, -6f))
                },
                Boards = new[]
                {
                    new Board("t1", BoardKind.Ice, OrbTheme.Ice, "F", new Rect(-16f, -17f, 10f, 8f)) { Rows = new[] { "..##..", "......", "....#.", ".#...#", ".#.#.G" }, Start = new Vector2Int(-1, 3) },
                    new Board("t2", BoardKind.Blocks, OrbTheme.Ice, "Q", new Rect(-51f, 3f, 12f, 10f)) { Rows = new[] { "P....S", "......", ".G..  ", "......", "G...S." } },
                    new Board("d1", BoardKind.Stones, OrbTheme.Volcano, "F", new Rect(8f, -9f, 10f, 8f)) { Rows = new[] { ". .G.", ".... ", "S  .G", "S.   " } },
                    new Board("d2", BoardKind.Slabs, OrbTheme.Volcano, "M", new Rect(52f, 20.5f, 10f, 8f)) { Rows = new[] { "ooooo", "oo oo", "ooooo", "ooooo" }, Start = new Vector2Int(5, 2), Goal = new Vector2Int(1, 4) },
                    new Board("d3", BoardKind.Lava, OrbTheme.Volcano, "U", new Rect(-9f, 21f, 12f, 12f)) { Cells = new[] { 0, 4, 2, 0, 1, 4, 12, 0, 1, 3, 3, 0, 2, 3, 3, 1, 2, 4, 6, 0, 3, 4, 3, 1, 3, 5, 12, 1, 4, 5, 12, 0, 4, 4, 14, 1, 4, 3, 1, 0, 5, 4, 3, 1, 5, 3, 5, 0, 5, 2, 11, 1, 4, 2, 2, 0, 5, 1, 5, 0, 5, 0, 9, 0, 4, 0, 10, 0, 3, 0, 3, 0, 3, 1, 6, 0, 4, 1, 8, 0 }, Spots = new[] { new Vector2Int(4, 3), new Vector2Int(4, 2), new Vector2Int(4, 1) } },
                    new Board("h1", BoardKind.Rails, OrbTheme.Desert, "M", new Rect(45f, 29.4f, 14f, 10f)) { Cells = new[] { 2, 0, 6, 0, 5, 0, 5, 3, 4, 0, 2, 0, 5, 3, 5, 0, 5, 2, 3, 2, 4, 2, 4, 3 }, Spots = new[] { new Vector2Int(4, 3), new Vector2Int(4, 2) }, Goal = new Vector2Int(6, 0) },
                    new Board("h2", BoardKind.Stones, OrbTheme.Desert, "H", new Rect(51f, 0f, 10f, 8f)) { Rows = new[] { "T G  ", ".H...", "G.  S", ". ..S" } },
                    new Board("s1", BoardKind.Stones, OrbTheme.Plain, "F", new Rect(23f, -34.6f, 10f, 8f)) { Rows = new[] { "G.G .", "..   ", ". S..", ".S. ." } },
                    new Board("s2", BoardKind.Water, OrbTheme.River, "F", new Rect(-15f, -37f, 12f, 12f)) { Cells = new[] { 0, 3, 2, 0, 1, 3, 11, 0, 2, 3, 9, 0, 2, 4, 9, 1, 3, 4, 11, 1, 3, 5, 6, 0, 4, 5, 3, 1, 4, 4, 6, 1, 5, 4, 6, 1, 5, 5, 4, 0, 1, 4, 5, 0, 1, 5, 12, 0, 0, 5, 6, 0, 0, 4, 1, 0, 3, 3, 5, 0, 3, 2, 9, 0, 2, 2, 12, 1, 2, 1, 5, 0, 2, 0, 1, 0 }, Spots = new[] { new Vector2Int(5, 5), new Vector2Int(0, 4), new Vector2Int(2, 0) } }
                },
                Trails = new[]
                {
                    new[] { V(5f, -31f), V(5f, -24f), V(3f, -22.4f) },
                    new[] { V(55.28f, -32.33f), V(46f, -31f), V(41f, -26f), V(6f, -25f), V(3f, -22.4f) },
                    new[] { V(3f, -22.4f), V(-11f, -22f), V(-18f, -18f), V(-18f, -11f), V(-16f, -10f), V(-17f, -8f), V(-16f, -1f), V(-18f, 1f) },
                    new[] { V(-28f, 1f), V(-30f, 3f), V(-30f, 9f), V(-33f, 11.5f) },
                    new[] { V(3f, -22.4f), V(6f, -25f), V(24f, -25f), V(24f, -5f), V(28f, -1f), V(33f, 0f), V(38f, 5f) },
                    new[] { V(38f, 14.6f), V(38f, 24f), V(33f, 29f) },
                    new[] { V(3f, -22.4f), V(-11f, -22f), V(-18f, -18f), V(-26f, -18f), V(-28.5f, -20f) },
                    new[] { V(38f, 14.6f), V(38f, 24f), V(41f, 25f), V(43f, 24f) },
                    new[] { V(23f, 29f), V(15f, 29f), V(8f, 22f) },
                    new[] { V(3f, -22.4f), V(-11f, -22f), V(-13f, -20f), V(-16f, -20f), V(-18f, -18f), V(-18f, -11f), V(-19f, -11f) },
                    new[] { V(-28f, 1f), V(-30f, -1f), V(-30f, -4f), V(-28f, -6f) },
                    new[] { V(-33f, 21f), V(-31f, 23f), V(-28f, 23f), V(-25f, 26f) },
                    new[] { V(49.6f, 15f), V(52f, 13f), V(55f, 13f), V(57f, 10.2f) },
                    new[] { V(-43f, -21f), V(-46f, -21f), V(-56f, -31f), V(-56f, -36f), V(-59.92f, -40.05f) },
                    new[] { V(3f, -22.4f), V(-4f, -22f), V(-4.5f, -18.5f) },
                    new[] { V(-28f, 1f), V(-30f, 3f), V(-37.5f, 1.5f) },
                    new[] { V(3f, -22.4f), V(6f, -25f), V(23f, -25f), V(24f, -24f), V(24f, -11f), V(16.5f, -10.5f) },
                    new[] { V(38f, 14.6f), V(38f, 23f), V(42f, 25f), V(44f, 28f), V(46f, 27f), V(50.5f, 19f) },
                    new[] { V(23f, 29f), V(15f, 29f), V(10f, 24f), V(4.5f, 28.5f) },
                    new[] { V(38f, 14.6f), V(38f, 23f), V(43.5f, 28f) },
                    new[] { V(49.6f, 15f), V(52f, 13f), V(49.5f, 9.5f) },
                    new[] { V(3f, -22.4f), V(6f, -25f), V(21.5f, -25f) },
                    new[] { V(3f, -22.4f), V(-1f, -22f), V(-1.5f, -23.5f) }
                },
                Brooks = new[] { new Brook(1.8f, V(3f, 45f), V(11f, 42f), V(18f, 41f), V(22f, 46f), V(25f, 56f), V(27f, 68f)) },
                Ponds = new Vector3[0]
            },
        };
    }
}
