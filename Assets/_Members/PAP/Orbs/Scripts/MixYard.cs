using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 섬의 장치와 구슬의 장치가 한 판에 섞인 복합 퍼즐. 선돌, 수레와 선로, 물길, 얼음, 용암이 서로에게 걸린다.
    /// 돌과 수레는 얼음 위에서 막힐 때까지 미끄러지고, 용암 구덩이에 빠지면 디딤돌이 되고, 물길에 놓이면 물을 막는다.
    /// 규칙은 task/tools/layout/mix.js의 풀이 프로그램과 같다. 한쪽을 바꾸면 다른 쪽도 바꾼다.
    /// </summary>
    public class MixYard : GridYard
    {
        private const float ResetTime = 0.75f;
        private const float SolvePause = 0.7f;
        private const float SinkDepth = 1.9f, SinkTime = 0.7f, BuriedDepth = 6f;
        // 수레 바퀴가 선로와 얼음에 닿는 높이
        private const float CartDrop = 0.04f;
        private const float ExitDepth = 0.1f;
        private const int MostSteps = 60;

        // 칸의 종류. a와 b는 물이나 용암이 닿으면 바뀌는 칸이다
        private const char Floor = '.', Ice = 'i', Pit = 'o', Goal = 'G', Exit = 'E', Rock = '#', Shut = 'x', FirstZone = 'a', SecondZone = 'b';

        // 북, 동, 남, 서. 선로와 물길의 비트 순서와 같다
        private static readonly Vector2Int[] Ways = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

        [Tooltip("아래에서 위로 한 줄씩")]
        [SerializeField, HideInInspector] private string[] rows;
        [SerializeField, HideInInspector] private Vector2Int[] railCells;
        [SerializeField, HideInInspector] private int[] railLinks;
        [SerializeField] private PushStone[] stones;
        [Tooltip("첫 수레가 바위를 실었다")]
        [SerializeField] private Cart[] carts;
        [Tooltip("첫 칸이 샘이다")]
        [SerializeField] private ChannelTile[] tiles;
        [SerializeField] private ChannelTile[] sinks;
        [Tooltip("sinks마다 물이 닿으면 바뀌는 자리의 글자. 물이 닿기만 하면 되는 판은 비워 둔다")]
        [SerializeField] private string zones;
        [Tooltip("바뀐 자리가 얼음이 되는지. 아니면 걸을 수 있는 바닥이 된다")]
        [SerializeField] private bool turnsToIce;
        [SerializeField] private MixSpot[] spots;
        [Tooltip("바위 수레가 들이받을 누름쇠. 없는 판은 꺼 둔다")]
        [SerializeField] private bool hasPlug;
        [SerializeField, HideInInspector] private Vector2Int plug;
        [SerializeField] private PressStone press;
        [Tooltip("거북이가 닿으면 풀리는 발판. 없는 판은 비워 둔다")]
        [SerializeField] private BoxCollider exit;
        [SerializeField] private Transform exitPlate;
        [SerializeField] private ResetPlate reset;

        private readonly Dictionary<Vector2Int, int> rails = new Dictionary<Vector2Int, int>();
        private readonly HashSet<Component> sunk = new HashSet<Component>();
        private readonly HashSet<char> changed = new HashSet<char>();
        private bool isMoving;
        private bool isLeaking;

        protected override Transform[] Pieces => stones.Select(stone => stone.transform).Concat(carts.Select(cart => cart.transform)).ToArray();

        public override bool IsStill => !isMoving;

        // 돌마다 넷, 수레마다 셋, 물길 칸마다 하나, 맨 끝은 바뀐 자리 둘
        public override int[] Note() => stones.SelectMany(stone => new[] { stone.Cell.x, stone.Cell.y, stone.IsSettled ? 1 : 0, sunk.Contains(stone) ? 1 : 0 })
            .Concat(carts.SelectMany(cart => new[] { cart.Cell.x, cart.Cell.y, sunk.Contains(cart) ? 1 : 0 })).Concat(tiles.Select(tile => tile.Turns))
            .Append(changed.Contains(FirstZone) ? 1 : 0).Append(changed.Contains(SecondZone) ? 1 : 0).ToArray();

        protected override void Recall(int[] note)
        {
            int at = 0;
            foreach (PushStone stone in stones)
            {
                stone.Place(new Vector2Int(note[at], note[at + 1]), note[at + 2] == 1);
                if (note[at + 3] == 1) Bury(stone, stone.Cell);
                at += 4;
            }

            foreach (Cart cart in carts)
            {
                cart.Cell = new Vector2Int(note[at], note[at + 1]);
                cart.transform.position = CartPlace(cart.Cell);
                if (note[at + 2] == 1) Bury(cart, cart.Cell);
                at += 3;
            }

            foreach (ChannelTile tile in tiles) tile.SetTurns(note[at++]);
            foreach (char zone in new[] { FirstZone, SecondZone })
            {
                if (note[at++] == 0) continue;
                changed.Add(zone);
                foreach (MixSpot spot in spots)
                    if (rows[spot.Cell.y][spot.Cell.x] == zone) spot.OpenNow();
            }

            if (!IsSolved) return;
            if (exit != null) exitPlate.localPosition += Vector3.down * ExitDepth;
            if (!hasPlug) return;
            press.PressNow();
            // 들이받은 수레는 누름쇠에 붙어 있다
            foreach (Cart cart in carts)
            {
                Vector2Int gap = plug - cart.Cell;
                if (cart.IsHeavy && Mathf.Abs(gap.x) + Mathf.Abs(gap.y) == 1) cart.transform.position += transform.TransformDirection(new Vector3(gap.x, 0f, gap.y)) * (PressStone.Gap + PressStone.Depth);
            }
        }

        // 저장해 둔 대로 이미 가라앉아 디딤돌이 되어 있다
        private void Bury(Component piece, Vector2Int cell)
        {
            sunk.Add(piece);
            spots.First(spot => spot.Cell == cell).OpenNow();
            piece.transform.position += Vector3.down * (SinkDepth + BuriedDepth);
        }

        private void Awake()
        {
            for (int i = 0; i < railCells.Length; i++) rails[railCells[i]] = railLinks[i];
            foreach (PushStone stone in stones) stone.Prepare();
            reset.Pressed += OnReset;
        }

        protected override void OnMerged()
        {
            foreach (ChannelTile tile in tiles) tile.Open();
            Flow();
        }

        protected override void OnParted()
        {
            isMoving = false;
            if (!IsSolved) Snap();
            foreach (ChannelTile tile in tiles) tile.Close();
        }

        private void Update()
        {
            if (exit == null || !IsMerged || IsSolved || isMoving || FindTurtle(exit) == null) return;
            exitPlate.DOLocalMoveY(-ExitDepth, 0.3f).SetRelative().SetLink(gameObject);
            Solve();
        }

        // ---------------------------------------------------------------- 칸

        private char At(Vector2Int cell)
        {
            if (cell.y < 0 || cell.y >= rows.Length || cell.x < 0 || cell.x >= rows[0].Length) return Rock;
            char mark = rows[cell.y][cell.x];
            if (mark == Pit) return spots.Any(spot => spot.Cell == cell && spot.IsOpen) ? Floor : Pit;
            if (mark is FirstZone or SecondZone) return !changed.Contains(mark) ? Shut : turnsToIce ? Ice : Floor;
            return mark;
        }

        private bool HasPiece(Vector2Int cell, Component except = null) =>
            stones.Any(stone => stone != except && !sunk.Contains(stone) && stone.Cell == cell) || carts.Any(cart => cart != except && !sunk.Contains(cart) && cart.Cell == cell);

        // 누름쇠, 샘, 돌아가는 물길 칸에는 아무것도 들어가지 못한다
        private bool IsSolid(Vector2Int cell) => (hasPlug && cell == plug) || tiles.Any(tile => tile.Cell == cell && (!tile.IsFixed || tile == tiles[0]));

        private Vector3 CartPlace(Vector2Int cell) => PlaceOf(cell) + Vector3.down * CartDrop;

        // ---------------------------------------------------------------- 밀기

        public override void Push(PushStone stone, Vector3 way)
        {
            if (isMoving || IsSolved) return;
            List<Vector2Int> path = Trace(stone, ToStep(way), out bool falls);
            if (IsMerged && path.Count > 0) StartCoroutine(Slide(stone, path, falls));
            else stone.Nudge(way);
        }

        public void Push(Cart cart, Vector3 way)
        {
            if (!isMoving && !IsSolved && IsMerged) StartCoroutine(Roll(cart, way));
        }

        public override void Turn(ChannelTile tile)
        {
            if (IsMerged && !isMoving && !IsSolved) StartCoroutine(TurnAndFlow(tile));
        }

        private List<Vector2Int> Trace(PushStone stone, Vector2Int step, out bool falls)
        {
            var path = new List<Vector2Int>();
            Vector2Int cell = stone.Cell;
            falls = false;
            while (path.Count < MostSteps)
            {
                Vector2Int next = cell + step;
                if (HasPiece(next, stone) || IsSolid(next)) break;
                char mark = At(next);
                if (mark is not (Floor or Ice or Goal or Exit or Pit)) break;
                path.Add(cell = next);
                falls = mark == Pit;
                if (mark != Ice) break;
            }

            return path;
        }

        // 선로가 이어진 데까지, 얼음 위에서는 곧게. 선로에 다시 올라타려면 그쪽으로 이어진 칸이어야 한다
        private List<Vector2Int> Trace(Cart cart, Vector2Int step, out bool falls, out bool hits)
        {
            var path = new List<Vector2Int>();
            Vector2Int cell = cart.Cell;
            int way = Array.IndexOf(Ways, step);
            falls = hits = false;
            while (path.Count < MostSteps)
            {
                bool hasRail = rails.TryGetValue(cell, out int links);
                bool isGliding = !hasRail && At(cell) == Ice;
                if (!isGliding && (links & (1 << way)) == 0 && (path.Count == 0 || !TryBend(links, ref way))) break;
                Vector2Int next = cell + Ways[way];
                if (hasPlug && next == plug)
                {
                    hits = true;
                    break;
                }

                if (HasPiece(next, cart) || IsSolid(next)) break;
                char mark = At(next);
                if (mark == Pit)
                {
                    // 바위 수레는 용암 앞에서 멈춘다. 빠지면 풀 수 없기 때문이다
                    if (cart.IsHeavy) break;
                    path.Add(next);
                    falls = true;
                    break;
                }

                if (rails.TryGetValue(next, out int ahead) ? (ahead & (1 << ((way + 2) % 4))) == 0 : mark != Ice) break;
                path.Add(cell = next);
            }

            return path;
        }

        // 굽은 선로를 따라 돈다. 갈림길에서는 저절로 꺾이지 않는다
        private static bool TryBend(int links, ref int way)
        {
            for (int i = 0; i < 4; i++)
            {
                if (i % 2 == way % 2 || (links & (1 << i)) == 0) continue;
                if ((links & (1 << ((i + 2) % 4))) != 0) return false;
                way = i;
                return true;
            }

            return false;
        }

        private IEnumerator Slide(PushStone stone, List<Vector2Int> path, bool falls)
        {
            isMoving = true;
            yield return stone.SlideTo(path[^1], path.Count).WaitForCompletion();
            if (falls) yield return Drown(stone, path[^1]);
            yield return AfterMove();
        }

        private IEnumerator Roll(Cart cart, Vector3 way)
        {
            isMoving = true;
            List<Vector2Int> path = Trace(cart, ToStep(way), out bool falls, out bool hits);
            if (path.Count > 0)
            {
                yield return cart.Ride(path.Select(CartPlace).ToArray(), Vector3.Distance(PlaceOf(Vector2Int.zero), PlaceOf(Vector2Int.right)) * path.Count);
                cart.Cell = path[^1];
            }

            if (falls) yield return Drown(cart, path[^1]);
            else if (hits) yield return press.Take(cart, transform.TransformDirection(new Vector3(plug.x - cart.Cell.x, 0f, plug.y - cart.Cell.y)));
            else cart.Bump(way);
            if (hits && press.IsPressed) Solve();

            yield return AfterMove();
        }

        // 용암에 가라앉아 디딤돌이 된다
        private IEnumerator Drown(Component piece, Vector2Int cell)
        {
            sunk.Add(piece);
            SoundPlayer.Play(Sound.LavaSink, piece.transform.position);
            spots.First(spot => spot.Cell == cell).Open(SinkTime * 0.4f);
            yield return piece.transform.DOMoveY(-SinkDepth, SinkTime).SetRelative().SetEase(Ease.InSine).SetLink(piece.gameObject).WaitForCompletion();
            // 판이 숨었다 다시 켜져도 바닥 위로 비치지 않게 깊이 묻는다
            piece.transform.position += Vector3.down * BuriedDepth;
        }

        private IEnumerator TurnAndFlow(ChannelTile tile)
        {
            isMoving = true;
            yield return tile.Turn().WaitForCompletion();
            yield return AfterMove();
        }

        private IEnumerator AfterMove()
        {
            int depth = Flow();
            if (!IsSolved && !hasPlug && exit == null && IsDone())
            {
                foreach (PushStone stone in stones)
                    if (!sunk.Contains(stone) && At(stone.Cell) == Goal) stone.Settle();
                yield return new WaitForSeconds(depth * ChannelFlow.Delay + SolvePause);
                Solve();
            }

            isMoving = false;
        }

        // 받침이 있으면 모두 돌이 앉아야 하고, 없으면 새는 데 없이 물이 다 닿아야 한다
        private bool IsDone()
        {
            var goals = new List<Vector2Int>();
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[y].Length; x++)
                    if (rows[y][x] == Goal) goals.Add(new Vector2Int(x, y));
            if (goals.Count > 0) return goals.All(goal => stones.Any(stone => !sunk.Contains(stone) && stone.Cell == goal));
            return tiles.Length > 0 && !isLeaking && sinks.All(sink => sink.IsWet);
        }

        // ---------------------------------------------------------------- 물과 용암

        private int Flow()
        {
            if (tiles.Length == 0) return 0;
            int depth = ChannelFlow.Run(tiles, tiles[0], sinks, cell => HasPiece(cell), out isLeaking);
            if (isLeaking) return depth;
            for (int i = 0; i < zones.Length; i++)
            {
                char zone = zones[i];
                if (!sinks[i].IsWet || !changed.Add(zone)) continue;
                foreach (MixSpot spot in spots)
                    if (rows[spot.Cell.y][spot.Cell.x] == zone) spot.Open(depth * ChannelFlow.Delay);
            }

            return depth;
        }

        // ---------------------------------------------------------------- 처음으로

        private void OnReset()
        {
            if (!isMoving && !IsSolved && IsMerged) StartCoroutine(ResetAll());
        }

        private IEnumerator ResetAll()
        {
            isMoving = true;
            Wake();
            foreach (PushStone stone in stones) stone.Return();
            foreach (Cart cart in carts) StartCoroutine(cart.Return(CartPlace(cart.Start)));
            yield return new WaitForSeconds(ResetTime);
            Clear();
            Flow();
            isMoving = false;
        }

        private void Snap()
        {
            Wake();
            foreach (PushStone stone in stones) stone.Snap();
            foreach (Cart cart in carts) cart.Snap(CartPlace(cart.Start));
            Clear();
        }

        private void Wake()
        {
            sunk.Clear();
        }

        private void Clear()
        {
            changed.Clear();
            foreach (MixSpot spot in spots) spot.Close();
            foreach (ChannelTile tile in tiles) tile.Snap();
        }
    }
}
