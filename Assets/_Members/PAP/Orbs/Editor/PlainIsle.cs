using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;
using static PAP.Orbs.EditorTools.IsleWorks;

namespace PAP.Orbs.EditorTools
{
    public class PlainRecipe : IsleRecipe
    {
        public override string Name => "Plain";
        public override int Order => 1;
        public override OrbTheme Orb => OrbTheme.Plain;
        public override Color Glass => Hex("DCEBF2");
        public override Color Stone => Structures.Stone;
        public override string Soft => "TallGrass";
        public override IslandPlan Plan() => PlainIsle.Plan();
        public override void Build(IslandSite site) => PlainIsle.Build(site);
    }

    /// <summary>
    /// 첫 섬. 낮은 마을과 호수를 북쪽의 계단 고원이 두르고, 맨 위에 무너진 신전이 서 있다. 신전 앞에서 물이 떨어진다.
    /// 서쪽 곶은 평야 구슬로 열어 사막으로, 동남쪽의 높은 곶은 사막 구슬로 열어 강으로 던진다.
    /// </summary>
    public static class PlainIsle
    {
        /// <summary>바닷가 낮은 땅의 높이. 다섯 섬이 모두 같다</summary>
        public const float Ground = 2.4f;
        private const float HoleRadius = 11.6f;

        private static readonly Color Stone = Structures.Stone, Marble = Hex("BDB5A6");
        private static readonly Vector2 Square = V(41f, -10f);


        public static IslandPlan Plan()
        {
            var plan = new IslandPlan
            {
                Name = "Orb_Plain", Theme = "Island_Plains", Density = 2.6f, Seed = 8, BaseHeight = Ground, CoastNoise = 2.6f,
                Land = new[]
                {
                    // 남쪽은 두 곶 사이로 강어귀가 파이고, 동남쪽으로 등대 곶이 길게 뻗는다
                    new Vector3(-50f, -18f, 13f), new Vector3(-59f, -25f, 8f), new Vector3(-36f, -26f, 14f), new Vector3(-26f, -25f, 13f), new Vector3(-17f, -28f, 11f), new Vector3(3f, -21f, 11f), new Vector3(24f, -29f, 12f), new Vector3(42f, -24f, 15f), new Vector3(57f, -14f, 12f),
                    new Vector3(66f, -24f, 7.5f), new Vector3(75f, -29f, 6.4f), new Vector3(-64f, 9f, 7f), new Vector3(62f, 12f, 7f), new Vector3(8f, 47f, 11f),
                    new Vector3(-54f, 2f, 14f), new Vector3(-34f, -4f, 18f), new Vector3(-12f, -4f, 18f), new Vector3(10f, -4f, 18f), new Vector3(30f, -4f, 18f), new Vector3(50f, 2f, 16f),
                    new Vector3(-46f, 20f, 15f), new Vector3(-28f, 20f, 17f), new Vector3(-8f, 22f, 17f), new Vector3(12f, 24f, 18f), new Vector3(32f, 22f, 17f), new Vector3(50f, 18f, 13f),
                    new Vector3(-34f, 36f, 11f), new Vector3(-10f, 37f, 12f), new Vector3(10f, 40f, 13f), new Vector3(30f, 36f, 12f),
                    // 해안선의 흔들림이 섬 안쪽까지 구덩이를 파지 않게 속을 메운다
                    new Vector3(1f, 9f, 8f), new Vector3(21f, 10f, 8f), new Vector3(-60f, -13f, 7f)
                },
                BeachIn = V(-27f, -34f), BeachOut = V(-26f, -51f), BeachHalfWidth = 8.6f, BeachFlare = 3.4f,
                Colors = new Palette
                {
                    SandDry = Hex("CDB78C"), SandWet = Hex("94795A"), Rock = Hex("55565C"), RockLight = Hex("8E8A82"),
                    GroundA = Hex("46602F"), GroundB = Hex("66793D"), GroundC = Hex("8B8F4C"), Mud = Hex("8F7650"), Path = Hex("9C8560"), GrassDark = Hex("3F5A2E"), GrassLight = Hex("98A456")
                }
            };

            plan.Hole = new Vector3(-36f, 2f, HoleRadius);
            IsleLayout.Of(plan).Shape(plan);
            plan.Finish();
            return plan;
        }

