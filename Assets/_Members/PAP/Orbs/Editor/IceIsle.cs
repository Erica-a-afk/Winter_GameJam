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
        public override void Dress(OrbWorlds world, OrbTheme theme) => IcePieces.Dress(world, theme);
    }

    /// <summary>
    /// 넷째 섬. 움푹한 눈 골짜기를 삼면의 빙벽이 내려다본다.
    /// 강 구슬로 서쪽 빙벽에 올라 사막 구슬로 얼음 구슬을 얻고, 얼음 구슬로 북쪽의 높은 곶을 열어 화산 섬으로 던진다.
    /// </summary>
    public static class IceIsle
    {
        private static readonly Color Stone = Hex("8FA3B2");
        private static readonly Color Ice = Hex("9CC3D6"), PaleIce = Hex("CFE6F2"), Snow = Hex("DDE7EF");

        public static IslandPlan Plan()
        {
            var plan = new IslandPlan
            {
                Name = "Orb_Ice", Theme = "Island_Ice", Density = 1.8f, Seed = 26, BaseHeight = PlainIsle.Ground, CoastNoise = 2.9f,
                BeachIn = V(7f, -24f), BeachOut = V(9.6f, -34f), BeachHalfWidth = 8.4f, BeachFlare = 3f,
                Colors = new Palette
                {
                    SandDry = Hex("AEB9C2"), SandWet = Hex("6F8091"), Rock = Hex("4F7191"), RockLight = Hex("A5C6DA"),
                    GroundA = Hex("A4BCD0"), GroundB = Hex("C2D3E0"), GroundC = Hex("DDE6EC"), Path = Hex("93A8B8"), GrassDark = Hex("7C939C"), GrassLight = Hex("C5D3D6")
                }
            };

            IsleLayout.Of(plan).Shape(plan);
            plan.Finish();
            return plan;
        }

        public static void Build(IslandSite site)
        {
            IsleLayout layout = IsleLayout.Of(site.Plan);
            // 층 사이 벼랑에 얼어붙은 폭포. 네모난 바위기둥이 줄지은 벽을 끊어 빙하 골처럼 보이게 한다
            Icefall(site, 15.6f, 7.3f, 5.6f, 6.6f, 3);
            Icefall(site, 28.6f, 7.3f, 7.4f, 6.8f, 8);
            Icefall(site, -27f, -17.4f, 5f, 3.4f, 14);
            // 동쪽 골짜기: 얼음판에 붙들린 배와 그것을 뒤지는 사냥꾼들의 야영지
            Lodge(site, PlaceKit.IceBow, 26f, -5f, 24f, V(6.6f, 5.6f), at => FrozenPool(site, at));
            Lodge(site, PlaceKit.HunterTent, 19f, 1f, -24f, V(3.8f, 3.8f));
            Lodge(site, PlaceKit.HideFrame, 22f, 2.4f, 12f, V(1.8f, 1.2f));
            Lodge(site, PlaceKit.Sled, 20.6f, -2.6f, 34f, V(1.9f, 1f));
            Lodge(site, PlaceKit.WhaleRibs, 33f, 2f, 16f, V(4.8f, 3.6f));
            // 골짜기를 따라 선 얼음 기둥과 구슬을 둘러싼 수정들
            Vector2[] pillars = { V(13f, 14f), V(17f, 24f), V(34f, 24f), V(24f, 30f), V(-22f, 24f), V(-31f, 24f), V(-34f, -4f), V(28f, -14f), V(50f, -8f), V(56f, 8f), V(-24f, -20f), V(22f, -20f), V(-40f, 6f), V(-54f, 40f) };
            for (int i = 0; i < pillars.Length; i++) Put(site, "IcePillar", pillars[i].x, pillars[i].y, i * 40f, new Vector3(1.7f, 3f, 1.7f), m => Structures.IcePillar(m, 3.4f + i % 4 * 1.3f, 20 + i), 0f, 1.2f);
            if (layout.Treasure is { } treasure) Ring(site, "IcePillar", treasure, 4.8f, 8, new Vector3(1.5f, 3f, 1.5f), (m, i) => Structures.IcePillar(m, 2.6f + i % 3, 60 + i));
            Ring(site, "Pillar", layout.Heart, 6.6f, 9, new Vector3(1.4f, 3f, 1.4f), (m, i) => Structures.Pillar(m, i % 2 == 0 ? 4.6f : 2.2f, 0.56f, Shade(Stone, 1.1f), i % 2 == 1, 70 + i));
            // 사람들이 살던 자리와 옛 문돌
            Put(site, "Igloo", 10f, -24.6f, 20f, new Vector3(4.6f, 2.4f, 4.6f), Landmarks.Igloo);
            Put(site, "Igloo", -30f, -22f, -50f, new Vector3(4.6f, 2.4f, 4.6f), Landmarks.Igloo);
            Put(site, "FishingSpot", -36f, -24f, 0f, new Vector3(1.6f, 1f, 1.6f), Landmarks.FishingSpot);
            Put(site, "Campfire", -27f, -20f, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire);
            Put(site, "Crates", 9.6f, -28f, 34f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Put(site, "Signpost", 7.4f, -25f, 6f, new Vector3(0.4f, 1.6f, 0.4f), m => Landmarks.Signpost(m, 14));
            Put(site, "Trilithon", -30f, 28f, 24f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.6f, Stone, 31));
            Put(site, "Watchtower", -58f, 40f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 6.4f, Stone, 36));
            Sea(site, 13);
            Floes(site);
        }

        // 바라는 자리에서 가장 가까운 빈자리에 PlaceKit의 부품을 놓고, 소품이 겹쳐 나지 않게 자리를 적어 둔다
        private static void Lodge(IslandSite site, Func<Transform, Vector3, float, GameObject> make, float x, float z, float yaw, Vector2 size, Action<Vector2> prepare = null)
        {
            if (IsleLayout.Of(site.Plan).FindOpen(site.Plan, V(x, z), Mathf.Max(size.x, size.y) * 0.5f) is not { } at) return;
            make(site.Root, site.Plan.OnGround(at), yaw);
            prepare?.Invoke(at);
            site.Plan.Obstacles.Add(new Obstacle { Center = at, Half = size * 0.5f, Yaw = yaw });
        }

        // 배를 붙든 얼음판. 땅에 깔려 있어 밟고 지나갈 수 있다
        private static void FrozenPool(IslandSite site, Vector2 middle)
        {
            GameObject pool = site.Place("FrozenPool", middle.x, middle.y, 0f, m =>
            {
                for (int ring = 0; ring < 3; ring++)
                {
                    int count = 5 + ring * 5;
                    for (int i = 0; i < count; i++)
                    {
                        float angle = (i + ring * 0.4f) * Mathf.PI * 2f / count, reach = 0.7f + ring * 1.05f;
                        m.Slab(new Vector3(Mathf.Cos(angle) * reach, 0.02f, Mathf.Sin(angle) * reach * 0.86f), new Vector3(1.24f, 0.1f, 1.16f), i * 67f, Color.Lerp(Ice, PaleIce, (i * 3 + ring) % 5 * 0.2f), ring * 20 + i, 0.03f, 0.12f);
                    }
                }
            });
            BuildKit.NoShadow(pool);
        }

        // 벼랑에 붙어 얼어붙은 폭포. 굵은 얼음 줄기들이 위에서 흘러내려 밑에서 퍼진다. 자리는 벼랑 밑이고 앞은 -z다
        private static void Icefall(IslandSite site, float x, float z, float width, float height, int seed)
        {
            GameObject fall = site.Place("Icefall", x, z, 0f, m =>
            {
                var random = new System.Random(seed);
                int count = Mathf.RoundToInt(width * 3.2f);
                for (int i = 0; i < count; i++)
                {
                    // 양옆은 짧게 끊겨 고드름으로 매달리고 가운데는 바닥까지 닿는다
                    float t = (i + 0.5f) / count, side = Mathf.Abs(t * 2f - 1f), at = (t - 0.5f) * width + Range(random, -0.12f, 0.12f), front = Range(random, -0.35f, 0.15f) - (1f - side) * 0.45f;
                    float foot = side > 0.72f || random.Next(6) == 0 ? height * Range(random, 0.25f, 0.55f) : -0.2f, thick = Range(random, 0.2f, 0.36f);
                    var line = new List<Vector3> { new Vector3(at * 0.9f, height + 0.1f, 1.7f), new Vector3(at * 0.92f, height + 0.06f, 0.9f + front * 0.3f) };
                    for (int k = 1; k <= 7; k++)
                    {
                        float down = k / 7f;
                        line.Add(new Vector3(Mathf.Lerp(at * 0.94f, at * 1.06f, down) + Mathf.Sin(down * 9f + i) * 0.04f, Mathf.Lerp(height - 0.1f, foot, down), 0.62f + front - down * (foot < 0f ? 0.75f : 0.15f)));
                    }

                    bool isHanging = foot > 0f;
                    int lump = i;
                    m.Bar(line, u => thick * (isHanging ? Mathf.Lerp(1.05f, 0.04f, Mathf.Clamp01((u - 0.3f) / 0.7f)) : 0.85f + 0.16f * Mathf.Sin(u * 17f + lump) + u * u * 0.55f), Color.Lerp(Ice, PaleIce, Range(random, 0f, 0.9f)), 8);
                }

                // 밑에 떨어져 쌓인 얼음과 눈
                for (int i = 0; i < width * 2.6f; i++)
                {
                    float size = Range(random, 0.24f, 0.58f);
                    var block = new Chunk(new Vector3(Range(random, -width * 0.52f, width * 0.52f), size * 0.3f, Range(random, -1.3f, -0.5f)), new Vector3(size, size * 0.8f, size * 0.85f), Quaternion.Euler(Range(random, -16f, 16f), i * 47f, Range(random, -16f, 16f)), seed * 30 + i, 8, 8);
                    block.Draw(m, Color.Lerp(Ice, PaleIce, Range(random, 0.1f, 0.8f)), i);
                    block.Cover(m, Snow, 0.8f, 0.04f, 1f, i);
                }
            });
            site.Block(fall, new Vector3(0f, height * 0.5f, 0.2f), new Vector3(width, height, 2.6f));
        }

        // 둘레 바다에 떠 있는 유빙
        private static void Floes(IslandSite site)
        {
            var random = new System.Random(8);
            BuildKit.Model(site.Root, "IceFloes", site.MeshName("IceFloes"), Vector3.zero, 0f, m =>
            {
                for (int i = 0, done = 0; i < 400 && done < 46; i++)
                {
                    Vector2 at = V(Range(random, -72f, 72f), Range(random, -58f, 58f));
                    if (site.Plan.Inland(at) > -3f || site.Plan.Inland(at) < -13f || site.Plan.SocketInside(at) > -3f || Vector2.Distance(at, site.Plan.BeachOut) < 11f || !Straits.IsOwnSea(site.Plan, at, 2f) || site.Plan.Calm.Any(strait => Vector2.Distance(strait, at) < 9f)) continue;
                    float size = Range(random, 1.2f, 3.4f);
                    m.Slab(new Vector3(at.x, 0.06f, at.y), new Vector3(size, 0.6f, size * Range(random, 0.6f, 1f)), Range(random, 0f, 180f), Color.Lerp(Hex("B7D3E2"), Hex("EAF2F6"), Range(random, 0f, 1f)), i, 0.16f, 0.2f);
                    done++;
                }
            });
        }
    }
}
