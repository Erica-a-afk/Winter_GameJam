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
    public class RiverRecipe : IsleRecipe
    {
        public override string Name => "River";
        public override int Order => 3;
        public override OrbTheme Orb => OrbTheme.River;
        public override Color Glass => Hex("D3EDEA");
        public override Color Stone => Hex("8B8F88");
        public override string Soft => "Fern";
        public override IslandPlan Plan() => RiverIsle.Plan();
        public override void Build(IslandSite site) => RiverIsle.Build(site);
        public override void Dress(OrbWorlds world, OrbTheme theme) => RiverPieces.Dress(world, theme);
    }

    /// <summary>
    /// 셋째 섬. 북쪽 벼랑 위에서 시작한 물이 세 단을 떨어져 서쪽 숲을 지나 바다로 나간다.
    /// 사막 구슬로 벼랑 위의 물의 신전에 올라 강 구슬을 얻고, 강 구슬로 동쪽 계단을 하나씩 올라 맨 위의 곶에서 얼음 섬으로 던진다.
    /// </summary>
    public static class RiverIsle
    {
        private const float HoleRadius = 11.6f;

        private static readonly Color Stone = Hex("8B8F88");


        public static IslandPlan Plan()
        {
            var plan = new IslandPlan
            {
                Name = "Orb_River", Theme = "Island_River", Density = 1.7f, Seed = 17, BaseHeight = PlainIsle.Ground, CoastNoise = 2.6f,
                Land = new[]
                {
                    new Vector3(0f, 0f, 21f), new Vector3(-20f, 0f, 17f), new Vector3(-38f, -4f, 16f), new Vector3(-52f, 8f, 13f), new Vector3(-46f, 22f, 13f), new Vector3(-30f, 18f, 15f), new Vector3(-44f, -18f, 13f), new Vector3(-26f, -20f, 14f),
                    new Vector3(-6f, -24f, 14f), new Vector3(10f, -26f, 14f), new Vector3(24f, -20f, 13f), new Vector3(38f, -10f, 15f), new Vector3(52f, -2f, 13f), new Vector3(62f, 10f, 9f), new Vector3(60f, 29f, 9.4f), new Vector3(46f, 24f, 14f),
                    new Vector3(34f, 14f, 14f), new Vector3(-12f, 34f, 14f), new Vector3(6f, 36f, 14f), new Vector3(20f, 32f, 13f), new Vector3(34f, 34f, 11f), new Vector3(-28f, 32f, 10f),
                    // 해안선의 흔들림이 섬 안쪽까지 구덩이를 파지 않게 속을 메운다
                    new Vector3(16f, 13f, 11f), new Vector3(20f, 2f, 10f), new Vector3(8f, 20f, 10f), new Vector3(22f, 22f, 9f), new Vector3(-14f, -13f, 8f), new Vector3(-10f, 20f, 8f),
                    new Vector3(-16f, 15f, 7f), new Vector3(-2f, 21f, 10f), new Vector3(21f, -9f, 9f), new Vector3(30f, 24f, 7f),
                    new Vector3(41f, 2f, 10f), new Vector3(57f, 18f, 10f), new Vector3(-46f, -26f, 10f), new Vector3(36f, -25f, 9f), new Vector3(53f, -14f, 10f)
                },
                BeachIn = V(8f, -31f), BeachOut = V(9f, -50f), BeachHalfWidth = 8.6f, BeachFlare = 3.2f,
                Colors = new Palette
                {
                    SandDry = Hex("C6B48E"), SandWet = Hex("84745C"), Mud = Hex("8F7650"), Rock = Hex("4A5258"), RockLight = Hex("868B84"),
                    GroundA = Hex("37593A"), GroundB = Hex("4E7040"), GroundC = Hex("7B8D4E"), Path = Hex("8E7F62"), GrassDark = Hex("2F5134"), GrassLight = Hex("86A05A")
                }
            };

            plan.Hole = new Vector3(0f, 0f, HoleRadius);
            IsleLayout.Of(plan).Shape(plan);
            KeepBoardsOpen(plan);
            plan.Finish();
            return plan;
        }

        public static void Build(IslandSite site)
        {
            Water(site);
            BuildShrines(site);
            BuildBanks(site);
            Sea(site, 14);
        }

        // 판 둘레 한 칸은 거북이가 서서 밀고 돌리는 자리다. 덤불과 바위가 저절로 나지 않게 비운다
        private static void KeepBoardsOpen(IslandPlan plan)
        {
            const float outside = 1f, step = 2f, room = 0.8f;
            foreach (Board board in IsleLayout.Of(plan).Boards)
            {
                Rect area = board.Area;
                for (float x = area.xMin - outside; x <= area.xMax + outside; x += step)
                    foreach (float z in new[] { area.yMin - outside, area.yMax + outside }) plan.Flats.Add(new Vector3(x, z, room));
                for (float z = area.yMin - outside; z <= area.yMax + outside; z += step)
                    foreach (float x in new[] { area.xMin - outside, area.xMax + outside }) plan.Flats.Add(new Vector3(x, z, room));
            }
        }

        // 벼랑 위 물의 신전 터와 서쪽 숲의 옛 성소
        private static void BuildShrines(IslandSite site)
        {
            IsleLayout layout = IsleLayout.Of(site.Plan);
            Ring(site, "Menhir", layout.Heart, 7f, 9, new Vector3(1f, 2f, 0.8f), (m, i) => Structures.Menhir(m, 2.4f + i % 3 * 0.7f, 40 + i));
            Put(site, "Totem", layout.Heart.x - 8f, layout.Heart.y + 5f, 30f, new Vector3(1f, 3f, 1f), m => Landmarks.Totem(m, 4.6f, 3));
            Put(site, "Trilithon", layout.Heart.x, layout.Heart.y - 9f, 0f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.4f, Stone, 12));
            if (layout.Treasure is not { } treasure) return;
            Pave(site, treasure, 6, Stone);
            Ring(site, "ShrinePillar", treasure, 5.4f, 9, new Vector3(1.4f, 3f, 1.4f), (m, i) => Structures.Pillar(m, i % 4 == 1 ? 2.2f : 4.8f, 0.56f, Shade(Stone, 1.1f), i % 4 == 1, 50 + i));
            Put(site, "ShrineWall", treasure.x, treasure.y + 7f, 0f, new Vector3(6f, 3f, 0.9f), m => Structures.Masonry(m, Vector3.zero, 6f, 4.2f, 0.9f, Stone, 61, 0.5f));
        }

        // 물방앗간과 끊긴 수로, 남쪽 나루, 동쪽 계단의 집터와 망루
        private static void BuildBanks(IslandSite site)
        {
            GameObject mill = Put(site, "WheelHouse", -21f, 2f, 90f, new Vector3(4.4f, 3f, 3.8f), Structures.WheelHouse);
            BuildKit.Model(mill.transform, "WaterWheel", "Orb_WaterWheel", new Vector3(0f, 1.9f, -3f), 0f, Structures.WaterWheel).AddComponent<Spinner>();
            Put(site, "Aqueduct", -26f, 14f, 0f, new Vector3(3.2f, 2f, 7.4f), m => Structures.Aqueduct(m, 7.4f, 2.4f), -0.2f);
            Put(site, "Totem", -38.6f, 13f, -20f, new Vector3(1f, 3f, 1f), m => Landmarks.Totem(m, 3.6f, 8));
            Put(site, "Watchtower", -40f, 22f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 6f, Stone, 22));
            Put(site, "RowBoat", 0.6f, -32f, -34f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Structures.WoodLight), 0.05f);
            Put(site, "Signpost", 11.6f, -26f, -8f, new Vector3(0.4f, 1.6f, 0.4f), m => Landmarks.Signpost(m, 9));
            Put(site, "Crates", 16.6f, -24f, 20f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Put(site, "Beehives", 17f, -13.6f, 0f, new Vector3(2.6f, 1.2f, 1.2f), Landmarks.Beehives);
            Put(site, "RuinedWall", 34f, -12f, 14f, new Vector3(5.6f, 2f, 0.8f), m => Structures.Masonry(m, Vector3.zero, 5.6f, 2.8f, 0.7f, Stone, 71, 0.5f));
            Put(site, "Well", 50f, -5f, 0f, new Vector3(2f, 1.6f, 2f), Structures.Well);
            Put(site, "FallenPillar", 42f, 22f, 40f, new Vector3(1f, 1f, 4.6f), m => Structures.FallenPillar(m, Stone, 81));
            Put(site, "Watchtower", 62f, 32f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 8f, Stone, 27));
        }
    }
}