        public static void Build(IslandSite site)
        {
            Water(site);
            BuildTemple(site);
            BuildFarms(site);
            BuildVillage(site);
            BuildHills(site);
            Sea(site, 15);
        }

        // ---------------------------------------------------------------- 정상의 신전

        private static void BuildTemple(IslandSite site)
        {
            Vector2 center = IsleLayout.Of(site.Plan).Heart;
            Pave(site, center, 9, Marble);
            // 하늘로 선 큰 기둥들. 몇은 부러졌다
            Ring(site, "TemplePillar", center, 7.2f, 12, new Vector3(1.5f, 4f, 1.5f), (m, i) => Structures.Pillar(m, i is 3 or 4 or 8 ? 2.4f + i % 3 * 0.8f : 6.6f, 0.62f, Marble, i is 3 or 4 or 8, i + 3));
            Put(site, "FallenPillar", center.x - 12f, center.y - 4f, 34f, new Vector3(1f, 1f, 4.6f), m => Structures.FallenPillar(m, Marble, 18));
            Put(site, "Trilithon", center.x + 8f, center.y + 6f, 20f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.4f, 4.4f, Marble, 21));
        }

        // ---------------------------------------------------------------- 풍차가 도는 고원, 남쪽 농가

        private static void BuildFarms(IslandSite site)
        {
            (float X, float Z, float Yaw, float Scale)[] mills = { (40f, 32f, -14f, 1.35f), (31.4f, 44f, 8f, 1.6f), (47f, 24f, -22f, 1.1f) };
            foreach ((float x, float z, float yaw, float scale) in mills)
            {
                GameObject tower = Put(site, "Windmill", x, z, yaw, new Vector3(4.2f, 6f, 4.2f), Structures.WindmillTower, 0f, scale);
                GameObject blades = BuildKit.Model(tower.transform, "Blades", "Orb_WindmillBlades", new Vector3(0f, 6f, -2.6f), 0f, Structures.WindmillBlades);
                blades.AddComponent<Spinner>();
            }

            Crops(site, V(36f, 36f), 9, 8, 24f);
            Crops(site, V(-52f, -20f), 10, 8, 6f);
            Crops(site, V(30f, -8f), 8, 5, 0f);
            House(site, 26f, 34f, 16f, 21);
            House(site, -44f, -20f, 10f, 5);
            House(site, -50f, -12f, -16f, 9);
            Put(site, "Crates", 36.6f, 27f, 14f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Put(site, "Cart", 38f, 38f, 60f, new Vector3(2.8f, 1.5f, 1.7f), Structures.Cart);
            Put(site, "Cart", -39f, -21.6f, 24f, new Vector3(2.8f, 1.5f, 1.7f), Structures.Cart);
            Put(site, "Scarecrow", -46f, -17f, 8f, new Vector3(0.5f, 1.8f, 0.5f), Landmarks.Scarecrow);
            Put(site, "Beehives", -23.4f, -22f, -14f, new Vector3(2.8f, 1.2f, 0.9f), Landmarks.Beehives);
            for (int i = 0; i < 4; i++) Put(site, "Fence", -53f + i * 4.8f, -15f - i % 2 * 0.2f, i * 5f - 6f, new Vector3(4.6f, 1f, 0.3f), m => Structures.Fence(m, 4.6f, 3 + i));
        }

        private static void Crops(IslandSite site, Vector2 corner, int columns, int rows, float yaw)
        {
            IsleLayout layout = IsleLayout.Of(site.Plan);
            Transform holder = BuildKit.Child(site.Root, "WheatField", Vector3.zero);
            for (int x = 0; x < columns; x++)
                for (int z = 0; z < rows; z++)
                {
                    Vector3 offset = Quaternion.Euler(0f, yaw, 0f) * new Vector3(x * 0.72f + z % 2 * 0.2f, 0f, z * 0.66f);
                    Vector2 at = corner + V(offset.x, offset.z);
                    if (layout.IsOpen(site.Plan, at, 0.3f)) Grow(site, holder, "Wheat", at, 0.95f + (x * 5 + z * 3) % 7 * 0.05f, (x * 7 + z * 11) % 5 * 8f - 16f);
                }
        }

        private static void House(IslandSite site, float x, float z, float yaw, int seed)
        {
            if (IsleLayout.Of(site.Plan).FindOpen(site.Plan, V(x, z), 3.4f) is not { } at) return;
            GameObject house = site.Place("RuinedHouse", at.x, at.y, yaw, m => Structures.RuinedHouse(m, seed));
            site.Block(house, new Vector3(0f, 1.4f, 2f), new Vector3(5.4f, 3.2f, 0.7f));
            site.Block(house, new Vector3(-2.4f, 1.2f, 0f), new Vector3(0.7f, 2.8f, 4f));
            site.Block(house, new Vector3(2.4f, 0.8f, 0.4f), new Vector3(0.7f, 1.9f, 3.2f));
            site.Block(house, new Vector3(-1.6f, 0.6f, -2f), new Vector3(1.9f, 1.6f, 0.7f));
        }

        // ---------------------------------------------------------------- 호수 동쪽의 버려진 마을

        private static void BuildVillage(IslandSite site)
        {
            Pave(site, Square, 5, Stone);
            Put(site, "Well", Square.x, Square.y, 20f, new Vector3(2f, 1.6f, 2f), Structures.Well);
            (float X, float Z, float Yaw, int Seed)[] houses = { (33.6f, -2.4f, 24f, 31), (45.4f, -1.6f, -20f, 33), (20f, -8f, 160f, 35), (48.6f, 6f, 105f, 37) };
            foreach ((float x, float z, float yaw, int seed) in houses) House(site, x, z, yaw, seed);
            Transform orchard = BuildKit.Child(site.Root, "Orchard", Vector3.zero);
            for (int x = 0; x < 6; x++)
                for (int z = 0; z < 3; z++)
                {
                    Vector2 at = V(12f + x * 4.6f + z * 1.8f, -22f + z * 4.4f + x % 2 * 0.8f);
                    if (!IsleLayout.Of(site.Plan).IsOpen(site.Plan, at, 0.8f)) continue;
                    Grow(site, orchard, "Tree_Autumn", at, 0.95f + (x + z) % 3 * 0.1f, x * 50f + z * 31f);
                    site.Plan.Obstacles.Add(new Obstacle { Center = at, Half = Vector2.one * 0.45f });
                }

            Put(site, "RowBoat", 12f, 1f, 128f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Structures.WoodLight), 0.05f);
            Put(site, "Watchtower", 55f, 5.6f, 20f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 5.6f, Stone, 14));
            Put(site, "BrokenWall", 26f, -12f, 74f, new Vector3(4.4f, 1.8f, 0.7f), m => Structures.Masonry(m, Vector3.zero, 4.4f, 2.4f, 0.6f, Stone, 44, 0.4f));
            Put(site, "Tent", 10f, -20f, -30f, new Vector3(2.6f, 2f, 2.8f), m => Landmarks.Tent(m, 2.6f, 2.8f, true));
            Put(site, "Campfire", 13f, -18f, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire);
        }

        // ---------------------------------------------------------------- 해변, 서쪽 선돌 언덕, 곶 끝의 등대

        private static void BuildHills(IslandSite site)
        {
            Put(site, "RowBoat", -34.6f, -31f, 58f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Structures.WoodLight), 0.05f);
            Put(site, "Signpost", -24.8f, -27.4f, 8f, new Vector3(0.4f, 1.6f, 0.4f), m => Landmarks.Signpost(m, 3));
            Put(site, "Watchtower", -30f, 24f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 6.4f, Stone, 12));
            for (int i = 0; i < 8; i++) Put(site, "Menhir", -38f + i % 4 * 4f, 22f + i / 4 * 4f, i * 45f, new Vector3(1f, 2.4f, 0.8f), m => Structures.Menhir(m, 2.6f + i % 3 * 0.6f, 20 + i), 0f, 1.15f);
            Put(site, "Totem", -20f, 12.4f, 14f, new Vector3(1.2f, 3.6f, 1.2f), m => Landmarks.Totem(m, 3.6f, 2));
            Put(site, "Totem", -44f, 14f, -10f, new Vector3(1.2f, 3f, 1.2f), m => Landmarks.Totem(m, 2.8f, 4));
            Put(site, "Lighthouse", 74f, -34f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 9f, Hex("C9C2B2"), 31), 0f, 1.15f);
        }
    }
}
