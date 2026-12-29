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
        public override void Dress(OrbWorlds world, OrbTheme theme) => VolcanoPieces.Dress(world, theme);
    }

    /// <summary>
    /// 다섯째 섬. 북쪽 고원의 분화구에서 용암이 바다로 흘러내리고, 길은 그 산을 끼고 돈다.
    /// 얼음 구슬로 서쪽 화산 어깨에 올라 강 구슬로 화산 구슬을 얻고, 화산 구슬로 서남쪽 벼랑을 열어 평야로 돌려보낸다.
    /// </summary>
    public static class VolcanoIsle
    {
        // 고원 위로 솟은 분화구와 그 안에 찬 용암의 높이
        private const float ConeRadius = 7.6f, ConeRise = 9.4f, BowlRise = 5f;

        private static readonly Color Stone = Hex("6E6468");
        private static readonly Vector2 Crater = V(-1f, 31.6f);


        public static IslandPlan Plan()
        {
            var plan = new IslandPlan
            {
                Name = "Orb_Volcano", Theme = "Island_Volcano", Density = 1.9f, Seed = 33, BaseHeight = PlainIsle.Ground, CoastNoise = 2.6f,
                BeachIn = V(6f, -22f), BeachOut = V(5.4f, -32.4f), BeachHalfWidth = 8.4f, BeachFlare = 3f,
                Colors = new Palette
                {
                    SandDry = Hex("55504F"), SandWet = Hex("322F33"), Rock = Hex("2C2931"), RockLight = Hex("5F565A"),
                    GroundA = Hex("474045"), GroundB = Hex("5A5052"), GroundC = Hex("75665F"), Path = Hex("80726E"), HasEmberCracks = true, GrassDark = Hex("40362F"), GrassLight = Hex("7D6248")
                }
            };

            IsleLayout layout = IsleLayout.Of(plan);
            layout.Shape(plan, true, () =>
            {
                float foot = layout.HeightOf("U");
                plan.Peak(Crater, ConeRadius, foot + ConeRise, 1.02f, foot);
                plan.Disc(Crater, 1.9f, foot + BowlRise, 1.4f);
                plan.Closed.Add(new Vector3(Crater.x, Crater.y, ConeRadius - 1.6f));
            });
            foreach (Vector2 spot in VolcanoPieces.Spots) plan.Flats.Add(new Vector3(spot.x, spot.y, 1.7f));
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
            // 동쪽 들의 제련소
            Lodge(site, PlaceKit.Furnace, 19f, 2f, -20f, V(3f, 3.2f));
            Lodge(site, PlaceKit.SlagHeap, 23f, 1f, 40f, V(1.8f, 1.7f));
            Lodge(site, PlaceKit.SlagHeap, 21.6f, -3f, 110f, V(1.8f, 1.7f));
            Lodge(site, PlaceKit.OreCart, 25f, -4f, 24f, V(3.5f, 1.3f));
            // 서남쪽 고원의 옛 문과 식은 용암
            Lodge(site, PlaceKit.BasaltGate, -20f, -20f, 24f, V(4.9f, 1.9f));
            Lodge(site, PlaceKit.LavaLump, -24f, -26f, 0f, V(1.8f, 1.7f));
            Lodge(site, PlaceKit.LavaLump, -19f, -25f, 130f, V(1.8f, 1.7f));
            // 분화구 앞 비탈로 흘러내리다 굳은 것
            Lodge(site, PlaceKit.LavaLump, 2f, 20f, 60f, V(1.8f, 1.7f));
            Lodge(site, PlaceKit.LavaLump, -3f, 18.6f, 200f, V(1.8f, 1.7f));
            Lodge(site, PlaceKit.LavaLump, 5f, 22.4f, 310f, V(1.8f, 1.7f));
            Put(site, "DragonRibs", -28f, -16f, 8f, new Vector3(6f, 2f, 2.2f), m => Landmarks.GiantRibs(m, Hex("8E857E"), 6), 0f, 1.3f);
            Put(site, "MineCart", 38.6f, 20f, 30f, new Vector3(2.2f, 1.4f, 1.2f), Landmarks.MineCart);
            Put(site, "Crates", 42f, 20f, 12f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Put(site, "RowBoat", -3f, -32f, 30f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Shade(Structures.Wood, 0.7f)), 0.05f);
            Put(site, "Signpost", -7f, -19f, 0f, new Vector3(0.4f, 1.6f, 0.4f), m => Landmarks.Signpost(m, 19));
            Put(site, "RuinedWall", 21f, -20f, 8f, new Vector3(5.6f, 2f, 0.8f), m => Structures.Masonry(m, Vector3.zero, 5.6f, 2.8f, 0.7f, Stone, 73, 0.5f));
            Put(site, "Trilithon", 44f, -14f, -20f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.6f, Stone, 41));
            Put(site, "Watchtower", -54f, -34f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 6.4f, Stone, 46), 0f, 0.9f);
            Sea(site, 14);
        }

        // 바라는 자리에서 가장 가까운 빈자리에 PlaceKit의 부품을 놓고, 소품이 겹쳐 나지 않게 자리를 적어 둔다
        private static void Lodge(IslandSite site, Func<Transform, Vector3, float, GameObject> make, float x, float z, float yaw, Vector2 size)
        {
            if (IsleLayout.Of(site.Plan).FindOpen(site.Plan, V(x, z), Mathf.Max(size.x, size.y) * 0.5f) is not { } at) return;
            make(site.Root, site.Plan.OnGround(at), yaw);
            site.Plan.Obstacles.Add(new Obstacle { Center = at, Half = size * 0.5f, Yaw = yaw });
        }

        // 화구에 고인 용암
        private static void BuildCrater(IslandSite site)
        {
            float level = IsleLayout.Of(site.Plan).HeightOf("U") + BowlRise + 0.6f;
            GameObject crater = BuildKit.Model(site.Root, "CraterLava", site.MeshName("CraterLava"), new Vector3(Crater.x, level, Crater.y), 0f, m => m.Blob(Vector3.zero, new Vector3(2.4f, 0.3f, 2.4f), Color.white, Color.white, 3, 0.05f, 4));
            crater.GetComponent<Renderer>().sharedMaterial = BuildKit.LavaLake;
            BuildKit.NoShadow(crater);
        }
    }
}
