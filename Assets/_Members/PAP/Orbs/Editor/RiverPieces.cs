using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 강 섬에 구슬을 꽂았을 때 바깥 조각 일곱에 생기는 장소들. 조각마다 하는 일이 정해져 있고 구슬에 따라 그 모습이 달라진다.
    /// 서남쪽은 사람이 모여 살던 곳, 서쪽 물가는 일터, 남쪽 곶은 외딴 자리, 동남쪽은 가장 큰 유적, 동쪽 끝은 폐허, 북쪽은 옛 마을, 북동쪽은 좁은 길이다.
    /// </summary>
    public static class RiverPieces
    {
        // 조각마다 장면의 한가운데. 큰 풍경(샘, 고인돌 따위)과 물가에서 떨어진 넓은 자리다
        private static readonly Vector2 Camp = V(-53f, -41f), Landing = V(-69f, 14f), Cape = V(-10f, -39f), Sanctum = V(40f, -38f), Garden = V(61f, -25f), Ruins = V(76f, -2f), Village = V(5f, 50f), Pass = V(41f, 55f);

        // 마을 우물을 둘러싼 집 세 채
        private static readonly Vector2[] Homes = { V(-4f, 3f), V(1.4f, 7f), V(4.6f, -4.6f) };

        private static readonly Color Stone = Hex("8B8F88"), Sand = Structures.Sandstone, Basalt = Hex("4C4650"), Thatch = Hex("9A8450"), Slate = Hex("5E6B72"), Snow = Hex("DCE6EC");

        public static void Dress(OrbWorlds world, OrbTheme theme)
        {
            var stage = new Stage(world);
            Color path = theme switch { OrbTheme.Desert => Sand, OrbTheme.Ice => Hex("9FB6C6"), OrbTheme.Volcano => Hex("5F565A"), _ => Stone };
            // 큰 풍경 앞에서 장면 앞까지. 큰 풍경까지 가는 길은 PieceScenes가 낸다
            world.Path(path, V(-61.6f, -35f), V(-59f, -38.6f), V(-56.4f, -39.4f));
            world.Path(path, V(-62.6f, 13f), V(-65f, 13.4f));
            world.Path(path, V(47f, -38f), V(44.6f, -37f));
            world.Path(path, V(51.6f, -34.8f), V(54f, -29f), V(57f, -26.6f));
            world.Path(path, V(68.4f, 0.4f), V(72f, -1f));
            world.Path(path, V(13f, 51f), V(8.6f, 50.4f));
            switch (theme)
            {
                case OrbTheme.Plain: Farmland(stage); break;
                case OrbTheme.Desert: Caravan(stage); break;
                case OrbTheme.River: Wetland(stage); break;
                case OrbTheme.Ice: Whalers(stage); break;
                default: Foundry(stage); break;
            }
        }

        // 풍차와 밀밭, 과수원, 외딴 망루, 거석 원과 목장, 무너진 성채, 빈 마을, 토템 고개
        private static void Farmland(Stage stage)
        {
            GameObject mill = stage.Put("Windmill", Camp.x - 7f, Camp.y - 3f, 24f, new Vector3(4.2f, 6f, 4.2f), Structures.WindmillTower, 0f, 1.3f);
            if (mill != null) BuildKit.Model(mill.transform, "Blades", "Orb_WindmillBlades", new Vector3(0f, 6f, -2.6f), 0f, Structures.WindmillBlades).AddComponent<Spinner>();
            stage.Field("Wheat", Camp + V(5f, 1.6f), 14, 9, 0.95f, 1.5f);
            Fence(stage, Camp.x + 2.5f, Camp.y - 4.6f, 0f, 1);
            stage.Put("Cottage", Camp.x + 1f, Camp.y - 9f, 180f, CottageSize, m => Cottage(m, Stone, Thatch, 11));
            for (int i = 0; i < 4; i++) stage.Plant("HayBale", Camp + V(-4f + i % 2 * 1.9f, 4.4f + i / 2 * 1.8f), 1f, i * 50f, 0.8f);

            for (int i = 0; i < 12; i++) stage.Tree(i % 3 == 1 ? "Tree_A" : "Tree_Autumn", Landing + V(-6f + i % 4 * 3.9f, -3.4f + i / 4 * 3.7f), 0.8f, i * 70f);
            stage.Put("Hives", -53f, 15f, 10f, new Vector3(2.6f, 1.2f, 1.2f), Landmarks.Beehives);
            stage.Put("Cottage", -52f, 9f, 90f, CottageSize, m => Cottage(m, Stone, Thatch, 12));
            stage.Put("Cart", -56f, 3f, 60f, new Vector3(1.8f, 1.4f, 2.8f), Structures.Cart);

            stage.Put("Tower", Cape.x, Cape.y, 0f, new Vector3(3.7f, 6f, 3.7f), m => Landmarks.Watchtower(m, 8.4f, Stone, 33));
            stage.Put("Campfire", Cape.x + 1f, Cape.y + 4.6f, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire);

            stage.Ring("Stone", Sanctum, 7.6f, 13, 10f, new Vector3(1.2f, 3f, 1f), (m, i) => Structures.Menhir(m, 3f + i % 3 * 0.7f, 120 + i), 1.2f);
            stage.Put("Trilithon", Sanctum.x - 1f, Sanctum.y, 96f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.8f, Stone, 31), 0f, 1.25f);
            stage.Ring("Fold", Garden, 6f, 11, 215f, new Vector3(3.2f, 1.2f, 0.4f), (m, i) => Structures.Fence(m, 3.2f, 60 + i));
            for (int i = 0; i < 5; i++) stage.Plant("HayBale", Garden + V(Mathf.Cos(i * 1.3f), Mathf.Sin(i * 1.3f)) * (1f + i * 0.6f), 1f, i * 40f, 0.8f);

            stage.Put("Keep", Ruins.x + 4f, Ruins.y, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 6f, Stone, 27), 0f, 1.2f);
            for (int i = 0; i < 4; i++) Wall(stage, Ruins + new[] { V(-2f, 4.2f), V(-2f, -3.6f), V(10f, 2.6f), V(-20f, -3f) }[i], new[] { 4f, -6f, 80f, 70f }[i], Stone, 90 + i);

            for (int i = 0; i < 3; i++)
            {
                int seed = 14 + i * 5;
                Vector2 at = Village + Homes[i];
                stage.Put("RuinedHouse", at.x, at.y, Face(at, Village), new Vector3(5f, 3f, 4.4f), m => Structures.RuinedHouse(m, seed));
            }

            stage.Put("Well", Village.x, Village.y, 0f, new Vector3(2f, 1.6f, 2f), Structures.Well, 0f, 1f, 9f);

            stage.Avenue("Totem", V(39f, 51f), V(41f, 60f), 3, 2.8f, new Vector3(1f, 3f, 1f), (m, i) => Landmarks.Totem(m, 3.8f + i % 2, 40 + i));
            stage.Put("Scarecrow", 38f, 34f, 10f, new Vector3(0.5f, 1.8f, 0.5f), Landmarks.Scarecrow);
        }

        // 대상의 천막촌, 도공의 마당, 묻힌 손, 신전 기둥과 석상, 말라붙은 못, 오벨리스크 길, 광산 마당, 거대한 뼈
        private static void Caravan(Stage stage)
        {
            stage.Ring("Tent", Camp, 6.2f, 6, 150f, new Vector3(3f, 2f, 3.2f), (m, i) => Landmarks.Tent(m, 3f, 3.2f, i % 2 == 0), 1.2f);
            stage.Put("Campfire", Camp.x, Camp.y, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire, 0f, 1.3f);
            stage.Put("Cart", Camp.x + 10f, Camp.y + 2f, 40f, new Vector3(1.8f, 1.4f, 2.8f), Structures.Cart);
            stage.Put("Crates", Camp.x + 9f, Camp.y - 3f, 20f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            stage.Put("Pots", Camp.x - 3f, Camp.y - 1f, 0f, new Vector3(1.6f, 1f, 1.6f), m => Landmarks.Pots(m, 18));

            stage.Put("Kiln", Landing.x, Landing.y + 1f, 100f, new Vector3(3.4f, 2.6f, 3.4f), m => Kiln(m, 1));
            stage.Put("Kiln", Landing.x - 5f, Landing.y - 1f, 60f, new Vector3(3.4f, 2.6f, 3.4f), m => Kiln(m, 2), 0f, 0.85f);
            stage.Put("Adobe", -52f, 11f, 90f, AdobeSize, m => Adobe(m, 3));
            for (int i = 0; i < 6; i++)
            {
                int seed = 20 + i;
                stage.Put("Pots", Landing.x - 6f + i * 2.6f, Landing.y - 4.6f - i % 2 * 1.4f, i * 60f, new Vector3(1.6f, 1f, 1.6f), m => Landmarks.Pots(m, seed));
            }

            stage.Put("Hand", Cape.x, Cape.y, 10f, new Vector3(2.8f, 3.4f, 2.2f), m => Landmarks.BuriedHand(m, Sand), -0.3f, 1.8f);

            stage.Avenue("Column", Sanctum + V(4.6f, 0f), Sanctum + V(-6.4f, -0.6f), 4, 3.6f, new Vector3(1.5f, 3f, 1.5f), (m, i) => Structures.Pillar(m, i % 3 == 1 ? 2.4f : 5.2f, 0.66f, Sand, i % 3 == 1, 70 + i), 1.15f);
            stage.Put("Colossus", Sanctum.x - 9f, Sanctum.y - 1f, 270f, new Vector3(7f, 4f, 3f), Structures.Colossus, -0.4f);
            stage.Pond(Garden + V(0f, 0.6f), 3.6f, Sand, null);
            stage.Ring("Stump", Garden + V(0f, 0.6f), 5.8f, 9, 215f, new Vector3(1.4f, 1.6f, 1.4f), (m, i) => Structures.Pillar(m, 1.2f + i % 4 * 0.7f, 0.5f, Sand, true, 90 + i));

            stage.Avenue("Obelisk", V(71f, -1f), V(84f, -2f), 3, 2.9f, new Vector3(1.5f, 5f, 1.5f), (m, i) => Structures.Obelisk(m, 5f, Sand, 60 + i));

            stage.Put("Hoist", Village.x - 1f, Village.y + 1f, 20f, new Vector3(3.2f, 3f, 3.2f), Hoist);
            for (int i = 0; i < 3; i++) stage.Put("MineCart", Village.x + 2f + i * 2.4f, Village.y + 5f, 70f + i * 14f, new Vector3(1.4f, 1.2f, 2f), Landmarks.MineCart);
            stage.Put("Adobe", Village.x + 3f, Village.y - 4.4f, 200f, AdobeSize, m => Adobe(m, 5));
            stage.Put("Crates", Village.x - 4f, Village.y - 2f, 30f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);

            stage.Put("Ribs", Pass.x, Pass.y, 70f, new Vector3(7f, 2f, 3.6f), m => Landmarks.GiantRibs(m, Hex("D8C7A6"), 6), 0f, 1.3f);
            for (int i = 0; i < 5; i++) stage.Plant("Bones", V(37f + i % 3 * 2.4f, 36f + i * 1.2f), 1.1f, i * 70f, 0.5f);
        }

        // 갈대 늪과 물 위의 오두막, 뗏목 나루, 등불 곶, 물방앗간과 수련 못, 끊긴 수로, 물의 신전, 이끼 낀 돌문 길
        private static void Wetland(Stage stage)
        {
            Marsh(stage, Camp + V(3f, 1f), 4.4f, 1);
            Marsh(stage, Camp + V(-6f, -5f), 3.2f, 2);
            Marsh(stage, Camp + V(8f, 9f), 2.6f, 3);
            stage.Put("StiltHut", Camp.x - 3.6f, Camp.y + 5f, 20f, StiltSize, m => StiltHut(m, 1));
            stage.Put("StiltHut", Camp.x + 2f, Camp.y - 7.6f, 170f, StiltSize, m => StiltHut(m, 2));

            for (int i = 0; i < 3; i++)
            {
                int seed = i;
                stage.Put("Raft", Landing.x - 8f + i * 4.4f, Landing.y - 5f + i % 2 * 0.8f, -12f + i * 16f, new Vector3(2.4f, 0.8f, 3.8f), m => Raft(m, seed), 0.05f);
            }

            stage.Put("StiltHut", Landing.x + 1f, Landing.y + 2.4f, 0f, StiltSize, m => StiltHut(m, 3));
            stage.Put("NetRack", Landing.x - 5f, Landing.y + 2f, 24f, new Vector3(3.4f, 2f, 1.2f), NetRack);
            stage.Put("Cottage", -52f, 10f, 90f, CottageSize, m => Cottage(m, Stone, Slate, 21));
            stage.Put("Crates", -55f, 3f, 20f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);

            stage.Put("Trilithon", Cape.x, Cape.y, 0f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.6f, Stone, 36));
            stage.Ring("Lantern", Cape, 4f, 6, 90f, new Vector3(0.8f, 1.8f, 0.8f), (m, _) => Structures.Lantern(m, Stone), 1.2f);

            stage.Pond(Sanctum + V(-3f, 1f), 4.2f, Stone, BuildKit.Lake);
            GameObject mill = stage.Put("Mill", Sanctum.x - 3.4f, Sanctum.y - 6f, 180f, new Vector3(4.4f, 3f, 3.8f), Structures.WheelHouse, 0f, 1.25f);
            if (mill != null) BuildKit.Model(mill.transform, "WaterWheel", "Orb_WaterWheel", new Vector3(0f, 1.9f, -3f), 0f, Structures.WaterWheel).AddComponent<Spinner>();
            stage.Put("Cottage", Sanctum.x + 5f, Sanctum.y - 6f, 200f, CottageSize, m => Cottage(m, Stone, Slate, 22));
            stage.Put("Crates", Sanctum.x + 3.6f, Sanctum.y + 5f, -20f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Marsh(stage, Garden, 4f, 4);
            stage.Ring("Lantern", Garden, 6.4f, 5, 215f, new Vector3(0.8f, 1.8f, 0.8f), (m, _) => Structures.Lantern(m, Stone));

            stage.Put("Aqueduct", Ruins.x - 1f, Ruins.y, 88f, new Vector3(3.2f, 2f, 7.4f), m => Structures.Aqueduct(m, 7.4f, 2.4f), -0.2f);
            stage.Put("Fallen", Ruins.x + 3f, Ruins.y - 4.4f, 70f, new Vector3(1f, 1f, 4.6f), m => Structures.FallenPillar(m, Stone, 78));

            stage.Pond(Village, 3f, Stone, BuildKit.Lake);
            stage.Ring("Pillar", Village, 5.2f, 10, 10f, new Vector3(1.4f, 3f, 1.4f), (m, i) => Structures.Pillar(m, i % 4 == 2 ? 2f : 4.8f, 0.54f, Shade(Stone, 1.12f), i % 4 == 2, 140 + i));

            stage.Put("Trilithon", Pass.x, Pass.y + 2f, 10f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.8f, Stone, 34));
            stage.Avenue("Lantern", V(39f, 51f), V(41f, 60f), 3, 2.6f, new Vector3(0.8f, 1.8f, 0.8f), (m, _) => Structures.Lantern(m, Stone));
        }

        // 고래잡이 마을, 얼음 낚시터, 얼음 송곳 곶, 갇힌 난파선, 사냥꾼의 천막, 얼음 동굴, 눈에 묻힌 마을, 얼음 기둥 길
        private static void Whalers(Stage stage)
        {
            stage.Put("Ribs", Camp.x + 6f, Camp.y + 2.6f, 14f, new Vector3(7f, 2f, 3.6f), m => Landmarks.GiantRibs(m, Hex("D9DEDC"), 7), 0f, 1.5f);
            for (int i = 0; i < 4; i++)
            {
                Vector2 at = Camp + new[] { V(-5f, 5f), V(-8f, -2f), V(-3.4f, -7f), V(4f, -7.4f) }[i];
                stage.Put("Igloo", at.x, at.y, Face(at, Camp + V(-2f, -1f)), new Vector3(3.6f, 2.2f, 3.6f), Landmarks.Igloo, 0f, 1.15f);
            }

            stage.Put("Campfire", Camp.x - 2f, Camp.y - 1.4f, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire, 0f, 1.2f);

            stage.Pond(Landing + V(-1f, 0f), 4.6f, Snow, BuildKit.IceMaterial);
            for (int i = 0; i < 3; i++)
            {
                Vector2 at = Landing + V(-1f, 0f) + V(Mathf.Cos(0.6f + i * 2.1f), Mathf.Sin(0.6f + i * 2.1f)) * 6.6f;
                stage.Put("Fishing", at.x, at.y, Face(at, Landing), new Vector3(2f, 1f, 2f), Landmarks.FishingSpot);
            }

            stage.Put("Igloo", -53f, 12f, 90f, new Vector3(3.6f, 2.2f, 3.6f), Landmarks.Igloo, 0f, 1.15f);

            stage.Ring("Icicle", Cape, 3.8f, 7, 90f, new Vector3(1.5f, 2f, 1.5f), (m, i) => Structures.IcePillar(m, 3f + i % 3 * 1.2f, 150 + i));

            stage.Put("Ship", Sanctum.x - 1f, Sanctum.y - 0.6f, 28f, new Vector3(10.6f, 3f, 4f), Structures.Shipwreck, -0.3f, 1.35f);
            stage.Ring("Icicle", Sanctum + V(-1f, 0f), 9.4f, 11, 10f, new Vector3(1.5f, 2f, 1.5f), (m, i) => Structures.IcePillar(m, 2.4f + i % 4 * 0.8f, 160 + i));
            for (int i = 0; i < 3; i++)
            {
                int seed = i;
                Vector2 at = Garden + new[] { V(-3f, 3.4f), V(3.6f, 2.6f), V(2f, -4f) }[i];
                stage.Put("Tent", at.x, at.y, Face(at, Garden), new Vector3(3f, 2f, 3.2f), m => Landmarks.Tent(m, 3f, 3.2f, seed == 1), 0f, 1.2f);
            }

            stage.Put("Campfire", Garden.x, Garden.y, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire, 0f, 1.2f);
            stage.Put("NetRack", Garden.x - 4f, Garden.y - 3f, 60f, new Vector3(3.4f, 2f, 1.2f), NetRack);

            stage.Put("Cave", Ruins.x + 2f, Ruins.y + 1.6f, 18f, new Vector3(7.6f, 4f, 4f), IceCave);
            stage.Ring("Icicle", Ruins + V(2f, 0f), 5.8f, 7, 250f, new Vector3(1.5f, 2f, 1.5f), (m, i) => Structures.IcePillar(m, 2f + i % 3 * 0.9f, 180 + i));

            for (int i = 0; i < 3; i++)
            {
                int seed = 31 + i;
                Vector2 at = Village + Homes[i];
                stage.Put("Cottage", at.x, at.y, Face(at, Village), CottageSize, m => Cottage(m, Stone, Snow, seed));
            }

            stage.Put("Well", Village.x, Village.y, 0f, new Vector3(2f, 1.6f, 2f), Structures.Well, 0f, 1f, 9f);

            stage.Avenue("Icicle", V(39f, 51f), V(41f, 60f), 3, 2.9f, new Vector3(1.5f, 2f, 1.5f), (m, i) => Structures.IcePillar(m, 3.4f + i % 2 * 0.8f, 190 + i));
        }

        // 제련소, 광석 야적장, 불의 제단, 용암이 고인 성소, 흑요석 밭, 그을린 뼈, 재에 묻힌 마을, 현무암 길
        private static void Foundry(Stage stage)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector2 at = Camp + new[] { V(-4f, -6f), V(4f, -6.6f), V(8f, 0.6f) }[i];
                stage.Put("Forge", at.x, at.y, Face(at, Camp + V(0f, 1f)), new Vector3(4.8f, 3f, 3.4f), Structures.Forge, 0f, 1.15f);
            }

            for (int i = 0; i < 3; i++) stage.Put("MineCart", Camp.x - 1f + i * 2.6f, Camp.y + 4.4f, 80f + i * 9f, new Vector3(1.4f, 1.2f, 2f), Landmarks.MineCart);
            stage.Put("Crates", Camp.x - 6f, Camp.y + 1f, 60f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);

            stage.Put("Hoist", Landing.x, Landing.y, 30f, new Vector3(3.2f, 3f, 3.2f), Hoist);
            for (int i = 0; i < 4; i++)
            {
                int seed = i;
                Vector2 at = Landing + new[] { V(-6f, 2f), V(-6.6f, -3.6f), V(4f, 4f), V(0f, -5f) }[i];
                stage.Put("OreHeap", at.x, at.y, i * 80f, new Vector3(2.8f, 1.4f, 2.8f), m => OreHeap(m, seed));
            }

            stage.Put("MineCart", Landing.x + 4f, Landing.y - 2.4f, 40f, new Vector3(1.4f, 1.2f, 2f), Landmarks.MineCart);
            stage.Put("Forge", -52f, 10f, 90f, new Vector3(4.8f, 3f, 3.4f), Structures.Forge);

            stage.Put("Altar", Cape.x, Cape.y, 0f, new Vector3(2.4f, 1.6f, 2.4f), Landmarks.FireAltar, 0f, 1.3f);
            stage.Ring("Spire", Cape, 4.8f, 6, 90f, new Vector3(1.8f, 2f, 1.8f), (m, i) => Structures.BasaltSpire(m, 2.6f + i % 3 * 0.9f, 180 + i));

            stage.Pond(Sanctum, 3.6f, Basalt, BuildKit.BowlLava);
            stage.Ring("Spire", Sanctum, 7.4f, 13, 10f, new Vector3(1.8f, 2f, 1.8f), (m, i) => Structures.BasaltSpire(m, 3f + i % 4 * 0.9f, 200 + i), 1.2f);
            for (int i = 0; i < 9; i++) stage.Plant("Obsidian", Garden + V(Mathf.Cos(i * 2.4f), Mathf.Sin(i * 2.4f)) * (1.4f + i * 0.55f), 1.5f + i % 3 * 0.3f, i * 47f, 0.7f);
            stage.Ring("Spire", Garden, 7f, 7, 215f, new Vector3(1.8f, 2f, 1.8f), (m, i) => Structures.BasaltSpire(m, 2f + i % 3 * 0.7f, 230 + i));

            stage.Put("Ribs", Ruins.x + 1f, Ruins.y, 10f, new Vector3(7f, 2f, 3.6f), m => Landmarks.GiantRibs(m, Hex("6B5A55"), 6), 0f, 1.5f);

            for (int i = 0; i < 3; i++)
            {
                int seed = 41 + i * 5;
                Vector2 at = Village + Homes[i];
                stage.Put("RuinedHouse", at.x, at.y, Face(at, Village), new Vector3(5.2f, 3f, 4.4f), m => Burnt(m, seed));
            }

            for (int i = 0; i < 4; i++) stage.Plant("CharredLog", Village + V(-1.6f + i * 1.3f, -1.4f + i % 2 * 2.4f), 1f, i * 62f, 0.8f);
            stage.Avenue("Spire", V(39f, 51f), V(41f, 60f), 3, 3f, new Vector3(1.8f, 2f, 1.8f), (m, i) => Structures.BasaltSpire(m, 3f + i % 2, 170 + i));
        }

        // ---------------------------------------------------------------- 여러 장면에서 쓰는 것

        // 앞면(-z)이 to를 보게 돌린다
        private static float Face(Vector2 at, Vector2 to) => Mathf.Atan2(at.x - to.x, at.y - to.y) * Mathf.Rad2Deg;

        private static void Fence(Stage stage, float x, float z, float yaw, int seed) => stage.Put("Fence", x, z, yaw, new Vector3(3.4f, 1.2f, 0.4f), m => Structures.Fence(m, 3.4f, 40 + seed), 0f, 1f, 1.5f);

        private static void Wall(Stage stage, Vector2 at, float yaw, Color stone, int seed) =>
            stage.Put("FortWall", at.x, at.y, yaw, new Vector3(4.2f, 2.4f, 1.1f), m => Structures.Masonry(m, Vector3.zero, 4.2f, 3.4f, 1f, stone, seed, 0.4f));

        // 갈대가 두른 얕은 못에 수련이 뜬다
        private static void Marsh(Stage stage, Vector2 at, float radius, int seed)
        {
            if (stage.Pond(at, radius, Hex("5A5A45"), BuildKit.Lake) is not { } pond) return;
            var random = new System.Random(seed * 31);
            for (int i = 0; i < radius * 9f; i++)
            {
                float angle = i * 2.399f;
                stage.Sow("Reed", pond.At + V(Mathf.Cos(angle), Mathf.Sin(angle)) * (radius + Range(random, 0.35f, 1.3f)), Range(random, 0.9f, 1.35f), i * 47f);
            }

            for (int i = 0; i < radius * 2f; i++)
            {
                float angle = i * 2.399f + seed;
                GameObject lily = stage.Sow("LilyPad", pond.At + V(Mathf.Cos(angle), Mathf.Sin(angle)) * Range(random, 0.3f, radius * 0.75f), Range(random, 0.8f, 1.2f), i * 80f);
                Vector3 place = lily.transform.localPosition;
                lily.transform.localPosition = new Vector3(place.x, pond.Level + 0.02f, place.z);
            }
        }

        // ---------------------------------------------------------------- 새로 만든 모델. 앞면은 -z다

        private static readonly Vector3 CottageSize = new Vector3(5f, 3f, 4.2f), AdobeSize = new Vector3(5f, 3f, 4.2f), StiltSize = new Vector3(3.6f, 3f, 3.6f);

        // 돌벽에 맞배지붕을 얹은 집
        private static void Cottage(LowPolyMesh m, Color wall, Color roof, int seed)
        {
            const float half = 1.8f, tall = 2.2f;
            Structures.Masonry(m, new Vector3(0f, 0f, half), 4.6f, tall, 0.45f, wall, seed, 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                Structures.Masonry(m, new Vector3(s * 1.45f, 0f, -half), 1.7f, tall, 0.45f, wall, seed + 2 + s, 0.02f);
                Structures.Masonry(m, new Vector3(s * 2.1f, 0f, 0f), 3.3f, tall, 0.45f, wall, seed + 6 + s, 0.02f, 90f);
                for (int r = 0; r < 4; r++) m.Slab(new Vector3(s * 2.1f, tall + 0.16f + r * 0.33f, 0f), new Vector3(0.42f, 0.33f, 3.5f - r * 0.92f), 0f, Shade(wall, 0.92f + r % 2 * 0.1f), seed + r, 0.05f, 0.03f);
                for (int i = 0; i < 8; i++)
                    for (int r = 0; r < 5; r++)
                        m.Slab(new Vector3(-2.6f + i * 0.74f, 3.86f - r * 0.41f, s * (0.24f + r * 0.52f)), new Vector3(0.76f, 0.16f, 0.74f), 0f, Shade(roof, 0.82f + (i * 3 + r * 2 + seed) % 5 * 0.07f), i + r * 9, 0.04f, 0.04f, Quaternion.Euler(s * 38f, 0f, 0f));
            }

            m.Slab(new Vector3(0f, 1f, -half + 0.08f), new Vector3(1.1f, 2f, 0.12f), 0f, Shade(Structures.Wood, 0.6f), seed + 20, 0.02f, 0f);
            m.Timber(new Vector3(-0.75f, 2.1f, -half - 0.1f), new Vector3(0.75f, 2.1f, -half - 0.1f), 0.24f, 0.24f, Structures.WoodLight, seed);
            m.Timber(new Vector3(-2.9f, 4.06f, 0f), new Vector3(2.9f, 4.06f, 0f), 0.24f, 0.2f, Shade(roof, 0.75f), seed + 1);
            Structures.Masonry(m, new Vector3(1.4f, 2.6f, 0.9f), 0.8f, 2.1f, 0.8f, Shade(wall, 0.85f), seed + 9, 0f);
        }

        // 지붕이 평평한 흙집. 들보 끝이 벽 밖으로 나온다
        private static void Adobe(LowPolyMesh m, int seed)
        {
            Color clay = Shade(Sand, 0.95f + seed % 3 * 0.05f);
            m.Slab(new Vector3(0f, 1.3f, 0.2f), new Vector3(4.6f, 3f, 3.4f), 0f, clay, seed, 0.18f, 0.06f);
            m.Slab(new Vector3(0f, 2.86f, 0.2f), new Vector3(3.9f, 0.14f, 2.7f), 0f, Shade(clay, 0.75f), seed + 1, 0.03f, 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Slab(new Vector3(0f, 2.98f, 0.2f + s * 1.56f), new Vector3(4.66f, 0.5f, 0.32f), 0f, Shade(clay, 1.06f), seed + 3 + s, 0.1f, 0.05f);
                m.Slab(new Vector3(s * 2.16f, 2.98f, 0.2f), new Vector3(0.32f, 0.5f, 3f), 0f, Shade(clay, 1.06f), seed + 7 + s, 0.1f, 0.05f);
            }

            for (int i = 0; i < 5; i++) m.Tube(new Vector3(-1.8f + i * 0.9f, 2.45f, -1.2f), new Vector3(-1.8f + i * 0.9f, 2.42f, -2f), 0.1f, 0.09f, 7, Structures.Wood, Structures.WoodLight);
            m.Slab(new Vector3(-0.7f, 0.95f, -1.5f), new Vector3(1.1f, 2f, 0.12f), 0f, Hex("2A1D15"), seed + 11, 0.03f, 0f);
            m.Slab(new Vector3(1.2f, 1.5f, -1.5f), new Vector3(0.6f, 0.6f, 0.12f), 0f, Hex("2A1D15"), seed + 12, 0.03f, 0f);
        }

        // 기둥 위에 올린 갈대 지붕 오두막
        private static void StiltHut(LowPolyMesh m, int seed)
        {
            const float floor = 1f, top = 2.7f;
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2) m.Timber(new Vector3(x * 1.45f, -0.6f, z * 1.45f), new Vector3(x * 1.4f, top, z * 1.4f), 0.2f, 0.2f, Structures.Wood, seed + x + z * 3);
            for (int i = 0; i < 10; i++) m.Slab(new Vector3(-1.62f + i * 0.36f, floor, -0.1f), new Vector3(0.34f, 0.1f, 3.7f), 0f, Shade(Structures.WoodLight, 0.8f + (i * 3 + seed) % 4 * 0.08f), i, 0.02f, 0.02f);
            for (int i = 0; i < 9; i++)
            {
                float x = -1.32f + i * 0.33f;
                Color plank = Shade(Structures.Wood, 0.85f + (i * 5 + seed) % 4 * 0.09f);
                m.Slab(new Vector3(x, (floor + top) * 0.5f, 1.4f), new Vector3(0.31f, top - floor, 0.1f), 0f, plank, i, 0.02f, 0.02f);
                m.Slab(new Vector3(-1.4f, (floor + top) * 0.5f, x), new Vector3(0.1f, top - floor, 0.31f), 0f, plank, i + 10, 0.02f, 0.02f);
                m.Slab(new Vector3(1.4f, (floor + top) * 0.5f, x), new Vector3(0.1f, top - floor, 0.31f), 0f, plank, i + 20, 0.02f, 0.02f);
            }

            for (int side = 0; side < 4; side++)
                for (int r = 0; r < 5; r++)
                {
                    // 네 면이 꼭대기로 모이는 지붕
                    int count = 1 + r;
                    float reach = 0.28f + r * 0.42f;
                    for (int i = 0; i < count; i++)
                        m.Slab(Quaternion.Euler(0f, side * 90f, 0f) * new Vector3((i - (count - 1) * 0.5f) * (reach * 2f / count), top + 1.62f - r * 0.4f, reach), new Vector3(reach * 2f / count + 0.16f, 0.16f, 0.66f), 0f, Shade(Thatch, 0.78f + (i * 3 + r * 2 + side + seed) % 5 * 0.07f), i + r * 7 + side * 40, 0.04f, 0.05f, Quaternion.Euler(0f, side * 90f, 0f) * Quaternion.Euler(43f, 0f, 0f));
                }

            for (int i = 0; i < 3; i++) m.Slab(new Vector3(0f, floor - 0.25f - i * 0.32f, -2f - i * 0.26f), new Vector3(1f, 0.1f, 0.3f), 0f, Structures.WoodLight, 60 + i, 0.02f, 0.02f);
        }

        // 물가에 끌어 올린 통나무 뗏목
        private static void Raft(LowPolyMesh m, int seed)
        {
            for (int i = 0; i < 7; i++) m.Tube(new Vector3(-1f + i * 0.33f, 0.18f, -1.8f - (i * 5 + seed) % 3 * 0.12f), new Vector3(-1f + i * 0.33f, 0.18f, 1.8f + (i * 3 + seed) % 4 * 0.1f), 0.17f, 0.15f, 8, Shade(Structures.Wood, 0.85f + (i + seed) % 3 * 0.1f), Structures.WoodLight);
            for (int s = -1; s <= 1; s += 2) m.Timber(new Vector3(-1.25f, 0.4f, s * 1.2f), new Vector3(1.25f, 0.4f, s * 1.2f), 0.16f, 0.14f, Structures.WoodLight, seed + s);
            if (seed % 2 == 0) m.Tube(new Vector3(0.6f, 0.46f, -1.7f), new Vector3(0.2f, 0.52f, 2.3f), 0.05f, 0.045f, 6, Structures.WoodLight, Structures.Wood);
            else Structures.Crates(m);
        }

        // 그물이나 고기를 말리는 틀
        private static void NetRack(LowPolyMesh m)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                m.Timber(new Vector3(s * 1.5f, -0.2f, -0.5f), new Vector3(s * 1.5f, 2.1f, 0.05f), 0.12f, 0.12f, Structures.Wood, 3 + s);
                m.Timber(new Vector3(s * 1.5f, -0.2f, 0.5f), new Vector3(s * 1.5f, 2.1f, -0.05f), 0.12f, 0.12f, Structures.Wood, 7 + s);
            }

            m.Timber(new Vector3(-1.8f, 2f, 0f), new Vector3(1.8f, 2f, 0f), 0.11f, 0.11f, Structures.WoodLight, 12);
            for (int i = 0; i < 8; i++) m.Slab(new Vector3(-1.22f + i * 0.35f, 1.5f - i % 3 * 0.06f, 0f), new Vector3(0.22f, 0.9f, 0.06f), i * 13f % 20f - 10f, Shade(Hex("A5806A"), 0.85f + i % 3 * 0.12f), i, 0.03f, 0.03f);
        }

        // 그릇을 굽던 둥근 가마
        private static void Kiln(LowPolyMesh m, int seed)
        {
            Color clay = Hex("B0714A");
            m.Turned(Vector3.zero, Vector3.up, clay, 22, new Vector2(1.8f, -0.4f), new Vector2(1.75f, 0.7f), new Vector2(1.5f, 1.6f), new Vector2(1f, 2.3f), new Vector2(0.5f, 2.6f), new Vector2(0.46f, 3.1f), new Vector2(0.3f, 3.1f), new Vector2(0.28f, 2.7f), new Vector2(0f, 2.7f));
            for (int i = 0; i < 14; i++)
            {
                float angle = (i * 360f / 14f + 12f) * Mathf.Deg2Rad;
                if (Mathf.Sin(angle) < -0.85f) continue;
                m.Slab(new Vector3(Mathf.Cos(angle) * 1.86f, 0.2f, Mathf.Sin(angle) * 1.86f), new Vector3(0.7f, 0.6f, 0.4f), 90f - angle * Mathf.Rad2Deg, Shade(Sand, 0.8f + i % 4 * 0.07f), i + seed * 20, 0.07f, 0.06f);
            }

            m.Slab(new Vector3(0f, 0.55f, -1.72f), new Vector3(0.95f, 1.1f, 0.3f), 0f, Hex("1E1512"), seed, 0.1f, 0f);
            for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 0.65f, 0.55f, -1.8f), new Vector3(0.3f, 1.3f, 0.4f), 0f, Shade(Sand, 0.9f), seed + 4 + s, 0.05f, 0.03f);
            m.Slab(new Vector3(0f, 1.3f, -1.76f), new Vector3(1.7f, 0.32f, 0.44f), 0f, Sand, seed + 8, 0.05f, 0.03f);
        }

        // 갱도에서 짐을 끌어 올리던 나무 틀
        private static void Hoist(LowPolyMesh m)
        {
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    m.Timber(new Vector3(x * 1.5f, -0.3f, z * 1.5f), new Vector3(x * 0.45f, 4.6f, z * 0.45f), 0.24f, 0.24f, Structures.Wood, 5 + x + z * 3);
                    m.Timber(new Vector3(x * 1.25f, 1.1f, z * 1.25f), new Vector3((x == z ? -x : x) * 1.25f, 1.1f, (x == z ? z : -z) * 1.25f), 0.16f, 0.16f, Structures.WoodLight, 20 + x + z * 3);
                }

            m.Slab(new Vector3(0f, 4.66f, 0f), new Vector3(1.4f, 0.16f, 1.4f), 0f, Structures.WoodLight, 30, 0.03f, 0.02f);
            m.Tube(new Vector3(-0.12f, 5.1f, 0f), new Vector3(0.12f, 5.1f, 0f), 0.5f, 0.5f, 16, Structures.Iron, Structures.Iron);
            m.Tube(new Vector3(0f, 5f, 0.45f), new Vector3(0f, 0.9f, 0.1f), 0.035f, 0.035f, 5, Hex("8C7A5A"), Hex("8C7A5A"));
            m.Tube(new Vector3(0f, 0.2f, 0.1f), new Vector3(0f, 0.95f, 0.1f), 0.34f, 0.42f, 12, Structures.Wood, Structures.WoodLight);
            for (int i = 0; i < 12; i++) m.Slab(Quaternion.Euler(0f, i * 30f, 0f) * new Vector3(0f, 0.1f, 1f), new Vector3(0.55f, 0.36f, 0.34f), i * 30f, Shade(Structures.StoneDark, 0.85f + i % 3 * 0.1f), i, 0.06f, 0.04f);
        }

        // 쌓아 둔 광석. 틈에 불씨가 남아 있다
        private static void OreHeap(LowPolyMesh m, int seed)
        {
            var random = new System.Random(seed + 5);
            for (int i = 0; i < 22; i++)
            {
                float reach = i / 22f * 1.4f, angle = i * 2.399f;
                float size = Range(random, 0.32f, 0.55f);
                m.Rock(new Vector3(Mathf.Cos(angle) * reach, (1f - reach / 1.5f) * 1.1f, Mathf.Sin(angle) * reach), new Vector3(size, size * 0.8f, size), i % 6 == 2 ? Hex("8C3B22") : Color.Lerp(Hex("2E292C"), Hex("5F565A"), Range(random, 0f, 1f)), i + seed * 30, 10, i * 40f, 1);
            }
        }

        // 불에 탄 집
        private static void Burnt(LowPolyMesh m, int seed)
        {
            Structures.Masonry(m, new Vector3(0f, 0f, 2f), 5.2f, 2.9f, 0.5f, Basalt, seed, 0.18f);
            Structures.Masonry(m, new Vector3(-2.4f, 0f, 0f), 4f, 2.5f, 0.5f, Basalt, seed + 1, 0.3f, 90f);
            Structures.Masonry(m, new Vector3(2.4f, 0f, 0.4f), 3.2f, 1.6f, 0.5f, Basalt, seed + 2, 0.4f, 90f);
            Structures.Masonry(m, new Vector3(-1.6f, 0f, -2f), 1.9f, 1.3f, 0.5f, Basalt, seed + 3, 0.4f);
            for (int i = 0; i < 6; i++) m.Tube(new Vector3(-1.9f + i * 0.75f, 2.7f - i * 0.1f, 1.9f), new Vector3(-1.7f + i * 0.72f, i % 3 == 2 ? 0.1f : 1.9f - i * 0.2f, i % 3 == 2 ? -0.8f : -1.2f + i * 0.3f), 0.12f, 0.09f, 6, Hex("1D1816"), Hex("3A2F2B"));
        }

        // 푸른 얼음 언덕에 뚫린 동굴
        private static void IceCave(LowPolyMesh m)
        {
            Color ice = Hex("9FC4DB"), white = Hex("E2EDF3");
            for (int i = 0; i < 26; i++)
            {
                float angle = Mathf.Lerp(-8f, 188f, i % 13 / 12f) * Mathf.Deg2Rad, layer = i / 13 * 1.5f;
                float reach = 2.7f + layer * 0.5f;
                m.Rock(new Vector3(Mathf.Cos(angle) * reach, Mathf.Max(0f, Mathf.Sin(angle)) * (2.6f + layer * 0.35f), layer + i % 2 * 0.3f - 0.4f), new Vector3(1.05f, 0.95f, 1.35f), Color.Lerp(ice, white, i * 7 % 10 * 0.1f), 60 + i, 14, i * 53f, 2);
            }

            m.Slab(new Vector3(0f, 1.2f, 1.2f), new Vector3(4.6f, 3.2f, 0.4f), 0f, Hex("16303F"), 3, 0.3f, 0.05f);
            for (int i = 0; i < 7; i++) m.Tube(new Vector3(-1.5f + i * 0.5f, 2.3f - Mathf.Abs(i - 3) * 0.16f, -0.4f), new Vector3(-1.5f + i * 0.5f, 1.6f - i % 3 * 0.24f - Mathf.Abs(i - 3) * 0.1f, -0.42f), 0.12f, 0.01f, 6, white, ice);
        }

        /// <summary>한 구슬의 조각들 위에 장면을 짜는 자리. 바라는 곳에서 가장 가까운 빈자리에 놓고, 먼저 세운 큰 것과 큰 풍경으로 가는 길을 비킨다.</summary>
        private class Stage
        {
            // PieceScenes가 섬에서 큰 풍경까지 내는 길. 그 위에는 세우지 않는다
            private static readonly Vector2[][] Lanes =
            {
                new[] { V(-56.5f, -24.5f), V(-65.5f, -33.5f) },
                new[] { V(-56f, 0.5f), V(-60.5f, 9.5f) },
                new[] { V(-6f, -36.5f), V(-10.5f, -48.5f) },
                new[] { V(44.8f, -24f), V(50.8f, -39f) },
                new[] { V(66f, 7.4f), V(64.5f, 1.4f) },
                new[] { V(11.1f, 43f), V(17.1f, 52f) },
                new[] { V(33.4f, 41.8f), V(39.4f, 46.3f) }
            };
            private const float LaneHalf = 2.4f, PondDepth = 0.7f;

            private readonly OrbWorlds world;
            private readonly List<Vector3> taken = new List<Vector3>();

            public Stage(OrbWorlds world) => this.world = world;

            private bool IsFree(Vector2 at, float half) =>
                world.HasRoom(at, half) && taken.All(other => Vector2.Distance(at, V(other.x, other.y)) > half + other.z + 0.3f) && Lanes.All(lane => LineDistance(at, lane) > half + LaneHalf);

            private Vector2? Find(Vector2 at, float half, float farthest)
            {
                for (float reach = 0f; reach <= farthest; reach += 0.6f)
                    for (int i = 0, count = Mathf.Max(1, Mathf.CeilToInt(reach * 5f)); i < count; i++)
                    {
                        float angle = i * Mathf.PI * 2f / count + reach;
                        Vector2 spot = at + V(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
                        if (IsFree(spot, half)) return spot;
                    }

                return null;
            }

            /// <summary>자리가 없으면 세우지 않고 null을 돌려준다.</summary>
            public GameObject Put(string name, float x, float z, float yaw, Vector3 size, Action<LowPolyMesh> build, float lift = 0f, float scale = 1f, float farthest = 5f)
            {
                float half = Mathf.Max(size.x, size.z) * 0.5f * scale;
                if (Find(V(x, z), half, farthest) is not { } at)
                {
                    Debug.Log($"강 섬 {world.Theme}: 자리가 없어 {name} ({x:0}, {z:0})를 세우지 않음");
                    return null;
                }

                taken.Add(new Vector3(at.x, at.y, half));
                GameObject thing = world.Set("Piece" + name, at.x, at.y, yaw, size, build, lift, scale);
                Reserve(at, V(size.x, size.z) * (scale * 0.5f), yaw);
                return thing;
            }

            // 뒤에 저절로 놓이는 것들은 물건의 가운데만 비킨다. 큰 물건은 양 끝에도 땅에 묻힌 돌을 두어 겹치지 않게 한다
            private void Reserve(Vector2 at, Vector2 half, float yaw)
            {
                const float keep = 1.7f;
                if (Mathf.Max(half.x, half.y) < keep) return;
                Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
                for (int x = -1; x <= 1; x += 2)
                    for (int z = -1; z <= 1; z += 2)
                    {
                        Vector3 corner = turn * new Vector3(x * half.x * 0.7f, 0f, z * half.y * 0.7f);
                        var spot = V(at.x + corner.x, at.y + corner.z);
                        if (world.CanSet(spot, 0.5f)) world.Set("PieceFooting", spot.x, spot.y, x * 40f + z * 15f, Vector3.zero, m => m.Slab(new Vector3(0f, -0.04f, 0f), new Vector3(0.6f, 0.14f, 0.5f), 0f, Structures.StoneDark, x + z * 3, 0.05f, 0.05f));
                    }
            }

            /// <summary>둥글게 두른 것들. gate(도) 쪽은 들어오는 길이라 비운다. 자리가 없는 차례는 건너뛴다.</summary>
            public void Ring(string name, Vector2 center, float radius, int count, float gate, Vector3 size, Action<LowPolyMesh, int> build, float scale = 1f)
            {
                float gap = 180f / count + 16f;
                for (int i = 0; i < count; i++)
                {
                    int index = i;
                    float angle = (gate + Mathf.Lerp(gap, 360f - gap, i / (count - 1f))) * Mathf.Deg2Rad;
                    Vector2 at = center + V(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                    Exact(name, at, Face(at, center), size, m => build(m, index), scale);
                }
            }

            /// <summary>두 줄로 마주 세운 것들</summary>
            public void Avenue(string name, Vector2 from, Vector2 to, int pairs, float half, Vector3 size, Action<LowPolyMesh, int> build, float scale = 1f)
            {
                Vector2 way = (to - from).normalized, side = V(-way.y, way.x) * half;
                for (int i = 0; i < pairs * 2; i++)
                {
                    int index = i;
                    Exact(name, Vector2.Lerp(from, to, i / 2 / (pairs - 1f)) + side * (i % 2 * 2 - 1), Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, size, m => build(m, index), scale);
                }
            }

            // 줄을 맞춰 선 것은 자리를 옮기지 않는다. 나란한 것끼리는 가까워도 된다
            private void Exact(string name, Vector2 at, float yaw, Vector3 size, Action<LowPolyMesh> build, float scale)
            {
                float half = Mathf.Min(1.2f, Mathf.Max(size.x, size.z) * 0.5f * scale);
                if (!world.CanSet(at, half) || !IsFree(at, 0.1f)) return;
                taken.Add(new Vector3(at.x, at.y, half));
                world.Set("Piece" + name, at.x, at.y, yaw, size, build, 0f, scale);
            }

            /// <summary>줄 맞춰 심은 밭</summary>
            public void Field(string prop, Vector2 center, int columns, int rows, float step, float scale)
            {
                for (int i = 0; i < columns * rows; i++)
                {
                    Vector2 at = center + V((i % columns - (columns - 1) * 0.5f) * step + i / columns % 2 * 0.3f, (i / columns - (rows - 1) * 0.5f) * step);
                    if (IsFree(at, 0.1f)) Sow(prop, at, scale * (1f + i * 7 % 5 * 0.08f), i * 73f);
                }

                Reserve(center, new Vector2(columns, rows) * (step * 0.5f), 0f);
            }

            /// <summary>둘레에 흙을 돋운 나무. 줄기에 막힌다</summary>
            public void Tree(string prop, Vector2 at, float scale, float yaw)
            {
                if (!world.CanSet(at, 1f) || !IsFree(at, 0.6f)) return;
                taken.Add(new Vector3(at.x, at.y, 1f));
                world.Set("PieceTreeBed", at.x, at.y, yaw, new Vector3(0.7f, 2f, 0.7f), m => m.Blob(new Vector3(0f, 0.02f, 0f), new Vector3(0.8f, 0.14f, 0.8f), Hex("5B4630"), Hex("7A6242"), 3, 0.12f, 2));
                Sow(prop, at, scale, yaw);
            }

            /// <summary>빈자리일 때만 놓는 소품</summary>
            public void Plant(string prop, Vector2 at, float scale, float yaw, float half)
            {
                if (!IsFree(at, half)) return;
                taken.Add(new Vector3(at.x, at.y, half));
                Sow(prop, at, scale, yaw);
            }

            public GameObject Sow(string prop, Vector2 at, float scale, float yaw)
            {
                GameObject plant = BuildKit.Spawn(OrbKit.Prop(prop), world.Root);
                plant.transform.localPosition = world.On(at, -0.05f);
                plant.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
                plant.transform.localScale = Vector3.one * scale;
                return plant;
            }

            /// <summary>
            /// 테를 두른 둥근 못. 물이나 용암을 채우고, 재질을 주지 않으면 말라붙은 바닥이나 얼음만 남는다.
            /// 물이 얕으면 온통 거품이 되므로, 테 안의 가장 높은 땅 위에 바닥을 깔고 PondDepth만큼 채운다.
            /// </summary>
            public (Vector2 At, float Level)? Pond(Vector2 wish, float radius, Color rim, Material fill)
            {
                if (Find(wish, radius, 4f) is not { } at) return null;
                taken.Add(new Vector3(at.x, at.y, radius + 0.4f));
                Reserve(at, V(radius, radius), 0f);
                float ground = world.On(at).y, top = ground;
                for (int i = 0; i < 40; i++)
                {
                    float angle = i * 2.399f;
                    top = Mathf.Max(top, world.On(at + V(Mathf.Cos(angle), Mathf.Sin(angle)) * (radius * i / 40f)).y);
                }

                float bottom = top - ground + 0.03f, level = bottom + (fill == null ? 0.1f : fill == BuildKit.Lake ? PondDepth : 0.3f);
                Color bed = Shade(rim, 0.72f);
                GameObject bowl = world.Set("PiecePond", at.x, at.y, 0f, new Vector3(radius * 1.6f, 1.6f, radius * 1.6f), m =>
                {
                    m.Turned(Vector3.zero, Vector3.up, bed, 36, new Vector2(radius + 0.3f, -1f), new Vector2(radius + 0.25f, level + 0.05f), new Vector2(radius - 0.2f, level + 0.06f), new Vector2(radius - 0.3f, bottom), new Vector2(0f, bottom));
                    int count = Mathf.RoundToInt(radius * 6.2f);
                    for (int i = 0; i < count; i++)
                    {
                        float angle = i * 360f / count;
                        m.Slab(Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, (level - 0.3f) * 0.5f, radius + 0.1f), new Vector3(Mathf.PI * 2f * radius / count * 1.04f, level + 0.62f + i * 5 % 4 * 0.07f, 0.62f + i * 3 % 5 * 0.07f), angle + i * 7 % 5 - 2f, Shade(rim, 0.82f + i * 5 % 6 * 0.05f), i, 0.1f, 0.07f);
                    }
                });
                if (fill == null) return (at, ground + level);
                var water = new LowPolyMesh();
                int half = Mathf.CeilToInt(radius * 2.4f);
                float step = (radius - 0.1f) / half;
                Vector3 Corner(int x, int z) => Vector3.ClampMagnitude(new Vector3(x, 0f, z) * step, radius - 0.22f);
                for (int x = -half; x < half; x++)
                    for (int z = -half; z < half; z++)
                        if (V(x + 0.5f, z + 0.5f).magnitude < half - 0.2f)
                            water.FlowQuad(Corner(x, z), Corner(x, z + 1), Corner(x + 1, z + 1), Corner(x + 1, z), V(x, z) * 0.1f, V(x, z + 1) * 0.1f, V(x + 1, z + 1) * 0.1f, V(x + 1, z) * 0.1f);
                GameObject surface = BuildKit.Part(bowl.transform, "PondSurface", BuildKit.SaveMesh($"Orb_River_{world.Theme}_Pond_{at.x:0}_{at.y:0}", water.ToMesh(true)), fill);
                surface.transform.localPosition = Vector3.up * level;
                BuildKit.NoShadow(surface);
                return (at, ground + level);
            }
        }
    }
}
