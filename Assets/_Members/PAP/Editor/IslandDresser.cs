using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>절벽 바위, 길바닥 돌, 풀, 나무처럼 섬을 채우는 것들. 퍼즐과 길은 비워 둔다.</summary>
    public class IslandDresser
    {
        private class Theme
        {
            public string[] Trees, Shrubs, Rocks, Flowers;
            public int TreeCount, ShrubCount, RockCount, FlowerCount, GrassCount;
            public float GrassHeight = 0.34f;
            public Patch[] Patches;
        }

        /// <summary>여러 가지가 한데 모여 난 무리. 첫 번째가 가운데에 온다.</summary>
        private class Patch
        {
            public string[] Names;
            public int Count, Members;
            public float Radius, Solid;

            public Patch(int count, int members, float radius, float solid, params string[] names) =>
                (Count, Members, Radius, Solid, Names) = (count, members, radius, solid, names);
        }

        private static readonly Dictionary<string, Theme> Themes = new Dictionary<string, Theme>
        {
            ["Island_Plains"] = new Theme
            {
                Trees = new[] { "Tree_A", "Tree_B", "Tree_Autumn" }, TreeCount = 50, Shrubs = new[] { "Bush", "Stump", "Sapling", "HayBale" }, ShrubCount = 50,
                Rocks = new[] { "Boulder_Slate", "Crag_Slate" }, RockCount = 30, Flowers = new[] { "Flower_White", "Flower_Violet", "TallGrass" }, FlowerCount = 100, GrassCount = 5200,
                Patches = new[]
                {
                    new Patch(9, 9, 2.2f, 0.3f, "Bush", "Flower_White", "Flower_Violet", "TallGrass"),
                    new Patch(7, 7, 1.8f, 0.7f, "Log", "Mushroom", "Fern", "Stump"),
                    new Patch(5, 5, 1.7f, 0.5f, "HayBale", "Wheat", "TallGrass"),
                    new Patch(6, 6, 2f, 0.8f, "Thicket", "Sapling", "Fern")
                }
            },
            ["Island_Desert"] = new Theme
            {
                Trees = new[] { "Cactus_A", "Cactus_B" }, TreeCount = 34, Shrubs = new[] { "DryShrub", "Agave", "Bones" }, ShrubCount = 40,
                Rocks = new[] { "Boulder_Sand", "Crag_Sand" }, RockCount = 38, Flowers = new[] { "DryGrass", "DryShrub" }, FlowerCount = 90, GrassCount = 900, GrassHeight = 0.28f,
                Patches = new[]
                {
                    new Patch(9, 6, 1.9f, 0.4f, "Agave", "DryGrass", "DryShrub"),
                    new Patch(6, 6, 2f, 0.6f, "Boulder_Sand", "Cactus_B", "DryGrass", "Agave"),
                    new Patch(5, 4, 1.4f, 0.6f, "Pots", "Driftwood", "Pots")
                }
            },
            ["Island_River"] = new Theme
            {
                Trees = new[] { "Tree_A", "Tree_B", "Tree_A", "Sapling" }, TreeCount = 64, Shrubs = new[] { "Thicket", "Bush", "Thicket", "Sapling" }, ShrubCount = 60,
                Rocks = new[] { "Boulder_Slate", "Crag_Slate" }, RockCount = 26, Flowers = new[] { "Fern", "TallGrass", "Flower_White", "Reed", "TallGrass" }, FlowerCount = 260, GrassCount = 5200, GrassHeight = 0.42f,
                Patches = new[]
                {
                    // 발 디딜 틈 없이 엉킨 수풀
                    new Patch(24, 11, 2.7f, 0.8f, "Thicket", "Thicket", "Fern", "TallGrass", "Bush", "Fern"),
                    new Patch(14, 9, 2f, 0.3f, "Bush", "Fern", "TallGrass", "Fern", "Flower_White"),
                    new Patch(9, 7, 1.8f, 0.7f, "Log", "Mushroom", "Fern", "Mushroom", "Stump")
                }
            },
            ["Island_Ice"] = new Theme
            {
                Trees = new[] { "Pine_Snow", "Pine_Small" }, TreeCount = 52, Shrubs = new[] { "Crystal_A", "Crystal_B", "FrostBush", "SnowLog", "FrostBush" }, ShrubCount = 50,
                Rocks = new[] { "Boulder_Snow" }, RockCount = 34, Flowers = new[] { "SnowDrift", "IceShard" }, FlowerCount = 90, GrassCount = 900, GrassHeight = 0.24f,
                Patches = new[]
                {
                    new Patch(9, 6, 1.9f, 0.5f, "Crystal_A", "Crystal_B", "IceShard", "SnowDrift"),
                    new Patch(8, 6, 2f, 0.4f, "FrostBush", "SnowDrift", "FrostBush"),
                    new Patch(6, 5, 1.8f, 0.7f, "SnowLog", "FrostBush", "Pine_Small", "SnowDrift")
                }
            },
            ["Island_Under"] = new Theme
            {
                Trees = new string[0], Shrubs = new[] { "Crystal_A", "Crystal_B" }, ShrubCount = 9, Rocks = new[] { "Boulder_Slate" }, RockCount = 9,
                Flowers = new[] { "IceShard", "SnowDrift" }, FlowerCount = 34, Patches = new Patch[0]
            },
            ["Island_Volcano"] = new Theme
            {
                Trees = new[] { "DeadTree" }, TreeCount = 30, Shrubs = new[] { "Ember_Rock", "Columns_Basalt", "CharredLog", "Vent" }, ShrubCount = 50,
                Rocks = new[] { "Boulder_Basalt" }, RockCount = 44, Flowers = new[] { "Obsidian", "AshMound" }, FlowerCount = 80, GrassCount = 800, GrassHeight = 0.24f,
                Patches = new[]
                {
                    new Patch(8, 6, 1.9f, 0.6f, "Vent", "AshMound", "Ember_Rock", "Obsidian"),
                    new Patch(8, 6, 1.8f, 0.5f, "Columns_Basalt", "Obsidian", "Boulder_Basalt"),
                    new Patch(6, 5, 1.8f, 0.7f, "CharredLog", "AshMound", "DeadTree")
                }
            }
        };

        private readonly IslandPlan plan;
        private readonly Transform root;
        private readonly Dictionary<string, GameObject> props;
        private readonly System.Random random;
        private readonly Theme theme;

        public IslandDresser(IslandPlan plan, Transform root, Dictionary<string, GameObject> props)
        {
            this.plan = plan;
            this.root = root;
            this.props = props;
            random = new System.Random(plan.Seed * 31);
            theme = Themes[plan.Theme ?? plan.Name];
        }

        public void Dress()
        {
            BuildCliffs();
            BuildPaths();
            Transform holder = BuildKit.Child(root, "Props", Vector3.zero);
            foreach (Patch patch in theme.Patches) ScatterPatch(holder, patch);
            Scatter(holder, theme.Trees, Dense(theme.TreeCount), 3.1f, 1.5f, 1.4f, 0.85f, 1.25f, 0.4f, true);
            Scatter(holder, theme.Rocks, Dense(theme.RockCount), 2.4f, 0.9f, 1.1f, 0.7f, 1.35f, 0.75f, true);
            Scatter(holder, theme.Shrubs, Dense(theme.ShrubCount), 1.8f, 0.7f, 1f, 0.8f, 1.3f, 0.5f, true);
            Scatter(holder, theme.Flowers, Dense(theme.FlowerCount), 0.7f, 0.2f, 0.5f, 0.8f, 1.2f, 0f, false);
            BuildGrass();
        }

        private int Dense(int count) => Mathf.RoundToInt(count * plan.Density);

        private void BuildCliffs()
        {
            var mesh = new LowPolyMesh();
            int seed = plan.Seed * 100;
            plan.EachCliff(1.35f, (p, high, low, up) =>
            {
                float tall = high - low, yaw = Mathf.Atan2(up.x, up.y) * Mathf.Rad2Deg;
                Color color = Shade(Color.Lerp(plan.Colors.Rock, plan.Colors.RockLight, Range(random, 0.15f, 0.8f)), Range(random, 0.9f, 1.1f));
                // 세로로 갈라진 각진 암벽: 뒤쪽 큰 판, 앞쪽에 한 단 낮은 판
                var across = new Vector2(up.y, -up.x);
                for (int layer = 0; layer < 2; layer++)
                {
                    float height = tall * (layer == 0 ? Range(random, 0.95f, 1.08f) : Range(random, 0.4f, 0.72f)) + 0.5f;
                    Vector2 at = p - up * (layer * 0.62f - 0.05f) + across * Range(random, -0.35f, 0.35f);
                    var block = new Vector3(Range(random, 1.25f, 1.9f) * (layer == 0 ? 1f : 0.72f), height, Range(random, 0.95f, 1.3f));
                    Quaternion lean = Quaternion.Euler(Range(random, 3f, 11f), 0f, Range(random, -6f, 6f));
                    mesh.Slab(new Vector3(at.x, low - 0.5f + height * 0.5f, at.y), block, yaw + Range(random, -13f, 13f), Shade(color, layer == 0 ? 1f : 0.9f), ++seed, 0.17f, 0.14f, Quaternion.Euler(0f, yaw, 0f) * lean * Quaternion.Euler(0f, -yaw, 0f));
                }

                // 발치에 떨어진 돌
                if (random.NextDouble() > 0.45) return;
                float size = Range(random, 0.25f, 0.55f);
                Vector2 foot = p - up * Range(random, 1.3f, 1.9f);
                if (plan.InPassage(foot) || plan.InRamp(foot) || plan.InWaterway(foot) || plan.TrailDistance(foot) < 0.5f || plan.IsPaved(foot)) return;
                mesh.Slab(plan.OnGround(foot, size * 0.2f), new Vector3(size * 1.5f, size, size * 1.2f), yaw + Range(random, -40f, 40f), color, ++seed, 0.14f, 0.12f);
            });
            BuildKit.Part(root, "Cliffs", BuildKit.SaveMesh(plan.Name + "_Cliffs", mesh.ToMesh()), BuildKit.Solid);
        }

        private const float SlopeThickness = 0.4f;

        private void BuildPaths()
        {
            var mesh = new LowPolyMesh();
            foreach (IslandPlan.Trail trail in plan.Trails)
            {
                for (int i = 0; i < trail.Points.Length - 1; i++)
                {
                    Vector2 a = trail.Points[i], way = trail.Points[i + 1] - a;
                    float length = way.magnitude;
                    way /= length;
                    for (float d = 0f; d < length; d += 0.72f)
                    {
                        for (int s = -1; s <= 1; s++)
                        {
                            if (random.NextDouble() < 0.3) continue;
                            Vector2 p = a + way * (d + Range(random, -0.2f, 0.2f)) + Vector2.Perpendicular(way) * (s * trail.HalfWidth * 0.62f + Range(random, -0.12f, 0.12f));
                            if (plan.InPassage(p) || plan.InRamp(p) || plan.Height(p) < 1.5f || plan.IsBlocked(p, 0.3f) || Steepness(p) > 0.25f) continue;
                            float yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg + Range(random, -16f, 16f);
                            var stone = new Vector3(Range(random, 0.42f, 0.66f), 0.1f, Range(random, 0.4f, 0.62f));
                            // 밝은 디딤돌이나 다른 길의 돌과 겹치면 놓지 않는다
                            if (!plan.ClaimStone(p, Mathf.Max(stone.x, stone.z) * 0.5f)) continue;
                            mesh.Slab(plan.OnGround(p, 0.01f), stone, yaw, Shade(plan.Colors.Path, Range(random, 0.8f, 1.12f)), random.Next(), 0.03f, 0.05f);
                        }
                    }
                }
            }

            foreach (IslandPlan.Ramp ramp in plan.Ramps)
            {
                var steps = new LowPolyMesh();
                Vector2 way = ramp.B - ramp.A;
                Structures.Steps(steps, way.magnitude, ramp.HeightB - ramp.HeightA, ramp.HalfWidth, plan.Rough != null && plan.Rough(ramp.A) < 0.1f ? Hex("B08A5E") : Color.Lerp(plan.Colors.Path, plan.Colors.RockLight, 0.5f), random.Next());
                GameObject part = BuildKit.Part(root, "Steps", BuildKit.SaveMesh($"{plan.Name}_Steps_{plan.Ramps.IndexOf(ramp)}", steps.ToMesh()), BuildKit.Solid);
                part.transform.localPosition = new Vector3(ramp.A.x, ramp.HeightA, ramp.A.y);
                part.transform.localRotation = Quaternion.Euler(0f, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 0f);
                // 울퉁불퉁한 땅 대신 곧은 비탈을 밟고 오른다. 양 끝은 위아래 땅과 높이가 같아 턱이 없다
                float rise = ramp.HeightB - ramp.HeightA;
                Quaternion tilt = Quaternion.Euler(-Mathf.Atan2(rise, way.magnitude) * Mathf.Rad2Deg, 0f, 0f);
                Transform slope = BuildKit.Child(part.transform, "Slope", new Vector3(0f, rise, way.magnitude) * 0.5f + tilt * Vector3.down * (SlopeThickness * 0.5f));
                slope.localRotation = tilt;
                slope.gameObject.AddComponent<BoxCollider>().size = new Vector3(ramp.HalfWidth * 2f + 0.4f, SlopeThickness, new Vector2(rise, way.magnitude).magnitude);
            }

            GameObject stones = BuildKit.Part(root, "PathStones", BuildKit.SaveMesh(plan.Name + "_Paths", mesh.ToMesh()), BuildKit.Solid);
            BuildKit.NoShadow(stones);
        }

        private float Steepness(Vector2 p)
        {
            float dx = plan.Height(p + new Vector2(0.3f, 0f)) - plan.Height(p - new Vector2(0.3f, 0f));
            float dz = plan.Height(p + new Vector2(0f, 0.3f)) - plan.Height(p - new Vector2(0f, 0.3f));
            return new Vector2(dx, dz).magnitude / 0.6f;
        }

        private readonly List<Vector3> placed = new List<Vector3>();

        private bool IsFree(Vector2 p, float trailGap, float flatGap, float margin)
        {
            if (plan.Inland(p) < 0.9f || plan.Height(p) < 1.6f || plan.Walkable(p) < 0.25f || plan.InPassage(p) || plan.InRamp(p) || plan.InWaterway(p)) return false;
            // 지하에서는 바위 천장 위와 돌을 쌓은 방을 비워 둔다
            if (plan.Cave != null && (plan.Height(p) > IslandPlans.Ground + 0.5f || plan.Rough(p) < 0.1f)) return false;
            if (margin > 0.3f && Vector2.Distance(p, plan.BeachIn) < 4.6f) return false; // 입구 앞은 틔워 둔다
            if (plan.TrailDistance(p) < trailGap || plan.IsBlocked(p, margin)) return false;
            foreach (Vector3 flat in plan.Flats)
                if (Vector2.Distance(p, new Vector2(flat.x, flat.y)) < flat.z + flatGap) return false;
            return true;
        }

        private void Scatter(Transform holder, string[] names, int count, float spacing, float trailGap, float flatGap, float minScale, float maxScale, float solid, bool isObstacle)
        {
            if (names.Length == 0) return;
            Rect area = plan.Bounds;
            int done = 0;
            for (int attempt = 0; attempt < count * 60 && done < count; attempt++)
            {
                var p = new Vector2(Range(random, area.xMin, area.xMax), Range(random, area.yMin, area.yMax));
                if (!IsFree(p, trailGap, flatGap, solid + 0.7f)) continue;
                bool crowded = false;
                foreach (Vector3 other in placed) crowded |= Vector2.Distance(p, new Vector2(other.x, other.y)) < Mathf.Min(spacing, other.z);
                if (crowded) continue;

                Spawn(holder, names[random.Next(names.Length)], p, Range(random, minScale, maxScale), isObstacle ? solid : 0f, spacing);
                done++;
            }
        }

        private void Spawn(Transform holder, string name, Vector2 p, float scale, float solid, float spacing)
        {
            GameObject prop = BuildKit.Spawn(props[name], holder);
            prop.transform.localPosition = plan.OnGround(p, -0.05f);
            prop.transform.localRotation = Quaternion.Euler(0f, Range(random, 0f, 360f), 0f);
            prop.transform.localScale = Vector3.one * scale;
            if (solid <= 0f) return;
            placed.Add(new Vector3(p.x, p.y, spacing));
            plan.Obstacles.Add(new IslandPlan.Obstacle { Center = p, Half = Vector2.one * (solid * scale) });
        }

        private void ScatterPatch(Transform holder, Patch patch)
        {
            Rect area = plan.Bounds;
            for (int attempt = 0, done = 0; attempt < patch.Count * 60 && done < patch.Count; attempt++)
            {
                var center = new Vector2(Range(random, area.xMin, area.xMax), Range(random, area.yMin, area.yMax));
                if (!IsFree(center, 1.1f, 1f, patch.Solid + 0.7f) || placed.Exists(other => Vector2.Distance(center, new Vector2(other.x, other.y)) < patch.Radius + 1.2f)) continue;
                Spawn(holder, patch.Names[0], center, Range(random, 0.95f, 1.25f), patch.Solid, 1.4f);
                for (int i = 1; i < patch.Members; i++)
                {
                    string name = patch.Names[1 + random.Next(patch.Names.Length - 1)];
                    bool isSolid = props[name].GetComponent<Collider>() != null;
                    float angle = i * 2.4f + Range(random, -0.4f, 0.4f);
                    Vector2 p = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (patch.Radius * Mathf.Sqrt((i + 0.6f) / patch.Members));
                    if (IsFree(p, isSolid ? 0.8f : 0.2f, isSolid ? 0.7f : 0.2f, 0.05f)) Spawn(holder, name, p, Range(random, 0.75f, 1.15f), isSolid ? 0.45f : 0f, 1.1f);
                }

                done++;
            }
        }

        // 풀은 수가 많아서 한 메시로 굽는다. 무리 지어 나고 길가에는 짧게 난다
        private void BuildGrass()
        {
            var mesh = new LowPolyMesh();
            Rect area = plan.Bounds;
            int done = 0;
            for (int attempt = 0; attempt < Dense(theme.GrassCount) * 12 && done < Dense(theme.GrassCount); attempt++)
            {
                var p = new Vector2(Range(random, area.xMin, area.xMax), Range(random, area.yMin, area.yMax));
                float clump = Mathf.PerlinNoise(p.x * 0.21f + plan.Seed, p.y * 0.21f + 70f);
                if (clump < Range(random, 0.25f, 0.75f) || !IsFree(p, 0.15f, -1f, 0.1f) || (plan.Bed != null && plan.Bed(p) > 0.3f) || plan.IsPaved(p)) continue;
                Vector3 ground = plan.OnGround(p);
                float tall = theme.GrassHeight * (0.55f + clump * 0.9f);
                Color dark = plan.Colors.GrassDark, light = Shade(plan.Colors.GrassLight, Range(random, 0.8f, 1.1f));
                for (int i = 0; i < 7; i++)
                {
                    float angle = i * 2.4f + done;
                    var dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    Vector3 blade = ground + dir * Range(random, 0f, 0.24f) + Vector3.down * 0.03f;
                    Vector3 tip = blade + dir * Range(random, 0.04f, 0.2f) + Vector3.up * (tall * Range(random, 0.6f, 1.15f));
                    mesh.GrassBlade(blade, tip, Vector3.Cross(dir, Vector3.up) * 0.032f, dark, light);
                }

                done++;
            }

            if (done > 0) BuildKit.NoShadow(BuildKit.Part(root, "Grass", BuildKit.SaveMesh(plan.Name + "_Grass", mesh.ToMesh()), BuildKit.Foliage));
        }
    }
}
