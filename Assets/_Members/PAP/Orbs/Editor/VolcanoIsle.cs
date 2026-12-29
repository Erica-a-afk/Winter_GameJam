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
    public class VolcanoRecipe : IsleRecipe
    {
        public override string Name => "Volcano";
        public override int Order => 5;
        public override OrbTheme Orb => OrbTheme.Volcano;
        public override Color Glass => Hex("F0D8C8");
        public override Color Stone => Hex("6E6468");
        public override string Soft => "AshMound";
        public override IslandPlan Plan() => VolcanoIsle.Plan();
        public override void Build(IslandSite site) => VolcanoIsle.Build(site);
    }

    /// <summary>
    /// 다섯째 섬. 북쪽 고원의 분화구에서 용암이 바다로 흘러내리고, 길은 그 산을 끼고 돈다.
    /// 얼음 구슬로 서쪽 화산 어깨에 올라 화산 구슬을 얻고, 화산 구슬로 산을 넘어 서남쪽 벼랑에서 평야로 돌려보낸다.
    /// </summary>
    public static class VolcanoIsle
    {
        private const float HoleRadius = 11.6f;
        // 고원 위로 솟은 분화구와 그 안에 찬 용암의 높이
        private const float ConeRadius = 9.6f, ConeRise = 12f, BowlRise = 6.4f;

        private static readonly Color Stone = Hex("6E6468");
        private static readonly Vector2 Crater = V(4f, 48f);


        public static IslandPlan Plan()
        {
            var plan = new IslandPlan
            {
                Name = "Orb_Volcano", Theme = "Island_Volcano", Density = 1.9f, Seed = 33, BaseHeight = PlainIsle.Ground, CoastNoise = 2.6f,
                Land = new[]
                {
                    new Vector3(0f, 0f, 21f), new Vector3(-20f, 0f, 17f), new Vector3(-38f, 0f, 15f), new Vector3(-52f, 4f, 12f), new Vector3(-40f, 14f, 14f), new Vector3(-24f, 20f, 15f), new Vector3(-56f, -26f, 9.6f), new Vector3(-42f, -26f, 13f),
                    new Vector3(-26f, -24f, 13f), new Vector3(-8f, -26f, 14f), new Vector3(10f, -26f, 14f), new Vector3(28f, -22f, 14f), new Vector3(46f, -22f, 13f), new Vector3(24f, 0f, 16f), new Vector3(40f, 0f, 15f), new Vector3(54f, 6f, 11f),
                    new Vector3(46f, 22f, 13f), new Vector3(56f, 26f, 10f), new Vector3(30f, 20f, 13f), new Vector3(12f, 28f, 16f), new Vector3(-4f, 38f, 18f), new Vector3(-20f, 36f, 12f), new Vector3(20f, 38f, 13f),
                    // 해안선의 흔들림이 섬 안쪽까지 구덩이를 파지 않게 속을 메운다
                    new Vector3(-14f, -15f, 9f), new Vector3(-9f, 20f, 9f), new Vector3(18f, -13f, 9f),
                    new Vector3(17f, 13f, 9f), new Vector3(0f, 20f, 8f), new Vector3(37f, -13f, 8f),
                    new Vector3(61f, 17f, 9f), new Vector3(23f, -33f, 8f)
                },
                BeachIn = V(5f, -31f), BeachOut = V(4f, -50f), BeachHalfWidth = 8.4f, BeachFlare = 3f,
                Colors = new Palette
                {
                    SandDry = Hex("55504F"), SandWet = Hex("322F33"), Rock = Hex("2C2931"), RockLight = Hex("5F565A"),
                    GroundA = Hex("474045"), GroundB = Hex("5A5052"), GroundC = Hex("75665F"), Path = Hex("80726E"), HasEmberCracks = true, GrassDark = Hex("40362F"), GrassLight = Hex("7D6248")
                }
            };

            plan.Hole = new Vector3(0f, 0f, HoleRadius);
            IsleLayout layout = IsleLayout.Of(plan);
            layout.Shape(plan, true, () =>
            {
                float foot = layout.HeightOf("U");
                plan.Peak(Crater, ConeRadius, foot + ConeRise, 1.02f, foot);
                plan.Disc(Crater, 2.4f, foot + BowlRise, 1.4f);
                plan.Closed.Add(new Vector3(Crater.x, Crater.y, ConeRadius - 1.6f));
            });
            plan.Finish();
            return plan;
        }

        public static void Build(IslandSite site)
        {
            BuildCrater(site);
            Lava(site);
            IsleLayout layout = IsleLayout.Of(site.Plan);
            if (layout.Treasure is { } treasure)
            {
                // 화산 구슬을 벼리던 옛 대장간
                Put(site, "Forge", treasure.x - 6f, treasure.y + 6f, -14f, new Vector3(5f, 3f, 4f), Structures.Forge);
                Put(site, "FireAltar", treasure.x + 1f, treasure.y + 8f, 40f, new Vector3(2.4f, 2f, 2.4f), Landmarks.FireAltar);
                Ring(site, "Pillar", treasure, 5f, 8, new Vector3(1.4f, 3f, 1.4f), (m, i) => Structures.Pillar(m, i % 3 == 1 ? 2f : 4.4f, 0.56f, Stone, i % 3 == 1, 80 + i));
            }

            Ring(site, "Pillar", layout.Heart, 6.4f, 9, new Vector3(1.4f, 3f, 1.4f), (m, i) => Structures.Pillar(m, i % 2 == 0 ? 4.8f : 2f, 0.58f, Stone, i % 2 == 1, 60 + i));
            // 현무암 첨탑들
            Vector2[] spires = { V(-14f, 16f), V(18.4f, 10f), V(23f, 14f), V(30f, -20f), V(40f, -13f), V(-32f, 16f), V(-40f, 6f), V(-36f, -20f), V(-14f, -22f), V(-34f, -4f), V(16f, -25f), V(14f, 34f), V(20f, 50f), V(-16f, 44f) };
            for (int i = 0; i < spires.Length; i++) Put(site, "BasaltSpire", spires[i].x, spires[i].y, i * 40f, new Vector3(2.6f, 3f, 2.6f), m => Structures.BasaltSpire(m, 3f + i % 4 * 1.2f, 10 + i));
            Put(site, "Colossus", 18f, 2f, 120f, new Vector3(3.6f, 4f, 3f), Structures.Colossus, -0.3f, 0.9f);
            Put(site, "DragonRibs", -28f, -16f, 8f, new Vector3(6f, 2f, 2.2f), m => Landmarks.GiantRibs(m, Hex("8E857E"), 6), 0f, 1.3f);
            Put(site, "MineCart", 38.6f, 20f, 30f, new Vector3(2.2f, 1.4f, 1.2f), Landmarks.MineCart);
            Put(site, "Crates", 42f, 20f, 12f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Put(site, "RowBoat", -3f, -32f, 30f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Shade(Structures.Wood, 0.7f)), 0.05f);
            Put(site, "Signpost", 9f, -26f, 0f, new Vector3(0.4f, 1.6f, 0.4f), m => Landmarks.Signpost(m, 19));
            Put(site, "RuinedWall", 21f, -20f, 8f, new Vector3(5.6f, 2f, 0.8f), m => Structures.Masonry(m, Vector3.zero, 5.6f, 2.8f, 0.7f, Stone, 73, 0.5f));
            Put(site, "Trilithon", 44f, -14f, -20f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.6f, Stone, 41));
            Put(site, "Watchtower", -54f, -34f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 6.4f, Stone, 46), 0f, 0.9f);
            Sea(site, 14);
        }

        // 화구에 고인 용암
        private static void BuildCrater(IslandSite site)
        {
            float level = IsleLayout.Of(site.Plan).HeightOf("U") + BowlRise + 0.6f;
            GameObject crater = BuildKit.Model(site.Root, "CraterLava", site.MeshName("CraterLava"), new Vector3(Crater.x, level, Crater.y), 0f, m => m.Blob(Vector3.zero, new Vector3(3f, 0.3f, 3f), Color.white, Color.white, 3, 0.05f, 4));
            crater.GetComponent<Renderer>().sharedMaterial = BuildKit.LavaLake;
            BuildKit.NoShadow(crater);
        }
    }
}
