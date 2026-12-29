using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>도르래 양쪽에 문과 물통을 매단 문. 물통이 무거워지면 문이 올라간다.</summary>
    public static class BucketGates
    {
        private const float DoorWidth = 2.1f, DoorHeight = 1.95f, PostX = 1.32f, BeamHeight = 3.95f, PulleyRadius = 0.2f;
        private const float BucketReach = 2.2f, BucketHeight = 1.3f, BucketRadius = 0.48f, BucketTall = 0.8f;
        private const float WallZ = 0.95f, WallThick = 0.7f, WallHeight = 2.3f;

        private static readonly Color RopeColor = Hex("B79A68"), Oak = Hex("6B4F38"), OakLight = Hex("8E6E48"), OakWet = Hex("3E2E22"), Iron = Hex("3A3C44");

        /// <summary>
        /// 길목 opening을 돌담으로 막고 가운데에 문을 단다. 길은 z축이고 물통은 side 쪽(x축)에 매달린다.
        /// isLeaky면 물통에 구멍이 있어 물로는 문이 버티지 못한다.
        /// </summary>
        public static void Create(IslandSite site, Vector2 at, float yaw, float opening, bool isLeaky, WalkZone zone, Color stone, int side = -1)
        {
            float bucketX = side * BucketReach;
            Transform holder = BuildKit.Child(site.Root, "BucketGate", site.Plan.OnGround(at));
            holder.localRotation = Quaternion.Euler(0f, yaw, 0f);

            for (int s = -1; s <= 1; s += 2)
            {
                float length = opening * 0.5f - PostX + 0.3f, x = s * (PostX - 0.1f + length * 0.5f);
                GameObject wall = BuildKit.Model(holder, "Wall", site.MeshName("BucketWall"), new Vector3(x, -0.1f, WallZ), 0f, m => Structures.Masonry(m, Vector3.zero, length, WallHeight, WallThick, stone, 30 + s, 0.12f));
                site.Block(wall, Vector3.up * 1.5f, new Vector3(length, 3.2f, WallThick));
            }

            GameObject frame = BuildKit.Model(holder, "Frame", site.MeshName("BucketFrame"), Vector3.zero, 0f, m => Frame(m, stone, side));
            for (int s = -1; s <= 1; s += 2) site.Block(frame, new Vector3(s * PostX, 1.9f, 0.3f), new Vector3(0.5f, 3.8f, 1.1f));

            GameObject door = BuildKit.Model(holder, "Door", site.MeshName("BucketDoor"), Vector3.up * 0.02f, 0f, Door);
            site.Block(door, new Vector3(0f, DoorHeight * 0.5f, 0f), new Vector3(DoorWidth, DoorHeight, 0.4f), 0f, true);
            Transform doorTie = BuildKit.Child(door.transform, "Tie", Vector3.up * (DoorHeight + 0.06f));

            GameObject bucket = HangBucket(site, holder, new Vector3(bucketX, BucketHeight, 0f), isLeaky, out Transform bucketTie, out GameObject water, out GameObject ice, out ParticleSystem splash);

            Transform HangRope(string name, float x) =>
                BuildKit.Model(holder, name, site.MeshName(name), new Vector3(x, BeamHeight - 0.34f, 0f), 0f, m => m.Rope(Vector3.zero, Vector3.down, 0.045f, RopeColor)).transform;
            Transform doorRope = HangRope("DoorRope", 0f), bucketRope = HangRope("BucketRope", bucketX);
            doorRope.localScale = new Vector3(1f, doorRope.position.y - doorTie.position.y, 1f);
            bucketRope.localScale = new Vector3(1f, bucketRope.position.y - bucketTie.position.y, 1f);

            GameObject leaks = isLeaky ? Leaks(site, bucket.transform) : null;
            // 문이나 물통 바로 앞에서 던진 것만 받는다. 바다 건너에서 던진 항아리는 닿지 않는다
            site.Trigger(holder, "PourSensor", new Vector3(side * 1.25f, 1.7f, -0.35f), new Vector3(3f, 2.2f, 0.8f));

            Cutscene scene = site.Scene(site.Root, holder.localPosition + holder.localRotation * new Vector3(side * 0.6f, 1.5f, 0f), 15f, 38f);
            scene.name = "BucketScene";
            var gate = holder.gameObject.AddComponent<BucketGate>();
            BuildKit.SetFields(gate, ("door", door.transform), ("bucket", bucket.transform), ("doorRope", doorRope), ("bucketRope", bucketRope), ("doorTie", doorTie), ("bucketTie", bucketTie),
                ("water", water.transform), ("ice", ice), ("leaks", leaks), ("zone", zone), ("splash", splash), ("dust", site.Dust(holder, Vector3.up * 0.15f, 1.4f)), ("cutscene", scene));
        }

        // 줄에 매다는 물통. 물과 얼음은 꺼 둔 채로 담아 둔다
        private static GameObject HangBucket(IslandSite site, Transform holder, Vector3 at, bool isLeaky, out Transform tie, out GameObject water, out GameObject ice, out ParticleSystem splash)
        {
            GameObject bucket = BuildKit.Model(holder, "Bucket", site.MeshName("Bucket"), at, 0f, m => Bucket(m, isLeaky));
            BoxCollider body = bucket.AddComponent<BoxCollider>();
            body.center = Vector3.up * BucketTall * 0.5f;
            body.size = new Vector3(BucketRadius * 1.8f, BucketTall, BucketRadius * 1.8f);
            tie = BuildKit.Child(bucket.transform, "Tie", Vector3.up * (BucketTall + 0.46f));

            water = BuildKit.Model(bucket.transform, "Water", site.MeshName("BucketWater"), Vector3.up * (BucketTall - 0.13f), 0f, m => Disc(m, BucketRadius * 0.93f, 1f));
            water.GetComponent<Renderer>().sharedMaterial = BuildKit.Lake;
            BuildKit.NoShadow(water);
            water.SetActive(false);
            ice = BuildKit.Model(bucket.transform, "Ice", site.MeshName("BucketIce"), Vector3.up * (BucketTall - 0.22f), 0f, m =>
            {
                for (int i = 0; i < 6; i++)
                {
                    float a = i * 1.26f, reach = i == 0 ? 0f : 0.24f;
                    m.Rock(new Vector3(Mathf.Cos(a) * reach, 0.05f + i % 3 * 0.05f, Mathf.Sin(a) * reach), new Vector3(0.21f, 0.19f, 0.2f), Glow(Hex("A5D3E8"), 0.05f), 500 + i, 11, i * 61f, 2);
                }
            });
            ice.SetActive(false);
            splash = BuildKit.CreateBurst(bucket.transform, "Splash", new Color(0.72f, 0.9f, 1f, 0.35f), 60, 1.8f);
            splash.transform.localPosition = Vector3.up * BucketTall;
            return bucket;
        }

        /// <summary>
        /// 끝이 물에 처박힌 나무다리. a 쪽 문틀의 굴대에 다리 줄과 물통 줄이 함께 감겨 있어, 물통을 채우면 다리가 a에서 b까지 올라온다.
        /// </summary>
        public static void Bridge(IslandSite site, Vector2 a, Vector2 b, WalkZone zone, Color stone)
        {
            const float width = 1.9f, postX = 1.3f, axleHeight = 3.6f, hang = 28f, bucketX = -2.6f, bucketZ = -0.28f, bucketY = 1.72f, surface = 0.03f;
            Vector2 way = (b - a).normalized;
            float span = Vector2.Distance(a, b), reach = span + 0.5f, tieZ = reach - 0.5f;
            Transform holder = BuildKit.Child(site.Root, "HoistBridge", new Vector3(a.x, site.BridgeBase(a, b), a.y));
            holder.localRotation = Quaternion.LookRotation(new Vector3(way.x, 0f, way.y));

            Transform floor = BuildKit.Child(holder, "Deck", new Vector3(0f, surface - 0.1f, reach * 0.5f));
            var deck = floor.gameObject.AddComponent<BoxCollider>();
            deck.size = new Vector3(width, 0.2f, reach + 0.3f);
            deck.enabled = false;
            BoxCollider gap = site.TurtleBlock(holder, new Vector3(0f, 2.4f, span * 0.5f), new Vector3(width + 1f, 6f, span - 0.5f));

            GameObject leaf = BuildKit.Model(holder, "Leaf", site.MeshName("HoistLeaf"), Vector3.zero, 0f, m =>
            {
                int planks = Mathf.RoundToInt(reach / 0.36f);
                float step = reach / planks;
                for (int i = 0; i < planks; i++)
                {
                    float z = (i + 0.5f) * step, wide = width - i * 5 % 4 * 0.06f;
                    m.Slab(new Vector3((i % 3 - 1) * 0.03f, surface - 0.06f, z), new Vector3(wide, 0.12f, step * 0.93f), (i % 3 - 1) * 1.3f, Shade(i % 4 == 0 ? OakLight : Oak, 0.9f + i * 7 % 5 * 0.06f), i, 0.025f, 0.02f);
                    // 널 위에 군데군데 얼어붙은 눈
                    if (i * 7 % 5 < 2) m.Slab(new Vector3((i % 2 == 0 ? 1f : -1f) * wide * 0.3f, surface + 0.005f, z), new Vector3(wide * 0.34f, 0.03f, step * 0.8f), i * 11 % 9 - 4f, Hex("DDE6EC"), i + 60, 0.015f, 0.05f);
                }

                for (int s = -1; s <= 1; s += 2)
                {
                    m.Timber(new Vector3(s * width * 0.34f, -0.17f, 0f), new Vector3(s * width * 0.34f, -0.17f, reach), 0.17f, 0.2f, Oak, 40 + s);
                    m.Strap(new Vector3(s * width * 0.46f, surface - 0.05f, tieZ), Vector3.forward, Vector3.right, new Vector2(0.09f, 0.1f), 0.12f, Iron);
                }
            });
            leaf.transform.localRotation = Quaternion.Euler(hang, 0f, 0f);

            const float axleZ = 0.12f;
            GameObject frame = BuildKit.Model(holder, "Frame", site.MeshName("HoistFrame"), Vector3.zero, 0f, m =>
            {
                foreach (float x in new[] { -postX, postX })
                {
                    int seed = Mathf.RoundToInt(x * 10f);
                    for (int i = 0; i < 2; i++) m.Slab(new Vector3(x, 0.1f + i * 0.28f, -0.1f), new Vector3(0.7f - i * 0.12f, 0.34f, 0.76f - i * 0.12f), 0f, Shade(stone, 0.84f + i * 0.12f), seed + i * 4, 0.05f, 0.04f);
                    m.Timber(new Vector3(x, 0.3f, -0.1f), new Vector3(x, axleHeight + 0.34f, -0.1f), 0.28f, 0.28f, Oak, seed + 3);
                    m.Timber(new Vector3(x, axleHeight * 0.62f, -0.16f), new Vector3(x, 0.05f, -1.5f), 0.17f, 0.18f, Oak, seed + 5);
                    m.Strap(new Vector3(x, axleHeight, -0.1f), Vector3.up, Vector3.right, new Vector2(0.15f, 0.15f), 0.22f, Iron);
                }

                m.Timber(new Vector3(postX + 0.35f, axleHeight + 0.44f, -0.1f), new Vector3(bucketX - 0.75f, axleHeight + 0.44f, -0.1f), 0.26f, 0.24f, OakLight, 11);
                // 들보 끝에 매달려 굴대 끝을 받치는 쇠고리
                m.Bar(new List<Vector3> { new Vector3(bucketX - 0.5f, axleHeight + 0.4f, -0.02f), new Vector3(bucketX - 0.5f, axleHeight, axleZ) }, _ => 0.05f, Iron);
            });
            foreach (float x in new[] { -postX, postX }) site.Block(frame, new Vector3(x, 1.8f, -0.2f), new Vector3(0.45f, 3.6f, 0.7f));

            // 다리 줄 두 가닥과 물통 줄이 한 굴대에 감겨 있다
            GameObject axle = BuildKit.Model(holder, "Axle", site.MeshName("HoistAxle"), new Vector3(0f, axleHeight, axleZ), 0f, m =>
            {
                m.Tube(Vector3.right * (postX + 0.2f), Vector3.right * (bucketX - 0.6f), 0.12f, 0.12f, 12, OakLight, Shade(OakLight, 0.8f));
                foreach (float x in new[] { -width * 0.46f, width * 0.46f }) m.Coil(new Vector3(x, 0f, 0f), Vector3.right, 0.15f, 0.04f, 5, RopeColor);
                // 물통 줄이 감긴 굵은 통. 통이 굵어 줄이 기둥 앞으로 비켜 내려온다
                m.Tube(new Vector3(bucketX - 0.24f, 0f, 0f), new Vector3(bucketX + 0.24f, 0f, 0f), axleZ - bucketZ - 0.05f, axleZ - bucketZ - 0.05f, 18, Oak, OakLight);
                m.Coil(new Vector3(bucketX, 0f, 0f), Vector3.right, axleZ - bucketZ, 0.045f, 4, RopeColor);
            });

            var ropes = new List<Object>();
            var ends = new List<Object>();
            for (int s = -1; s <= 1; s += 2)
            {
                Transform end = BuildKit.Child(leaf.transform, "RopeEnd", new Vector3(s * width * 0.46f, surface + 0.02f, tieZ));
                Transform rope = BuildKit.Model(holder, "BridgeRope", site.MeshName("HoistRope"), new Vector3(s * width * 0.46f, axleHeight, axleZ), 0f, m => m.Rope(Vector3.zero, Vector3.forward, 0.045f, RopeColor)).transform;
                Vector3 line = end.position - rope.position;
                rope.rotation = Quaternion.LookRotation(line);
                rope.localScale = new Vector3(1f, 1f, line.magnitude);
                ropes.Add(rope);
                ends.Add(end);
            }

            GameObject bucket = HangBucket(site, holder, new Vector3(bucketX, bucketY, bucketZ), false, out Transform tie, out GameObject water, out GameObject ice, out ParticleSystem splash);
            Transform bucketRope = BuildKit.Model(holder, "BucketRope", site.MeshName("HoistBucketRope"), new Vector3(bucketX, axleHeight, bucketZ), 0f, m => m.Rope(Vector3.zero, Vector3.down, 0.045f, RopeColor)).transform;
            bucketRope.localScale = new Vector3(1f, bucketRope.position.y - tie.position.y, 1f);
            site.Trigger(holder, "PourSensor", new Vector3(bucketX, 1.7f, bucketZ), new Vector3(1.5f, 2.4f, 1.6f));

            ParticleSystem frost = BuildKit.CreateBurst(bucket.transform, "Frost", new Color(0.88f, 0.96f, 1f, 0.2f), 40, 1.2f);
            frost.transform.localPosition = Vector3.up * BucketTall;
            Cutscene scene = site.Scene(site.Root, holder.localPosition + holder.localRotation * new Vector3(0.6f, 0.6f, span * 0.4f), 19f, 42f);
            scene.name = "HoistScene";
            var bridge = holder.gameObject.AddComponent<BucketBridge>();
            BuildKit.SetFields(bridge, ("bridge", leaf.transform), ("axle", axle.transform), ("bucket", bucket.transform), ("bucketRope", bucketRope), ("bucketTie", tie), ("water", water), ("ice", ice), ("deck", deck), ("gapBlocker", gap),
                ("zone", zone), ("splash", splash), ("frost", frost), ("dust", site.Dust(holder, new Vector3(0f, 0.15f, span), 1.6f)), ("cutscene", scene));
            BuildKit.SetArray(bridge, "ropes", ropes);
            BuildKit.SetArray(bridge, "ropeEnds", ends);
        }

        // 두 기둥과, 물통 쪽으로 길게 뻗은 들보. 밧줄이 들보 위 도르래 둘을 넘어간다
        private static void Frame(LowPolyMesh m, Color stone, int side)
        {
            float bucketX = side * BucketReach;
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < 2; i++) m.Slab(new Vector3(s * PostX, 0.12f + i * 0.3f, 0.05f), new Vector3(0.74f - i * 0.12f, 0.36f, 0.82f - i * 0.14f), 0f, Shade(stone, 0.84f + i * 0.12f), 6 + s + i * 4, 0.05f, 0.04f);
                m.Timber(new Vector3(s * PostX, 0.3f, 0f), new Vector3(s * PostX, BeamHeight, 0f), 0.3f, 0.3f, Oak, 3 + s);
                m.Strap(new Vector3(s * PostX, 1.1f, 0f), Vector3.up, Vector3.right, new Vector2(0.16f, 0.16f), 0.1f, Iron);
                m.Strap(new Vector3(s * PostX, BeamHeight - 0.28f, 0f), Vector3.up, Vector3.right, new Vector2(0.16f, 0.16f), 0.1f, Iron);
            }

            m.Timber(new Vector3(-side * (PostX + 0.35f), BeamHeight + 0.12f, 0f), new Vector3(bucketX + side * 0.4f, BeamHeight + 0.12f, 0f), 0.26f, 0.28f, OakLight, 11);
            m.Timber(new Vector3(side * PostX, BeamHeight - 1.05f, 0f), new Vector3(bucketX - side * 0.3f, BeamHeight, 0f), 0.16f, 0.18f, Oak, 12);
            foreach (float x in new[] { 0f, bucketX }) m.Pulley(new Vector3(x + (x == 0f ? side : -side) * PulleyRadius * 0.74f, BeamHeight - 0.34f, 0f), PulleyRadius, 0.36f, OakLight, Iron);
            m.Rope(new Vector3(side * PulleyRadius, BeamHeight - 0.34f + PulleyRadius * 0.74f, 0f), new Vector3(bucketX - side * PulleyRadius, BeamHeight - 0.34f + PulleyRadius * 0.74f, 0f), 0.045f, RopeColor);
        }

        // 너머가 들여다보이는 통나무 살문
        private static void Door(LowPolyMesh m)
        {
            const int bars = 7;
            for (int i = 0; i < bars; i++)
            {
                float x = Mathf.Lerp(-DoorWidth * 0.5f + 0.1f, DoorWidth * 0.5f - 0.1f, i / (bars - 1f));
                m.Tube(new Vector3(x, 0.16f, 0f), new Vector3(x, DoorHeight - 0.04f, 0f), 0.085f, 0.08f, 8, Shade(OakLight, 0.86f + i % 3 * 0.1f), Shade(OakLight, 0.95f + i % 2 * 0.08f));
                m.Tube(new Vector3(x, 0.16f, 0f), new Vector3(x, 0f, 0f), 0.085f, 0.01f, 8, Iron, Iron);
            }

            foreach (float y in new[] { 0.45f, 1.05f, DoorHeight - 0.14f })
            {
                m.Timber(new Vector3(-DoorWidth * 0.5f, y, 0f), new Vector3(DoorWidth * 0.5f, y, 0f), 0.16f, 0.24f, Oak, Mathf.RoundToInt(y * 10f));
                for (int i = 0; i < bars; i++) m.Rivet(new Vector3(Mathf.Lerp(-DoorWidth * 0.5f + 0.1f, DoorWidth * 0.5f - 0.1f, i / (bars - 1f)), y, -0.12f), Vector3.back, 0.032f, Iron);
            }

            m.Coil(new Vector3(0f, DoorHeight - 0.14f, 0f), Vector3.right, 0.17f, 0.035f, 4, RopeColor);
            m.Rope(new Vector3(0f, DoorHeight, 0f), new Vector3(0f, DoorHeight + 0.1f, 0f), 0.045f, RopeColor);
        }

        // 널을 둘러 쇠테로 조인 물통. 구멍 난 것은 앞쪽 널 두 장이 부러져 있다
        private static void Bucket(LowPolyMesh m, bool isLeaky)
        {
            const int staves = 14;
            float Girth(float y) => Mathf.Lerp(0.8f, 1f, y / BucketTall) * BucketRadius;
            m.Tube(Vector3.up * 0.04f, Vector3.up * 0.1f, Girth(0.05f) * 0.96f, Girth(0.1f) * 0.96f, 14, OakWet, OakWet);
            for (int i = 0; i < staves; i++)
            {
                float angle = i * Mathf.PI * 2f / staves - Mathf.PI * 0.5f;
                var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                bool isBroken = isLeaky && (i == 0 || i == 1 || i == staves - 2);
                Color wood = Shade(i % 3 == 0 ? OakLight : Oak, 0.9f + i * 5 % 4 * 0.07f);
                if (!isBroken) Stave(0f, BucketTall, wood);
                else
                {
                    // 부러진 자리 위아래만 남고, 둘레는 물이 밴 자국으로 짙다
                    float gap = 0.2f + i % 2 * 0.07f;
                    Stave(0f, gap, OakWet);
                    Stave(gap + 0.2f, BucketTall, wood);
                }

                void Stave(float from, float to, Color color)
                {
                    float middle = (from + to) * 0.5f;
                    m.Slab(way * Girth(middle) + Vector3.up * middle, new Vector3(BucketRadius * 2f * Mathf.PI / staves * 0.99f * Girth(middle) / BucketRadius, to - from, 0.055f), 90f - angle * Mathf.Rad2Deg, color, i + 20, 0.012f, 0.012f);
                }
            }

            foreach (float y in new[] { 0.13f, BucketTall - 0.17f })
            {
                float r = Girth(y) + 0.03f;
                m.Turned(Vector3.up * y, Vector3.up, Iron, 22, new Vector2(r, -0.04f), new Vector2(r + 0.025f, -0.035f), new Vector2(r + 0.025f, 0.035f), new Vector2(r, 0.04f));
            }

            var handle = new List<Vector3>();
            for (int i = 0; i <= 12; i++) handle.Add(new Vector3(-Mathf.Cos(i * Mathf.PI / 12f) * BucketRadius * 1.04f, BucketTall - 0.1f + Mathf.Sin(i * Mathf.PI / 12f) * 0.56f, 0f));
            m.Bar(handle, _ => 0.026f, Iron);
        }

        // 부러진 널 틈으로 쏟아지는 세 줄기와, 그 아래 고인 웅덩이
        private static GameObject Leaks(IslandSite site, Transform bucket)
        {
            Transform leaks = BuildKit.Child(bucket, "Leaks", Vector3.zero);
            for (int i = 0; i < 3; i++)
            {
                float side = (i - 1) * 0.2f, reach = 0.42f - Mathf.Abs(i - 1) * 0.1f;
                var line = new List<Vector3>();
                for (int k = 0; k <= 7; k++)
                {
                    float t = k / 7f;
                    line.Add(new Vector3(side * (1f + t * 0.4f), 0.3f - 1.2f * t * t, -BucketRadius * 0.82f - reach * t));
                }

                site.Stream(leaks, "Leak", line, p => Mathf.Lerp(0.05f, 0.1f, Mathf.InverseLerp(0.3f, -0.9f, p.y)), BuildKit.Spill);
            }

            GameObject puddle = BuildKit.Model(leaks, "Puddle", site.MeshName("BucketPuddle"), new Vector3(0f, -0.82f, -0.75f), 0f, m => Disc(m, 0.7f, 0.8f));
            puddle.GetComponent<Renderer>().sharedMaterial = BuildKit.Puddle;
            BuildKit.NoShadow(puddle);
            leaks.gameObject.SetActive(false);
            return leaks.gameObject;
        }

        private static void Disc(LowPolyMesh m, float radius, float depth)
        {
            const int sides = 20;
            Vector3 Rim(int k)
            {
                float angle = k % sides * Mathf.PI * 2f / sides;
                return new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius * depth);
            }

            for (int k = 0; k < sides; k++) m.FlowQuad(Rim(k + 1) * 0.02f, Rim(k + 1), Rim(k), Rim(k) * 0.02f, Vector2.zero, new Vector2(0.3f, 0f), new Vector2(0.3f, 0.3f), new Vector2(0f, 0.3f));
        }
    }
}
