using System;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 강 섬에 구슬을 꽂았을 때 바깥 조각 둘에 서는 것들. 서남쪽 조각은 숲 너머 용암판에서, 동남쪽 조각은 동문 밖 선돌 터에서 길이 이어진다.
    /// 서남쪽은 누군가 살던 곳, 동남쪽은 무언가를 모시던 곳이다. 구슬마다 그 모습이 달라진다.
    /// </summary>
    public static class RiverPieces
    {
        private static readonly Color Stone = Hex("8B8F88"), Sand = Structures.Sandstone;

        // 용암판을 돌아 서남쪽 조각 아래로, 다시 서북쪽 끝으로
        private static readonly Vector2[] Hamlet = { V(-36.5f, -26f), V(-41f, -33f), V(-49f, -35.5f), V(-57f, -39f), V(-58f, -46f) };
        private static readonly Vector2[] Point = { V(-56f, -38f), V(-59.4f, -30f), V(-64f, -22f), V(-69f, -15f) };
        // 선돌 터 옆을 지나 남쪽 끝의 성소로, 다시 동쪽 끝으로
        private static readonly Vector2[] Shrine = { V(51f, -14f), V(53f, -21f), V(52f, -30f), V(44f, -33f), V(39f, -38f) };
        private static readonly Vector2[] Cape = { V(53f, -20f), V(62f, -20f), V(70f, -19f) };
        private static readonly Vector2 Sanctum = V(36f, -42f);

        public static void Dress(OrbWorlds world, OrbTheme theme)
        {
            Color path = theme switch { OrbTheme.Desert => Sand, OrbTheme.Ice => Hex("9FB6C6"), OrbTheme.Volcano => Hex("5F565A"), _ => Stone };
            foreach (Vector2[] line in new[] { Hamlet, Point, Shrine, Cape }) world.Path(path, line);
            Ridge(world);
            switch (theme)
            {
                case OrbTheme.Plain: Farm(world); break;
                case OrbTheme.Desert: Caravan(world); break;
                case OrbTheme.River: Ferry(world); break;
                case OrbTheme.Ice: Whalers(world); break;
                default: Foundry(world); break;
            }
        }

        // 섬의 능선에서 이어진 벽. 섬 쪽 절벽처럼 바위를 세워 매끈한 비탈을 감춘다
        private static void Ridge(OrbWorlds world)
        {
            var random = new System.Random(71);
            BuildKit.Model(world.Root, "PieceRidge", "Orb_River_" + world.Root.name + "_PieceRidge", Vector3.zero, 0f, m =>
            {
                for (int i = 0; i < 30; i++)
                {
                    float z = -31f - i / 2 * 1.6f, side = i % 2 * 2f - 1f, x = Mathf.Lerp(27f, 26f, (-30f - z) / 28f) + side * Range(random, 1.9f, 2.5f);
                    float top = Mathf.Min(world.On(V(x - side * 1.6f, z)).y, 6.2f) - Range(random, 0.1f, 1f);
                    if (top < 2.6f) continue;
                    m.Slab(new Vector3(x, (top - 0.6f) * 0.5f, z), new Vector3(Range(random, 1.1f, 1.6f), top + 0.6f, Range(random, 1.7f, 2.2f)), Range(random, -9f, 9f), Color.Lerp(Hex("4A5258"), Hex("868B84"), Range(random, 0f, 0.8f)), i, 0.16f, 0.1f);
                }
            });
        }

        // 풍차가 도는 밀밭과 언덕 위의 거석 원
        private static void Farm(OrbWorlds world)
        {
            GameObject mill = world.Set("PieceWindmill", -73.4f, -42f, 28f, new Vector3(4.2f, 6f, 4.2f), Structures.WindmillTower);
            BuildKit.Model(mill.transform, "Blades", "Orb_WindmillBlades", new Vector3(0f, 6f, -2.6f), 0f, Structures.WindmillBlades).AddComponent<Spinner>();
            world.Set("PieceHouse", -52f, -45f, 160f, new Vector3(5f, 3f, 4.4f), m => Structures.RuinedHouse(m, 6));
            world.Set("PieceWell", -63f, -41f, 0f, new Vector3(2f, 1.6f, 2f), Structures.Well);
            world.Set("PieceCart", -64f, -46f, 70f, new Vector3(1.8f, 1.4f, 2.8f), Structures.Cart);
            world.Set("PieceScarecrow", -42.6f, -39.6f, 20f, new Vector3(0.5f, 1.8f, 0.5f), Landmarks.Scarecrow);
            for (int x = 0; x < 6; x++)
                for (int z = 0; z < 4; z++)
                    if (x != 2 || z != 1) Sow(world, "Wheat", -46.4f + x * 1.5f + z % 2 * 0.3f, -37.6f - z * 1.4f, 1f + (x * 3 + z) % 4 * 0.08f, x * 70f + z * 40f);
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                world.Set("PieceFence", -46f + i * 3.6f, -43.6f + i * 0.5f, -8f, new Vector3(3.4f, 1.2f, 0.4f), m => Structures.Fence(m, 3.4f, 40 + index));
            }

            for (int i = 0; i < 3; i++) Sow(world, "HayBale", -68f + i * 2f, -47.4f + i % 2 * 0.8f, 1f, i * 50f);
            world.Set("PieceTotem", -73f, -13.4f, 40f, new Vector3(1f, 3f, 1f), m => Landmarks.Totem(m, 4.4f, 14));
            world.Set("PieceHives", -65f, -14f, -20f, new Vector3(2.6f, 1.2f, 1.2f), Landmarks.Beehives);

            Ring(world, 9, 5.4f, "PieceMenhir", new Vector3(1f, 2.4f, 0.8f), (m, i) => Structures.Menhir(m, 2.6f + i % 3 * 0.6f, 120 + i));
            world.Set("PieceTrilithon", Sanctum.x, Sanctum.y, 45f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.6f, Stone, 31));
            world.Set("PieceCart", 63f, -27f, 30f, new Vector3(1.8f, 1.4f, 2.8f), Structures.Cart);
            world.Set("PieceTower", 71f, -25f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 5.4f, Stone, 51));
        }

        // 대상이 머물던 천막촌과, 기둥 길 끝에 묻힌 석상
        private static void Caravan(OrbWorlds world)
        {
            world.Set("PieceTent", -51f, -44f, 200f, new Vector3(3f, 2f, 3.2f), m => Landmarks.Tent(m, 3f, 3.2f, true));
            world.Set("PieceTent", -43.4f, -40f, 150f, new Vector3(3f, 2f, 3.2f), m => Landmarks.Tent(m, 3f, 3.2f, false));
            world.Set("PieceTent", -65f, -46f, 110f, new Vector3(3.6f, 2f, 3.6f), m => Landmarks.Tent(m, 3.6f, 3.6f, true));
            world.Set("PieceCampfire", -53f, -40.6f, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire);
            world.Set("PiecePots", -47f, -40f, 0f, new Vector3(1.6f, 1f, 1.6f), m => Landmarks.Pots(m, 18));
            world.Set("PieceCrates", -55f, -49f, 30f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            world.Set("PieceHand", -74.4f, -42f, 40f, new Vector3(2.6f, 3f, 2f), m => Landmarks.BuriedHand(m, Sand), -0.3f, 1.6f);
            Avenue(world, Point, 3, 3f, "PieceObelisk", new Vector3(1.5f, 4f, 1.5f), (m, i) => Structures.Obelisk(m, 4.4f, Sand, 60 + i));

            Avenue(world, Shrine, 5, 3f, "PiecePillar", new Vector3(1.5f, 3f, 1.5f), (m, i) => Structures.Pillar(m, i % 3 == 1 ? 2.2f : 5f, 0.6f, Sand, i % 3 == 1, 70 + i));
            world.Set("PieceColossus", Sanctum.x - 1.4f, Sanctum.y - 0.6f, 322f, new Vector3(7f, 4f, 3f), Structures.Colossus, -0.4f, 0.95f);
            world.Set("PieceFallen", 43f, -44f, 60f, new Vector3(1f, 1f, 4.6f), m => Structures.FallenPillar(m, Sand, 77));
            world.Set("PieceObelisk", 70f, -25f, 10f, new Vector3(1.5f, 5f, 1.5f), m => Structures.Obelisk(m, 6.4f, Sand, 66));
            world.Set("PiecePots", 63f, -26f, 0f, new Vector3(1.6f, 1f, 1.6f), m => Landmarks.Pots(m, 19));
        }

        // 물가의 나루 마을과, 수로가 물을 대는 둥근 못
        private static void Ferry(OrbWorlds world)
        {
            world.Set("PieceHouse", -52f, -45f, 170f, new Vector3(5f, 3f, 4.4f), m => Structures.RuinedHouse(m, 9));
            world.Set("PieceHouse", -74f, -41f, 80f, new Vector3(5f, 3f, 4.4f), m => Structures.RuinedHouse(m, 11));
            world.Set("PieceBoat", -44f, -39f, 60f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Structures.WoodLight, true), 0.05f);
            world.Set("PieceBoat", -62f, -48f, -20f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Structures.WoodLight), 0.05f);
            world.Set("PieceFishing", -65f, -44f, 200f, new Vector3(2f, 1f, 2f), Landmarks.FishingSpot);
            world.Set("PieceCrates", -45f, -43.4f, -15f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Avenue(world, Point, 3, 2.6f, "PieceLantern", new Vector3(0.8f, 1.8f, 0.8f), (m, i) => Structures.Lantern(m, Stone));

            world.Set("PieceAqueduct", 32f, -33.6f, 0f, new Vector3(3.2f, 2f, 7.4f), m => Structures.Aqueduct(m, 7.4f, 2.4f), -0.2f);
            world.Set("PieceFallen", 45f, -44f, 70f, new Vector3(1f, 1f, 4.6f), m => Structures.FallenPillar(m, Stone, 78));
            Pool(world, Sanctum + V(1f, 0.6f), 2.7f);
            Ring(world, 7, 5.2f, "PiecePillar", new Vector3(1.4f, 3f, 1.4f), (m, i) => Structures.Pillar(m, i % 3 == 2 ? 2f : 4.4f, 0.52f, Shade(Stone, 1.1f), i % 3 == 2, 140 + i), 1.2f);
            Avenue(world, Cape, 2, 2.6f, "PieceLantern", new Vector3(0.8f, 1.8f, 0.8f), (m, i) => Structures.Lantern(m, Stone));
            world.Set("PieceTrilithon", 70f, -25f, 20f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.4f, Stone, 34));
        }

        // 얼음집 둘과 고래 뼈, 얼어붙은 바다에 갇힌 배
        private static void Whalers(OrbWorlds world)
        {
            world.Set("PieceRibs", -50f, -43f, 12f, new Vector3(7f, 2f, 3.6f), m => Landmarks.GiantRibs(m, Hex("D9DEDC"), 6), 0f, 1.35f);
            world.Set("PieceIgloo", -65f, -45f, 60f, new Vector3(3.6f, 2.2f, 3.6f), Landmarks.Igloo);
            world.Set("PieceIgloo", -74f, -41f, 100f, new Vector3(3.6f, 2.2f, 3.6f), Landmarks.Igloo);
            world.Set("PieceCampfire", -62.6f, -40.6f, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire);
            world.Set("PieceCrates", -41.6f, -38.6f, 20f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            world.Set("PieceFishing", -54f, -51f, 160f, new Vector3(2f, 1f, 2f), Landmarks.FishingSpot);
            world.Set("PieceArch", -63f, -23.6f, -32f, Vector3.zero, m => Structures.IceArch(m, 5.4f, 3.6f, 27));

            world.Set("PieceShip", Sanctum.x, Sanctum.y - 0.6f, 35f, new Vector3(10.6f, 3f, 4f), Structures.Shipwreck, -0.3f);
            for (int i = 0; i < 5; i++)
            {
                int index = i;
                Vector2 at = new[] { V(31.4f, -37f), V(33f, -47f), V(43f, -45f), V(44f, -41f), V(31f, -34f) }[i];
                world.Set("PieceIce", at.x, at.y, i * 50f, new Vector3(1.5f, 2f, 1.5f), m => Structures.IcePillar(m, 2.8f + index % 3, 160 + index));
            }

            world.Set("PieceCrates", 38f, -34f, -30f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            world.Set("PieceIgloo", 70f, -25f, -20f, new Vector3(3.6f, 2.2f, 3.6f), Landmarks.Igloo);
        }

        // 아직 불이 남은 제련소와, 현무암이 둘러선 불의 제단
        private static void Foundry(OrbWorlds world)
        {
            world.Set("PieceForge", -51f, -44f, 175f, new Vector3(4f, 3f, 3f), Structures.Forge);
            world.Set("PieceForge", -74f, -41f, 95f, new Vector3(4f, 3f, 3f), Structures.Forge);
            world.Set("PieceMineCart", -45f, -40f, 40f, new Vector3(1.4f, 1.2f, 2f), Landmarks.MineCart);
            world.Set("PieceMineCart", -63f, -45f, -30f, new Vector3(1.4f, 1.2f, 2f), Landmarks.MineCart);
            world.Set("PieceCrates", -45f, -44f, 10f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Avenue(world, Point, 3, 3.2f, "PieceSpire", new Vector3(1.8f, 2f, 1.8f), (m, i) => Structures.BasaltSpire(m, 2.2f + i % 3 * 0.8f, 170 + i));

            world.Set("PieceAltar", Sanctum.x, Sanctum.y, 0f, new Vector3(2.4f, 1.6f, 2.4f), Landmarks.FireAltar, 0f, 1.3f);
            Ring(world, 8, 5.6f, "PieceSpire", new Vector3(1.8f, 2f, 1.8f), (m, i) => Structures.BasaltSpire(m, 2.6f + i % 3 * 0.9f, 180 + i));
            world.Set("PieceRibs", 63f, -27f, 30f, new Vector3(7f, 2f, 3.4f), m => Landmarks.GiantRibs(m, Hex("6B5A55"), 5));
        }

        // 성소를 둘러싼 것들. 길이 들어오는 동북쪽은 비워 둔다
        private static void Ring(OrbWorlds world, int count, float radius, string name, Vector3 size, Action<LowPolyMesh, int> build, float shift = 0f)
        {
            const float entrance = 52f, gap = 38f;
            for (int i = 0; i < count; i++)
            {
                int index = i;
                float angle = (entrance + Mathf.Lerp(gap, 360f - gap, i / (count - 1f))) * Mathf.Deg2Rad;
                Vector2 at = Sanctum + V(shift, shift * 0.5f) + V(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                world.Set(name, at.x, at.y, 90f - angle * Mathf.Rad2Deg, size, m => build(m, index));
            }
        }

        // 길 양쪽에 짝지어 세운 것들
        private static void Avenue(OrbWorlds world, Vector2[] line, int pairs, float half, string name, Vector3 size, Action<LowPolyMesh, int> build)
        {
            var points = IslandSite.Smoothed(line, 0.5f);
            for (int i = 0; i < pairs; i++)
            {
                int k = Mathf.RoundToInt(Mathf.Lerp(0.46f, 0.94f, i / Mathf.Max(1f, pairs - 1f)) * (points.Count - 2));
                Vector2 way = (points[k + 1] - points[k]).normalized;
                for (int s = 0; s < 2; s++)
                {
                    int index = i * 2 + s;
                    Vector2 at = points[k] + V(-way.y, way.x) * (half * (s * 2f - 1f));
                    world.Set(name, at.x, at.y, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, size, m => build(m, index));
                }
            }
        }

        // 돌테를 두른 둥근 못
        private static void Pool(OrbWorlds world, Vector2 at, float radius)
        {
            GameObject rim = world.Set("PiecePool", at.x, at.y, 0f, new Vector3(radius * 2f, 1f, radius * 2f), m => m.Turned(Vector3.zero, Vector3.up, Shade(Stone, 0.9f), 32, new Vector2(radius + 0.3f, -0.3f), new Vector2(radius + 0.2f, 0.5f), new Vector2(radius - 0.3f, 0.52f), new Vector2(radius - 0.36f, 0.1f), new Vector2(0f, 0.06f)));
            var water = new LowPolyMesh();
            const int half = 7;
            float step = (radius - 0.1f) / half;
            for (int x = -half; x < half; x++)
                for (int z = -half; z < half; z++)
                {
                    if (V(x + 0.5f, z + 0.5f).magnitude > half - 0.4f) continue;
                    Vector3 A(int i, int k) => Vector3.ClampMagnitude(new Vector3(i, 0f, k) * step, radius - 0.32f);
                    water.FlowQuad(A(x, z), A(x, z + 1), A(x + 1, z + 1), A(x + 1, z), V(x, z) * 0.1f, V(x, z + 1) * 0.1f, V(x + 1, z + 1) * 0.1f, V(x + 1, z) * 0.1f);
                }

            GameObject surface = BuildKit.Part(rim.transform, "PoolWater", BuildKit.SaveMesh("Orb_River_PiecePoolWater", water.ToMesh(true)), BuildKit.Lake);
            surface.transform.localPosition = Vector3.up * 0.36f;
            BuildKit.NoShadow(surface);
        }

        private static void Sow(OrbWorlds world, string prop, float x, float z, float scale, float yaw)
        {
            GameObject plant = BuildKit.Spawn(OrbKit.Prop(prop), world.Root);
            plant.transform.localPosition = world.On(V(x, z), -0.05f);
            plant.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            plant.transform.localScale = Vector3.one * scale;
        }
    }
}
