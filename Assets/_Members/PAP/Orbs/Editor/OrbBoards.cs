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
    /// 섬 하나의 이음매 셋에 판을 다섯씩, 열다섯 심는다. 판은 뜯긴 자리의 테두리에 걸쳐 있다.
    /// 섬 쪽 칸은 부서져 흩어진 조각이고, 뜯긴 자리 위의 칸은 구슬 속 땅에 딸려 솟아 하나로 맞물린다.
    /// 구슬이 없을 때는 섬 장치만의 판이 부서진 채 보이고, 다른 구슬을 꽂으면 그 판이 물러나고 두 장치가 섞인 판이 나온다. 자리와 칸은 Layouts에서 정한다.
    /// </summary>
    public class OrbBoards
    {
        // 판의 윗면. 판이 걸치는 땅은 그 층의 높이로 평평하다
        private const float BoardLift = 0.14f;
        private const float StoneCell = 2f, ChannelCell = 2f, IceCell = 1.6f, LavaCell = 1.9f, MixCell = 2f;
        // 복합 판의 선로가 땅에서 뜬 높이. 판석과 얼음 위로 침목이 보인다
        private const float RailLift = 0.1f, BedLift = 0.07f;
        // 판 둘레에서 비워 두는 너비
        private const float Apron = 1.3f;
        // 되돌리는 발판이 제 칸과 떨어지는 가장 가까운 거리와, 한 화면에 드는 거리
        private const float LeastAway = 1.8f, MostAway = 4f, SearchReach = 12f;
        // 발판이 판의 돌 뒤(북쪽)에 가려지거나, 종이 바로 뒤의 칸을 가리거나, 받침에서 멀어지면 그만큼 멀다고 친다
        private const float BehindCost = 4f, BlockCost = 2.5f, SeatPull = 0.03f, FarCost = 2f;
        // 발판과 종이 벼랑 바위에서, 그리고 뜯긴 둘레의 바위벽에서 떨어지는 거리. 바위는 비스듬히 기울어 안쪽까지 넘어온다
        private const float CliffRoom = 2.9f, RimInner = 1.7f, RimOuter = 2.6f, RockCost = 6f;

        private static readonly Color Gold = Hex("D2A24A");

        private readonly IslandSite site;
        private readonly IsleParts parts;
        private readonly IsleLayout layout;
        private readonly Vector2 center;
        private readonly int seed;
        private readonly Dictionary<Board, Vector2> resets = new Dictionary<Board, Vector2>();
        // 벼랑 바위가 서는 자리
        private readonly List<Vector2> cliffs = new List<Vector2>();
        // 섬의 바위 빛이 도는 돌
        private readonly Color stoneTone;
        // 판의 얼음과 판석. 판석에는 이끼가 옅게만 껴서 풀밭과 갈린다
        // 판의 돌과, 밀고 밟는 장치에 눈과 모래와 재가 덮이는 정도. 섬이 어떻게 바뀌어도 장치는 또렷해야 한다
        private const float BoardCover = 0.35f, DeviceCover = 0.15f;
        private readonly Material iceSheet, boardStone, boardLava, device;

        // 지금 짓는 판
        private Board board;
        private OrbWorlds world;
        private Transform root;
        private List<Transform> shards;
        private List<Vector3> places;
        private List<Quaternion> turns;

        private OrbBoards(IslandSite site, IsleParts parts, IsleLayout layout, int seed)
        {
            (this.site, this.parts, this.layout, this.seed) = (site, parts, layout, seed);
            center = new Vector2(site.Plan.Hole.x, site.Plan.Hole.y);
            // 풍경의 벼랑 바위는 땅이 뜯긴 모습에 맞추어 선다
            bool wasCut = site.Plan.IsCut;
            site.Plan.IsCut = true;
            site.Plan.EachCliff(1.35f, (at, _, _, _) => cliffs.Add(at));
            site.Plan.IsCut = wasCut;
            stoneTone = Color.Lerp(Hex("8E8A80"), site.Plan.Colors.RockLight, 0.45f);
            iceSheet = BuildKit.GetMaterial("Orb_IceSheet", "PAP/Ice");
            iceSheet.SetFloat("_Board", 1f);
            iceSheet.SetColor("_Deep", new Color(0.075f, 0.235f, 0.33f));
            iceSheet.SetColor("_Clear", new Color(0.27f, 0.52f, 0.63f));
            boardStone = BuildKit.GetSurface("Orb_BoardStone");
            // 숲의 구슬을 꽂아도 판에는 이끼가 끼지 않는다. 풀이 타일을 뚫은 것처럼 보이기 때문이다
            boardStone.SetFloat("_Moss", 0f);
            boardStone.SetFloat("_Cover", BoardCover);
            device = BuildKit.GetSurface("Orb_Device");
            device.SetFloat("_Moss", 0f);
            device.SetFloat("_Cover", DeviceCover);
            boardLava = BuildKit.GetMaterial("Orb_BoardLava", "PAP/Lava");
            boardLava.CopyPropertiesFromMaterial(BuildKit.LavaLake);
            // 판의 용암은 바닥에서 4cm 떠 있다. 그보다 깊이 출렁이면 땅이 둥글게 뚫고 나온다
            boardLava.SetFloat("_Heave", 0.3f);
        }

        /// <summary>구슬 다섯의 땅과 판 열다섯을 모두 짓는다. resultsOf는 판을 풀면 벌어지는 일이다.</summary>
        public static void Build(IslandSite site, IsleParts parts, IsleLayout layout, int seed, Func<Board, YardResult[]> resultsOf)
        {
            var boards = new OrbBoards(site, parts, layout, seed);
            // 같은 이음매의 판이라도 저마다 놓인 칸이 다르다. 되돌리는 발판은 제 칸 바로 옆에 둔다
            foreach (Board board in layout.Boards.Where(HasReset))
            {
                Vector2 beside = boards.resets[board] = boards.Beside(board);
                site.Plan.Paved.Add(new Vector3(beside.x, beside.y, 1.6f));
            }

            foreach (IGrouping<OrbTheme, Board> group in layout.Boards.GroupBy(board => board.Orb))
            {
                Board[] own = group.ToArray();
                parts.Worlds[(int)group.Key] = OrbWorlds.Create(site, layout, group.Key, seed + (int)group.Key * 7, p => own.Min(board => boards.Room(board, p)));
            }

            foreach (Board board in layout.Boards) boards.Raise(board, resultsOf(board));
            // 아직 풍경을 꾸미기 전이라 여기 있는 것은 모두 판의 장치다
            foreach (Transform holder in parts.Puzzles.Select(puzzle => puzzle.transform).Concat(parts.Worlds.Where(world => world != null).Select(world => world.Root)))
                foreach (Renderer part in holder.GetComponentsInChildren<Renderer>(true))
                    if (part.sharedMaterial == BuildKit.Solid) part.sharedMaterial = boards.device;
        }

        private static bool HasReset(Board board) => board.Kind is BoardKind.Stones or BoardKind.Rails or BoardKind.Mix;

        // 구멍 가운데 기준인 자리 p가 그 판에 딸린 것들에서 떨어진 거리
        private float Room(Board board, Vector2 p)
        {
            Vector2 at = center + p;
            float room = Distance(board.Area, at) - Apron;
            if (resets.TryGetValue(board, out Vector2 reset)) room = Mathf.Min(room, Vector2.Distance(at, reset + V(0f, 0.8f)) - 1.8f);
            if (board.Kind is BoardKind.Ice or BoardKind.Slabs) room = Mathf.Min(room, Vector2.Distance(at, board.At(board.Start)) - 1.4f);
            if (board.Kind == BoardKind.Slabs) room = Mathf.Min(room, Vector2.Distance(at, board.At(board.Goal)) - 1.4f);
            return room;
        }

        private void Raise(Board next, YardResult[] results)
        {
            board = next;
            switch (board.Kind)
            {
                case BoardKind.Rails: Rails(results); break;
                case BoardKind.Water:
                case BoardKind.Lava: Channel(board.Cells, board.Spots, results); break;
                case BoardKind.Ice: Ice(board.Rows, board.Start, results); break;
                case BoardKind.Slabs: Lava(board.Rows, board.Start, board.Goal, results); break;
                case BoardKind.Mix: Mix(results); break;
                default: Stones(board.Rows, results); break;
            }
        }

        internal static float Distance(Rect rect, Vector2 p) =>
            new Vector2(Mathf.Max(0f, Mathf.Max(rect.xMin - p.x, p.x - rect.xMax)), Mathf.Max(0f, Mathf.Max(rect.yMin - p.y, p.y - rect.yMax))).magnitude;

        private Vector2 Flat(Vector3 local) => new Vector2(root.localPosition.x + local.x, root.localPosition.z + local.z) - center;
        private bool IsInHole(Vector2 p) => site.Plan.SocketInside(center + p) > 0.3f;

        // ---------------------------------------------------------------- 뼈대

        private T Begin<T>() where T : MergePuzzle
        {
            world = parts.Worlds[(int)board.Orb];
            root = BuildKit.Child(site.Root, "Puzzle_" + board.Name, new Vector3(board.Corner.x, layout.HeightOf(board.Level) + BoardLift, board.Corner.y));
            (shards, places, turns) = (new List<Transform>(), new List<Vector3>(), new List<Quaternion>());
            var puzzle = root.gameObject.AddComponent<T>();
            BuildKit.SetChoice(puzzle, "theme", (int)board.Orb);
            BuildKit.SetFlag(puzzle, "isResident", board.Kind != BoardKind.Mix);
            parts.Puzzles.Add(puzzle);
            return puzzle;
        }

        private void Finish(MergePuzzle puzzle, IEnumerable<YardResult> results)
        {
            BuildKit.SetFields(puzzle, ("world", world.Pieces[world.PieceAt(board.Area.center)]), ("terrain", site.Root.Find("Terrain").GetComponent<Collider>()));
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
            var random = new System.Random(seed * 31 + shards.Count * 17 + board.Name[0] * 7 + board.Name[1]);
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

        private const float ResetHalf = 0.85f, ResetLift = 0.05f;

        // 되돌리는 발판이 놓일 높이까지 잰 자리
        private Vector3 ResetSpot()
        {
            Vector2 at = resets[board] - center;
            // 구슬 속 땅은 섬의 땅과 이어지는 곳에서 조금 낮다. 둘 다 재어 발판 둘레에서 가장 높은 곳에 올려야 묻히지 않는다
            Vector3 place = world.On(at);
            for (int i = 0; i < 9; i++)
            {
                Vector2 near = at + V(i % 3 - 1, i / 3 - 1) * ResetHalf;
                place.y = Mathf.Max(place.y, world.On(near).y, site.Plan.Height(center + near));
            }

            return place + Vector3.up * ResetLift;
        }

        private ResetPlate Reset()
        {
            Transform plate = RailSet.ResetPlate(site, world.Root, ResetSpot(), out BoxCollider sensor);
            var reset = plate.parent.gameObject.AddComponent<ResetPlate>();
            BuildKit.SetFields(reset, ("sensor", sensor), ("plate", plate), ("bell", plate.parent.GetComponent<ResetBell>()));
            return reset;
        }

        // 판에서 실제로 무언가 놓인 칸들. 누름쇠는 칸 밖으로 나와 있어 둘레 칸까지 센다
        private static List<Vector2Int> Taken(Board board)
        {
            var cells = new List<Vector2Int>();
            string[] rows = board.Rows ?? new string[0];
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[y].Length; x++)
                    if (rows[y][x] != ' ') cells.Add(new Vector2Int(x, board.Kind == BoardKind.Stones ? rows.Length - 1 - y : y));
            if (board.Kind == BoardKind.Rails) cells.AddRange(new RailTrack(board.Corner, board.Cells).Links.Keys);
            else if (board.Cells != null)
                for (int i = 0; i < board.Cells.Length; i += 4) cells.Add(new Vector2Int(board.Cells[i], board.Cells[i + 1]));
            for (int i = 0; i < board.Links.Length; i += 3) cells.Add(new Vector2Int(board.Links[i], board.Links[i + 1]));
            cells.AddRange(board.Stones);
            cells.AddRange(board.Carts);
            if (board.Goal.x >= 0) cells.AddRange(RailTrack.Ways.Select(way => board.Goal + way));
            return cells.Distinct().ToList();
        }

        // 놓인 칸들 바로 옆의 빈자리. 되도록 구슬 속 땅 위에서 찾고, 없으면 섬 쪽에 둔다
        private Vector2 Beside(Board board)
        {
            IslandPlan plan = site.Plan;
            float height = layout.HeightOf(board.Level);
            Rect[] cells = Taken(board).Select(cell => new Rect(board.At(cell) - Vector2.one * (board.Cell * 0.5f), Vector2.one * board.Cell)).ToArray();
            float Away(Vector2 at) => cells.Min(cell => Distance(cell, at + V(0f, 0.8f)));
            bool IsFree(Vector2 at, float edge) => plan.Inland(at) > 2.6f && Enumerable.Range(0, 8).All(i => Mathf.Abs(plan.Height(at + V(Mathf.Cos(i * 0.785f), Mathf.Sin(i * 0.785f)) * edge) - height) < 0.35f)
                && layout.Boards.Where(other => other.Seam != board.Seam).All(other => Distance(other.Area, at) > 2.3f) && layout.Steps.All(step => LineDistance(at, new[] { step.Foot, step.Head }) > 4f) && layout.SpotDistance(at) > 1.8f
                && resets.All(other => other.Key.Seam == board.Seam || Vector2.Distance(other.Value, at) > 4f) && !plan.Flats.Any(flat => flat.z < 1.9f && Vector2.Distance(at, V(flat.x, flat.y)) < flat.z + 1.2f) && plan.TrailDistance(at) > 1.6f && !plan.InWaterway(at) && plan.BeachWeight(at, out _) < 0.2f;
            // 섬 쪽에는 같은 자리에 오는 다른 판들의 부서진 조각도 누워 있다
            Rect[] litter = layout.Boards.Where(other => other.Seam == board.Seam && other != board)
                .SelectMany(other => Taken(other).Where(cell => plan.SocketInside(other.At(cell)) < 0.6f).Select(cell => new Rect(other.At(cell) - Vector2.one * (other.Cell * 0.5f), Vector2.one * other.Cell))).ToArray();
            bool IsClean(Vector2 at) => litter.All(piece => Distance(piece, at) > 1.7f && Distance(piece, at + V(0f, 1.6f)) > 1f);
            Vector2[] cages = layout.Shards.Concat(layout.Treasure is { } treasure ? new[] { treasure } : new Vector2[0]).ToArray();
            // 바로 뒤(북쪽)에 서면 돌이나 우리에 가려지고, 바로 앞에 서면 종이 칸을 가린다
            bool IsBehind(Vector2 at) => cells.Any(cell => Mathf.Abs(cell.center.x - at.x) < 2.4f && cell.center.y < at.y && at.y - cell.yMax < 3.4f) || cages.Any(cage => Mathf.Abs(cage.x - at.x) < 3.4f && cage.y < at.y && at.y - cage.y < 6.5f);
            bool IsBlocking(Vector2 at) => cells.Any(cell => Mathf.Abs(cell.center.x - at.x) < 2.2f && cell.center.y > at.y && cell.yMin - at.y < 3.2f);
            float Rocks(Vector2 at)
            {
                float inside = plan.SocketInside(at), rim = Mathf.Max(0f, Mathf.Min(RimInner - inside, inside + RimOuter));
                return rim + cliffs.Max(cliff => Mathf.Max(0f, CliffRoom - Mathf.Min(Vector2.Distance(cliff, at), Vector2.Distance(cliff, at + V(0f, 1.6f)) + 0.3f)));
            }

            // 바위, 가려짐, 거리를 한꺼번에 견주어 가장 나은 자리를 고른다
            Rect area = board.Area;
            Vector2? best = null;
            float bestCost = float.MaxValue;
            for (float x = area.xMin - SearchReach; x <= area.xMax + SearchReach; x += 0.4f)
                for (float y = area.yMin - SearchReach; y <= area.yMax + SearchReach; y += 0.4f)
                {
                    Vector2 at = V(x, y);
                    float away = Away(at);
                    if (away < LeastAway) continue;
                    float cost = away + Mathf.Max(0f, away - MostAway) * FarCost + (IsBehind(at) ? BehindCost : 0f) + (IsBlocking(at) ? BlockCost : 0f) + Vector2.Distance(at, layout.Seat) * SeatPull;
                    if (cost >= bestCost || !IsFree(at, 1.7f) || !IsClean(at)) continue;
                    cost += Rocks(at) * RockCost;
                    if (cost < bestCost) (best, bestCost) = (at, cost);
                }

            if (best is { } spot)
            {
                Debug.Log($"{plan.Name} {board.Name} 발판 {spot} 거리 {Away(spot):0.0} 바위 {Rocks(spot):0.0}{(IsBehind(spot) ? " 판 뒤" : "")}{(IsBlocking(spot) ? " 판 앞" : "")}");
                return spot;
            }

            throw new InvalidOperationException($"{plan.Name} {board.Name}: 되돌리는 발판을 놓을 자리가 판 옆에 없습니다");
        }

        private static void SetCells(Object target, string name, IReadOnlyList<Vector2Int> cells)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty array = serialized.FindProperty(name);
            array.arraySize = cells.Count;
            for (int i = 0; i < cells.Count; i++) array.GetArrayElementAtIndex(i).vector2IntValue = cells[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetNumbers(Object target, string name, int[] numbers)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty array = serialized.FindProperty(name);
            array.arraySize = numbers.Length;
            for (int i = 0; i < numbers.Length; i++) array.GetArrayElementAtIndex(i).intValue = numbers[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetCell(Object target, string name, Vector2Int cell)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(name).vector2IntValue = cell;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetText(Object target, string name, params string[] lines)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty field = serialized.FindProperty(name);
            if (!field.isArray || field.propertyType == SerializedPropertyType.String) field.stringValue = lines[0];
            else
            {
                field.arraySize = lines.Length;
                for (int i = 0; i < lines.Length; i++) field.GetArrayElementAtIndex(i).stringValue = lines[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------------------------------------------------------------- 평야: 밀어서 앉히는 선돌

        /// <summary>
        /// 위에서 아래로 한 줄씩, '.'는 바닥, 'S'와 'T'는 미는 것, 'G'와 'H'는 저마다 짝이 맞는 받침, 'P'는 서 있는 돌기둥, 빈칸은 땅이다.
        /// </summary>
        private void Stones(string[] rows, YardResult[] results)
        {
            int width = rows[0].Length, height = rows.Length;
            char At(int x, int y) => x < 0 || y < 0 || x >= width || y >= height ? ' ' : rows[height - 1 - y][x];
            var yard = Begin<StoneYard>();
            var floor = new List<Vector2Int>();
            var goals = new List<Vector2Int>();
            var stones = new List<Object>();
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                {
                    char mark = At(x, y);
                    if (mark == ' ') continue;
                    Vector3 local = new Vector3(x, 0f, y) * StoneCell;
                    int cx = x, cy = y, look = x * 31 + y * 17 + seed;
                    Piece("StoneTile", local, m =>
                    {
                        BuildFloor(m, look);
                        // 땅과 만나는 쪽에만 낮은 턱을 둘러 어디까지 밀리는지 보인다
                        foreach (Vector2Int side in RailTrack.Ways)
                            if (At(cx + side.x, cy + side.y) == ' ') m.Slab(new Vector3(side.x, 0f, side.y) * 1.04f + Vector3.down * 0.03f, new Vector3(2.04f, 0.2f, 0.2f), side.x != 0 ? 90f : 0f, Shade(stoneTone, 1.08f), look + side.x * 3 + side.y * 5, 0.05f, 0.03f);
                        if (mark is 'G' or 'H') BuildGoal(m, mark == 'H');
                    }, boardStone);
                    if (mark == 'P')
                    {
                        Piece("StandingPillar", local, m => Structures.Pillar(m, 2.8f, 0.62f, Shade(stoneTone, 1.1f), true, seed + 5));
                        Wall(local + Vector3.up * 1.2f, new Vector3(1.7f, 2.4f, 1.7f));
                        continue;
                    }

                    var cell = new Vector2Int(x, y);
                    floor.Add(cell);
                    if (mark is 'G' or 'H') goals.Add(cell);
                    if (mark is 'S' or 'T') stones.Add(AddStone(yard, cell, local, seed + stones.Count, mark == 'T' ? 1 : 0));
                }

            BuildKit.SetNumber(yard, "cellSize", StoneCell);
            BuildKit.SetFields(yard, ("reset", Reset()));
            BuildKit.SetArray(yard, "stones", stones);
            SetCells(yard, "floor", floor);
            SetCells(yard, "goals", goals);
            SetNumbers(yard, "goalKinds", goals.Select(cell => At(cell.x, cell.y) == 'H' ? 1 : 0).ToArray());
            Finish(yard, results);
        }

        // 큰 판석 하나를 네 조각으로 맞춘 칸
        private void BuildFloor(LowPolyMesh m, int look) => BuildFloor(m, look, stoneTone);

        private static void BuildFloor(LowPolyMesh m, int look, Color tone)
        {
            for (int k = 0; k < 4; k++)
                Worn(m, new Vector3(k % 2 - 0.5f, -0.07f, k / 2 - 0.5f), new Vector3(0.96f, 0.16f, 0.96f), Shade(tone, 0.76f + (look * 7 + k * 5) % 6 * 0.045f), look * 4 + k, 0.045f);
        }

        // 식어 굳은 용암 껍질 네 조각. 붉은 용암과 멀리서도 갈리도록 재처럼 옅다
        private static void BuildCrust(LowPolyMesh m, int look, float step, float size, float height, float thick)
        {
            for (int k = 0; k < 4; k++)
                Worn(m, new Vector3((k % 2 - 0.5f) * step, height, (k / 2 - 0.5f) * step), new Vector3(size, thick, size), Shade(Hex("5C5856"), 1.05f + (look + k * 3) % 5 * 0.11f), look * 4 + k, 0.065f);
        }

        /// <summary>
        /// 모서리가 저마다 다르게 닳은 판석. 여섯에 넷은 한 귀퉁이가 크게 깨졌다. 윗면은 늘 평평해 물건이 그 위로 미끄러진다.
        /// </summary>
        private static void Worn(LowPolyMesh m, Vector3 center, Vector3 size, Color color, int seed, float wear)
        {
            var random = new System.Random(seed * 7919 + 13);
            float top = size.y * 0.5f, least = Mathf.Min(size.x, size.z) * 0.5f, shade = Range(random, 0.94f, 1.06f);
            int broken = random.Next(6);
            var rim = new List<(Vector2 At, float In, float Down, bool IsBroken)>();
            for (int i = 0; i < 4; i++)
            {
                // 네 귀퉁이와 그 사이 변의 이 빠진 자리를 차례로 돈다
                var corner = new Vector2(i < 2 ? -size.x : size.x, i == 0 || i == 3 ? -size.z : size.z) * 0.5f;
                bool isBroken = i == broken;
                float cut = least * Range(random, 0.08f, 0.22f), deep = wear * (isBroken ? Range(random, 3f, 4.6f) : Range(random, 0.5f, 1.5f)), down = Mathf.Min(deep * 0.8f, size.y * 0.6f);
                Vector2 a = corner - new Vector2(Mathf.Sign(corner.x) * cut, 0f), b = corner - new Vector2(0f, Mathf.Sign(corner.y) * cut);
                rim.Add((i % 2 == 0 ? a : b, deep, down, isBroken));
                rim.Add((i % 2 == 0 ? b : a, deep, down, isBroken));
                float along = Range(random, -0.3f, 0.3f), nick = Range(random, 0f, wear * 0.8f), worn = wear * Range(random, 0.4f, 1.6f);
                Vector2 side = i % 2 == 0 ? new Vector2(corner.x - Mathf.Sign(corner.x) * nick, size.z * along) : new Vector2(size.x * along, corner.y - Mathf.Sign(corner.y) * nick);
                rim.Add((side, worn, Mathf.Min(worn * 0.8f, size.y * 0.5f), false));
            }

            Color face = Shade(color, shade), edge = Shade(color, shade * 1.1f), fresh = Shade(color, shade * 1.22f), wall = Shade(color, shade * 0.72f);
            for (int i = 0; i < rim.Count; i++)
            {
                var (a, b) = (rim[i], rim[(i + 1) % rim.Count]);
                Vector3 insideA = Point(a.At - a.At.normalized * a.In, top), insideB = Point(b.At - b.At.normalized * b.In, top), lipA = Point(a.At, top - a.Down), lipB = Point(b.At, top - b.Down);
                m.Tri(Point(Vector2.zero, top), insideA, insideB, face);
                m.Quad(lipA, lipB, insideB, insideA, a.IsBroken && b.IsBroken ? fresh : edge);
                m.Quad(Point(a.At, -top), Point(b.At, -top), lipB, lipA, wall);
            }

            Vector3 Point(Vector2 p, float y) => center + new Vector3(p.x, y, p.y);
        }

        // 바닥에 붙은 가늘고 납작한 띠. 물길 바닥에 쓴다
        private static void Streak(LowPolyMesh m, Vector3 from, Vector3 to, float widthFrom, float widthTo, Color color)
        {
            Vector3 side = Vector3.Cross(Vector3.up, to - from).normalized;
            m.Quad(from - side * widthFrom, to - side * widthTo, to + side * widthTo, from + side * widthFrom, color);
        }

        // 얼음 한 칸. 속의 금과 성에는 얼음 재질이 자리를 따라 그려서 칸끼리 틈 없이 한 판으로 이어진다
        private static void BuildIce(LowPolyMesh m, int look, float size)
        {
            Worn(m, Vector3.down * 0.07f, new Vector3(size * 1.004f, 0.18f, size * 1.004f), Color.Lerp(Hex("8FBFD9"), Hex("B9DCEC"), look % 5 / 5f), look, 0.014f);
        }

        // 둥근 받침과 네모난 받침. 밑동이 같은 모양인 것만 앉는다
        private void BuildGoal(LowPolyMesh m, bool isSquare)
        {
            Color deep = Shade(stoneTone, 0.55f);
            if (!isSquare)
            {
                m.Turned(Vector3.up * 0.005f, Vector3.up, deep, 28, new Vector2(0f, 0.01f), new Vector2(0.76f, 0.01f));
                m.Turned(Vector3.zero, Vector3.up, Gold, 28, new Vector2(0.76f, 0f), new Vector2(0.78f, 0.045f), new Vector2(0.9f, 0.045f), new Vector2(0.92f, 0f));
                return;
            }

            m.Slab(Vector3.down * 0.015f, new Vector3(1.4f, 0.06f, 1.4f), 0f, deep, 3, 0f, 0f);
            for (int i = 0; i < 4; i++) m.Slab(Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(0f, 0.01f, 0.76f), new Vector3(1.66f, 0.08f, 0.14f), i * 90f, Gold, 5 + i, 0.02f, 0f);
        }

        // 거북이보다 키가 큰, 밀 수 있는 것. 밑동에 받침과 짝이 맞는 금빛 테가 있다
        private PushStone AddStone(GridYard yard, Vector2Int cell, Vector3 at, int look, int kind, bool isIce = false)
        {
            Transform stone = BuildKit.Child(root, "PushStone", at);
            var box = stone.gameObject.AddComponent<BoxCollider>();
            box.center = Vector3.up * 1.1f;
            box.size = new Vector3(1.5f, 2.2f, 1.5f);
            stone.gameObject.AddComponent<Rigidbody>().isKinematic = true;
            GameObject model = BuildKit.Model(stone, "Model", site.MeshName("PushStone"), Vector3.zero, 0f, m =>
            {
                if (isIce) BuildIceBlock(m, look);
                else BuildMenhir(m, look, kind);
            });
            var push = stone.gameObject.AddComponent<PushStone>();
            BuildKit.SetFields(push, ("yard", yard), ("model", model.transform), ("dust", site.Dust(stone, Vector3.up * 0.1f, 1.2f)));
            BuildKit.SetChoice(push, "kind", kind);
            SetCell(push, "start", cell);
            if (IsInHole(Flat(at))) stone.SetParent(world.Root, true);
            return push;
        }

        private void BuildMenhir(LowPolyMesh m, int look, int kind)
        {
            if (kind == 0)
            {
                m.Turned(Vector3.zero, Vector3.up, Shade(stoneTone, 0.95f), 22, new Vector2(0f, 0.02f), new Vector2(0.7f, 0.02f), new Vector2(0.72f, 0.42f), new Vector2(0.62f, 0.54f), new Vector2(0f, 0.54f));
                m.Turned(new Vector3(0f, 0.24f, 0f), Vector3.up, Gold, 28, new Vector2(0.7f, -0.06f), new Vector2(0.77f, 0f), new Vector2(0.7f, 0.07f));
                // 큰 면 몇 개로 깨뜨려 세운 선돌. 이끼는 위를 보는 면에만 앉는다
                var stone = new Chunk(new Vector3(0f, 1.4f, 0f), new Vector3(0.56f, 1.12f, 0.46f), Quaternion.Euler(3f, 8f + look * 23f, 2f), look + 7, 6, 28);
                stone.Draw(m, Shade(stoneTone, 1.04f), look + 7);
                stone.Cover(m, Shade(Hex("6F8440"), 0.8f), 0.62f, 0.03f, 0.8f, look);
                return;
            }

            // 네모난 밑동 위에 층층이 쌓은 돌
            Worn(m, Vector3.up * 0.28f, new Vector3(1.36f, 0.54f, 1.36f), Shade(stoneTone, 0.9f), look, 0.05f);
            for (int i = 0; i < 4; i++) m.Slab(Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(0f, 0.24f, 0.69f), new Vector3(1.42f, 0.12f, 0.06f), i * 90f, Gold, i, 0.01f, 0f);
            for (int i = 0; i < 3; i++) new Chunk(Vector3.up * (0.82f + i * 0.5f), new Vector3(0.6f - i * 0.08f, 0.275f, 0.6f - i * 0.08f), Quaternion.Euler(0f, i * 9f - 6f, 0f), look + i + 11, 0, 20).Draw(m, Shade(stoneTone, 1f + i % 2 * 0.1f), look + i + 11);
        }

        // 쇠 썰매에 얹힌 얼음덩이. 썰매를 두른 금테가 미는 것이라는 표시다
        private static void BuildIceBlock(LowPolyMesh m, int look)
        {
            Color ice = Color.Lerp(Hex("8DBBD6"), Hex("BFE0EE"), look % 4 / 4f);
            m.Turned(Vector3.zero, Vector3.up, Structures.Iron, 28, new Vector2(0f, 0.02f), new Vector2(0.84f, 0.02f), new Vector2(0.92f, 0.16f), new Vector2(0.92f, 0.3f), new Vector2(0.66f, 0.34f));
            m.Turned(new Vector3(0f, 0.24f, 0f), Vector3.up, Gold, 28, new Vector2(0.9f, -0.05f), new Vector2(0.95f, 0f), new Vector2(0.9f, 0.05f));
            var block = new Chunk(Vector3.up * 1f, new Vector3(0.66f, 0.74f, 0.66f), Quaternion.identity, look, 3, 24);
            block.Draw(m, Shade(ice, 0.92f), look);
            block.Cover(m, Hex("EDF3F7"), 0.92f, 0.05f, 1f, look);
        }

        // 바닥에 박혀 움직이지 않는 바위. 금테도 받침도 없이 넓게 퍼져 앉는다
        private static Chunk BuildBoulder(LowPolyMesh m, Vector3 half, Color color, int look)
        {
            var rock = new Chunk(Vector3.up * (half.y * 0.45f), half, Quaternion.Euler(0f, look * 40f, 0f), look, 16, 30);
            rock.Draw(m, color, look);
            return rock;
        }

        // ---------------------------------------------------------------- 사막: 선로와 수레

        /// <summary>첫 수레가 바위를 실었다. 그것이 동쪽 끝의 누름쇠에 닿으면 풀린다.</summary>
        private void Rails(YardResult[] results)
        {
            // 구슬 속 땅은 섬의 땅보다 조금 높다. 그만큼 올려야 침목이 모래에 묻히지 않는다
            float ground = layout.HeightOf(board.Level) + BedLift;
            var track = new RailTrack(board.Corner, board.Cells);
            var puzzle = Begin<RailPuzzle>();
            var rails = new RailSet(site, "OrbRails", track, world.Root, null, ground);
            for (int i = 0; i < board.Spots.Length; i++)
            {
                Vector2Int spot = board.Spots[i];
                Cart cart = rails.AddCart(spot.x, spot.y, i == 0);
                cart.transform.SetParent(IsInside(track, spot) ? world.Root : root, true);
            }

            ResultPlug plug = Plug(track, board.Goal, ground, results);
            rails.Join(plug, board.Goal.x, board.Goal.y);
            rails.Finish(ResetSpot(), track.Links.Keys.Where(cell => !IsInside(track, cell)).ToArray());
            rails.Yard.enabled = false;
            plug.transform.SetParent(IsInside(track, board.Goal) ? world.Root : root, true);

            // 섬에 남은 선로. 끊긴 자리에 가까운 칸은 휘고 튀어 올라 있다. 다른 구슬의 판이 나올 때 함께 물러난다
            bool IsBent(Vector2Int cell) => site.Plan.SocketInside(track.At(cell.x, cell.y)) > -4.6f;
            Transform old = rails.LayTrack(site.Root, cell => !IsInside(track, cell) && !IsBent(cell)).transform;
            old.name = "OldRails";
            old.SetParent(root, true);
            foreach (Vector2Int bent in track.Links.Keys.Where(cell => !IsInside(track, cell) && IsBent(cell)))
            {
                Transform piece = rails.LayTrack(site.Root, cell => cell == bent).transform;
                piece.name = "BentRail";
                piece.SetParent(root, true);
                Break(piece, piece.localPosition + RailSet.Local(bent.x, bent.y), 0.8f);
            }

            BuildKit.SetFields(puzzle, ("yard", rails.Yard), ("plug", plug));
            BuildKit.SetArray(puzzle, "carts", rails.Carts);
            Finish(puzzle, Array.Empty<YardResult>());
        }

        // 그 칸의 선로가 잘려 나간 땅 위에 있는지
        private bool IsInside(RailTrack track, Vector2Int cell) => site.Plan.SocketInside(track.At(cell.x, cell.y)) > -0.6f;

        // 선로 끝의 돌 누름쇠. 바위를 실은 수레가 닿으면 눌린다
        private ResultPlug Plug(RailTrack track, Vector2Int cell, float ground, YardResult[] results)
        {
            PressStone press = BuildPlug(track, cell, ground);
            var stop = press.gameObject.AddComponent<ResultPlug>();
            BuildKit.SetFields(stop, ("press", press));
            BuildKit.SetArray(stop, "results", results);
            return stop;
        }

        private PressStone BuildPlug(RailTrack track, Vector2Int cell, float ground)
        {
            Vector2 at = track.At(cell.x, cell.y);
            GameObject plug = BuildKit.Child(site.Root, "RailPlug", new Vector3(at.x, ground, at.y)).gameObject;
            GameObject frame = BuildKit.Model(plug.transform, "Frame", site.MeshName("RailPlug"), Vector3.zero, 0f, m =>
            {
                for (int s = -1; s <= 1; s += 2) new Chunk(new Vector3(0.5f, 0.6f, s * 0.97f), new Vector3(0.58f, 0.85f, 0.38f), Quaternion.identity, 4 + s, 0, 14).Draw(m, Shade(stoneTone, 0.95f + s * 0.05f), 4 + s);
                new Chunk(new Vector3(0.9f, 0.7f, 0f), new Vector3(0.33f, 0.92f, 0.86f), Quaternion.identity, 9, 0, 14).Draw(m, Shade(stoneTone, 1.1f), 9);
                // 머리가 드나드는 쇠테
                m.Tube(new Vector3(0.5f, 0.6f, 0f), new Vector3(-0.08f, 0.6f, 0f), 0.6f, 0.6f, 14, Shade(Structures.Iron, 0.7f), Shade(Structures.Iron, 0.9f));
            });
            // 수레 쪽으로 길게 튀어나와 있어서, 밀려 들어간 것이 멀리서도 보인다
            GameObject head = BuildKit.Model(plug.transform, "Head", site.MeshName("RailPress"), Vector3.zero, 0f, m =>
            {
                m.Tube(new Vector3(0.6f, 0.6f, 0f), new Vector3(-0.5f, 0.6f, 0f), 0.24f, 0.24f, 14, Structures.Iron, Shade(Structures.Iron, 1.3f));
                m.Tube(new Vector3(-0.44f, 0.6f, 0f), new Vector3(-0.64f, 0.6f, 0f), 0.52f, 0.46f, 16, Gold, Shade(Gold, 1.1f));
            });
            site.Block(plug, new Vector3(0.36f, 0.8f, 0f), new Vector3(1.88f, 1.6f, 2.4f));
            var press = plug.AddComponent<PressStone>();
            BuildKit.SetFields(press, ("head", head.transform), ("frame", frame.transform), ("dust", site.Dust(plug.transform, new Vector3(-0.2f, 0.3f, 0f), 1.2f)));
            return press;
        }

        // ---------------------------------------------------------------- 강과 화산: 돌려서 잇는 물길과 용암 길

        /// <summary>cells는 칸마다 x, y, 이어진 방향, 돌릴 수 있으면 1. 첫 칸이 샘이고 sinks가 물이 닿아야 하는 칸이다.</summary>
        private void Channel(int[] cells, Vector2Int[] sinks, YardResult[] results)
        {
            var spots = Enumerable.Range(0, cells.Length / 4).Select(i => (Cell: new Vector2Int(cells[i * 4], cells[i * 4 + 1]), Links: cells[i * 4 + 2], IsTurning: cells[i * 4 + 3] == 1)).ToList();
            var yard = Begin<ChannelYard>();
            var tiles = new List<ChannelTile>();
            for (int i = 0; i < spots.Count; i++) tiles.Add(AddTile(yard, spots[i].Cell, spots[i].Links, spots[i].IsTurning, i == 0 ? 1 : sinks.Contains(spots[i].Cell) ? 2 : 0, board.Kind == BoardKind.Lava));
            BuildKit.SetFields(yard, ("source", tiles[0]));
            BuildKit.SetArray(yard, "tiles", tiles);
            BuildKit.SetArray(yard, "sinks", tiles.Where(tile => sinks.Contains(tile.Cell)).ToList());
            Finish(yard, results);
        }

        // kind 0 물길, 1 샘, 2 물이 나가는 돌그릇
        private ChannelTile AddTile(GridYard yard, Vector2Int cell, int links, bool isTurning, int kind, bool isLava)
        {
            Vector3 at = new Vector3(cell.x, 0f, cell.y) * ChannelCell;
            Transform holder = BuildKit.Child(root, isTurning ? "TurnTile" : kind == 1 ? "SpringTile" : kind == 2 ? "SinkTile" : "ChannelTile", at);
            int look = cell.x * 7 + cell.y * 13 + 60;
            Color stone = isLava ? Hex(isTurning ? "6E6064" : "3F383D") : Hex(isTurning ? "A79E8C" : "77787A");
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
                    Worn(m, corner + Vector3.down * 0.05f, new Vector3(0.56f, 0.38f, 0.56f), Shade(stone, 0.86f + (look + i) % 4 * 0.06f), look + i, 0.05f);
                    if (!Opens(i)) Worn(m, Way(i) * 0.69f + Vector3.down * 0.05f, new Vector3(i % 2 == 0 ? 0.86f : 0.56f, 0.38f, i % 2 == 0 ? 0.56f : 0.86f), Shade(stone, 0.95f), look + i + 9, 0.05f);
                    // 돌릴 수 있는 칸에는 손잡이처럼 선돌이 섰다
                    if (isTurning) new Chunk(corner + Vector3.up * 0.42f, new Vector3(0.22f, 0.44f, 0.22f), Quaternion.Euler(0f, 45f, 0f), look + i + 20, 3, 8).Draw(m, Shade(stone, 1.12f + i % 2 * 0.06f), look + i);
                }

                // 흐르는 것에 씻긴 옅은 바닥이 트인 쪽으로만 이어져, 말라 있어도 어디로 흐르는지 보인다
                Color bed = isLava ? Hex("8A5A48") : Shade(stone, isTurning ? 0.8f : 1.2f);
                // 판 밑의 땅보다, 돌리는 칸에서는 금빛 원판보다 조금 위
                Vector3 lift = Vector3.up * (isTurning ? -0.008f : -0.11f);
                Wash(Vector3.zero, Vector3.forward, 0.37f, 0.37f, 1f);
                for (int i = 0; i < 4; i++)
                    if (Opens(i)) Wash(Way(i) * 0.685f, Way(i), 0.38f, 0.315f, 1.04f + (look + i) % 2 * 0.06f);

                void Wash(Vector3 middle, Vector3 way, float half, float reach, float shade) =>
                    Streak(m, middle - way * reach + lift, middle + way * reach + lift, half, half, Shade(bed, shade));

                if (isTurning) m.Turned(Vector3.down * 0.02f, Vector3.up, Gold, 32, new Vector2(1.02f, 0f), new Vector2(1f, 0.05f), new Vector2(0.95f, 0.05f), new Vector2(0.94f, 0f));
                if (kind != 1) return;
                Vector3 mouth = Way(Enumerable.Range(0, 4).First(Opens));
                for (int i = 0; i < 6; i++) new Chunk(mouth * -0.75f + new Vector3((i % 3 - 1) * 0.12f, 0.3f + i % 2 * 0.35f, (i % 3 - 1) * 0.7f), new Vector3(0.4f, 0.56f + i % 2 * 0.32f, 0.44f), Quaternion.Euler(0f, i * 31f, 0f), look + i + 40, 5, 6).Draw(m, Shade(Hex("5A6066"), 0.95f + i % 3 * 0.12f), look + i);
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
            GameObject surface = BuildKit.Part(water, "Surface", BuildKit.SaveMesh(site.MeshName("ChannelWater"), sheet.ToMesh(true)), isLava ? boardLava : BuildKit.Puddle);
            surface.transform.localPosition = Vector3.up * 0.04f;
            BuildKit.NoShadow(surface);
            water.gameObject.SetActive(false);

            ParticleSystem spill = isLava ? BuildKit.CreateBurst(holder, "Spray", new Color(0.12f, 0.1f, 0.1f, 0.5f), 18, 1.2f) : BuildKit.CreateSpray(holder, 0.28f);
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
            if (kind == 2) BuildKit.SetFields(tile, ("wheel", Wheel(holder, model, Way(Enumerable.Range(0, 4).First(Opens)), isLava)));
            SetCell(tile, "cell", cell);
            BuildKit.SetChoice(tile, "links", links);
            BuildKit.SetFlag(tile, "isFixed", !isTurning);
            Settle(holder, 0.8f);
            return tile;
        }

        // 물길 끝의 물레바퀴. 멎어 있는 바퀴가 여기까지 물을 끌어와야 한다는 것을 말해 준다
        private Transform Wheel(Transform holder, Transform model, Vector3 way, bool isLava)
        {
            const float radius = 0.56f, half = 0.26f, height = 0.53f;
            Color wood = isLava ? Shade(Structures.Iron, 0.9f) : Structures.Wood, band = isLava ? Gold : Structures.Iron;
            Transform mount = BuildKit.Child(model, "WheelMount", way * 0.15f);
            mount.localRotation = Quaternion.LookRotation(way);
            BuildKit.Model(mount, "Posts", site.MeshName("WheelPosts"), Vector3.zero, 0f, m =>
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    m.Slab(new Vector3(s * 0.56f, 0.36f, 0f), new Vector3(0.16f, 0.6f, 0.26f), 0f, Shade(wood, 0.8f), 3 + s, 0.02f, 0.01f);
                    m.Tube(new Vector3(s * 0.48f, height, 0f), new Vector3(s * 0.68f, height, 0f), 0.1f, 0.1f, 12, band, Shade(band, 1.2f));
                }
            });
            Transform wheel = BuildKit.Model(mount, "Wheel", site.MeshName("Wheel"), Vector3.up * height, 0f, m =>
            {
                m.Tube(Vector3.left * 0.5f, Vector3.right * 0.5f, 0.06f, 0.06f, 10, band, band);
                m.Tube(Vector3.left * 0.2f, Vector3.right * 0.2f, 0.14f, 0.14f, 12, Shade(wood, 0.75f), Shade(wood, 1.1f));
                const int blades = 8;
                for (int i = 0; i < blades; i++)
                {
                    Quaternion turn = Quaternion.Euler(i * 360f / blades, 0f, 0f), next = Quaternion.Euler((i + 1) * 360f / blades, 0f, 0f);
                    m.Slab(turn * Vector3.up * (radius - 0.13f), new Vector3(half * 2f - 0.02f, 0.26f, 0.045f), 0f, Shade(wood, 1f + i % 3 * 0.08f), i, 0.01f, 0f, turn);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Vector3 side = Vector3.right * (s * half);
                        m.Tube(side, side + turn * Vector3.up * (radius - 0.06f), 0.026f, 0.026f, 6, Shade(wood, 0.85f), Shade(wood, 0.85f));
                        m.Tube(side + turn * Vector3.up * (radius - 0.06f), side + next * Vector3.up * (radius - 0.06f), 0.04f, 0.04f, 6, band, band);
                    }
                }
            }).transform;
            BoxCollider box = BuildKit.Child(holder, "Block", way * 0.15f + Vector3.up * 0.55f).gameObject.AddComponent<BoxCollider>();
            box.size = new Vector3(0.9f, 1.1f, 0.9f);
            return wheel;
        }

        // ---------------------------------------------------------------- 두 섬의 장치가 섞인 판

        /// <summary>
        /// 아래에서 위로 한 줄씩, '.'는 판석, 'i'는 얼음, 'o'는 용암 구덩이, '#'은 바위, 'G'는 금빛 받침, 'E'는 거북이가 닿을 발판,
        /// 'a'와 'b'는 물이나 용암이 닿으면 바뀌는 자리, 빈칸은 땅이다. 규칙은 MixYard에 있다.
        /// </summary>
        private void Mix(YardResult[] results)
        {
            string[] rows = board.Rows;
            var yard = Begin<MixYard>();
            bool Has(char kind) => board.Pair.Contains(kind);
            var tiles = new List<ChannelTile>();
            for (int i = 0; i < (board.Cells?.Length ?? 0); i += 4)
            {
                var cell = new Vector2Int(board.Cells[i], board.Cells[i + 1]);
                tiles.Add(AddTile(yard, cell, board.Cells[i + 2], board.Cells[i + 3] == 1, i == 0 ? 1 : board.Spots.Contains(cell) ? 2 : 0, !Has('R')));
            }

            var spots = new List<Object>();
            var pits = new List<Vector2Int>();
            BoxCollider exit = null;
            Transform exitPlate = null;
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[y].Length; x++)
                {
                    char mark = rows[y][x];
                    var cell = new Vector2Int(x, y);
                    if (mark == ' ' || tiles.Any(tile => tile.Cell == cell)) continue;
                    Vector3 local = new Vector3(x, 0f, y) * MixCell;
                    int look = x * 31 + y * 17 + seed;
                    switch (mark)
                    {
                        case 'i': Piece("MixIce", local, m => BuildIce(m, look, MixCell), iceSheet); break;
                        case '#':
                            Piece("MixRock", local, m => BuildBoulder(m, new Vector3(0.98f, 1.14f, 0.96f), stoneTone, look));
                            Wall(local + Vector3.up * 0.9f, new Vector3(1.9f, 1.8f, 1.9f));
                            break;
                        case 'o':
                        case 'a':
                        case 'b':
                            bool isPit = mark == 'o' || (Has('R') && Has('V'));
                            if (isPit) pits.Add(cell);
                            spots.Add(AddSpot(cell, local, look, isPit ? null : Has('V') ? m => BuildIceWall(m, look) : m => BuildBasin(m, look), isPit ? m => BuildCrust(m, look, 1f, 0.96f, -0.07f, 0.16f) : m => BuildIce(m, look, MixCell), isPit ? null : iceSheet));
                            break;
                        case 'E':
                            Piece("MixTile", local, m => BuildFloor(m, look), boardStone);
                            Transform holder = BuildKit.Child(root, "ExitPlate", local);
                            exitPlate = BuildKit.Model(holder, "Plate", site.MeshName("ExitPlate"), Vector3.up * 0.04f, 0f, BuildPlate).transform;
                            exit = Area(local + Vector3.up, new Vector3(1.3f, 2.4f, 1.3f));
                            Settle(holder);
                            break;
                        default:
                            Piece("MixTile", local, m =>
                            {
                                BuildFloor(m, look);
                                if (mark == 'G') BuildGoal(m, false);
                            }, boardStone);
                            break;
                    }
                }

            if (pits.Count > 0) LavaSheet(pits);
            List<Object> stones = board.Stones.Select((cell, i) => (Object)AddStone(yard, cell, new Vector3(cell.x, 0f, cell.y) * MixCell, seed + i, 0, !Has('P'))).ToList();
            BuildKit.SetNumber(yard, "cellSize", MixCell);
            SetText(yard, "rows", rows);
            SetText(yard, "zones", board.Regions);
            BuildKit.SetFlag(yard, "turnsToIce", Has('I'));
            BuildKit.SetFlag(yard, "hasPlug", board.Goal.x >= 0);
            SetCell(yard, "plug", board.Goal);
            BuildKit.SetArray(yard, "stones", stones);
            BuildKit.SetArray(yard, "carts", MixRails(yard));
            BuildKit.SetArray(yard, "tiles", tiles);
            BuildKit.SetArray(yard, "sinks", (board.Spots ?? Array.Empty<Vector2Int>()).Select(spot => (Object)tiles.First(tile => tile.Cell == spot)).ToList());
            BuildKit.SetArray(yard, "spots", spots);
            BuildKit.SetFields(yard, ("exit", exit), ("exitPlate", exitPlate), ("reset", Reset()));
            Finish(yard, results);
        }

        // 복합 판의 선로와 수레. 첫 수레가 바위를 실었다
        private List<Object> MixRails(MixYard yard)
        {
            var carts = new List<Object>();
            var track = new RailTrack(board.Corner);
            for (int i = 0; i < board.Links.Length; i += 3) track.Links[new Vector2Int(board.Links[i], board.Links[i + 1])] = board.Links[i + 2];
            SetCells(yard, "railCells", track.Links.Keys.ToList());
            SetNumbers(yard, "railLinks", track.Links.Values.ToArray());
            if (board.Carts.Length == 0) return carts;

            float ground = layout.HeightOf(board.Level);
            var rails = new RailSet(site, "MixRails", track, world.Root, null, ground + RailLift);
            var link = yard.gameObject.AddComponent<MixCarts>();
            BuildKit.SetFields(link, ("yard", yard));
            for (int i = 0; i < board.Carts.Length; i++)
            {
                Cart cart = rails.AddCart(board.Carts[i].x, board.Carts[i].y, i == 0);
                BuildKit.SetFields(cart, ("yard", link));
                cart.transform.SetParent(IsInside(track, board.Carts[i]) ? world.Root : root, true);
                carts.Add(cart);
            }

            rails.LayTrack(world.Root, cell => IsInside(track, cell));
            foreach (Vector2Int cell in track.Links.Keys.Where(cell => !IsInside(track, cell)))
            {
                Transform piece = rails.LayTrack(site.Root, other => other == cell).transform;
                piece.name = "BentRail";
                piece.SetParent(root, true);
                Break(piece, piece.localPosition + RailSet.Local(cell.x, cell.y), 0.8f);
            }

            Object.DestroyImmediate(rails.Root.gameObject);
            if (board.Goal.x < 0) return carts;
            PressStone plug = BuildPlug(track, board.Goal, ground);
            BuildKit.SetFields(yard, ("press", plug));
            plug.transform.SetParent(IsInside(track, board.Goal) ? world.Root : root, true);
            return carts;
        }

        // 모습이 바뀌는 칸. 바뀌기 전의 것은 가라앉고 새 바닥이 떠오른다
        private MixSpot AddSpot(Vector2Int cell, Vector3 local, int look, Action<LowPolyMesh> closed, Action<LowPolyMesh> opened, Material openedLook)
        {
            Transform holder = BuildKit.Child(root, "MixSpot", local);
            Transform Part(string name, Action<LowPolyMesh> build, Material skin = null)
            {
                if (build == null) return null;
                Transform part = BuildKit.Child(holder, name, Vector3.zero);
                GameObject model = BuildKit.Model(part, "Model", site.MeshName("MixSpot" + name), Vector3.zero, 0f, build);
                if (skin != null) model.GetComponent<Renderer>().sharedMaterial = skin;
                return part;
            }

            Transform before = Part("Closed", closed), after = Part("Opened", opened, openedLook);
            after.gameObject.SetActive(false);
            var spot = holder.gameObject.AddComponent<MixSpot>();
            BuildKit.SetFields(spot, ("closed", before), ("opened", after), ("blocker", Wall(local + Vector3.up * 0.9f, new Vector3(1.86f, 1.8f, 1.86f))));
            SetCell(spot, "cell", cell);
            Settle(holder, 0.5f);
            return spot;
        }

        // 물이 빠져 바닥이 드러난 웅덩이
        private void BuildBasin(LowPolyMesh m, int look)
        {
            m.Slab(Vector3.down * 0.13f, new Vector3(1.98f, 0.1f, 1.98f), 0f, Shade(Hex("3C444A"), 0.9f + look % 4 * 0.05f), look, 0.02f, 0.02f);
            for (int i = 0; i < 9; i++)
                m.Rock(new Vector3((i % 3 - 1) * 0.58f, -0.02f, (i / 3 - 1) * 0.58f), Vector3.one * (0.2f + (look + i * 5) % 4 * 0.05f), Shade(Hex("5E686E"), 0.8f + (look + i) % 5 * 0.08f), look + i, 9, i * 50f, 2);
        }

        // 길을 막은 얼음벽
        private static void BuildIceWall(LowPolyMesh m, int look)
        {
            BuildIce(m, look, MixCell);
            for (int i = 0; i < 4; i++)
                new Chunk(new Vector3((i % 2 - 0.5f) * 0.92f, 0.62f + (look + i * 3) % 4 * 0.12f, (i / 2 - 0.5f) * 0.92f), new Vector3(0.54f, 0.8f + (look + i * 3) % 4 * 0.13f, 0.53f), Quaternion.Euler(0f, (look + i * 5) % 9 - 4f, 0f), look * 4 + i, 3, 12).Draw(m, Shade(Color.Lerp(Hex("8DBBD6"), Hex("CBE6F1"), (look + i) % 4 / 4f), 0.86f), look + i);
        }

        // 거북이가 닿을 금테 두른 발판
        private static void BuildPlate(LowPolyMesh m)
        {
            m.Turned(Vector3.zero, Vector3.up, Hex("6A6672"), 24, new Vector2(0.78f, -0.1f), new Vector2(0.78f, 0.07f), new Vector2(0.68f, 0.09f), new Vector2(0f, 0.09f));
            m.Turned(Vector3.up * 0.08f, Vector3.up, Gold, 24, new Vector2(0.6f, 0f), new Vector2(0.58f, 0.03f), new Vector2(0.44f, 0.03f), new Vector2(0.42f, 0f));
        }

        // 구덩이마다 고인 용암. 구슬 속 땅에 딸려 올라온다
        private void LavaSheet(List<Vector2Int> cells)
        {
            var sheet = new LowPolyMesh();
            foreach (Vector2Int cell in cells)
                for (int i = 0; i < 9; i++)
                {
                    Vector2 P(int u, int v) => ((Vector2)cell + V(u, v) / 3f - Vector2.one * 0.5f) * MixCell;
                    Vector3 L(Vector2 p) => new Vector3(p.x, 0f, p.y);
                    Vector2 a = P(i % 3, i / 3), b = P(i % 3, i / 3 + 1), c = P(i % 3 + 1, i / 3 + 1), d = P(i % 3 + 1, i / 3);
                    sheet.FlowQuad(L(a), L(b), L(c), L(d), a * 0.3f, b * 0.3f, c * 0.3f, d * 0.3f);
                }

            GameObject lava = BuildKit.Part(root, "PitLava", BuildKit.SaveMesh(site.MeshName("PitLava"), sheet.ToMesh(true)), boardLava);
            lava.transform.localPosition = Vector3.down * 0.03f;
            BuildKit.NoShadow(lava);
            lava.transform.SetParent(world.Root, true);
            // 구덩이를 두른 검은 돌. 판석이나 다른 구덩이와 맞닿은 쪽은 비운다
            Piece("PitRim", Vector3.zero, m =>
            {
                foreach (Vector2Int cell in cells)
                    foreach (Vector2Int side in RailTrack.Ways)
                    {
                        Vector2Int next = cell + side;
                        if (next.y >= 0 && next.y < board.Rows.Length && next.x >= 0 && next.x < board.Rows[0].Length && board.Rows[next.y][next.x] != ' ') continue;
                        Vector3 along = side.x != 0 ? Vector3.forward : Vector3.right;
                        for (int k = 0; k < 4; k++) m.Rock((new Vector3(cell.x, 0f, cell.y) + new Vector3(side.x, 0f, side.y) * 0.5f) * MixCell + along * ((k - 1.5f) * 0.5f), new Vector3(0.3f, 0.16f, 0.3f), Shade(Hex("3A3238"), 0.85f + k % 3 * 0.12f), cell.x * 9 + cell.y * 5 + k, 9, k * 70f, 2);
                    }
            }, null, 0f);
        }

        // ---------------------------------------------------------------- 얼음: 미끄러지는 판

        /// <summary>rows는 아래에서 위로 한 줄씩. '.' 얼음, '#' 바위, 'G' 멈춰 설 눈밭. entry는 판 바깥의 들어오는 칸이다.</summary>
        private void Ice(string[] rows, Vector2Int entry, YardResult[] results)
        {
            int width = rows[0].Length, height = rows.Length;
            var field = Begin<SlideField>();
            var ice = new List<Vector2Int>();
            Vector2Int goal = default;
            Transform plate = null;
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                {
                    char kind = rows[y][x];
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

                    Piece("IceTile", local, m => BuildIce(m, look, IceCell), iceSheet);
                    if (kind == '.')
                    {
                        ice.Add(cell);
                        continue;
                    }

                    Piece("IceRock", local, m => BuildBoulder(m, new Vector3(0.78f, 0.95f, 0.76f), Hex("6E8496"), look).Cover(m, Hex("EDF3F7"), 0.92f, 0.05f, 1f, look));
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

        /// <summary>rows는 아래에서 위로 한 줄씩, 'o'가 용암판이고 빈칸은 용암이다. start와 goal은 판 바깥의 단단한 자리.</summary>
        private void Lava(string[] rows, Vector2Int start, Vector2Int goal, YardResult[] results)
        {
            int width = rows[0].Length, height = rows.Length;
            var field = Begin<LavaField>();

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

            GameObject lava = BuildKit.Part(root, "SlabLava", BuildKit.SaveMesh(site.MeshName("SlabLava"), sheet.ToMesh(true)), boardLava);
            lava.transform.localPosition = Vector3.down * 0.03f;
            BuildKit.NoShadow(lava);
            lava.transform.SetParent(world.Root, true);

            var slabs = new List<Object>();
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                {
                    Vector3 local = new Vector3(x, 0f, y) * LavaCell;
                    BoxCollider blocker = Wall(local + Vector3.up * 0.9f, new Vector3(1.66f, 1.8f, 1.66f));
                    if (rows[y][x] != 'o') continue;
                    blocker.enabled = false;
                    int look = x * 11 + y * 23 + seed;
                    Transform holder = BuildKit.Child(root, "LavaSlab", local);
                    Transform model = BuildKit.Child(holder, "Model", Vector3.zero);
                    BuildKit.Model(model, "Slab", site.MeshName("LavaSlab"), Vector3.zero, 0f, m => BuildCrust(m, look, 0.83f, 0.8f, -0.04f, 0.24f));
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
                    Piece("LavaStep", local, m => Worn(m, Vector3.down * 0.06f, side.x != 0 ? new Vector3(0.9f, 0.2f, 1.7f) : new Vector3(1.7f, 0.2f, 0.9f), Hex("8A8078"), look, 0.06f));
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
