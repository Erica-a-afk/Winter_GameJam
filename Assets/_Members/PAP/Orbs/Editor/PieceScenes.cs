using System;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬을 빙 두른 바깥 조각마다 작은 장면을 하나씩 세운다. 섬에 남은 땅에서 큰 풍경까지 길이 나고, 그 둘레에 살던 흔적이 놓인다.
    /// 구슬과 조각에 따라 장면이 다르다. 섬 파일의 Dress가 먼저 세운 것이 있으면 비켜서 놓는다.
    /// </summary>
    public static class PieceScenes
    {
        private const int Most = 6;
        private const float Near = 5f, Far = 13f;

        private class Thing
        {
            public string Name;
            public Vector3 Size;
            public Action<LowPolyMesh, int> Build;
            public float Half => Mathf.Max(Size.x, Size.z) * 0.5f;
        }

        private static readonly Color Stone = Structures.Stone, Sand = Structures.Sandstone;

        // 구슬마다 장면 셋. 조각은 차례대로 돌아가며 하나씩 맡는다
        private static readonly Thing[][][] Scenes =
        {
            new[]
            {
                new[] { House, Of("Well", 2f, 1.6f, 2f, (m, _) => Structures.Well(m)), Of("Cart", 1.8f, 1.4f, 2.8f, (m, _) => Structures.Cart(m)), Rail, Of("Hives", 2.6f, 1.2f, 1.2f, (m, _) => Landmarks.Beehives(m)), Rail },
                new[] { Of("Trilithon", 4.4f, 3f, 1f, (m, i) => Structures.Trilithon(m, 3.2f, 3.4f, Stone, i)), Standing, Standing, Of("Totem", 1f, 3f, 1f, (m, i) => Landmarks.Totem(m, 4.4f, i)), Standing, Standing },
                new[] { Of("Tower", 3.7f, 4f, 3.7f, (m, i) => Landmarks.Watchtower(m, 5.4f, Stone, i)), Of("Scarecrow", 0.5f, 1.8f, 0.5f, (m, _) => Landmarks.Scarecrow(m)), Rail, Rail, Box, House }
            },
            new[]
            {
                new[] { Column, Obelisk, Column, Of("Fallen", 1f, 1f, 4.6f, (m, i) => Structures.FallenPillar(m, Sand, i)), Column, Obelisk },
                new[] { Tent, Of("Campfire", 1.2f, 0.5f, 1.2f, (m, _) => Landmarks.Campfire(m)), Tent, Pots, Box, Pots },
                new[] { Of("Hand", 4.2f, 4.6f, 3.4f, (m, _) => Landmarks.BuriedHand(m, Sand)), Obelisk, Pots, Of("Ribs", 7f, 2f, 3.4f, (m, _) => Landmarks.GiantRibs(m, Hex("D8C7A6"), 5)), Column, Column }
            },
            new[]
            {
                new[] { House, Boat, Of("Fishing", 2f, 1f, 2f, (m, _) => Landmarks.FishingSpot(m)), Box, Light, Boat },
                new[] { Of("Aqueduct", 3.2f, 2f, 7.4f, (m, _) => Structures.Aqueduct(m, 7.4f, 2.4f)), Of("Fallen", 1f, 1f, 4.6f, (m, i) => Structures.FallenPillar(m, Stone, i)), Ruin, Ruin, Ruin, Light },
                new[] { Of("Trilithon", 4.4f, 3f, 1f, (m, i) => Structures.Trilithon(m, 3.2f, 3.4f, Stone, i)), Light, Of("Well", 2f, 1.6f, 2f, (m, _) => Structures.Well(m)), Light, Boat, Ruin }
            },
            new[]
            {
                new[] { Hut, Of("Campfire", 1.2f, 0.5f, 1.2f, (m, _) => Landmarks.Campfire(m)), Hut, Box, Of("Fishing", 2f, 1f, 2f, (m, _) => Landmarks.FishingSpot(m)), Spike },
                new[] { Of("Ship", 10.6f, 3f, 4f, (m, _) => Structures.Shipwreck(m)), Spike, Box, Spike, Spike, Spike },
                new[] { Of("Ribs", 7f, 2f, 3.4f, (m, _) => Landmarks.GiantRibs(m, Hex("D9DEDC"), 6)), Spike, Hut, Spike, Box, Spike }
            },
            new[]
            {
                new[] { Of("Forge", 4f, 3f, 3f, (m, _) => Structures.Forge(m)), Ore, Box, Spire, Ore, Spire },
                new[] { Of("Altar", 2.4f, 1.6f, 2.4f, (m, _) => Landmarks.FireAltar(m)), Spire, Spire, Spire, Spire, Spire },
                new[] { Of("Ribs", 7f, 2f, 3.4f, (m, _) => Landmarks.GiantRibs(m, Hex("6B5A55"), 5)), Spire, Ore, Spire, Spire, Box }
            }
        };

        private static Thing House => Of("House", 5f, 3f, 4.4f, Structures.RuinedHouse);
        private static Thing Rail => Of("Fence", 3.4f, 1.2f, 0.4f, (m, i) => Structures.Fence(m, 3.4f, i));
        private static Thing Box => Of("Crates", 2.4f, 1.5f, 1.2f, (m, _) => Structures.Crates(m));
        private static Thing Standing => Of("Menhir", 1f, 2.4f, 0.8f, (m, i) => Structures.Menhir(m, 2.4f + i % 3 * 0.6f, i));
        private static Thing Column => Of("Pillar", 1.5f, 3f, 1.5f, (m, i) => Structures.Pillar(m, i % 3 == 1 ? 2.2f : 5f, 0.6f, Sand, i % 3 == 1, i));
        private static Thing Ruin => Of("Pillar", 1.4f, 3f, 1.4f, (m, i) => Structures.Pillar(m, i % 3 == 2 ? 2f : 4.4f, 0.52f, Stone, i % 3 == 2, i));
        private static Thing Obelisk => Of("Obelisk", 1.5f, 5f, 1.5f, (m, i) => Structures.Obelisk(m, 5f + i % 3 * 0.8f, Sand, i));
        private static Thing Tent => Of("Tent", 3f, 2f, 3.2f, (m, i) => Landmarks.Tent(m, 3f, 3.2f, i % 2 == 0));
        private static Thing Pots => Of("Pots", 1.6f, 1f, 1.6f, Landmarks.Pots);
        private static Thing Boat => Of("Boat", 1.5f, 0.8f, 3.6f, (m, i) => Landmarks.RowBoat(m, Structures.WoodLight, i % 2 == 0));
        private static Thing Light => Of("Lantern", 0.8f, 1.8f, 0.8f, (m, _) => Structures.Lantern(m, Stone));
        private static Thing Hut => Of("Igloo", 3.6f, 2.2f, 3.6f, (m, _) => Landmarks.Igloo(m));
        private static Thing Spike => Of("Ice", 1.5f, 2f, 1.5f, (m, i) => Structures.IcePillar(m, 2.6f + i % 3, i));
        private static Thing Spire => Of("Spire", 1.8f, 2f, 1.8f, (m, i) => Structures.BasaltSpire(m, 2.4f + i % 3 * 0.9f, i));
        private static Thing Ore => Of("MineCart", 1.4f, 1.2f, 2f, (m, _) => Landmarks.MineCart(m));

        private static Thing Of(string name, float x, float y, float z, Action<LowPolyMesh, int> build) => new Thing { Name = "Piece" + name, Size = new Vector3(x, y, z), Build = build };

        public static void Fill(OrbWorlds world, IslandPlan plan)
        {
            var random = new System.Random(plan.Seed * 53 + (int)world.Theme * 11);
            Vector2[] marks = world.Marks.ToArray();
            Socket[] outers = marks.Select(mark => plan.Sockets.Where(socket => socket.IsOuter).OrderByDescending(socket => socket.Inside(mark)).First()).ToArray();
            Color path = world.Theme switch { OrbTheme.Desert => Sand, OrbTheme.Ice => Hex("9FB6C6"), OrbTheme.Volcano => Hex("5F565A"), _ => Stone };
            for (int i = 0; i < marks.Length; i++)
            {
                Vector2 mark = marks[i];
                if (Entrance(plan, outers[i], mark) is { } from)
                {
                    Vector2 way = (mark - from).normalized, side = V(-way.y, way.x) * Range(random, -2.4f, 2.4f);
                    if (Vector2.Distance(from, mark) > 6f) world.Path(path, from, (from + mark) * 0.5f + side, mark - way * 4f);
                }

                Thing[] scene = Scenes[(int)world.Theme][(i + plan.Seed) % 3];
                for (int k = 0; k < Most; k++)
                {
                    Thing thing = scene[k];
                    // 큰 풍경 둘레를 돌며 가장 가까운 빈자리를 찾는다. 앞면은 풍경 쪽을 본다
                    float turn = Range(random, 0f, 360f);
                    for (int t = 0; t < 90; t++)
                    {
                        float angle = (turn + t * 137.5f) * Mathf.Deg2Rad;
                        Vector2 at = mark + V(Mathf.Cos(angle), Mathf.Sin(angle)) * (Mathf.Lerp(Near, Far, t / 90f) + thing.Half);
                        if (outers[i].Inside(at) < thing.Half || !world.HasRoom(at, thing.Half)) continue;
                        int seed = plan.Seed * 40 + i * Most + k;
                        world.Set(thing.Name, at.x, at.y, Mathf.Atan2(at.x - mark.x, at.y - mark.y) * Mathf.Rad2Deg + Range(random, -18f, 18f), thing.Size, m => thing.Build(m, seed));
                        break;
                    }
                }
            }
        }

        // 섬에 남은 땅에서 조각으로 건너오는 자리. 큰 풍경에서 가장 가깝고 높이가 같은 곳
        private static Vector2? Entrance(IslandPlan plan, Socket socket, Vector2 mark)
        {
            Vector2? best = null;
            float ground = plan.Height(mark);
            for (float x = socket.Box.xMin; x < socket.Box.xMax; x += 1.5f)
                for (float z = socket.Box.yMin; z < socket.Box.yMax; z += 1.5f)
                {
                    Vector2 at = V(x, z);
                    if (best != null && Vector2.Distance(at, mark) >= Vector2.Distance(best.Value, mark)) continue;
                    float inside = socket.Inside(at);
                    if (inside < 0.4f || inside > 2.4f) continue;
                    Vector2 host = at + plan.SocketOutward(at) * 4f;
                    if (Mathf.Abs(plan.Height(at) - ground) > 0.6f || Mathf.Abs(plan.Height(host) - ground) > 0.6f) continue;
                    plan.IsCut = true;
                    bool isLand = plan.Inland(host) > 2f && plan.SocketInside(host) < -1f;
                    plan.IsCut = false;
                    if (isLand) best = at;
                }

            return best;
        }
    }
}
