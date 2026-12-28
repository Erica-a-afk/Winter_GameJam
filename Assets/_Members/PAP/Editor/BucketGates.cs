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

            GameObject bucket = BuildKit.Model(holder, "Bucket", site.MeshName("Bucket"), new Vector3(bucketX, BucketHeight, 0f), 0f, m => Bucket(m, isLeaky));
            BoxCollider body = bucket.AddComponent<BoxCollider>();
            body.center = Vector3.up * BucketTall * 0.5f;
            body.size = new Vector3(BucketRadius * 1.8f, BucketTall, BucketRadius * 1.8f);
            Transform bucketTie = BuildKit.Child(bucket.transform, "Tie", Vector3.up * (BucketTall + 0.46f));

            GameObject water = BuildKit.Model(bucket.transform, "Water", site.MeshName("BucketWater"), Vector3.up * (BucketTall - 0.13f), 0f, m => Disc(m, BucketRadius * 0.93f, 1f));
            water.GetComponent<Renderer>().sharedMaterial = BuildKit.Lake;
            BuildKit.NoShadow(water);
            water.SetActive(false);
            GameObject ice = BuildKit.Model(bucket.transform, "Ice", site.MeshName("BucketIce"), Vector3.up * (BucketTall - 0.22f), 0f, m =>
            {
                for (int i = 0; i < 6; i++)
                {
                    float a = i * 1.26f, reach = i == 0 ? 0f : 0.24f;
                    m.Rock(new Vector3(Mathf.Cos(a) * reach, 0.05f + i % 3 * 0.05f, Mathf.Sin(a) * reach), new Vector3(0.21f, 0.19f, 0.2f), Glow(Hex("A5D3E8"), 0.05f), 500 + i, 11, i * 61f, 2);
                }
            });
            ice.SetActive(false);

            Transform HangRope(string name, float x) =>
                BuildKit.Model(holder, name, site.MeshName(name), new Vector3(x, BeamHeight - 0.34f, 0f), 0f, m => m.Rope(Vector3.zero, Vector3.down, 0.045f, RopeColor)).transform;
            Transform doorRope = HangRope("DoorRope", 0f), bucketRope = HangRope("BucketRope", bucketX);
            doorRope.localScale = new Vector3(1f, doorRope.position.y - doorTie.position.y, 1f);
            bucketRope.localScale = new Vector3(1f, bucketRope.position.y - bucketTie.position.y, 1f);

            GameObject leaks = isLeaky ? Leaks(site, bucket.transform) : null;
            // 문이나 물통 바로 앞에서 던진 것만 받는다. 바다 건너에서 던진 항아리는 닿지 않는다
            site.Trigger(holder, "PourSensor", new Vector3(side * 1.25f, 1.7f, -0.35f), new Vector3(3f, 2.2f, 0.8f));
            ParticleSystem splash = BuildKit.CreateBurst(bucket.transform, "Splash", new Color(0.72f, 0.9f, 1f, 0.35f), 60, 1.8f);
            splash.transform.localPosition = Vector3.up * BucketTall;

            Cutscene scene = site.Scene(site.Root, holder.localPosition + holder.localRotation * new Vector3(side * 0.6f, 1.5f, 0f), 15f, 38f);
            scene.name = "BucketScene";
            var gate = holder.gameObject.AddComponent<BucketGate>();
            BuildKit.SetFields(gate, ("door", door.transform), ("bucket", bucket.transform), ("doorRope", doorRope), ("bucketRope", bucketRope), ("doorTie", doorTie), ("bucketTie", bucketTie),
                ("water", water.transform), ("ice", ice), ("leaks", leaks), ("zone", zone), ("splash", splash), ("dust", site.Dust(holder, Vector3.up * 0.15f, 1.4f)), ("cutscene", scene));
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
