using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>
    /// 섬별 배치.
    /// 흐름: 강에서 항아리 집기 → 평지에서 벽과 바람개비 연습 → 강에서 물 배우기와 둑 → 사막 물로 평지의 물통 문과 얼음 다리
    /// → 얼음으로 사막 피라미드와 화산의 용암 길 → 용암을 들고 강의 모루 문, 그리고 강, 평지, 사막, 얼음의 봉화.
    /// </summary>
    public static partial class GimmickBuilder
    {
        // ---------------------------------------------------------------- 평지

        private static void Plains(IslandSite site)
        {
            Color stone = Structures.Stone;
            // 시작 초원: 버려진 농가
            House(site, -19.6f, -14.6f, 12f, 5);
            Put(site, "Well", -24.8f, -19.4f, 0f, 1.6f, 2f, 2f, Structures.Well);
            Put(site, "Cart", -40.4f, -12.2f, 28f, 1.5f, 2.8f, 1.7f, Structures.Cart);
            Put(site, "Signpost", -44.4f, -13.8f, 10f, 1.6f, 0.4f, 0.4f, m => Landmarks.Signpost(m, 3));
            Fences(site, new Vector3(-41f, -21f, 6f), new Vector3(-26.8f, -23.4f, -8f), new Vector3(-22f, -20.4f, -24f));

            // 농장: 밀밭과 허수아비, 벌통, 헛간
            House(site, -42.6f, 7.4f, -8f, 9);
            Put(site, "Scarecrow", -50.6f, 7.4f, 8f, 1.8f, 0.5f, 0.5f, Landmarks.Scarecrow);
            Put(site, "Beehives", -53.4f, 1.2f, -14f, 1.2f, 2.8f, 0.9f, Landmarks.Beehives);
            Put(site, "Well", -46.6f, -1.8f, 20f, 1.6f, 2f, 2f, Structures.Well);
            Put(site, "Cart", -38.6f, -1.6f, -16f, 1.5f, 2.8f, 1.7f, Structures.Cart);
            Fences(site, new Vector3(-53.4f, 4.6f, 4f), new Vector3(-48.2f, 4.7f, -2f), new Vector3(-54f, 11.4f, 12f), new Vector3(-49f, 11.2f, -6f));
            Transform crops = BuildKit.Child(site.Root, "WheatField", Vector3.zero);
            for (int x = 0; x < 13; x++)
            {
                for (int z = 0; z < 8; z++)
                {
                    var at = V(-55.6f + x * 0.72f + z % 2 * 0.2f, 5.6f + z * 0.66f);
                    if (site.Plan.Inland(at) < 1.4f || site.Plan.IsBlocked(at, 0.35f)) continue;
                    Grow(site, crops, "Wheat", at, 0.9f + (x * 5 + z * 3) % 7 * 0.05f, (x * 7 + z * 11) % 5 * 8f - 16f);
                }
            }

            // 거석 언덕: 둥글게 선 돌
            for (int i = 0; i < 7; i++)
            {
                float angle = (i * 45f + 23f) * Mathf.Deg2Rad;
                Put(site, "Menhir", -39.5f + Mathf.Cos(angle) * 3.1f, 20f + Mathf.Sin(angle) * 2.9f, -angle * Mathf.Rad2Deg + 90f, 2.4f, 1f, 0.8f, m => Structures.Menhir(m, 2.1f + i % 3 * 0.55f, 20 + i));
            }

            // 과수원, 연못, 무너진 망루
            Transform orchard = BuildKit.Child(site.Root, "Orchard", Vector3.zero);
            Vector2[] trees = { V(42.6f, 2.2f), V(53f, 1.8f), V(56.6f, -1.4f), V(52f, -3.4f), V(47.6f, -0.8f), V(56.4f, -6f), V(39f, -5.8f), V(43.4f, -8f), V(34.6f, -5f) };
            for (int i = 0; i < trees.Length; i++)
            {
                Grow(site, orchard, "Tree_Autumn", trees[i], 0.8f + i % 3 * 0.1f, i * 50f);
                site.Plan.Obstacles.Add(new Obstacle { Center = trees[i], Half = Vector2.one * 0.45f });
            }

            Put(site, "Crates", 50.2f, -0.6f, -12f, 1.5f, 2.4f, 1.2f, Structures.Crates);
            Put(site, "Watchtower", 36.4f, 18.2f, 0f, 4f, 3.7f, 3.7f, m => Landmarks.Watchtower(m, 5.4f, stone, 12));
            Put(site, "Signpost", 31.4f, -3.4f, -8f, 1.6f, 0.4f, 0.4f, m => Landmarks.Signpost(m, 7));
            // 물은 강과 사막에만 있다. 여기 못은 말라서 배가 바닥에 주저앉아 있다
            Put(site, "RowBoat", 48.8f, 7f, 64f, 0.8f, 1.5f, 3.6f, m => Landmarks.RowBoat(m, Structures.WoodLight), 0.05f);

            // 봉화 언덕의 폐허
            for (int s = -1; s <= 1; s += 2) Put(site, "ShrinePillar", 27.6f + s * 3.4f, 13.2f, 0f, 3f, 1.2f, 1.2f, m => Structures.Pillar(m, 2.6f + s * 0.8f, 0.42f, stone, s < 0, 7 + s));
            Put(site, "BrokenWall", 17.6f, 16.4f, 20f, 1.8f, 4.4f, 0.7f, m => Structures.Masonry(m, Vector3.zero, 4.4f, 1.9f, 0.6f, stone, 44, 0.4f));
            Put(site, "FallenPillar", 19.6f, 19f, -18f, 1f, 4.6f, 1f, m => Structures.FallenPillar(m, stone, 18));
            Lanterns(site, stone, V(-33.2f, -11f), V(-26.8f, -11f), V(-38f, -24f), V(-28.4f, 5.4f));

            // 사막 물가까지 뚫린 굴. 여기서 깨야 양쪽이 열리고, 그 뒤로는 던진 항아리를 바로 따라간다
            ThinIce.Burrow(site, "Cove", IslandPlans.PlainsBurrow, Hex("54555A"), Hex("7A786F"));

            // 금 간 벽
            Transform wall = BuildKit.Child(site.Root, "CrackedWall", new Vector3(-30f, IslandPlans.Ground, -7.4f));
            Rubble rubble = site.CrackedStone(wall, "Stones", 4.8f, 3.6f, 0.9f, V(0.25f, 1.75f), Hex("A8977C"), 4);
            BuildKit.SetFields(wall.gameObject.AddComponent<CrackedWall>(), ("rubble", rubble), ("zone", site.Zone("Field")));

            // 항아리가 놓인 강의 돌바닥과 똑같은 빈 돌바닥이 바다 건너 마주 보고 있고, 거기서 디딤돌이 금 간 벽까지 이어진다
            StoneRing(site, V(-34f, -24.4f));
            Reliefs.Lane(site, V(-34f, -28f), V(-34f, -26.6f));
            Reliefs.Lane(site, V(-34f, -22.2f), V(-32.4f, -16f), V(-30f, -12.4f), V(-30f, -9.2f));
            Reliefs.Statue(site, V(-31f, -25f), 180f, stone);
            Reliefs.ThrowTale(site, V(-36.2f, -13.4f), -6f, Hex("9C978C"));
            Reliefs.HoledWall(site, V(-24.2f, -12f), 4f, Hex("A8977C"));

            // 바로 옆 언덕으로 오르는 낮은 바람개비
            JarDevices.Pinwheel(site, V(-18.6f, 6f), V(-19.4f, 9.4f), V(-13f, 6f), "Hill", stone);
            JarDevices.DryBasin(site, V(-23.6f, 8.6f), stone);
            // 골짜기 건너편에 선 바람개비가 도는 동안만 도개교가 내려온다. 그 안에 건너가 발판을 밟아야 고정된다
            Crossings.Drawbridge(site, site.Plan.Passages[1], IslandPlans.BridgeWheel, IslandPlans.BridgeLatch, site.Zone("Ledge"), stone);
            // 둔덕 위에서 맞히면 초원 쪽으로 넘어져, 물가까지 곧장 걸어갈 지름길이 된다
            Crossings.FallingStone(site, site.Plan.Passages[2], 1.2f, 7.2f, site.Zone("Ledge"), stone, 17);

            // 사막 물가 바로 맞은편의 문. 물통에 구멍이 있어 물은 새어 버리고, 얼음을 넣어야 열린 채로 남는다
            BucketGates.Create(site, IslandPlans.CoveGate, 0f, 6.8f, true, site.Zone("East"), stone);
            JarDevices.Beacon(site, IslandPlans.PlainsBeacon, stone);
        }

        // ---------------------------------------------------------------- 사막

        private static void Desert(IslandSite site)
        {
            Color sand = Structures.Sandstone;
            // 해변의 거대 석상과 서쪽 신전 터
            // 평지 물가에서 뚫고 나오는 굴. 이쪽에서는 깨지지 않는다
            ThinIce.Burrow(site, "Cove", IslandPlans.DesertBurrow, Hex("9A6243"), Hex("7E4D3A"), true);
            Put(site, "Colossus", -9f, -20.6f, 14f, 6f, 7.2f, 3.2f, Structures.Colossus, -0.4f);
            for (int i = 0; i < 6; i++)
                Put(site, "TemplePillar", -25.6f - i % 3 * 4.6f, -9f + i / 3 * 6f, i * 9f, 4f, 1.5f, 1.5f, m => Structures.Pillar(m, 4.4f - i * 7 % 5 * 0.7f, 0.5f, sand, i % 2 == 1, 40 + i));
            Put(site, "FallenPillar", -32f, -6f, -34f, 1f, 4.6f, 1f, m => Structures.FallenPillar(m, sand, 8));
            Put(site, "TempleWall", -31f, -0.6f, 0f, 3.6f, 11f, 0.9f, m => Structures.Masonry(m, Vector3.zero, 11f, 3.8f, 0.8f, sand, 61, 0.3f));
            foreach (Vector3 spot in new[] { new Vector3(35.4f, -22f, 4.6f), new Vector3(39f, -16.4f, 3.4f), new Vector3(-35f, 18.6f, 3.8f) })
                Put(site, "Obelisk", spot.x, spot.y, 0f, 5f, 1.7f, 1.7f, m => Structures.Obelisk(m, spot.z, sand, 5));

            // 동쪽 폐허와 모래에 묻힌 돌 손
            Put(site, "EastRuin", 37.4f, -3f, -8f, 2.4f, 6f, 0.9f, m => Structures.Masonry(m, Vector3.zero, 6f, 2.6f, 0.8f, sand, 71, 0.4f));
            GameObject gate = site.Place("EastGate", 42.6f, -9.4f, -4f, m => Structures.Trilithon(m, 3.2f, 3.2f, sand, 75));
            for (int s = -1; s <= 1; s += 2) site.Block(gate, new Vector3(s * 1.6f, 1.5f, 0f), new Vector3(1f, 3.2f, 1f));
            Put(site, "BuriedHand", 46.6f, -13.2f, -24f, 3f, 2.4f, 1f, m => Landmarks.BuriedHand(m, sand), -0.3f);

            // 상인들이 떠난 야영지
            Put(site, "Tent", -11.6f, 22.8f, 30f, 2f, 3f, 3.2f, m => Landmarks.Tent(m, 3f, 3.2f, true));
            Put(site, "Tent", -15.4f, 24.8f, -24f, 2f, 2.6f, 2.8f, m => Landmarks.Tent(m, 2.6f, 2.8f, false));
            Put(site, "Campfire", -14.6f, 21.4f, 0f, 0.5f, 1.2f, 1.2f, Landmarks.Campfire);
            Put(site, "Crates", -11.6f, 27.6f, -30f, 1.5f, 2.4f, 1.2f, Structures.Crates);
            Put(site, "Cart", -7.6f, 26.4f, 24f, 1.5f, 2.8f, 1.7f, Structures.Cart);

            // 평지 쪽 곶
            Put(site, "FallenPillar", 14.6f, 31.6f, 30f, 1f, 4.6f, 1f, m => Structures.FallenPillar(m, sand, 21));
            Put(site, "Pillar", 16.8f, 28f, 0f, 3f, 1.4f, 1.4f, m => Structures.Pillar(m, 3f, 0.48f, sand, true, 47));
            Put(site, "Pillar", -3.6f, 31.4f, 20f, 3f, 1.4f, 1.4f, m => Structures.Pillar(m, 2.2f, 0.48f, sand, true, 49));
            Put(site, "Signpost", -11f, 15.4f, -12f, 1.6f, 0.4f, 0.4f, m => Landmarks.Signpost(m, 9));

            // 강물이 들어오면 평지를 마주 보는 물가 바로 옆 샘이 차오른다
            SpringCurb(site, sand);
            // 강에서 던져 맞히면 도랑 위로 쓰러져, 곶에 떨어진 항아리를 가지러 갈 다리가 되는 죽은 나무
            Crossings.DeadTree(site, site.Plan.Passages[1], site.Zone("Cape"));

            // 얼음 쪽 곶에서 평지 쪽 물가로 곧장 건너가는 지름길. 남쪽 강기슭의 높은 돌기둥을 넘어뜨린다
            Crossings.FallingStone(site, site.Plan.Passages[2], 0.9f, 8.6f, site.Zone("North"), sand, 29);

            // 모래 늪
            Vector2 center = IslandPlans.Mire;
            GameObject mire = site.Pool(site.Root, "SinkingSand", new Rect(center.x - 4f, center.y - 4f, 8f, 8f), IslandPlans.Ground - 0.28f, BuildKit.Solid, p => Vector2.Distance(p, center) < 4.3f);
            PaintMire(mire.GetComponent<MeshFilter>().sharedMesh);
            mire.AddComponent<MeshCollider>();
            mire.AddComponent<SinkingSand>();

            Pyramid(site, sand);
            DryRiverbed(site, sand);
            Bloom(site);
        }

        // 샘과 수로를 두른 돌. 길이 지나는 자리에는 땅 밑으로 드나드는 돌구멍이 있다
        private static void SpringCurb(IslandSite site, Color sand)
        {
            var random = new System.Random(63);
            BuildKit.Model(site.Root, "SpringCurb", site.MeshName("SpringCurb"), Vector3.zero, 0f, m =>
            {
                Vector2 center = IslandPlans.Spring;
                for (int i = 0; i < 22; i++)
                {
                    float angle = i * Mathf.PI * 2f / 22f;
                    Vector2 p = center + V(Mathf.Cos(angle), Mathf.Sin(angle)) * (IslandPlans.SpringRadius + 0.62f);
                    // 수로가 들어오는 남쪽은 비운다
                    if (p.y < center.y - 2.4f && Mathf.Abs(p.x + 19.2f) < 1.5f) continue;
                    m.Slab(new Vector3(p.x, IslandPlans.Ground - 0.02f, p.y), new Vector3(0.98f, 0.36f, 0.52f), -angle * Mathf.Rad2Deg + 90f + Range(random, -5f, 5f), Shade(sand, Range(random, 0.82f, 1.08f)), i, 0.06f, 0.05f);
                }

                for (int s = -1; s <= 1; s += 2)
                {
                    for (float z = 9.8f; z < 14.2f; z += 0.86f)
                        m.Slab(new Vector3(-21f + s * 1.5f, IslandPlans.Ground - 0.02f, z), new Vector3(0.5f, 0.34f, 0.82f), Range(random, -5f, 5f), Shade(sand, Range(random, 0.82f, 1.08f)), random.Next(), 0.05f, 0.05f);
                }

                // 길 밑으로 드나드는 돌구멍
                foreach (Vector3 mouth in new[] { new Vector3(-21.05f, 0f, 14.9f), new Vector3(-21.4f, 0f, 17.7f) })
                {
                    for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(mouth.x + s * 1.15f, 1.7f, mouth.z), new Vector3(0.5f, 1.9f, 0.6f), 0f, Shade(sand, 0.86f), 7 + s, 0.06f, 0.05f);
                    m.Slab(new Vector3(mouth.x, IslandPlans.Ground + 0.1f, mouth.z), new Vector3(3f, 0.4f, 0.74f), 0f, Shade(sand, 1.02f), 11, 0.07f, 0.05f);
                    m.Slab(new Vector3(mouth.x, 1.5f, mouth.z), new Vector3(1.9f, 1.6f, 0.1f), 0f, Hex("20170F"), 12, 0.01f, 0f);
                }
            });
        }

        // 물이 말라 갈라진 강바닥. 주저앉은 배와 무너진 기둥, 겨우 남은 웅덩이가 있다
        private static void DryRiverbed(IslandSite site, Color sand)
        {
            var random = new System.Random(58);
            Passage raft = site.Plan.Passages[0];
            var mud = new LowPolyMesh();
            for (float x = -43f; x < 46f; x += 0.92f)
            {
                for (float z = -9f; z < 26f; z += 0.92f)
                {
                    Vector2 p = V(x + Range(random, -0.2f, 0.2f), z + Range(random, -0.2f, 0.2f));
                    float height = site.Plan.Height(p);
                    // 묻혀 있는 판자가 보이도록 그 둘레는 비운다
                    if (LineDistance(p, new[] { raft.A, raft.B }) < 2.4f) continue;
                    if (IslandPlans.BankDistance(p) > -0.4f || height < 0.3f || height > 0.95f || random.NextDouble() < 0.12) continue;
                    mud.Slab(new Vector3(p.x, height + Range(random, 0f, 0.05f), p.y), new Vector3(Range(random, 0.7f, 0.92f), 0.12f, Range(random, 0.7f, 0.92f)), Range(random, -25f, 25f), Shade(Hex("A98360"), Range(random, 0.82f, 1.1f)), random.Next(), 0.04f, 0.08f);
                }
            }

            BuildKit.NoShadow(BuildKit.Part(site.Root, "CrackedMud", BuildKit.SaveMesh(site.MeshName("CrackedMud"), mud.ToMesh()), BuildKit.Solid));
            site.Pool(site.Root, "Puddle", new Rect(7f, -4f, 8f, 9f), 0.3f, BuildKit.Lake, p => Vector2.Distance(p, V(11f, 0.4f)) < 2.9f);
            Put(site, "RowBoat", 21.4f, 1.8f, -62f, 0.8f, 1.5f, 3.6f, m => Landmarks.RowBoat(m, Structures.Wood), 0.05f);
            Put(site, "SunkenPillar", 9.4f, 7.8f, 0f, 2.6f, 1.2f, 1.2f, m => Structures.Pillar(m, 2.6f, 0.44f, sand, true, 90));
            Put(site, "SunkenPillar", 1.4f, -4.4f, -40f, 3.2f, 1.2f, 1.2f, m => Structures.Pillar(m, 3.2f, 0.44f, sand, false, 91));
            Put(site, "FallenPillar", -30.6f, 6.8f, -14f, 1f, 4.6f, 1f, m => Structures.FallenPillar(m, sand, 92));

            Transform holder = BuildKit.Child(site.Root, "RiverbedProps", Vector3.zero);
            (string Prop, float X, float Z, float Scale)[] things =
            {
                ("Palm", 13.4f, 2.6f, 1.15f), ("Palm", 12.8f, -2f, 0.95f), ("Palm", 9.4f, -1.6f, 1.05f), ("Reed", 13.6f, 0.4f, 1.1f), ("Reed", 10f, 3f, 1f), ("Reed", 9f, 1.6f, 1.2f), ("TallGrass", 12.4f, 3.2f, 0.8f), ("TallGrass", 10.4f, -2.4f, 0.8f),
                ("Bones", 31f, 3.4f, 1.3f), ("Bones", -24f, 6.4f, 1.1f), ("Driftwood", -9.4f, 6.4f, 1.2f), ("Driftwood", 36f, 4.6f, 1.1f), ("Driftwood", -38f, 8.6f, 1f),
                ("Boulder_Sand", -6f, 3.4f, 0.8f), ("Boulder_Sand", 25.8f, 4.2f, 0.9f), ("DryShrub", 40f, 3.2f, 1.2f), ("DryShrub", -34f, 6.4f, 1f), ("DryShrub", -9.6f, 5.2f, 1f), ("Shell", 17f, -0.4f, 1.6f), ("Shell", -21.6f, 5.2f, 1.6f)
            };
            for (int i = 0; i < things.Length; i++) Grow(site, holder, things[i].Prop, V(things[i].X, things[i].Z), things[i].Scale, i * 67f);
        }

        // 물을 부어야 열리는 정문, 앞방의 버튼과 지하로 내려가는 계단, 벽화와 봉화가 있는 안쪽 방
        private static void Pyramid(IslandSite site, Color sand)
        {
            const float wallHeight = 2.7f, thick = 0.7f, doorWidth = 2.8f, middleWall = -1.6f, innerWidth = 3f;
            float x0 = IslandPlans.PyramidSpot.x, z0 = IslandPlans.PyramidSpot.y;
            Transform root = BuildKit.Child(site.Root, "Pyramid", new Vector3(x0, IslandPlans.Ground, z0));
            var half = new Vector2(9.6f, 7.2f);

            void Wall(float x, float z, float length, bool alongX, float height = wallHeight)
            {
                GameObject wall = BuildKit.Model(root, "Wall", site.MeshName("PyramidWall"), new Vector3(x, -0.15f, z), alongX ? 0f : 90f, m =>
                {
                    int columns = Mathf.Max(1, Mathf.RoundToInt(length / 1.25f)), rows = Mathf.RoundToInt(height / 0.7f);
                    for (int c = 0; c < columns; c++)
                        for (int r = 0; r < rows; r++)
                            m.Slab(new Vector3(-length * 0.5f + (c + 0.5f) * length / columns, (r + 0.5f) * height / rows, 0f), new Vector3(length / columns * 0.985f, height / rows * 0.985f, thick), 0f, Shade(sand, 0.78f + (c * 3 + r * 5) % 5 * 0.06f), c + r * 9, 0.05f, 0.025f);
                });
                site.Block(wall, Vector3.up * height * 0.5f, new Vector3(length, height, thick));
            }

            float sideLength = half.x - doorWidth * 0.5f - 0.7f, innerSide = half.x - innerWidth * 0.5f - 0.7f;
            for (int s = -1; s <= 1; s += 2)
            {
                Wall(s * (half.x - sideLength * 0.5f), -half.y, sideLength, true);
                Wall(s * half.x, 0f, half.y * 2f, false);
                Wall(s * (half.x - innerSide * 0.5f), middleWall, innerSide, true, 2.1f);
            }

            Wall(0f, half.y, half.x * 2f, true);

            // 지하로 내려가는 계단 자리만 비운 바닥
            var well = Rect.MinMaxRect(4.9f, -5.76f, half.x, -3.2f);
            GameObject tiles = BuildKit.Model(root, "Floor", site.MeshName("PyramidFloor"), Vector3.zero, 0f, m =>
            {
                for (int x = 0; x < 13; x++)
                    for (int z = 0; z < 10; z++)
                    {
                        var at = new Vector3(-half.x + (x + 0.5f) * half.x * 2f / 13f, 0f, -half.y + (z + 0.5f) * half.y * 2f / 10f);
                        if (well.Contains(V(at.x, at.z))) continue;
                        m.Slab(at, new Vector3(1.44f, 0.12f, 1.4f), 0f, Shade(Hex("A07D58"), 0.75f + (x * 5 + z * 3) % 7 * 0.045f), x + z * 20, 0.035f, 0.02f);
                    }

                // 계단 둘레의 낮은 턱
                for (int s = 0; s < 2; s++) m.Slab(new Vector3((well.xMin + well.xMax) * 0.5f, 0.1f, s == 0 ? well.yMin : well.yMax), new Vector3(well.width, 0.4f, 0.28f), 0f, Shade(sand, 0.95f), 700 + s, 0.05f, 0.02f);
            });
            foreach (Rect part in new[] { Rect.MinMaxRect(-half.x, -half.y, well.xMin, half.y), Rect.MinMaxRect(well.xMin, -half.y, half.x, well.yMin), Rect.MinMaxRect(well.xMin, well.yMax, half.x, half.y) })
            {
                var box = tiles.AddComponent<BoxCollider>();
                box.center = new Vector3(part.center.x, 0f, part.center.y);
                box.size = new Vector3(part.width, 0.12f, part.height);
            }

            ThinIce.Stairs(site, "Pyramid", IslandPlans.CellarTop, IslandPlans.CellarEnd, 0.9f, false, sand);

            // 지붕은 안에 들어가면 사라진다
            GameObject roof = BuildKit.Model(root, "Roof", site.MeshName("PyramidRoof"), Vector3.zero, 0f, m =>
            {
                Structures.PyramidRoof(m, half + Vector2.one * 0.5f, wallHeight - 0.2f);
                m.Slab(new Vector3(0f, wallHeight - 0.1f, -half.y - 0.35f), new Vector3(6.6f, 1.5f, 1.5f), 0f, Shade(sand, 1.06f), 5, 0.12f, 0.03f);
            });
            BoxCollider inside = site.Trigger(root, "Inside", new Vector3(0f, 1.2f, 0.2f), new Vector3(half.x * 2f - 0.8f, 2.6f, half.y * 2f - 0.6f));
            BuildKit.SetFields(inside.gameObject.AddComponent<RoofReveal>(), ("roof", roof.GetComponent<Renderer>()));

            LiftGate door = site.Gate("PyramidDoor", root.localPosition + Vector3.back * half.y, 0f, doorWidth, site.Zone("Hall"), sand, 2.6f);
            WaterChannel(site, door, sand);

            // 버튼은 문 바로 앞에 있다. 한 번 밟으면 계속 열려 있다
            LiftGate inner = site.Gate("MuralDoor", root.localPosition + Vector3.forward * middleWall, 0f, innerWidth, site.Zone("Mural"), sand, 2.2f);
            JarDevices.Button(site, root.localPosition + new Vector3(0f, 0.08f, middleWall - 2.3f), inner);
            // 지하로 먼저 들어온 거북이도 안쪽에서 정문을 열고 나갈 수 있다
            JarDevices.Button(site, root.localPosition + new Vector3(-4.4f, 0.08f, -half.y + 2.4f), door);
            JarDevices.Beacon(site, V(x0, z0 + 1.9f), sand, new Vector3(0f, 1.5f, -0.4f), new Vector3(3.2f, 3.4f, 3.4f), 17f, 52f);
            BuildKit.Model(root, "Mural", site.MeshName("Mural"), new Vector3(0f, 0.05f, half.y - 0.5f), 0f, m => Structures.Mural(m, 7.4f, 3f, sand));
            for (int s = -1; s <= 1; s += 2) Put(site, "MuralPillar", x0 + s * 6.4f, z0 + 3.4f, 0f, 2.4f, 1.2f, 1.2f, m => Structures.Pillar(m, 2.4f, 0.42f, sand, s < 0, 33 + s));
            Put(site, "HallPots", x0 - 7.8f, z0 - 3f, -20f, 1f, 1.4f, 1.2f, m => Landmarks.Pots(m, 11));
        }

        // 돌그릇에서 정문까지 이어진 마른 수로
        private static void WaterChannel(IslandSite site, LiftGate door, Color sand)
        {
            Vector2 bowlAt = IslandPlans.WaterBowl;
            Transform bowl = JarDevices.Bowl(site, "WaterBowl", bowlAt, sand, out Transform still);
            List<Vector2> way = IslandSite.Smoothed(new[] { bowlAt + V(0.5f, 0.7f), bowlAt + V(1.4f, 2.6f), V(IslandPlans.PyramidSpot.x - 3.4f, -21.4f), V(IslandPlans.PyramidSpot.x - 2.2f, -20.7f) });
            float level = IslandPlans.Ground + 0.09f;
            BuildKit.NoShadow(BuildKit.Model(site.Root, "Channel", site.MeshName("Channel"), Vector3.zero, 0f, m =>
            {
                for (int i = 0; i < way.Count - 1; i++)
                {
                    Vector2 along = way[i + 1] - way[i], side = Vector2.Perpendicular(along.normalized), middle = (way[i] + way[i + 1]) * 0.5f;
                    float yaw = Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg;
                    m.Slab(new Vector3(middle.x, level - 0.08f, middle.y), new Vector3(0.8f, 0.08f, along.magnitude * 1.1f), yaw, Shade(sand, 0.5f), i, 0.01f, 0.01f);
                    for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(middle.x + side.x * s * 0.5f, level, middle.y + side.y * s * 0.5f), new Vector3(0.24f, 0.2f, along.magnitude * 0.98f), yaw, Shade(sand, 0.88f + i % 3 * 0.08f), i * 2 + s, 0.03f, 0.02f);
                }
            }));
            Transform water = BuildKit.Child(site.Root, "ChannelWater", Vector3.zero);
            List<Vector3> surface = way.Select(p => new Vector3(p.x, level + 0.03f, p.y)).ToList();
            FlowFront flow = CreateFlood(water, surface.Select(p => new Vector4(p.x, p.y, p.z, 0.35f)).ToList(), 0.25f, site.Stream(water, "ChannelStream", surface, 0.38f, BuildKit.Spill));
            Cutscene scene = site.Scene(site.Root, new Vector3(IslandPlans.PyramidSpot.x - 2.6f, IslandPlans.Ground + 0.8f, -21.8f), 18f, 38f);
            BuildKit.SetFields(bowl.gameObject.AddComponent<WaterLock>(), ("water", still), ("channel", flow), ("gate", door), ("cutscene", scene));
        }

        // 둑이 무너지면 밀려드는 물과, 마른 오아시스 바닥에서 떠오르는 판자길
        private static void Bloom(IslandSite site)
        {
            const float waterLevel = 1.45f;
            Transform holder = BuildKit.Child(site.Root, "Oasis", Vector3.zero);
            // 수로 끝에서 메마른 강바닥으로 떨어져 동쪽 끝까지 밀려간다
            List<Vector2> bed = IslandSite.Smoothed(new[] { V(-46.7f, 9f) }.Concat(IslandPlans.DryRiver).ToArray());
            float Bank(Vector2 p) => Mathf.Abs(p.x - IslandPlans.Oasis.x) < IslandPlans.OasisRadius ? 7f : 2.7f;
            Transform water = BuildKit.Child(holder, "Flood", Vector3.zero);
            GameObject chute = site.Stream(water, "FloodChute", bed.Where(p => p.x < -39.5f).Select(p => new Vector3(p.x, Mathf.Lerp(0.95f, 1.85f, Smooth((-p.x - 41.6f) / 1.6f)), p.y)).ToList(), p => Mathf.Lerp(2.4f, 1.2f, Smooth((-p.x - 40f) / 2f)), BuildKit.Spill);
            GameObject sheet = site.FloodSheet(water, "CanyonWater", bed, new Rect(-42f, -10f, 89f, 25f), waterLevel, BuildKit.Flood, p => site.Plan.Inland(p) > 0.1f && IslandPlans.RiverBankDistance(p) < 2f && !(p.y > 12.4f && p.x < -41f));
            MakeFresh(sheet);
            // 갈림목에서 북쪽으로 꺾어 물가의 샘까지 차오르는 물
            List<Vector2> stream = IslandSite.Smoothed(IslandPlans.SpringStream.Append(IslandPlans.Spring + V(0f, 2.6f)).ToArray());
            float fork = 0f;
            for (int i = 1; i < bed.Count && bed[i].x < stream[0].x; i++) fork += Vector2.Distance(bed[i - 1], bed[i]);
            GameObject spring = site.FloodSheet(water, "SpringWater", stream, new Rect(-26f, 7.6f, 12f, 28f), waterLevel - 0.02f, BuildKit.Flood, p => IslandPlans.SpringBankDistance(p) < 1.2f && IslandPlans.RiverBankDistance(p) > -0.6f, 1.9f, fork);
            MakeFresh(spring);
            FlowFront flood = CreateFlood(water, bed.Select(p => new Vector4(p.x, waterLevel - 0.3f, p.y, Bank(p))).ToList(), 1f, chute, sheet, spring);

            RisingPath raft = PuzzlePaths.Raft(site, site.Plan.Passages[0], waterLevel, site.Zone("North"));
            BuildKit.SetFields(holder.gameObject.AddComponent<DesertBloom>(), ("flood", flood), ("raft", raft), ("terrain", site.Root.Find("Terrain").GetComponent<Renderer>()));
            site.Scene(holder, new Vector3(-3f, 1.5f, 2.4f), 43f, 44f).name = "DesertScene";
        }

        // ---------------------------------------------------------------- 강

        private static void River(IslandSite site)
        {
            // 폭포에서 시작해 바다까지 이어지는 물길. 빠진 항아리는 끝까지 떠내려간다
            List<Vector3> fall = new List<Vector3> { new Vector3(-5.4f, 6.35f, 25.4f), new Vector3(-5.2f, 6.33f, 21.8f), new Vector3(-5f, 6.3f, 17.8f), new Vector3(-4.9f, 6.24f, 16.2f), new Vector3(-4.8f, 5.7f, 15.4f), new Vector3(-4.75f, 3.6f, 14.9f), new Vector3(-4.7f, WaterLevel - 0.1f, 14.6f) };
            GameObject falls = site.Stream(site.Root, "Waterfall", fall, 1.45f, BuildKit.Spill);
            falls.AddComponent<MeshCollider>();
            List<Vector3> main = site.AtLevel(IslandSite.Smoothed(IslandPlans.RiverMain), WaterLevel), branch = site.AtLevel(IslandSite.Smoothed(IslandPlans.RiverBranch), WaterLevel + 0.02f);
            GameObject mainWater = CreateRiver(site, "River", main, 1.75f, main.Last());
            CreateRiver(site, "RiverBranch", branch, 1.45f, branch.Last());
            // 폭포로 떨어진 물건도 큰 물길을 따라 내려간다
            ConnectRiver(falls, mainWater);
            site.Pool(site.Root, "FallsPool", new Rect(-8f, 9.8f, 6.6f, 6.4f), WaterLevel + 0.01f, BuildKit.Lake, p => Vector2.Distance(p, V(-4.6f, 13f)) < 3.1f);
            StoneBridge(site, site.Plan.Passages[1], Structures.Stone);
            StoneBridge(site, site.Plan.Passages[2], Structures.Stone);

            // 물레방앗간
            Put(site, "WheelHouse", -14f, -11.4f, -90f, 3.6f, 4.2f, 3.8f, Structures.WheelHouse);
            GameObject wheel = BuildKit.Model(site.Root, "WaterWheel", site.MeshName("WaterWheel"), new Vector3(-10.6f, 2.9f, -11.6f), -90f, Structures.WaterWheel);
            wheel.AddComponent<Spinner>();
            Put(site, "Cart", -18.6f, -2.8f, 30f, 1.5f, 2.8f, 1.7f, Structures.Cart);
            Put(site, "Crates", -17.4f, -16.2f, -24f, 1.5f, 2.4f, 1.2f, Structures.Crates);
            Fences(site, new Vector3(-22f, -15.6f, 10f), new Vector3(-23f, -2.6f, -30f));

            // 서쪽 숲 언덕의 폐가와 장승
            House(site, -40.6f, 1.6f, 0f, 17);
            Put(site, "Totem", -41.4f, 9.4f, -10f, 3.6f, 1.2f, 1.2f, m => Landmarks.Totem(m, 3.4f, 2));
            Put(site, "Totem", 24.4f, 25.2f, -12f, 3f, 1.2f, 1.2f, m => Landmarks.Totem(m, 2.6f, 4));
            Put(site, "Totem", 15.4f, 25.4f, 12f, 3.4f, 1.2f, 1.2f, m => Landmarks.Totem(m, 3.4f, 6));
            Put(site, "Totem", 42.4f, 18.4f, -6f, 2.6f, 1.2f, 1.2f, m => Landmarks.Totem(m, 2.6f, 8));
            GameObject arch = site.Place("Trilithon", 20.6f, 14.8f, 90f, m => Structures.Trilithon(m, 3.4f, 3.2f, Structures.StoneDark, 21));
            for (int s = -1; s <= 1; s += 2) site.Block(arch, new Vector3(s * 1.7f, 1.5f, 0f), new Vector3(1f, 3.2f, 1f));
            for (int i = 0; i < 4; i++) Put(site, "Menhir", -40.4f - i * 1.7f, -12.4f - i * 1.5f, i * 25f, 2.4f, 1f, 0.8f, m => Structures.Menhir(m, 1.9f + i % 3 * 0.5f, 60 + i));
            Put(site, "Campfire", 13.8f, -9.6f, 0f, 0.5f, 1.2f, 1.2f, Landmarks.Campfire);
            Put(site, "Tent", 16.6f, -8f, -30f, 2f, 2.6f, 2.8f, m => Landmarks.Tent(m, 2.6f, 2.8f, false));
            Put(site, "Signpost", 5f, -11.2f, -8f, 1.6f, 0.4f, 0.4f, m => Landmarks.Signpost(m, 13));

            // 이끼 늪
            GameObject swamp = site.Pool(site.Root, "Swamp", new Rect(-28f, -12f, 8f, 8f), 1.8f, BuildKit.Lake, p => Vector2.Distance(p, V(-24f, -8f)) < 3.9f);
            MakeFresh(swamp);
            Float(swamp.transform, 1.81f, V(-23f, -7f), V(-25.2f, -8.8f), V(-23.6f, -9.6f), V(-25f, -6.6f));
            Lanterns(site, Structures.Stone, V(9.2f, 1f), V(4.8f, 10.8f), V(-3.6f, -7.8f), V(-14.6f, -3.6f), V(-34f, -24f), V(-41.4f, -23f), V(30.6f, 19.6f));

            // 물을 처음 배우는 곳. 바로 옆 호수에서 물을 떠 물통에 부으면 그 무게로 바람개비 마당의 문이 올라간다
            // 남쪽 카메라에서 문살과 물통이 보이도록 문을 비스듬히 틀고 물통을 앞쪽에 매단다
            BucketGates.Create(site, IslandPlans.YardGate, 60f, 6.4f, false, site.Zone("Yard"), Structures.Stone, 1);
            // 절벽 위에서 마당으로 넘어뜨리는 돌기둥. 바람을 못 타는, 무언가 든 항아리도 둑 쪽으로 들고 갈 수 있다
            Crossings.FallingStone(site, site.Plan.Passages[5], 0.8f, 7.4f, site.Zone("Cliff"), Structures.Stone, 37);
            // 항아리로 가는 길목에서 살문 너머로 보이는, 이따금 돌풍에 도는 바람개비
            site.Plan.Paved.Add(new Vector3(32.4f, 14.6f, 2.3f));
            Pinwheel pinwheel = JarDevices.Pinwheel(site, V(32.4f, 14.6f), IslandPlans.YardWheel, V(38.6f, 14.6f), "Cliff", Structures.Stone);
            BuildKit.SetFields(pinwheel.gameObject.AddComponent<GustTeaser>(), ("pinwheel", pinwheel));
            StoneRing(site, IslandPlans.JarSpot);
            Reliefs.Lane(site, IslandPlans.JarSpot + V(0f, 1.9f), IslandPlans.JarSpot + V(0f, 3f));
            Reliefs.Statue(site, IslandPlans.JarSpot + V(3f, 0.4f), 180f, Structures.Stone);
            JarDevices.DryBasin(site, V(22.4f, 11.2f), Structures.Stone);
            // 용암으로 밧줄을 태우면 모루가 버튼에 떨어져, 봉화로 가는 돌길 앞 문이 열린다
            LiftGate gate = site.Gate("CausewayGate", site.Plan.OnGround(IslandPlans.CausewayGate), 0f, 2.4f, site.Zone("Causeway"), Structures.Stone, 2.4f);
            HangingWeights.Anvil(site, IslandPlans.AnvilButton, IslandPlans.AnvilBrazier, gate, Structures.Stone);
            // 물가에서 던져서는 안 닿게 좁게 잡는다. 문을 열고 돌길로 들어가야 켤 수 있다
            JarDevices.Beacon(site, IslandPlans.LakeIsle, Structures.Stone, Vector3.up * 1.5f, new Vector3(1.8f, 3f, 1.8f), 19f, 40f);
            CreateDam(site);
        }

        // 바다 건너에서도 항아리와 던질 자리가 눈에 띄게 하는 밝은 돌바닥
        private static void StoneRing(IslandSite site, Vector2 at)
        {
            site.Plan.Paved.Add(new Vector3(at.x, at.y, 1.9f));
            site.Place("StoneRing", at.x, at.y, 0f, m =>
            {
                m.Tube(Vector3.down * 0.1f, Vector3.up * 0.03f, 1.5f, 1.42f, 14, Hex("C9BFA8"), Hex("DDD3BB"));
                for (int i = 0; i < 10; i++)
                {
                    float a = i * Mathf.PI / 5f;
                    m.Slab(new Vector3(Mathf.Cos(a) * 1.5f, 0.02f, Mathf.Sin(a) * 1.5f), new Vector3(0.84f, 0.16f, 0.42f), -a * Mathf.Rad2Deg + 90f, Shade(Structures.Stone, 0.86f + i % 3 * 0.08f), i, 0.04f, 0.03f);
                }
            });
        }

        private static void CreateDam(IslandSite site)
        {
            const float lakeLevel = IslandPlans.LakeLevel;
            Transform holder = BuildKit.Child(site.Root, "Dam", new Vector3(44.7f, 1.2f, 3.2f));
            // 앞(-z)이 거북이가 서는 동쪽을 본다. x축은 세계의 북쪽(+z)
            holder.localRotation = Quaternion.Euler(0f, -90f, 0f);
            // 물길 바로 위의 윗부분이 이미 크게 깨져 나가, 위에서 내려다보아도 금이 간 둑으로 보인다
            Rubble rubble = site.CrackedStone(holder, "DamStones", 11f, 3.1f, 1.3f, V(-1.7f, 1.5f), Hex("8B867D"), 11, 1.65f);
            GameObject leaks = DamLeaks(site, holder);
            Braces(site, rubble);
            // 항아리가 처음 놓여 있던 자리, 평지의 던지는 자리와 똑같은 돌바닥. 여기 서면 금 간 데가 바로 앞이다
            StoneRing(site, IslandPlans.DamSpot);
            ParticleSystem crumbs = site.Dust(holder, new Vector3(-1.7f, 1.9f, -0.8f), 1.5f);

            GameObject lake = site.Pool(site.Root, "Lake", new Rect(18.4f, -3.4f, 27f, 13f), lakeLevel, BuildKit.Lake, p => p.x < 44.8f && LineDistance(p, new[] { V(42.4f, 3.2f), V(26f, 3.2f) }) < 7f);
            MakeFresh(lake);
            Float(lake.transform, lakeLevel + 0.01f, V(38f, 7.2f), V(37.4f, 0.4f), V(27f, 6f), V(27.4f, 1.4f), V(24.6f, 4.4f), V(41f, 2f));
            BuildKit.Model(lake.transform, "RowBoat", site.MeshName("RowBoat"), new Vector3(26.4f, lakeLevel - 0.12f, 3.6f), -70f, m => Landmarks.RowBoat(m, Structures.WoodLight));
            BuildKit.Model(site.Root, "Dock", site.MeshName("Dock"), new Vector3(24.4f, IslandPlans.Ground, 8.6f), 0f, m => Landmarks.Dock(m, 3.6f));
            Causeway(site);

            List<Vector2> way = IslandSite.Smoothed(new[] { V(43.2f, 0.6f), V(55.6f, 0.6f) });
            List<Vector3> pour = way.Select((p, i) => new Vector3(p.x, 1.9f - 0.05f * i / way.Count, p.y)).ToList();
            Transform burst = BuildKit.Child(site.Root, "Spill", Vector3.zero);
            FlowFront spill = CreateFlood(burst, pour.Select(p => new Vector4(p.x, p.y, p.z, 1.25f)).ToList(), 0.75f, site.Stream(burst, "SpillWater", pour, 1.25f, BuildKit.Spill));
            GameObject aqueduct = BuildKit.Model(site.Root, "Aqueduct", site.MeshName("Aqueduct"), new Vector3(51.6f, 1.62f, 0.6f), 90f, m => Structures.Aqueduct(m, 7.4f, 5.6f));
            var channel = aqueduct.AddComponent<BoxCollider>();
            channel.center = new Vector3(0f, -0.22f, 0f);
            channel.size = new Vector3(3.3f, 0.4f, 7.4f);

            var dam = holder.gameObject.AddComponent<Dam>();
            BuildKit.SetFields(dam, ("rubble", rubble), ("lakeWater", lake.transform), ("spill", spill), ("leaks", leaks), ("crumbs", crumbs));
            site.Scene(site.Root, new Vector3(41f, 2f, 3f), 31f, 46f).name = "DamScene";
        }

        // 금 간 틈마다 뿜어 나와 마른 물길로 떨어지는 물과, 사막에 닿기 전에 말라 버리는 얕은 물줄기
        private static GameObject DamLeaks(IslandSite site, Transform dam)
        {
            Transform leaks = BuildKit.Child(dam, "Leaks", Vector3.zero);
            Vector4[] holes = { new Vector4(-3.35f, 0.85f, 1.5f, 0.15f), new Vector4(-2.75f, 0.95f, 2.6f, 0.24f), new Vector4(-2.1f, 0.8f, 1.9f, 0.17f), new Vector4(-1.6f, 0.9f, 1.1f, 0.1f) };
            foreach (Vector4 hole in holes)
            {
                var jet = new List<Vector3>();
                for (int k = 0; k <= 8; k++)
                {
                    float t = k / 8f;
                    jet.Add(new Vector3(hole.x + (-2.5f - hole.x) * 0.3f * t, Mathf.Lerp(hole.y, 0.42f, t * t), -0.6f - hole.z * t));
                }

                site.Stream(leaks, "Jet", jet, p => hole.w * Mathf.Lerp(0.6f, 1.5f, Mathf.InverseLerp(-0.6f, -0.6f - hole.z, p.z)), BuildKit.Spill);
            }

            // 둑에서 6m 남짓까지 물길 바닥을 적신다
            const float reach = 5.6f;
            var trickle = new List<Vector3>();
            for (float d = 0f; d <= reach; d += 0.5f) trickle.Add(new Vector3(-2.6f + Mathf.Sin(d * 0.9f) * 0.12f, 0.45f, -0.6f - d));
            site.Stream(leaks, "Trickle", trickle, p => Mathf.Lerp(0.6f, 0.05f, Mathf.Pow((-0.6f - p.z) / reach, 1.4f)), BuildKit.Spill);
            return leaks.gameObject;
        }

        // 넘어가려는 둑을 겨우 받친 버팀목과 이미 떨어진 돌. 둑과 함께 무너진다
        private static void Braces(IslandSite site, Rubble rubble)
        {
            var serialized = new SerializedObject(rubble);
            SerializedProperty pieces = serialized.FindProperty("pieces");
            foreach (float x in new[] { 0.1f, 2f })
            {
                var foot = new Vector3(0f, -1f, -0.85f);
                GameObject brace = BuildKit.Model(rubble.transform, "Brace", site.MeshName("DamBrace"), new Vector3(x, 2.1f, -1.25f), 0f, m =>
                {
                    m.Timber(foot, new Vector3(0f, 0.7f, 0.55f), 0.24f, 0.24f, Structures.Wood, 5);
                    m.Timber(new Vector3(-0.55f, 0.62f, 0.52f), new Vector3(0.55f, 0.72f, 0.52f), 0.2f, 0.16f, Structures.WoodLight, 6);
                    m.Rock(foot + new Vector3(0.05f, 0.05f, -0.22f), new Vector3(0.3f, 0.24f, 0.24f), Hex("77736B"), 7, 11, x * 40f, 2);
                });
                pieces.InsertArrayElementAtIndex(pieces.arraySize);
                pieces.GetArrayElementAtIndex(pieces.arraySize - 1).objectReferenceValue = brace.transform;
            }

            // 이미 떨어져 나와 둑 아래 풀밭에 널브러진 큰 돌들
            foreach ((Vector3 at, Vector3 size, float yaw) in new[] { (new Vector3(-0.75f, 1.32f, -1.5f), new Vector3(0.95f, 0.5f, 0.62f), 24f), (new Vector3(-0.2f, 1.28f, -2.35f), new Vector3(0.6f, 0.4f, 0.5f), -38f), (new Vector3(-0.55f, 1.68f, -1.3f), new Vector3(0.5f, 0.34f, 0.44f), 70f) })
            {
                GameObject block = BuildKit.Model(rubble.transform, "FallenBlock", site.MeshName("DamBlock"), at, yaw, m => m.Slab(Vector3.zero, size, 0f, Hex("8B867D"), Mathf.RoundToInt(yaw), 0.06f, 0.07f, Quaternion.Euler(9f, 0f, -7f)));
                pieces.InsertArrayElementAtIndex(pieces.arraySize);
                pieces.GetArrayElementAtIndex(pieces.arraySize - 1).objectReferenceValue = block.transform;
            }

            SerializedProperty blockers = serialized.FindProperty("blockers");
            blockers.InsertArrayElementAtIndex(blockers.arraySize);
            blockers.GetArrayElementAtIndex(blockers.arraySize - 1).objectReferenceValue = site.TurtleBlock(rubble.transform, new Vector3(1.05f, 2f, -1.4f), new Vector3(2.5f, 3f, 1.7f));
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // 문에서 봉화섬까지 물 위로 놓인 넓적한 돌
        private static void Causeway(IslandSite site)
        {
            var random = new System.Random(41);
            Passage path = site.Plan.Passages[3];
            BuildKit.NoShadow(BuildKit.Model(site.Root, "Causeway", site.MeshName("Causeway"), Vector3.zero, 0f, m =>
            {
                Vector2 along = (path.B - path.A).normalized, side = Vector2.Perpendicular(along);
                for (float d = 0.2f; d < Vector2.Distance(path.A, path.B); d += 0.95f)
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Vector2 p = path.A + along * d + side * (s * 0.52f + Range(random, -0.06f, 0.06f));
                        m.Slab(site.Plan.OnGround(p, -0.02f), new Vector3(0.96f, 0.14f, 0.88f), Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg + Range(random, -8f, 8f), Shade(Hex("A7A08F"), Range(random, 0.85f, 1.1f)), random.Next(), 0.04f, 0.05f);
                    }
            }));
        }

        // ---------------------------------------------------------------- 얼음과 화산

        private static void Ice(IslandSite site)
        {
            Color frost = Hex("8FA6B8");
            Put(site, "Shipwreck", 32f, -1f, 84f, 4f, 11.6f, 3.8f, Structures.Shipwreck, -0.3f);
            GameObject arch = site.Place("IceArch", -6.4f, 3.4f, 6f, m => Structures.IceArch(m, 5.4f, 3.6f, 8));
            for (int s = -1; s <= 1; s += 2) site.Block(arch, new Vector3(s * 2.7f, 1.2f, 0f), new Vector3(2f, 3f, 1.8f));

            // 항아리를 들고는 건널 수 없는 얼음판 줄: 해변과 안쪽 설원 사이, 꺼지는 바닥 옆, 석판 언덕 앞
            ThinIce.Walk(site, IslandPlans.InnerRowA, IslandPlans.InnerRowB, 4);
            ThinIce.Walk(site, V(IslandPlans.SideRow, 20.9f), V(IslandPlans.SideRow, 29.1f), 4);
            ThinIce.Walk(site, IslandPlans.TabletRowA, IslandPlans.TabletRowB, 2);
            ThinIce.Floor(site, IslandPlans.ThinFloorSpot, IslandPlans.ThinFloorSize, "Hole");
            // 강에서 배운 물통. 채우면 무거워져 물에 처박힌 다리를 끌어 올리고, 추위에 얼어 그대로 남는다
            BucketGates.Bridge(site, IslandPlans.HoistA, IslandPlans.HoistB, site.Zone("West"), frost);
            // 다리를 건넌 뒤의 지름길. 구멍은 지하의 용암 수레 방으로, 좁은 굴은 화산으로 이어진다
            ThinIce.Shaft(site, "Moulin", IslandPlans.Moulin, 1.45f);
            ThinIce.Burrow(site, "Strait", IslandPlans.IceBurrow, frost, Hex("A9D3E6"));
            // 동굴을 드나드는 계단. 첫 방에서는 기어 나올 수만 있고 도로 들어가지는 못한다
            ThinIce.Stairs(site, "MouthA", IslandPlans.MouthATop, IslandPlans.MouthAEnd, 1f, false, frost);
            ThinIce.Stairs(site, "MouthB", IslandPlans.MouthBTop, IslandPlans.MouthBEnd, 1f, false, frost);
            ThinIce.Arrival(site, "Crawl", IslandPlans.CrawlSpot, Vector2.down);
            ThinIce.Hollow(site, IslandPlans.CrawlSpot + V(0f, 2f), frost);
            Vector3[] pillars =
            {
                new Vector3(-13.6f, 19.6f, 4.4f), new Vector3(-3.4f, 23.6f, 3.8f), new Vector3(20.4f, -6.4f, 5f), new Vector3(-1.4f, -17.6f, 4.6f), new Vector3(19.4f, -17f, 6.2f), new Vector3(-13f, -9.4f, 4f),
                new Vector3(27f, 9f, 5f), new Vector3(-30.4f, 9f, 4f), new Vector3(-35.4f, -9.6f, 4.6f), new Vector3(11.4f, 13.4f, 3.6f), new Vector3(12f, 3.4f, 4.2f), new Vector3(1.4f, 5.4f, 3.4f)
            };
            for (int i = 0; i < pillars.Length; i++)
                Put(site, "IcePillar", pillars[i].x, pillars[i].y, i * 50f, 4f, 1.8f, 1.8f, m => Structures.IcePillar(m, pillars[i].z, 30 + i));

            // 누군가 살던 자리: 이글루, 모닥불, 눈 거북이, 얼음낚시
            Put(site, "Igloo", 10.4f, -4.6f, 18f, 3f, 4f, 4.8f, Landmarks.Igloo);
            Put(site, "Campfire", 9f, -8.8f, 0f, 0.5f, 1.2f, 1.2f, Landmarks.Campfire);
            Put(site, "SnowTurtle", 5.6f, 19.4f, -20f, 1.4f, 1.8f, 2.4f, Landmarks.SnowTurtle);
            Put(site, "Crates", -24f, -10.4f, -14f, 1.5f, 2.4f, 1.2f, Structures.Crates);
            Put(site, "Signpost", -8.8f, -7.6f, 6f, 1.6f, 0.4f, 0.4f, m => Landmarks.Signpost(m, 15));
            Fences(site, new Vector3(-0.6f, -18f, -6f));
            Lanterns(site, frost, V(-10.6f, 4.4f), V(11f, -18.4f));

            // 동굴로만 닿는 언덕의 봉화, 용암으로 녹이는 얼음 속의 석판
            JarDevices.Beacon(site, IslandPlans.IceBeacon, frost);
            PuzzlePaths.FrozenTablet(site, IslandPlans.TabletSpot, 0f);
        }

        private static void Volcano(IslandSite site)
        {
            Vector2 crater = IslandPlans.CraterPool, spring = IslandPlans.VeinPool;
            GameObject lake = site.Pool(site.Root, "LavaLake", new Rect(-13f, -13f, 26f, 26f), 1.25f, BuildKit.LavaLake, p => p.magnitude < 12.8f);
            GameObject vein = site.Pool(site.Root, "LavaPool", new Rect(spring.x - 4f, spring.y - 4f, 8f, 8f), 1.6f, BuildKit.LavaLake, p => Vector2.Distance(p, spring) < 3.4f);
            GameObject pit = site.Pool(site.Root, "CraterPool", new Rect(crater.x - 3f, crater.y - 3f, 6f, 6f), IslandPlans.CraterHeight - 0.4f, BuildKit.LavaLake, p => Vector2.Distance(p, crater) < 2.8f);
            // 화구에서 동쪽을 감아 도는 줄기. 비탈에서는 좁고 땅을 파고 흐르는 데서는 넓다
            List<Vector2> bend = IslandSite.Smoothed(IslandPlans.LavaStream);
            float StreamLevel(Vector2 p) => Mathf.Lerp(1.3f, Mathf.Max(1.75f, site.Plan.Height(p) + 0.2f), Smooth((p.magnitude - 12f) / 2.6f));
            GameObject stream = site.Stream(site.Root, "LavaStream", bend.Select(p => new Vector3(p.x, StreamLevel(p), p.y)).ToList(), p => Mathf.Lerp(2.1f, 1.1f, Smooth((p.y - 1.9f) / 1.6f)), BuildKit.Lava);
            foreach (GameObject pool in new[] { lake, vein, pit, stream })
            {
                pool.AddComponent<MeshCollider>();
                pool.AddComponent<LavaSurface>();
            }

            // 화구에서 호수까지 흘러내리는 용암
            List<Vector2> way = IslandSite.Smoothed(new[] { V(19.2f, 18f), V(15.8f, 14.8f), V(12.6f, 11.6f), V(9.6f, 8f) });
            GameObject flow = site.Stream(site.Root, "LavaFlow", way.Select(p => new Vector3(p.x, Mathf.Max(1.3f, site.Plan.Height(p) + 0.18f), p.y)).ToList(), 0.95f, BuildKit.Lava);
            flow.AddComponent<MeshCollider>();
            flow.AddComponent<LavaSurface>();
            site.Pool(site.Root, "PeakLava", new Rect(17f, 16f, 6f, 6f), 10.9f, BuildKit.LavaLake, p => Vector2.Distance(p, V(20f, 19f)) < 2f);
            foreach (Vector3 at in new[] { new Vector3(-7f, 2.6f, -5f), new Vector3(7f, 2.6f, -6f), new Vector3(-7f, 2.6f, 6f), new Vector3(20f, 12.6f, 18f), new Vector3(spring.x, 2.8f, spring.y), new Vector3(28.8f, 2.8f, -1f), new Vector3(-4f, 2.4f, -24f), new Vector3(crater.x, 7.4f, crater.y) })
            {
                var light = BuildKit.Child(site.Root, "LavaGlow", at).gameObject.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(1f, 0.42f, 0.14f);
                light.range = 11f;
                light.intensity = 26f;
            }

            // 물은 땅에 닿자마자 마르고, 얼음을 부으면 용암이 굳어 길이 된다
            site.Root.gameObject.AddComponent<HotGround>();
            Color ash = Hex("6B626C");
            RailGap cooling = CartForge(site, stream);
            ThinIce.Burrow(site, "Strait", IslandPlans.VolcanoBurrow, Hex("47414A"), Hex("322E34"));
            // 안쪽 섬의 바람개비. 분화구 절벽 바로 밑에 있다
            // 안쪽 섬으로 가는 문. 고인 용암의 마개를 깨면 용암이 흘러 밧줄을 태우고, 매달린 돌이 버튼을 누른다
            LiftGate gate = site.Gate("CoreGate", site.Plan.OnGround(IslandPlans.LessonGate), 90f, 2.4f, site.Zone("Core"), ash, 2.4f);
            HangingWeights.LavaLesson(site, IslandPlans.LessonButton, IslandPlans.LessonBrazier, IslandPlans.LessonSource, gate, ash);
            Pinwheel pinwheel = JarDevices.Pinwheel(site, V(1.6f, 1.4f), V(-2.2f, 2f), V(1.6f, 7.4f), "Crater", ash);
            // 바람 구멍은 용암에 막혀 있다. 얼음 수레 하나가 용암 줄기와 이 구멍을 함께 식힌다. 굳은 껍질은 항아리로 깬다
            VentPlug vent = JarDevices.SealVent(site, V(1.6f, 1.4f));
            BuildKit.SetFields(pinwheel, ("plug", vent));
            BuildKit.SetFields(cooling, ("vent", vent));
            // 안쪽 섬에서 서쪽 기슭으로 넘어뜨리는 돌기둥. 해변에서 안쪽 섬까지 곧장 이어진다
            Crossings.FallingStone(site, site.Plan.Passages.Last(), 0.35f, 8.8f, site.Zone("Core"), Hex("6A626C"), 43);
            Vector3[] spires =
            {
                new Vector3(-22f, -5f, 4.6f), new Vector3(-20.6f, -17f, 5.4f), new Vector3(4f, -24f, 4.4f), new Vector3(13.6f, -20.4f, 5f), new Vector3(-9f, 25f, 4.4f), new Vector3(33.4f, -17.4f, 5f), new Vector3(-13.4f, 11f, 3.6f), new Vector3(25f, 1f, 4f), new Vector3(-2f, 25.6f, 3.2f), new Vector3(6f, 24f, 4f)
            };
            for (int i = 0; i < spires.Length; i++)
                Put(site, "BasaltSpire", spires[i].x, spires[i].y, i * 33f, 4f, i < 8 ? 3f : 2.4f, i < 8 ? 3f : 2.4f, m => Structures.BasaltSpire(m, spires[i].z, 50 + i));

            // 검은 땅에 남은 흔적: 광차, 불의 제단, 거대한 갈비뼈
            Put(site, "MineCart", -27.6f, -0.6f, -22f, 1.4f, 2.2f, 1.2f, Landmarks.MineCart);
            Put(site, "Crates", -29.4f, 13.4f, 16f, 1.5f, 2.4f, 1.2f, Structures.Crates);
            Put(site, "FireAltar", -5f, -23f, 0f, 1.6f, 4.6f, 4.6f, Landmarks.FireAltar);
            GameObject ribs = site.Place("GiantRibs", -34f, -4f, 14f, m => Landmarks.GiantRibs(m, Hex("B9AE9A"), 5));
            for (int s = -1; s <= 1; s += 2) site.Block(ribs, new Vector3(0f, 1f, s * 1.45f), new Vector3(5.6f, 2.4f, 0.6f));
            Put(site, "Signpost", -23f, 8.6f, 12f, 1.6f, 0.4f, 0.4f, m => Landmarks.Signpost(m, 17));
            Lanterns(site, Hex("4C4650"), V(15.6f, 1.8f), V(15.6f, -3.8f), V(37f, -6f), V(37f, -14f), V(-1f, -13.6f), V(5.4f, 29f), V(-1.4f, 29f));
        }

        // 지하에서 배운 수레를 모두 쓰는 섬 입구: 빈 수레로 구덩이를 메우고, 바위 수레로 막힌 틈을 뚫고, 얼음을 실은 수레로 용암을 굳힌다
        private static RailGap CartForge(IslandSite site, GameObject stream)
        {
            var rails = new RailSet(site, "CartForge", IslandPlans.ForgeRails);
            rails.AddCart(2, -5, true);
            rails.AddCart(3, -4);
            rails.AddCart(3, -3);

            var pit = rails.AddStop<RailGap>("Pit", 0, -2);
            BuildKit.SetFields(pit, ("path", PuzzlePaths.WreckPath(site, "CartBridge", site.Plan.Passages[3].A, site.Plan.Passages[3].B, null)));
            BuildKit.SetNumber(pit, "depth", 1.75f);

            var plug = rails.AddStop<RailPlug>("BasaltRubble", 0, -1);
            BuildKit.SetFields(plug, ("rubble", site.CrackedStone(plug.transform, "Stones", 2.9f, 2.7f, 0.8f, V(-0.1f, 1.1f), Hex("6A626C"), 53, 0.3f)));

            var gap = rails.AddStop<RailGap>("LavaGap", 0, 0);
            RisingPath path = PuzzlePaths.BasaltPath(site, "StreamCrossing", site.Plan.Passages[2], site.Zone("Shore"), stream, 4.4f);
            BuildKit.SetFields(gap, ("path", path), ("cutscene", site.Scene(site.Root, path.transform.localPosition, 27f, 54f)));
            BuildKit.SetChoice(gap, "needed", (int)JarContent.Ice);
            BuildKit.SetNumber(gap, "depth", 2.4f);
            rails.Finish(V(31f, -14.6f), new Vector2Int(0, 0), new Vector2Int(0, -2));
            return gap;
        }
    }
}
