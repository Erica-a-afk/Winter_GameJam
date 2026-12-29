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
    public class IceRecipe : IsleRecipe
    {
        public override string Name => "Ice";
        public override int Order => 4;
        public override OrbTheme Orb => OrbTheme.Ice;
        public override Color Glass => Hex("DDEFF8");
        public override Color Stone => Hex("8FA3B2");
        public override string Soft => "SnowDrift";
        public override IslandPlan Plan() => IceIsle.Plan();
        public override void Build(IslandSite site) => IceIsle.Build(site);
    }

    /// <summary>
    /// 넷째 섬. 움푹한 눈 골짜기를 삼면의 빙벽이 내려다본다.
    /// 강 구슬로 동북쪽 빙벽에 올라 얼음 구슬을 얻고, 얼음 구슬로 서쪽 빙벽을 세 단 올라 화산 섬으로 던진다.
    /// </summary>
    public static class IceIsle
    {
        private const float HoleRadius = 11.6f;

        private static readonly Color Stone = Hex("8FA3B2");


        public static IslandPlan Plan()
        {
            var plan = new IslandPlan
            {
                Name = "Orb_Ice", Theme = "Island_Ice", Density = 1.8f, Seed = 26, BaseHeight = PlainIsle.Ground, CoastNoise = 2.9f,
                Land = new[]
                {
                    new Vector3(0f, 0f, 21f), new Vector3(-20f, 2f, 17f), new Vector3(-38f, 2f, 15f), new Vector3(-54f, 4f, 11f), new Vector3(-52f, 20f, 12f), new Vector3(-54f, 32f, 9.4f), new Vector3(-38f, 24f, 14f), new Vector3(-22f, 20f, 13f),
                    new Vector3(-48f, -22f, 13f), new Vector3(-34f, -24f, 13f), new Vector3(-18f, -24f, 14f), new Vector3(0f, -26f, 14f), new Vector3(16f, -26f, 13f), new Vector3(30f, -16f, 14f), new Vector3(46f, -8f, 14f), new Vector3(58f, 0f, 9f),
                    new Vector3(24f, 6f, 16f), new Vector3(40f, 10f, 13f), new Vector3(6f, 28f, 14f), new Vector3(24f, 32f, 14f), new Vector3(38f, 30f, 13f), new Vector3(-8f, 34f, 10f),
                    // 해안선의 흔들림이 섬 안쪽까지 구덩이를 파지 않게 속을 메운다
                    new Vector3(19f, -12f, 9f), new Vector3(-11f, 16f, 9f), new Vector3(34f, -2f, 9f), new Vector3(-44f, -13f, 8f),
                    new Vector3(-29f, -12f, 9f), new Vector3(16f, 19f, 9f), new Vector3(-46f, 12f, 8f), new Vector3(-31f, 13f, 8f), new Vector3(11f, -16f, 8f),
                    new Vector3(-37f, -12f, 7f), new Vector3(-14f, -13f, 7f), new Vector3(30f, 20f, 9f), new Vector3(9f, 16f, 7f),
                    new Vector3(32f, -30f, 9f), new Vector3(43f, -22f, 10f), new Vector3(55f, -14f, 9f)
                },
                BeachIn = V(4f, -31f), BeachOut = V(3f, -50f), BeachHalfWidth = 8.4f, BeachFlare = 3f,
                Colors = new Palette
                {
                    SandDry = Hex("AEB9C2"), SandWet = Hex("6F8091"), Rock = Hex("4F7191"), RockLight = Hex("A5C6DA"),
                    GroundA = Hex("A4BCD0"), GroundB = Hex("C2D3E0"), GroundC = Hex("DDE6EC"), Path = Hex("93A8B8"), GrassDark = Hex("7C939C"), GrassLight = Hex("C5D3D6")
                }
            };

            plan.Hole = new Vector3(0f, 0f, HoleRadius);
            IsleLayout.Of(plan).Shape(plan);
            plan.Finish();
            return plan;
        }

        public static void Build(IslandSite site)
        {
            IsleLayout layout = IsleLayout.Of(site.Plan);
            // 골짜기를 따라 선 얼음 기둥과 구슬을 둘러싼 수정들
            Vector2[] pillars = { V(13f, 14f), V(17f, 24f), V(34f, 24f), V(24f, 30f), V(-22f, 24f), V(-31f, 24f), V(-34f, -4f), V(28f, -14f), V(50f, -8f), V(56f, 8f), V(-24f, -20f), V(22f, -20f), V(-40f, 6f), V(-54f, 40f) };
            for (int i = 0; i < pillars.Length; i++) Put(site, "IcePillar", pillars[i].x, pillars[i].y, i * 40f, new Vector3(1.7f, 3f, 1.7f), m => Structures.IcePillar(m, 3.4f + i % 4 * 1.3f, 20 + i), 0f, 1.2f);
            if (layout.Treasure is { } treasure) Ring(site, "IcePillar", treasure, 4.8f, 8, new Vector3(1.5f, 3f, 1.5f), (m, i) => Structures.IcePillar(m, 2.6f + i % 3, 60 + i));
            Ring(site, "Pillar", layout.Heart, 6.6f, 9, new Vector3(1.4f, 3f, 1.4f), (m, i) => Structures.Pillar(m, i % 2 == 0 ? 4.6f : 2.2f, 0.56f, Shade(Stone, 1.1f), i % 2 == 1, 70 + i));
            // 얼음에 붙들린 난파선, 사람들이 살던 자리, 옛 문돌과 고래 뼈
            Put(site, "Shipwreck", 14f, -34f, 64f, new Vector3(4f, 3f, 9f), Structures.Shipwreck, -0.4f);
            Put(site, "Igloo", 10f, -24.6f, 20f, new Vector3(4.6f, 2.4f, 4.6f), Landmarks.Igloo);
            Put(site, "Igloo", -30f, -22f, -50f, new Vector3(4.6f, 2.4f, 4.6f), Landmarks.Igloo);
            Put(site, "FishingSpot", -36f, -24f, 0f, new Vector3(1.6f, 1f, 1.6f), Landmarks.FishingSpot);
            Put(site, "Campfire", -27f, -20f, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire);
            Put(site, "Crates", 9.6f, -28f, 34f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Put(site, "Signpost", 7.4f, -25f, 6f, new Vector3(0.4f, 1.6f, 0.4f), m => Landmarks.Signpost(m, 14));
            Put(site, "Trilithon", -30f, 28f, 24f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.6f, Stone, 31));
            Put(site, "WhaleRibs", 24f, -4f, 14f, new Vector3(6f, 2f, 2.4f), m => Landmarks.GiantRibs(m, Hex("D9DEDC"), 6), 0f, 1.4f);
            Put(site, "Watchtower", -58f, 40f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 6.4f, Stone, 36));
            Sea(site, 13);
            Floes(site);
        }

        // 둘레 바다에 떠 있는 유빙
        private static void Floes(IslandSite site)
        {
            var random = new System.Random(8);
            BuildKit.Model(site.Root, "IceFloes", site.MeshName("IceFloes"), Vector3.zero, 0f, m =>
            {
                for (int i = 0, done = 0; i < 400 && done < 46; i++)
                {
                    Vector2 at = V(Range(random, -92f, 92f), Range(random, -64f, 70f));
                    if (site.Plan.Inland(at) > -3f || site.Plan.Inland(at) < -13f || site.Plan.SocketInside(at) > -3f || Vector2.Distance(at, V(3f, -48f)) < 11f || site.Plan.Calm.Any(strait => Vector2.Distance(strait, at) < 9f)) continue;
                    float size = Range(random, 1.2f, 3.4f);
                    m.Slab(new Vector3(at.x, 0.06f, at.y), new Vector3(size, 0.6f, size * Range(random, 0.6f, 1f)), Range(random, 0f, 180f), Color.Lerp(Hex("B7D3E2"), Hex("EAF2F6"), Range(random, 0f, 1f)), i, 0.16f, 0.2f);
                    done++;
                }
            });
        }
    }
}
