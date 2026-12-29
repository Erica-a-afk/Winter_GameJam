using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 평야 섬에 구슬을 꽂았을 때 바깥 조각 둘에 서는 것들. 서남쪽 조각은 선돌 터에서, 서북쪽 조각은 용암판에서 길이 이어진다.
    /// 같은 조각이라도 구슬마다 다른 마을, 유적, 물길, 빙원, 대장간이 된다.
    /// </summary>
    public static class PlainPieces
    {
        private static readonly Color Stone = Structures.Stone, Sand = Structures.Sandstone;

        // 선돌 터 아래에서 서남쪽 조각 끝까지, 용암판 위에서 서북쪽 조각 끝까지
        private static readonly Vector2[] South = { V(-44f, -36f), V(-49f, -42f), V(-52f, -50f), V(-56f, -60f) };
        private static readonly Vector2[] North = { V(-50f, 38f), V(-50f, 46f), V(-42f, 50f), V(-34f, 56f), V(-34f, 64f) };

        public static void Dress(OrbWorlds world, OrbTheme theme)
        {
            Color path = theme switch { OrbTheme.Desert => Sand, OrbTheme.Ice => Hex("9FB6C6"), OrbTheme.Volcano => Hex("5F565A"), _ => Stone };
            world.Path(path, South);
            world.Path(path, North);
            switch (theme)
            {
                case OrbTheme.Plain: Village(world); break;
                case OrbTheme.Desert: Ruins(world); break;
                case OrbTheme.River: Mill(world); break;
                case OrbTheme.Ice: Camp(world); break;
                default: Smithy(world); break;
            }
        }

        // 섬에서 떨어져 나갔던 작은 마을
        private static void Village(OrbWorlds world)
        {
            world.Set("PieceHouse", -66f, -56f, 40f, new Vector3(5f, 3f, 4.4f), m => Structures.RuinedHouse(m, 3));
            world.Set("PieceWell", -47f, -58f, 0f, new Vector3(2f, 1.6f, 2f), Structures.Well);
            world.Set("PieceCart", -66f, -36f, 60f, new Vector3(1.8f, 1.4f, 2.8f), Structures.Cart);
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                world.Set("PieceFence", -63f + i * 3.6f, -62.4f + i % 2 * 0.4f, i * 9f - 9f, new Vector3(3.4f, 1.2f, 0.4f), m => Structures.Fence(m, 3.4f, index));
            }

            world.Set("PieceTrilithon", -57f, 44f, 20f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.4f, Stone, 5));
            world.Set("PieceTotem", -56f, 62f, 20f, new Vector3(1f, 3f, 1f), m => Landmarks.Totem(m, 4.4f, 6));
            world.Set("PieceHives", -28f, 52f, -20f, new Vector3(2.6f, 1.2f, 1.2f), Landmarks.Beehives);
        }

        // 길 양쪽으로 기둥이 늘어선 모래 속 유적
        private static void Ruins(OrbWorlds world)
        {
            Vector2[] road = { V(-46f, -45f), V(-54f, -42f), V(-48f, -53f), V(-57f, -50f) };
            for (int i = 0; i < road.Length; i++)
            {
                int index = i;
                bool isBroken = i % 3 != 0;
                world.Set("PiecePillar", road[i].x, road[i].y, i * 40f, new Vector3(1.5f, 3f, 1.5f), m => Structures.Pillar(m, isBroken ? 2f + index * 0.5f : 5f, 0.6f, Sand, isBroken, 90 + index));
            }

            world.Set("PieceHand", -67f, -38f, 30f, new Vector3(2.6f, 3f, 2f), m => Landmarks.BuriedHand(m, Sand), -0.3f, 1.6f);
            for (int s = -1; s <= 1; s += 2) world.Set("PieceObelisk", -50f + s * 3.4f, 48f, 0f, new Vector3(1.5f, 5f, 1.5f), m => Structures.Obelisk(m, 6f, Sand, 40 + s));
            world.Set("PieceTent", -58f, 60f, 40f, new Vector3(3f, 2f, 3.2f), m => Landmarks.Tent(m, 3f, 3.2f, true));
            world.Set("PiecePots", -28f, 52f, 0f, new Vector3(1.6f, 1f, 1.6f), m => Landmarks.Pots(m, 8));
        }

        // 물방앗간과 끊겼던 수로
        private static void Mill(OrbWorlds world)
        {
            GameObject mill = world.Set("PieceMill", -66f, -42f, 90f, new Vector3(4.4f, 3f, 3.8f), Structures.WheelHouse);
            BuildKit.Model(mill.transform, "WaterWheel", "Orb_WaterWheel", new Vector3(0f, 1.9f, -3f), 0f, Structures.WaterWheel).AddComponent<Spinner>();
            world.Set("PieceAqueduct", -67f, -54f, 12f, new Vector3(3.2f, 2f, 7.4f), m => Structures.Aqueduct(m, 7.4f, 2.4f), -0.2f);
            world.Set("PieceBoat", -46f, -61f, 30f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Structures.WoodLight), 0.05f);
            world.Set("PieceTrilithon", -57f, 44f, 10f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.4f, Stone, 22));
            world.Set("PieceFishing", -57f, 60f, 60f, new Vector3(2f, 1f, 2f), Landmarks.FishingSpot);
        }

        // 눈 속에 남은 탐험대의 자리
        private static void Camp(OrbWorlds world)
        {
            world.Set("PieceIgloo", -66f, -40f, 70f, new Vector3(3.6f, 2.2f, 3.6f), Landmarks.Igloo);
            world.Set("PieceCrates", -47f, -47f, 20f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            for (int i = 0; i < 4; i++)
            {
                int index = i;
                world.Set("PieceIce", -66f + i * 1.8f, -61f + i % 2 * 1.6f, i * 50f, new Vector3(1.5f, 2f, 1.5f), m => Structures.IcePillar(m, 2.6f + index % 3, 60 + index));
            }

            world.Set("PieceIgloo", -57f, 58f, 130f, new Vector3(3.6f, 2.2f, 3.6f), Landmarks.Igloo);
            world.Set("PieceArch", -57f, 44f, 60f, Vector3.zero, m => Structures.IceArch(m, 5f, 3.4f, 17));
        }

        // 식지 않은 대장간과 거대한 뼈
        private static void Smithy(OrbWorlds world)
        {
            world.Set("PieceForge", -66f, -40f, 80f, new Vector3(4f, 3f, 3f), Structures.Forge);
            world.Set("PieceMineCart", -46f, -46f, 30f, new Vector3(1.4f, 1.2f, 2f), Landmarks.MineCart);
            for (int i = 0; i < 4; i++)
            {
                int index = i;
                world.Set("PieceSpire", -67f + i * 2f, -60f + i % 2 * 1.8f, i * 70f, new Vector3(1.8f, 2f, 1.8f), m => Structures.BasaltSpire(m, 2.4f + index % 3 * 0.9f, 70 + index));
            }

            world.Set("PieceAltar", -56f, 60f, 0f, new Vector3(2.4f, 1.6f, 2.4f), Landmarks.FireAltar);
            for (int s = -1; s <= 1; s += 2) world.Set("PieceSpire", -50f + s * 3.6f, 48f, s * 30f, new Vector3(1.8f, 2f, 1.8f), m => Structures.BasaltSpire(m, 3.4f, 80 + s));
        }
    }
}
