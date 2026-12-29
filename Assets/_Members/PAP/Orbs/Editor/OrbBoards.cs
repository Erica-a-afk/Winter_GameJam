using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEditor;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;
using Object = UnityEngine.Object;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬 하나에 다섯 구슬의 퍼즐을 심는다. 판은 빠진 자리의 테두리에 걸쳐 있다.
    /// 바깥쪽 칸은 부서진 채 섬에 흩어져 처음부터 보이고, 안쪽 칸은 구슬 속 땅에 딸려 솟아 하나로 맞물린다.
    /// 어느 판이 어느 조각에 걸치는지는 섬마다 다르다. 자리는 Sockets에서 정한다.
    /// </summary>
    public class OrbBoards
    {
        private const float StoneCell = 2f, ChannelCell = 2f, IceCell = 1.6f, LavaCell = 1.9f;
        // 판의 윗면. 잘린 자리 둘레의 땅은 이 높이에 맞춰 평평하다
        private const float BoardLift = 0.14f;

        // 판마다 첫 칸(남서쪽 구석 칸의 가운데). 가운데 구멍의 중심 기준
        private Vector2 StoneCorner => V(-14f, -2f) + Sockets.Shift(site.Plan, 0);
        private Vector2 ChannelCorner => V(-10.5f, -11.5f) + Sockets.Shift(site.Plan, 1);
        private Vector2 IceCorner => V(2.8f, 4.8f) + Sockets.Shift(site.Plan, 2);
        private Vector2 LavaCorner => V(4f, -11.2f) + Sockets.Shift(site.Plan, 3);

        private static readonly Color Stone = Hex("8E8A80"), Gold = Hex("D2A24A");

        private readonly IslandSite site;
        private readonly IsleParts parts;
        private readonly Vector2 center;
        private readonly int seed;

        // 지금 짓는 판
        private OrbWorlds world;
        private Transform root;
        private List<Transform> shards;
        private List<Vector3> places;
        private List<Quaternion> turns;

        public OrbBoards(IslandSite site, IsleParts parts, int seed)
        {
            (this.site, this.parts, this.seed) = (site, parts, seed);
            center = new Vector2(site.Plan.Hole.x, site.Plan.Hole.y);
        }

        /// <summary>판이 걸치는 땅을 평평하게 두고 소품을 비운다.</summary>
        public static void Prepare(IslandPlan plan)
        {
            Straits.Shape(plan);
            Sockets.Shape(plan);
        }

        internal static float Distance(Rect rect, Vector2 p) =>
            new Vector2(Mathf.Max(0f, Mathf.Max(rect.xMin - p.x, p.x - rect.xMax)), Mathf.Max(0f, Mathf.Max(rect.yMin - p.y, p.y - rect.yMax))).magnitude;

        private Vector2 Flat(Vector3 local) => new Vector2(root.localPosition.x + local.x, root.localPosition.z + local.z) - center;
        private bool IsInHole(Vector2 p) => site.Plan.SocketInside(center + p) > 0.3f;

        // ---------------------------------------------------------------- 뼈대

        private T Begin<T>(OrbTheme theme, Vector2 corner, Func<Vector2, float> board) where T : MergePuzzle
        {
            world = OrbWorlds.Create(site, theme, seed + (int)theme * 7, board);
            parts.Worlds[(int)theme] = world;
            root = BuildKit.Child(site.Root, "Puzzle_" + theme, new Vector3(center.x + corner.x, PlainIsle.Ground + BoardLift, center.y + corner.y));
            (shards, places, turns) = (new List<Transform>(), new List<Vector3>(), new List<Quaternion>());
            var puzzle = root.gameObject.AddComponent<T>();
            parts.Puzzles[(int)theme] = puzzle;
            return puzzle;
        }

        private void Finish(MergePuzzle puzzle, IEnumerable<YardResult> results)
        {
            BuildKit.SetFields(puzzle, ("world", world.Root), ("terrain", site.Root.Find("Terrain").GetComponent<Collider>()));
            BuildKit.SetArray(puzzle, "shards", shards);
            BuildKit.SetArray(puzzle, "results", results.ToList());
            var serialized = new SerializedObject(puzzle);
            SerializedProperty placeArray = serialized.FindProperty("wholePlaces"), turnArray = serialized.FindProperty("wholeTurns");
            placeArray.arraySize = turnArray.arraySize = shards.Count;
            for (int i = 0; i < shards.Count; i++)
            {
                placeArray.GetArrayElementAtIndex(i).vector3Value = places[i];
                turnArray.GetArrayElementAtIndex(i).quaternionValue = turns[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // 판의 한 조각. 잘린 자리 위면 구슬 속 땅에 딸리고, 섬 쪽이면 부서진 자세로 놓아 둔다
        private Transform Settle(Transform piece, float mess = 1f)
        {
            if (IsInHole(Flat(piece.localPosition)))
            {
                piece.SetParent(world.Root, true);
                return piece;
            }

            Break(piece, piece.localPosition, mess);
            return piece;
        }

        private void Break(Transform piece, Vector3 pivot, float mess)
        {
            shards.Add(piece);
            places.Add(piece.localPosition);
            turns.Add(piece.localRotation);
            var random = new System.Random(seed * 31 + shards.Count * 17);
            Quaternion tilt = Quaternion.AngleAxis(Range(random, 7f, 19f) * mess, Quaternion.Euler(0f, Range(random, 0f, 360f), 0f) * Vector3.right) * Quaternion.Euler(0f, Range(random, -16f, 16f) * mess, 0f);
            Vector2 out2 = site.Plan.SocketOutward(center + Flat(pivot));
            Vector3 shift = new Vector3(out2.x * 0.3f + Range(random, -0.32f, 0.32f), Range(random, -0.2f, 0.02f), out2.y * 0.3f + Range(random, -0.32f, 0.32f)) * mess;
            piece.localPosition = pivot + shift + tilt * (piece.localPosition - pivot);
            piece.localRotation = tilt * piece.localRotation;
        }

        private Transform Piece(string name, Vector3 local, Action<LowPolyMesh> build, Material material = null, float mess = 1f)
        {
            GameObject piece = BuildKit.Model(root, name, site.MeshName(name), local, 0f, build);
            if (material != null) piece.GetComponent<Renderer>().sharedMaterial = material;
            return Settle(piece.transform, mess);
        }

        // 합쳐진 동안에만 거북이를 막는다
        private BoxCollider Wall(Vector3 local, Vector3 size)
        {
            Transform holder = BuildKit.Child(root, "Block", local);
            holder.SetParent(world.Root, true);
            var box = holder.gameObject.AddComponent<BoxCollider>();
            box.size = size;
            return box;
        }

        private BoxCollider Area(Vector3 local, Vector3 size)
        {
            BoxCollider box = site.Trigger(root, "Area", local, size);
            box.transform.SetParent(world.Root, true);
            return box;
        }

        private ResetPlate Reset(Vector2 at)
        {
            Transform plate = RailSet.ResetPlate(site, world.Root, world.On(at, 0.08f), out BoxCollider sensor);
            var reset = plate.parent.gameObject.AddComponent<ResetPlate>();
            BuildKit.SetFields(reset, ("sensor", sensor), ("plate", plate));
            return reset;
        }

        // 판 바로 옆, 구슬 속 땅 위의 빈자리
        private Vector2 Beside(Rect area)
        {
            // 넉넉한 자리부터 찾고, 좁은 조각이면 테두리에 더 붙인다
            for (float room = 2.4f; room > 0.9f; room -= 0.7f)
                for (int i = 0; i < 32 * 30; i++)
                {
                    float angle = i % 32 * Mathf.PI / 16f, away = 2.4f + i / 32 * 0.4f;
                    Vector2 way = V(Mathf.Cos(angle), Mathf.Sin(angle)), at = area.center + V(way.x * (area.width * 0.5f + away), way.y * (area.height * 0.5f + away));
                    if (Distance(area, at) > 2.2f && site.Plan.SocketInside(center + at) > room && site.Plan.Inland(center + at) > 3f) return at;
                }

            throw new InvalidOperationException(site.Plan.Name + ": 되돌리는 발판을 놓을 자리가 판 옆에 없습니다");
        }

        private static void SetCells(Object target, string name, IReadOnlyList<Vector2Int> cells)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty array = serialized.FindProperty(name);
            array.arraySize = cells.Count;
            for (int i = 0; i < cells.Count; i++) array.GetArrayElementAtIndex(i).vector2IntValue = cells[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetCell(Object target, string name, Vector2Int cell)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(name).vector2IntValue = cell;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------------------------------------------------------------- 평야: 선돌

        /// <summary>
        /// 판석이 깔린 선돌 터. board는 위에서 아래로 한 줄씩, '.'는 판석, 'S'는 선돌, 'G'는 받침, 'P'는 서 있는 돌기둥, 빈칸은 풀밭이다.
        /// </summary>
        public void Stones(string[] board, params YardResult[] results)
        {
            int width = board[0].Length, height = board.Length;
            char At(int x, int y) => x < 0 || y < 0 || x >= width || y >= height ? ' ' : board[height - 1 - y][x];
            var area = new Rect(StoneCorner - Vector2.one, new Vector2(width, height) * StoneCell);
            Vector2 resetAt = Beside(area);
            var yard = Begin<StoneYard>(OrbTheme.Plain, StoneCorner, p => Mathf.Min(Distance(area, p), Vector2.Distance(p, resetAt) - 1.6f));
            var floor = new List<Vector2Int>();
            var goals = new List<Vector2Int>();
            var stones = new List<Object>();
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                {
                    char kind = At(x, y);
                    if (kind == ' ') continue;
                    Vector3 local = new Vector3(x, 0f, y) * StoneCell;
                    int cx = x, cy = y, tile = x * 31 + y * 17 + seed;
                    Piece("StoneTile", local, m =>
                    {
                        // 큰 판석 하나를 네 조각으로 맞춘 칸
                        for (int k = 0; k < 4; k++)
                            m.Slab(new Vector3(k % 2 - 0.5f, -0.07f, k / 2 - 0.5f), new Vector3(0.95f, 0.16f, 0.95f), 0f, Shade(Stone, 0.78f + (tile * 7 + k * 5) % 6 * 0.035f), tile * 4 + k, 0.045f, 0.03f);
                        // 풀밭과 만나는 쪽에만 낮은 돌턱을 둘러 어디까지 밀리는지 보인다
                        foreach (Vector2Int side in RailTrack.Ways)
                            if (At(cx + side.x, cy + side.y) == ' ') m.Slab(new Vector3(side.x, 0f, side.y) * 1.04f + Vector3.down * 0.03f, new Vector3(2.04f, 0.2f, 0.2f), side.x != 0 ? 90f : 0f, Shade(Stone, 1.08f), tile + side.x * 3 + side.y * 5, 0.05f, 0.03f);
                        if (kind != 'G') return;
                        m.Turned(Vector3.up * 0.005f, Vector3.up, Shade(Stone, 0.55f), 28, new Vector2(0f, 0.01f), new Vector2(0.76f, 0.01f));
                        m.Turned(Vector3.zero, Vector3.up, Gold, 28, new Vector2(0.76f, 0f), new Vector2(0.78f, 0.045f), new Vector2(0.9f, 0.045f), new Vector2(0.92f, 0f));
                    });
                    if (kind == 'P')
                    {
                        Piece("StandingPillar", local, m => Structures.Pillar(m, 2.8f, 0.62f, Shade(Stone, 1.1f), true, seed + 5));
                        Wall(local + Vector3.up * 1.2f, new Vector3(1.7f, 2.4f, 1.7f));
                        continue;
                    }

                    var cell = new Vector2Int(x, y);
                    floor.Add(cell);
                    if (kind == 'G') goals.Add(cell);
                    if (kind == 'S') stones.Add(AddStone(yard, cell, local, seed + stones.Count));
                }

            BuildKit.SetNumber(yard, "cellSize", StoneCell);
            BuildKit.SetFields(yard, ("reset", Reset(resetAt)));
            BuildKit.SetArray(yard, "stones", stones);
            SetCells(yard, "floor", floor);
            SetCells(yard, "goals", goals);
            Finish(yard, results);
        }

        // 거북이보다 키가 큰, 밀 수 있는 선돌. 밑동에 받침과 짝이 맞는 금빛 테가 있다
        private PushStone AddStone(StoneYard yard, Vector2Int cell, Vector3 at, int look)
        {
            Transform stone = BuildKit.Child(root, "PushStone", at);
            var box = stone.gameObject.AddComponent<BoxCollider>();
            box.center = Vector3.up * 1.1f;
            box.size = new Vector3(1.5f, 2.2f, 1.5f);
            stone.gameObject.AddComponent<Rigidbody>().isKinematic = true;
            GameObject model = BuildKit.Model(stone, "Model", site.MeshName("PushStone"), Vector3.zero, 0f, m =>
            {
                m.Turned(Vector3.zero, Vector3.up, Shade(Stone, 0.95f), 22, new Vector2(0f, 0.02f), new Vector2(0.7f, 0.02f), new Vector2(0.72f, 0.42f), new Vector2(0.62f, 0.54f), new Vector2(0f, 0.54f));
                m.Turned(new Vector3(0f, 0.24f, 0f), Vector3.up, Gold, 28, new Vector2(0.7f, -0.06f), new Vector2(0.77f, 0f), new Vector2(0.7f, 0.07f));
                m.Slab(new Vector3(0f, 1.42f, 0f), new Vector3(0.94f, 2f, 0.74f), 8f + look * 23f, Stone, look + 7, 0.18f, 0.1f, Quaternion.Euler(3f, 0f, 2f));
                m.Blob(new Vector3(0f, 2.38f, 0f), new Vector3(0.42f, 0.1f, 0.32f), Hex("4E6B35"), Hex("8A9A4C"), look, 0.2f, 3);
            });
            var push = stone.gameObject.AddComponent<PushStone>();
            BuildKit.SetFields(push, ("yard", yard), ("model", model.transform), ("dust", site.Dust(stone, Vector3.up * 0.1f, 1.2f)));
            SetCell(push, "start", cell);
            if (IsInHole(Flat(at))) stone.SetParent(world.Root, true);
            return push;
        }

        // ---------------------------------------------------------------- 사막: 선로와 수레

        /// <summary>0번 줄이 동쪽으로 뻗어 섬에 남은 선로와 이어진다.</summary>
        public void Rails(RailTrack track, Func<Vector2Int, float> lift, (int I, int J, bool IsHeavy)[] carts, Vector2 resetAt, Action<RailSet> join, Func<Vector2Int, bool> isLaid = null)
        {
            float Near(Vector2 p) => Mathf.Min(track.Links.Keys.Min(cell => Vector2.Distance(p, track.At(cell.x, cell.y) - center)) - 1.1f, Vector2.Distance(p, resetAt + V(0f, 0.8f)) - 1.8f);
            var puzzle = Begin<RailPuzzle>(OrbTheme.Desert, track.Origin - center, Near);
            var rails = new RailSet(site, "OrbRails", track, world.Root, lift);
            foreach ((int i, int j, bool isHeavy) in carts)
            {
                Cart cart = rails.AddCart(i, j, isHeavy);
                cart.transform.SetParent(IsInside(track, new Vector2Int(i, j)) ? world.Root : root, true);
            }

            join(rails);
            rails.Finish(center + resetAt, track.Links.Keys.Where(cell => !IsInside(track, cell)).ToArray());
            rails.Yard.enabled = false;

            // 섬에 남은 선로. 끊긴 자리에 가까운 칸은 휘고 튀어 올라 있다
            bool IsLand(Vector2Int cell) => !IsInside(track, cell) && (isLaid == null || isLaid(cell));
            bool IsBent(Vector2Int cell) => site.Plan.SocketInside(track.At(cell.x, cell.y)) > -4.6f;
            rails.LayTrack(site.Root, cell => IsLand(cell) && !IsBent(cell)).name = "OldRails";
            foreach (Vector2Int bent in track.Links.Keys.Where(cell => IsLand(cell) && IsBent(cell)))
            {
                Transform piece = rails.LayTrack(site.Root, cell => cell == bent).transform;
                piece.name = "BentRail";
                piece.SetParent(root, true);
                Break(piece, piece.localPosition + RailSet.Local(bent.x, bent.y), 0.8f);
            }

            BuildKit.SetFields(puzzle, ("yard", rails.Yard));
            BuildKit.SetArray(puzzle, "carts", rails.Carts);
            Finish(puzzle, Array.Empty<YardResult>());
        }

        private bool IsInside(RailTrack track, Vector2Int cell) => IsInside(site.Plan, track, cell);

        /// <summary>그 칸의 선로가 잘려 나간 땅 위에 있는지.</summary>
        public static bool IsInside(IslandPlan plan, RailTrack track, Vector2Int cell) => plan.SocketInside(track.At(cell.x, cell.y)) > -0.6f;

        /// <summary>선로 끝의 돌 누름쇠. 바위를 실은 수레가 닿으면 눌린다.</summary>
        public ResultPlug Plug(RailTrack track, int i, int j, params YardResult[] results)
        {
            Vector2 at = track.At(i, j);
            GameObject plug = site.Place("RailPlug", at.x, at.y, 0f, m =>
            {
                for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(0.5f, 0.6f, s * 0.95f), new Vector3(1.1f, 1.6f, 0.7f), 0f, Shade(Stone, 0.9f + s * 0.05f), 4 + s, 0.1f, 0.05f);
                m.Slab(new Vector3(0.9f, 0.7f, 0f), new Vector3(0.6f, 1.7f, 1.6f), 0f, Shade(Stone, 1.05f), 9, 0.1f, 0.05f);
                m.Tube(new Vector3(0.6f, 0.6f, 0f), new Vector3(0f, 0.6f, 0f), 0.42f, 0.42f, 14, Structures.Iron, Shade(Structures.Iron, 1.3f));
                m.Tube(new Vector3(0f, 0.6f, 0f), new Vector3(-0.12f, 0.6f, 0f), 0.56f, 0.5f, 14, Gold, Shade(Gold, 1.1f));
            });
            site.Block(plug, new Vector3(0.6f, 0.8f, 0f), new Vector3(1.4f, 1.6f, 2.4f));
            var stop = plug.AddComponent<ResultPlug>();
            BuildKit.SetArray(stop, "results", results);
            return stop;
        }

        // ---------------------------------------------------------------- 강: 돌리는 물길

        /// <summary>cells는 칸마다 x, y, 이어진 방향, 돌릴 수 있으면 1. 첫 칸이 샘이고 sinks가 물이 닿아야 하는 칸이다.</summary>
        public void Channel(int[] cells, Vector2Int[] sinks, params YardResult[] results)
        {
            var spots = Enumerable.Range(0, cells.Length / 4).Select(i => (Cell: new Vector2Int(cells[i * 4], cells[i * 4 + 1]), Links: cells[i * 4 + 2], IsTurning: cells[i * 4 + 3] == 1)).ToList();
            float Board(Vector2 p) => spots.Min(spot => Distance(new Rect(ChannelCorner + (Vector2)spot.Cell * ChannelCell - Vector2.one, Vector2.one * 2f), p));
            var yard = Begin<ChannelYard>(OrbTheme.River, ChannelCorner, Board);
            var tiles = new List<ChannelTile>();
            for (int i = 0; i < spots.Count; i++) tiles.Add(AddTile(yard, spots[i].Cell, spots[i].Links, spots[i].IsTurning, i == 0 ? 1 : sinks.Contains(spots[i].Cell) ? 2 : 0));
            BuildKit.SetFields(yard, ("source", tiles[0]));
            BuildKit.SetArray(yard, "tiles", tiles);
            BuildKit.SetArray(yard, "sinks", tiles.Where(tile => sinks.Contains(tile.Cell)).ToList());
            Finish(yard, results);
        }

        // kind 0 물길, 1 샘, 2 물이 나가는 돌그릇
        private ChannelTile AddTile(ChannelYard yard, Vector2Int cell, int links, bool isTurning, int kind)
        {
            Vector3 at = new Vector3(cell.x, 0f, cell.y) * ChannelCell;
            Transform holder = BuildKit.Child(root, isTurning ? "TurnTile" : kind == 1 ? "SpringTile" : kind == 2 ? "SinkTile" : "ChannelTile", at);
            int look = cell.x * 7 + cell.y * 13 + 60;
            Color stone = isTurning ? Hex("A79E8C") : Hex("77787A");
            bool Opens(int way) => (links & (1 << way)) != 0;
            Vector3 Way(int way) => new Vector3(RailTrack.Ways[way].x, 0f, RailTrack.Ways[way].y);
            const float gutter = 0.42f;
            Transform model = BuildKit.Child(holder, "Model", Vector3.zero);
            BuildKit.Model(model, "Stone", site.MeshName("ChannelStone"), Vector3.zero, 0f, m =>
            {
                m.Slab(Vector3.down * 0.26f, new Vector3(1.9f, 0.16f, 1.9f), 0f, Shade(stone, 0.62f), look, 0.03f, 0.02f);
                for (int i = 0; i < 4; i++)
                {
                    // 네 모서리의 둑돌과, 막힌 쪽을 메운 돌
                    Vector3 corner = (Way(i) + Way((i + 1) % 4)) * 0.69f;
                    m.Slab(corner + Vector3.down * 0.05f, new Vector3(0.56f, 0.38f, 0.56f), 0f, Shade(stone, 0.88f + (look + i) % 4 * 0.05f), look + i, 0.06f, 0.03f);
                    if (!Opens(i)) m.Slab(Way(i) * 0.69f + Vector3.down * 0.05f, new Vector3(i % 2 == 0 ? 0.86f : 0.56f, 0.38f, i % 2 == 0 ? 0.56f : 0.86f), 0f, Shade(stone, 0.95f), look + i + 9, 0.06f, 0.03f);
                    // 돌릴 수 있는 칸에는 손잡이처럼 선돌이 섰다
                    if (isTurning) m.Slab(corner + Vector3.up * 0.42f, new Vector3(0.4f, 0.78f, 0.4f), 45f, Shade(stone, 1.06f + i % 2 * 0.06f), look + i + 20, 0.09f, 0.05f);
                }

                if (isTurning) m.Turned(Vector3.down * 0.02f, Vector3.up, Gold, 32, new Vector2(1.02f, 0f), new Vector2(1f, 0.05f), new Vector2(0.95f, 0.05f), new Vector2(0.94f, 0f));
                if (kind == 2) m.Turned(Vector3.zero, Vector3.up, Shade(stone, 1.2f), 26, new Vector2(0.98f, 0f), new Vector2(0.94f, 0.42f), new Vector2(0.78f, 0.44f), new Vector2(0.72f, 0f));
                if (kind != 1) return;
                Vector3 mouth = Way(Enumerable.Range(0, 4).First(Opens));
                for (int i = 0; i < 6; i++) m.Slab(mouth * -0.75f + new Vector3((i % 3 - 1) * 0.12f, 0.3f + i % 2 * 0.35f, (i % 3 - 1) * 0.7f), new Vector3(0.7f, 1f + i % 2 * 0.6f, 0.8f), i * 31f, Shade(Hex("5A6066"), 0.9f + i % 3 * 0.12f), look + i + 40, 0.18f, 0.1f);
            });

            var sheet = new LowPolyMesh();
            void Sheet(Vector2 a, Vector2 b) => sheet.FlowQuad(new Vector3(a.x, 0f, a.y), new Vector3(a.x, 0f, b.y), new Vector3(b.x, 0f, b.y), new Vector3(b.x, 0f, a.y), a * 0.3f, V(a.x, b.y) * 0.3f, b * 0.3f, V(b.x, a.y) * 0.3f);
            Sheet(V(-gutter, -gutter), V(gutter, gutter));
            if (Opens(0)) Sheet(V(-gutter, gutter), V(gutter, 1f));
            if (Opens(1)) Sheet(V(gutter, -gutter), V(1f, gutter));
            if (Opens(2)) Sheet(V(-gutter, -1f), V(gutter, -gutter));
            if (Opens(3)) Sheet(V(-1f, -gutter), V(-gutter, gutter));
            // 물은 오르내리므로 높이 0에 두고, 눈에 보이는 면만 둑 안쪽에 맞춘다
            Transform water = BuildKit.Child(model, "Water", Vector3.zero);
            GameObject surface = BuildKit.Part(water, "Surface", BuildKit.SaveMesh(site.MeshName("ChannelWater"), sheet.ToMesh(true)), BuildKit.Puddle);
            surface.transform.localPosition = Vector3.up * 0.04f;
            BuildKit.NoShadow(surface);
            water.gameObject.SetActive(false);

            ParticleSystem spill = BuildKit.CreateSpray(holder, 0.28f);
            spill.transform.localPosition = Vector3.up * 0.08f;
            ParticleSystem.MainModule main = spill.main;
            main.playOnAwake = false;
            if (isTurning || kind == 1)
            {
                var box = holder.gameObject.AddComponent<BoxCollider>();
                box.center = Vector3.up * 0.6f;
                box.size = new Vector3(1.5f, 1.2f, 1.5f);
                if (isTurning) holder.gameObject.AddComponent<Rigidbody>().isKinematic = true;
            }

            var tile = holder.gameObject.AddComponent<ChannelTile>();
            BuildKit.SetFields(tile, ("yard", yard), ("model", model), ("water", water), ("spill", spill));
            SetCell(tile, "cell", cell);
            BuildKit.SetChoice(tile, "links", links);
            BuildKit.SetFlag(tile, "isFixed", !isTurning);
            Settle(holder, 0.8f);
            return tile;
        }

        // ---------------------------------------------------------------- 얼음: 미끄러지는 판

        /// <summary>board는 아래에서 위로 한 줄씩. '.' 얼음, '#' 바위, 'G' 멈춰 설 눈밭. entry는 판 바깥의 들어오는 칸이다.</summary>
        public void Ice(string[] board, Vector2Int entry, params YardResult[] results)
        {
            int width = board[0].Length, height = board.Length;
            var area = new Rect(IceCorner - Vector2.one * IceCell * 0.5f, new Vector2(width, height) * IceCell);
            Vector2 door = IceCorner + (Vector2)entry * IceCell;
            var field = Begin<SlideField>(OrbTheme.Ice, IceCorner, p => Mathf.Min(Distance(area, p) - 0.4f, Vector2.Distance(p, door) - 1.4f));
            var ice = new List<Vector2Int>();
            Vector2Int goal = default;
            Transform plate = null;
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                {
                    char kind = board[y][x];
                    var cell = new Vector2Int(x, y);
                    Vector3 local = new Vector3(x, 0f, y) * IceCell;
                    int look = x * 13 + y * 29 + seed;
                    if (kind == 'G')
                    {
                        goal = cell;
                        Piece("SnowTile", local, m => m.Slab(Vector3.down * 0.07f, new Vector3(IceCell, 0.18f, IceCell), 0f, Hex("E8EFF3"), look, 0.06f, 0.03f));
                        plate = BuildKit.Child(root, "GoalPlate", local);
                        Transform disc = BuildKit.Model(plate, "Plate", site.MeshName("GoalPlate"), Vector3.up * 0.02f, 0f, m =>
                        {
                            m.Turned(Vector3.zero, Vector3.up, Hex("6A7684"), 24, new Vector2(0.62f, -0.1f), new Vector2(0.62f, 0.08f), new Vector2(0.52f, 0.1f), new Vector2(0f, 0.1f));
                            m.Turned(Vector3.up * 0.09f, Vector3.up, Gold, 24, new Vector2(0.46f, 0f), new Vector2(0.44f, 0.03f), new Vector2(0.32f, 0.03f), new Vector2(0.3f, 0f));
                        }).transform;
                        Settle(plate);
                        plate = disc;
                        continue;
                    }

                    Piece("IceTile", local, m =>
                    {
                        m.Slab(Vector3.down * 0.07f, new Vector3(IceCell * 1.004f, 0.18f, IceCell * 1.004f), 0f, Color.Lerp(Hex("8FBFD9"), Hex("B9DCEC"), look % 5 / 5f), look, 0.012f, 0f);
                        // 속에서 얼어붙은 금
                        for (int k = 0; k < 2; k++) m.Slab(new Vector3(((look + k * 3) % 5 - 2) * 0.2f, 0.022f, ((look * 3 + k) % 5 - 2) * 0.2f), new Vector3(0.03f, 0.006f, 0.9f), look * 37f + k * 80f, Hex("DDF0F8"), look + k, 0f, 0f);
                    });
                    if (kind == '.')
                    {
                        ice.Add(cell);
                        continue;
                    }

                    Piece("IceRock", local, m =>
                    {
                        m.Rock(Vector3.up * 0.35f, new Vector3(0.74f, 0.8f, 0.72f), Hex("6E8496"), look, 15, look * 40f);
                        m.Blob(Vector3.up * 0.98f, new Vector3(0.52f, 0.16f, 0.5f), Hex("DCE8EF"), Hex("F2F7FA"), look, 0.16f, 3);
                    });
                    Wall(local + Vector3.up * 0.8f, new Vector3(IceCell * 0.96f, 1.6f, IceCell * 0.96f));
                }

            // 판을 두른 낮은 눈둑. 들어오는 자리만 트여 있다
            for (int i = 0; i < (width + height) * 2; i++)
            {
                Vector2Int side = RailTrack.Ways[i < width ? 0 : i < width * 2 ? 2 : i < width * 2 + height ? 1 : 3];
                int along = i < width * 2 ? i % width : (i - width * 2) % height;
                Vector2Int cell = side.y != 0 ? new Vector2Int(along, side.y > 0 ? height : -1) : new Vector2Int(side.x > 0 ? width : -1, along);
                if (cell == entry) continue;
                Vector3 local = new Vector3(cell.x - side.x * 0.28f, 0f, cell.y - side.y * 0.28f) * IceCell;
                int look = i * 5 + seed;
                Piece("SnowBank", local, m => m.Slab(Vector3.up * 0.16f, new Vector3(IceCell * 1.05f, 0.62f + look % 3 * 0.09f, 0.56f), side.x != 0 ? 90f : 0f, look % 3 == 0 ? Hex("BFD5E2") : Hex("E3ECF1"), look, 0.16f, 0.07f), null, 0.7f);
                Wall(local + Vector3.up * 0.9f, side.x != 0 ? new Vector3(0.5f, 1.8f, IceCell) : new Vector3(IceCell, 1.8f, 0.5f));
            }

            BuildKit.SetNumber(field, "cellSize", IceCell);
            BuildKit.SetFields(field, ("goalPlate", plate), ("area", Area(new Vector3((width - 1) * 0.5f, 0f, (height - 1) * 0.5f) * IceCell + Vector3.up, new Vector3(width * IceCell, 2.4f, height * IceCell))));
            SetCells(field, "ice", ice);
            SetCells(field, "snow", new[] { goal, entry });
            SetCell(field, "goal", goal);
            Finish(field, results);
        }

        // ---------------------------------------------------------------- 화산: 한 번만 밟는 용암판

        /// <summary>board는 아래에서 위로 한 줄씩, 'o'가 용암판이고 빈칸은 용암이다. start와 goal은 판 바깥의 단단한 자리.</summary>
        public void Lava(string[] board, Vector2Int start, Vector2Int goal, params YardResult[] results)
        {
            int width = board[0].Length, height = board.Length;
            var area = new Rect(LavaCorner - Vector2.one * LavaCell * 0.5f, new Vector2(width, height) * LavaCell);
            Vector2 from = LavaCorner + (Vector2)start * LavaCell, to = LavaCorner + (Vector2)goal * LavaCell;
            var field = Begin<LavaField>(OrbTheme.Volcano, LavaCorner, p => Mathf.Min(Distance(area, p) - 0.4f, Mathf.Min(Vector2.Distance(p, from), Vector2.Distance(p, to)) - 1.4f));

            // 판 밑에 고인 용암. 구슬 속 땅에 딸려 올라온다
            var sheet = new LowPolyMesh();
            for (int x = 0; x < width * 3; x++)
                for (int z = 0; z < height * 3; z++)
                {
                    Vector2 P(int i, int k) => (V(i, k) / 3f - Vector2.one * 0.5f) * LavaCell;
                    Vector3 L(Vector2 p) => new Vector3(p.x, 0f, p.y);
                    Vector2 a = P(x, z), b = P(x, z + 1), c = P(x + 1, z + 1), d = P(x + 1, z);
                    sheet.FlowQuad(L(a), L(b), L(c), L(d), a * 0.3f, b * 0.3f, c * 0.3f, d * 0.3f);
                }

            GameObject lava = BuildKit.Part(root, "SlabLava", BuildKit.SaveMesh(site.MeshName("SlabLava"), sheet.ToMesh(true)), BuildKit.LavaLake);
            lava.transform.localPosition = Vector3.down * 0.03f;
            BuildKit.NoShadow(lava);
            lava.transform.SetParent(world.Root, true);

            var slabs = new List<Object>();
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                {
                    Vector3 local = new Vector3(x, 0f, y) * LavaCell;
                    BoxCollider blocker = Wall(local + Vector3.up * 0.9f, new Vector3(1.66f, 1.8f, 1.66f));
                    if (board[y][x] != 'o') continue;
                    blocker.enabled = false;
                    int look = x * 11 + y * 23 + seed;
                    Transform holder = BuildKit.Child(root, "LavaSlab", local);
                    Transform model = BuildKit.Child(holder, "Model", Vector3.zero);
                    BuildKit.Model(model, "Slab", site.MeshName("LavaSlab"), Vector3.zero, 0f, m =>
                    {
                        // 육각으로 갈라진 현무암을 넷으로 맞춘 판
                        for (int k = 0; k < 4; k++) m.Slab(new Vector3((k % 2 - 0.5f) * 0.83f, -0.04f, (k / 2 - 0.5f) * 0.83f), new Vector3(0.8f, 0.24f, 0.8f), 0f, Shade(Hex("4A4148"), 0.8f + (look + k * 3) % 5 * 0.09f), look * 4 + k, 0.09f, 0.04f);
                    });
                    GameObject cracks = BuildKit.Model(model, "Cracks", site.MeshName("SlabCracks"), Vector3.zero, 0f, m =>
                    {
                        m.Slab(Vector3.up * 0.05f, new Vector3(0.07f, 0.04f, 1.5f), 0f, Color.white, look, 0f, 0f);
                        m.Slab(Vector3.up * 0.05f, new Vector3(1.5f, 0.04f, 0.07f), 0f, Color.white, look, 0f, 0f);
                    });
                    cracks.GetComponent<Renderer>().sharedMaterial = BuildKit.BowlLava;
                    cracks.SetActive(false);
                    var slab = holder.gameObject.AddComponent<LavaSlab>();
                    BuildKit.SetFields(slab, ("model", model), ("cracks", cracks), ("blocker", blocker));
                    SetCell(slab, "cell", new Vector2Int(x, y));
                    slabs.Add(slab);
                    Settle(holder);
                }

            // 용암을 가둔 검은 기둥 둑. 처음과 끝 자리만 트여 있다
            for (int i = 0; i < (width + height) * 2; i++)
            {
                Vector2Int side = RailTrack.Ways[i < width ? 0 : i < width * 2 ? 2 : i < width * 2 + height ? 1 : 3];
                int along = i < width * 2 ? i % width : (i - width * 2) % height;
                Vector2Int cell = side.y != 0 ? new Vector2Int(along, side.y > 0 ? height : -1) : new Vector2Int(side.x > 0 ? width : -1, along);
                Vector3 local = new Vector3(cell.x - side.x * 0.32f, 0f, cell.y - side.y * 0.32f) * LavaCell;
                int look = i * 7 + seed;
                if (cell == start || cell == goal)
                {
                    // 디딤돌처럼 판까지 이어지는 턱 없는 돌바닥
                    Piece("LavaStep", local, m => m.Slab(Vector3.down * 0.06f, new Vector3(1.7f, 0.2f, 0.9f), side.x != 0 ? 90f : 0f, Hex("8A8078"), look, 0.06f, 0.03f));
                    continue;
                }

                Piece("BasaltCurb", local, m =>
                {
                    for (int k = 0; k < 4; k++)
                    {
                        Vector3 foot = (side.x != 0 ? Vector3.forward : Vector3.right) * ((k - 1.5f) * 0.48f) + Vector3.down * 0.2f;
                        m.Tube(foot, foot + Vector3.up * (0.62f + (look + k * 5) % 4 * 0.12f), 0.29f, 0.27f, 6, Hex("241F26"), Shade(Hex("5F565A"), 0.85f + (look + k) % 3 * 0.12f));
                    }
                }, null, 0.7f);
                Wall(local + Vector3.up * 0.9f, side.x != 0 ? new Vector3(0.5f, 1.8f, LavaCell) : new Vector3(LavaCell, 1.8f, 0.5f));
            }

            BuildKit.SetNumber(field, "cellSize", LavaCell);
            BuildKit.SetFields(field, ("area", Area(new Vector3((width - 1) * 0.5f, 0f, (height - 1) * 0.5f) * LavaCell + Vector3.up, new Vector3(width * LavaCell, 2.4f, height * LavaCell))));
            BuildKit.SetArray(field, "slabs", slabs);
            SetCell(field, "startCell", start);
            SetCell(field, "goalCell", goal);
            Finish(field, results);
        }
    }
}
