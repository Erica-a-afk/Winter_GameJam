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
    public class DesertRecipe : IsleRecipe
    {
        public override string Name => "Desert";
        public override int Order => 2;
        public override OrbTheme Orb => OrbTheme.Desert;
        public override Color Glass => Hex("F2E4CC");
        public override Color Stone => Structures.Sandstone;
        public override string Soft => "DryGrass";
        public override IslandPlan Plan() => DesertIsle.Plan();
        public override void Build(IslandSite site) => DesertIsle.Build(site);
        public override void Dress(OrbWorlds world, OrbTheme theme) => DesertPieces.Dress(world, theme);
    }

    /// <summary>
    /// 둘째 섬. 붉은 고원 사이로 협곡이 갈라져 있고, 바닥에는 오아시스가 있다.
    /// 평야 구슬로 동쪽 메사를 올라 사막 구슬을 얻고, 사막 구슬로 그 끝의 높은 곶을 열어 강으로 던진다.
    /// </summary>
    public static class DesertIsle
    {
        private static readonly Color Sand = Structures.Sandstone, Red = Hex("B9825A");
        // 고원 위의 피라미드가 서면 좋을 자리
        private static readonly Vector2 Pyramid = V(42f, 46f);


        public static IslandPlan Plan()
        {
            var plan = new IslandPlan
            {
                Name = "Orb_Desert", Theme = "Island_Desert", Density = 2.3f, Seed = 21, BaseHeight = PlainIsle.Ground, CoastNoise = 2.4f, Dunes = 0.34f,
                BeachIn = V(2f, -22f), BeachOut = V(3f, -32.4f), BeachHalfWidth = 9f, BeachFlare = 3.2f,
                Colors = new Palette
                {
                    SandDry = Hex("DCC08E"), SandWet = Hex("A07E57"), Rock = Hex("7E4D3A"), RockLight = Hex("BC8357"), Mud = Hex("8A6446"),
                    GroundA = Hex("B07F4B"), GroundB = Hex("C4965C"), GroundC = Hex("D6B079"), Path = Hex("B58D60"), GrassDark = Hex("7E7040"), GrassLight = Hex("C2AD6C")
                }
            };

            IsleLayout.Of(plan).Shape(plan);
            foreach (Vector2 spot in DesertPieces.Spots) plan.Flats.Add(new Vector3(spot.x, spot.y, 1.6f));
            plan.Finish();
            return plan;
        }

        public static void Build(IslandSite site)
        {
            BuildPyramid(site);
            Water(site);
            BuildSouth(site);
            BuildHeights(site);
            Sea(site, 15);
        }

        // ---------------------------------------------------------------- 고원의 계단 피라미드

        private static void BuildPyramid(IslandSite site)
        {
            const float side = 25f, step = 1.12f, shrink = 1.62f;
            // 넓은 자리가 있으면 크게, 없으면 줄여서 짓는다
            float scale = 0.8f;
            Vector2? spot = null;
            while (scale > 0.3f && (spot = IsleLayout.Of(site.Plan).FindOpen(site.Plan, Pyramid, side * 0.5f * scale, 40f)) == null) scale -= 0.05f;
            if (spot is not { } at) return;
            GameObject pyramid = site.Place("StepPyramid", at.x, at.y, 0f, m =>
            {
                for (int tier = 0; tier < 14; tier++)
                {
                    float half = side * 0.5f - tier * shrink * 0.5f, y = tier * step;
                    int count = Mathf.Max(2, Mathf.RoundToInt(half * 2f / 1.7f));
                    for (int face = 0; face < 4; face++)
                    {
                        Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                        for (int i = 0; i < count; i++)
                        {
                            float x = -half + (i + 0.5f) * half * 2f / count;
                            // 남쪽 계단이 지나는 자리와, 세월에 떨어져 나간 돌
                            if ((face == 2 && Mathf.Abs(x) < 1.7f) || (tier > 1 && (i * 7 + tier * 11 + face * 5) % 23 == 0)) continue;
                            m.Slab(turn * new Vector3(x, y + step * 0.5f - 0.1f, half - 0.75f), new Vector3(half * 2f / count * 0.985f, step * 1.02f, 1.5f), face * 90f, Shade(Color.Lerp(Sand, Hex("B07F52"), (i * 3 + tier) % 5 * 0.2f), 0.84f + (i * 5 + tier * 3 + face) % 6 * 0.045f), tier * 200 + face * 50 + i, 0.1f, 0.05f);
                        }
                    }
                }

                // 꼭대기까지 곧게 오르는 계단과 양옆 난간
                for (int i = 0; i < 42; i++)
                {
                    float t = i / 42f;
                    m.Slab(new Vector3(0f, t * 14f * step - 0.05f, -side * 0.5f - 0.1f + t * 14f * shrink * 0.5f), new Vector3(2.9f, 0.4f, 0.62f), 0f, Shade(Hex("D3AE7C"), 0.86f + i % 4 * 0.05f), i + 4000, 0.04f, 0.02f);
                    if (i % 3 == 0)
                        for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 1.7f, t * 14f * step + 0.2f, -side * 0.5f - 0.1f + t * 14f * shrink * 0.5f), new Vector3(0.6f, 1.3f, 1.1f), 0f, Shade(Sand, 1.02f), i + 5000 + s, 0.08f, 0.04f);
                }

                // 꼭대기의 작은 사당
                for (int k = 0; k < 4; k++) m.Tube(new Vector3(k % 2 * 2f - 1f, 14f * step - 0.6f, k / 2 * 2f - 1f), new Vector3(k % 2 * 2f - 1f, 14f * step + 1.9f, k / 2 * 2f - 1f), 0.22f, 0.18f, 10, Shade(Sand, 1.08f), Shade(Sand, 1.12f));
                m.Slab(new Vector3(0f, 14f * step + 2.1f, 0f), new Vector3(3f, 0.45f, 3f), 0f, Shade(Sand, 1.05f), 6001, 0.08f, 0.04f);
                m.Slab(new Vector3(0f, 14f * step + 2.6f, 0f), new Vector3(1.8f, 0.6f, 1.8f), 0f, Hex("D2A24A"), 6002, 0.08f, 0.02f);
            });
            pyramid.transform.localScale = Vector3.one * scale;
            site.Block(pyramid, Vector3.up * 3f, new Vector3(side, 6f, side));
            site.Plan.Obstacles.Last().Half *= scale;
            for (int s = -1; s <= 1; s += 2) Put(site, "Obelisk", at.x + s * 5f, at.y - side * scale * 0.5f - 3f, 0f, new Vector3(1.5f, 5f, 1.5f), m => Structures.Obelisk(m, 7f, Sand, 5 + s));
        }

        // ---------------------------------------------------------------- 협곡 바닥: 해변, 기둥길, 오아시스의 대상들

        private static void BuildSouth(IslandSite site)
        {
            // 해변에서 받침까지 늘어선 부러진 기둥길
            Vector2[] road = { V(3.6f, -29f), V(12f, -29f), V(1.4f, -25f), V(12f, -25f), V(-7f, -24f), V(5f, -17f) };
            for (int i = 0; i < road.Length; i++)
            {
                int index = i;
                bool isBroken = i % 3 != 0;
                Put(site, "Pillar", road[i].x, road[i].y, i * 40f, new Vector3(1.5f, 3f, 1.5f), m => Structures.Pillar(m, isBroken ? 2f + index % 2 * 1.4f : 5f, 0.6f, Sand, isBroken, 20 + index));
            }

            // 모래에서 솟은 거대한 돌손과 짐승 뼈
            Put(site, "BuriedHand", -36f, -20.6f, 24f, new Vector3(2.6f, 3f, 2f), m => Landmarks.BuriedHand(m, Sand), -0.3f, 2f);
            Put(site, "GiantRibs", 46f, -14f, -10f, new Vector3(6f, 2f, 3f), m => Landmarks.GiantRibs(m, Hex("DCCFB4"), 6), 0f, 1.5f);
            Put(site, "RowBoat", 18f, -34f, -40f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Structures.WoodLight), 0.05f);
            Put(site, "Signpost", 12.6f, -28f, 10f, new Vector3(0.4f, 1.6f, 0.4f), m => Landmarks.Signpost(m, 5));
            Put(site, "Tent", 34f, -22f, -36f, new Vector3(3f, 2f, 3.2f), m => Landmarks.Tent(m, 3f, 3.2f, true));
            Put(site, "Tent", 38f, -17.4f, 24f, new Vector3(2.6f, 2f, 2.8f), m => Landmarks.Tent(m, 2.6f, 2.8f, false));
            Put(site, "Campfire", 36f, -19f, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire);
            Put(site, "Crates", 40f, -20.8f, 14f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Put(site, "MineCart", 22f, 8f, -30f, new Vector3(2.2f, 1.4f, 1.2f), Landmarks.MineCart);
            // 옛 도시의 무너진 담
            for (int i = 0; i < 3; i++) Put(site, "BrokenWall", -20f - i * 6.6f, -26f + i % 2 * 1.4f, 12f - i * 14f, new Vector3(5.4f, 1.8f, 0.8f), m => Structures.Masonry(m, Vector3.zero, 5.4f, 2.6f, 0.7f, Sand, 81 + i, 0.4f));
            // 오아시스 북쪽에 짐을 푼 대상과, 모래에 묻힌 신전 터
            Lodge(site, PlaceKit.NomadTent, 13f, 13f, 200f, V(4.3f, 3.6f));
            Lodge(site, PlaceKit.BrokenCart, -6f, 16f, 30f, V(3f, 2.8f));
            Lodge(site, PlaceKit.BuriedColumns, -7f, 7f, 12f, V(4.9f, 2.9f));
            Lodge(site, PlaceKit.FallenColumn, -3f, 21f, 50f, V(1.9f, 1.4f));
            // 서쪽 고원의 남쪽과 동쪽 단의 광산 길
            Lodge(site, PlaceKit.BuriedColumns, -42f, -14f, -20f, V(4.9f, 2.9f));
            Lodge(site, PlaceKit.RockGate, -30f, -18f, 10f, V(4.7f, 2.1f));
            Lodge(site, PlaceKit.RailPile, 24f, 6f, 24f, V(1.9f, 1.6f));
        }

        // 바라는 자리에서 가장 가까운 빈자리에 PlaceKit의 부품을 놓고, 소품이 겹쳐 나지 않게 자리를 적어 둔다
        private static void Lodge(IslandSite site, Func<Transform, Vector3, float, GameObject> make, float x, float z, float yaw, Vector2 size)
        {
            if (IsleLayout.Of(site.Plan).FindOpen(site.Plan, V(x, z), Mathf.Max(size.x, size.y) * 0.5f) is not { } at) return;
            make(site.Root, site.Plan.OnGround(at), yaw);
            site.Plan.Obstacles.Add(new Obstacle { Center = at, Half = size * 0.5f, Yaw = yaw });
        }

        // ---------------------------------------------------------------- 메사 위의 무덤 터, 심장, 동쪽 곶

        private static void BuildHeights(IslandSite site)
        {
            IsleLayout layout = IsleLayout.Of(site.Plan);
            Ring(site, "Pillar", layout.Heart, 7f, 10, new Vector3(1.4f, 3f, 1.4f), (m, i) => Structures.Pillar(m, i % 3 == 1 ? 2.4f : 5.4f, 0.6f, Sand, i % 3 == 1, 61 + i));
            if (layout.Treasure is { } tomb) Ring(site, "Pillar", tomb, 5f, 8, new Vector3(1.5f, 4f, 1.5f), (m, i) => Structures.Pillar(m, i % 3 == 2 ? 2.2f : 5.4f, 0.62f, Red, i % 3 == 2, 100 + i));
            Put(site, "Obelisk", -40f, 4f, 20f, new Vector3(1.4f, 4f, 1.4f), m => Structures.Obelisk(m, 6f, Red, 13));
            Put(site, "Trilithon", -40f, 20f, -20f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.4f, 3.6f, Sand, 77));
            Put(site, "FallenPillar", -4f, 38f, 70f, new Vector3(1f, 1f, 4.6f), m => Structures.FallenPillar(m, Sand, 63));
            Put(site, "Watchtower", 74f, 4f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 7f, Sand, 41));
        }
    }
}
