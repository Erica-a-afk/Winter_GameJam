using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>던진 항아리로 끊어진 길을 잇는 것들. 쓰러지는 죽은 나무와 금 간 돌기둥, 바람개비가 도는 동안 내려오는 도개교.</summary>
    public static class Crossings
    {
        private static readonly Color DeadBark = Hex("6E5846"), DeadLight = Hex("A08B73"), FreshWood = Hex("D3A265");
        private static readonly Color Rope = Hex("B79A68");

        /// <summary>
        /// 도랑 끝에 기운 채 서 있는 죽은 나무. 밑동이 패어 있고, 항아리로 맞히면 도랑 위로 쓰러져 통나무다리가 된다.
        /// 나무는 passage의 A에서 B 쪽으로 쓰러진다.
        /// </summary>
        public static void DeadTree(IslandSite site, IslandPlan.Passage passage, WalkZone zone)
        {
            const float length = 7.2f, sunk = 0.35f, foot = 0.62f, lean = 4f;
            Vector2 way = passage.B - passage.A, along = way.normalized, root = passage.A + along * 0.2f;
            float half = way.magnitude * 0.5f, yaw = Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg;
            // 누웠을 때 통나무가 땅에 반쯤 묻히게, 도는 축을 땅속에 둔다
            Transform holder = BuildKit.Child(site.Root, "DeadTree", site.Plan.OnGround(root, -sunk));
            holder.localRotation = Quaternion.Euler(0f, yaw, 0f);
            float Girth(float y) => Mathf.Lerp(foot, 0.2f, y / length);

            GameObject trunk = BuildKit.Model(holder, "Trunk", site.MeshName("DeadTrunk"), Vector3.zero, 0f, m =>
            {
                // 쓰러질 쪽(+z)이 도끼로 찍은 듯 쐐기꼴로 깊게 패어 속살이 보인다
                float Notch(float y) => Mathf.Lerp(-0.14f, foot + 0.1f, y < 1.12f ? (1.12f - y) / 0.22f : (y - 1.12f) / 0.62f);
                List<Vector3[]> Trunk(float size, float lift)
                {
                    const int rows = 46, sides = 26;
                    var rings = new List<Vector3[]>();
                    for (int r = 0; r <= rows; r++)
                    {
                        float y = length * Mathf.Pow(r / (float)rows, 1.25f);
                        var ring = new Vector3[sides];
                        for (int i = 0; i < sides; i++)
                        {
                            float a = i * Mathf.PI * 2f / sides, ridge = 0.93f + 0.07f * Mathf.Sin(a * 6f + Mathf.Sin(y * 0.9f) * 1.4f) - 0.05f * Mathf.PerlinNoise(a * 2f + 9f, y * 2.1f);
                            float z = Mathf.Sin(a) * Girth(y) * ridge * size;
                            ring[i] = new Vector3(Mathf.Cos(a) * Girth(y) * ridge * size + Mathf.Sin(y * 0.9f) * 0.07f, y, Mathf.Min(z, Notch(y) + lift));
                        }

                        rings.Add(ring);
                    }

                    return rings;
                }

                m.Loft(Trunk(1f, 0f), DeadBark);
                m.Loft(Trunk(0.95f, 0.02f), FreshWood);
                // 잎 없는 가지. 누웠을 때 길을 가리지 않게 양옆으로만 뻗는다
                for (int i = 0; i < 9; i++)
                {
                    float side = i % 2 == 0 ? -1f : 1f, y = 3.5f + i * 0.42f, reach = 1.7f - i * 0.1f;
                    Vector3 from = new Vector3(0f, y, 0f), elbow = new Vector3(side * reach * 0.6f, y + 0.55f, (i % 3 - 1) * 0.18f), tip = new Vector3(side * reach, y + 1.3f, (i % 3 - 1) * 0.3f);
                    m.Tube(from, elbow, Girth(y) * 0.5f, 0.08f, 6, DeadBark, DeadLight);
                    m.Tube(elbow, tip, 0.08f, 0.02f, 5, DeadLight, DeadLight);
                    m.Tube(elbow, elbow + new Vector3(side * 0.62f, 0.12f, 0f), 0.05f, 0.015f, 5, DeadLight, DeadLight);
                }
            });
            trunk.transform.localRotation = Quaternion.Euler(lean, 0f, 0f);

            BuildKit.Model(holder, "Roots", site.MeshName("DeadRoots"), Vector3.up * sunk, 0f, m =>
            {
                for (int i = 0; i < 7; i++)
                {
                    // 다리가 놓이는 앞쪽은 비운다
                    float a = (i - 3f) * 0.62f;
                    var out1 = new Vector3(Mathf.Sin(a), 0f, -Mathf.Cos(a));
                    m.Tube(out1 * 0.35f + Vector3.up * 0.34f, out1 * (1.15f + i % 3 * 0.25f) + Vector3.down * 0.12f, 0.24f, 0.07f, 6, DeadBark, Shade(DeadBark, 0.8f));
                }
            });

            BoxCollider standing = site.Block(holder.gameObject, new Vector3(0f, 2.4f, 0f), new Vector3(1.7f, 4.8f, 1.3f), 0f, true);
            Transform fallen = BuildKit.Child(holder, "Fallen", Vector3.zero);
            fallen.localRotation = Quaternion.Euler(90f, 0f, 0f);

            // 쓰러진 통나무 윗면을 따라 걷는 면. x축이 A에서 B로 향한다
            Vector2 middle = (passage.A + passage.B) * 0.5f;
            Transform log = BuildKit.Child(site.Root, "LogBridge", new Vector3(middle.x, site.BridgeBase(passage.A, passage.B), middle.y));
            log.localRotation = Quaternion.Euler(0f, yaw - 90f, 0f);
            site.Deck(log.gameObject, half, 1.5f, x => Mathf.Max(0.02f, (Girth(x + half) - sunk) * Mathf.Clamp01((half - Mathf.Abs(x)) / 0.8f)));
            var deck = log.GetComponent<MeshCollider>();
            deck.enabled = false;
            BoxCollider gap = site.TurtleBlock(log, Vector3.up, new Vector3(half * 2f - 1.4f, 6f, 2.2f));
            BuildKit.SetFields(holder.gameObject.AddComponent<FallingPillar>(), ("pillar", trunk.transform), ("fallen", fallen), ("standing", standing), ("ramp", deck), ("gapBlocker", gap), ("zone", zone), ("dust", site.Dust(holder, new Vector3(0f, sunk + 0.2f, half * 1.7f), 3f)));
        }

        /// <summary>
        /// 밑동에 금이 간 채 passage의 A 쪽 끝에 선 돌기둥. A 쪽에서 맞히면 B 쪽으로 넘어져, 퍼즐을 다시 풀지 않고 오가는 지름길이 된다.
        /// 양쪽 높이가 다르면 비탈이 되고, 같으면 사이의 틈을 건너는 다리가 된다.
        /// </summary>
        public static void FallingStone(IslandSite site, IslandPlan.Passage passage, float edge, float length, WalkZone zone, Color stone, int seed)
        {
            const float width = 2.1f, thick = 0.5f, levelGap = 0.4f;
            Vector2 way = (passage.B - passage.A).normalized, foot = passage.A + way * edge;
            float high = site.Plan.Height(passage.A), low = site.Plan.Height(passage.B), drop = high - low;
            bool isLevel = Mathf.Abs(drop) < levelGap;
            // 평평한 다리는 양쪽 기슭 중 높은 쪽에 맞춰 턱이 생기지 않게 한다
            if (isLevel) (high, drop) = (Mathf.Max(high, low), 0f);
            float run = Mathf.Sqrt(length * length - drop * drop), tilt = Mathf.Asin(drop / length) * Mathf.Rad2Deg;
            Transform holder = BuildKit.Child(site.Root, "CrackedPillar", new Vector3(foot.x, high, foot.y));
            holder.localRotation = Quaternion.Euler(0f, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 0f);
            GameObject pillar = BuildKit.Model(holder, "Pillar", site.MeshName("CrackedPillar"), Vector3.zero, 0f, m =>
            {
                // 넘어질 쪽(+z)에 두께를 두어야 넘어진 뒤의 윗면이 도는 축과 같은 높이가 되고, 거북이가 그 위를 걷는다.
                // 금은 그려 넣지 않고 밑동을 맞아 실제로 갈라진 조각들로 만든다. 속심은 틈 너머가 비쳐 보이지 않게 막는다
                m.Slab(new Vector3(0f, length * 0.5f, thick * 0.5f), new Vector3(width * 0.94f, length * 0.985f, thick * 0.72f), 0f, Shade(stone, 0.26f), 2, 0.02f, 0f);
                var fracture = new Fracture(width, length, thick, new Vector2(0.15f, 0.95f), seed);
                for (int i = 0; i < fracture.Shards.Count; i++)
                {
                    var shard = new LowPolyMesh();
                    fracture.Build(shard, i, Shade(stone, 0.96f), false);
                    m.Append(shard, new Vector3(fracture.Shards[i].Center.x, fracture.Shards[i].Center.y, thick * 0.5f), Quaternion.identity);
                }
            });
            BoxCollider standing = site.Block(holder.gameObject, new Vector3(0f, 2f, thick * 0.5f), new Vector3(width, 4f, 0.7f), 0f, true);
            Transform fallen = BuildKit.Child(holder, "Fallen", Vector3.zero);
            fallen.localRotation = Quaternion.Euler(90f + tilt, 0f, 0f);

            Transform slope = BuildKit.Child(holder, "Slope", new Vector3(0f, -drop * 0.5f + 0.02f, run * 0.5f));
            slope.localRotation = Quaternion.Euler(tilt, 0f, 0f);
            var ramp = slope.gameObject.AddComponent<BoxCollider>();
            ramp.center = Vector3.down * 0.1f;
            ramp.size = new Vector3(width, 0.2f, length + 0.5f);
            ramp.enabled = false;
            // 벼랑이면 기둥 앞만, 틈이면 양쪽 기슭에서 모두 못 들어가게 막는다
            BoxCollider gap = isLevel
                ? site.TurtleBlock(holder, new Vector3(0f, 2.4f, run * 0.5f + 0.1f), new Vector3(3f, 6f, run - 0.6f))
                : site.TurtleBlock(holder, new Vector3(0f, 2.4f, 0.7f), new Vector3(3f, 5f, 0.8f));
            BuildKit.SetFields(holder.gameObject.AddComponent<FallingPillar>(), ("pillar", pillar.transform), ("fallen", fallen), ("standing", standing), ("ramp", ramp), ("gapBlocker", gap), ("zone", zone), ("dust", site.Dust(holder, new Vector3(0f, 0.3f - drop, run), 3f)));
        }

        /// <summary>
        /// B 쪽에 세워져 있다가 wheel의 바람개비가 도는 동안만 A 쪽으로 내려오는 도개교.
        /// 건너편 latch의 발판을 밟으면 걸쇠가 걸려 내려온 채로 남는다.
        /// </summary>
        public static void Drawbridge(IslandSite site, IslandPlan.Passage passage, Vector2 wheel, Vector2 latch, WalkZone zone, Color stone)
        {
            const float width = 1.9f, postHeight = 3.3f, raised = -76f, surface = 0.1f;
            Vector2 middle = (passage.A + passage.B) * 0.5f, way = passage.B - passage.A;
            float half = way.magnitude * 0.5f, hinge = half - 0.2f, reach = hinge * 2f;
            Transform holder = BuildKit.Child(site.Root, "DrawBridge", new Vector3(middle.x, site.BridgeBase(passage.A, passage.B), middle.y));
            holder.localRotation = Quaternion.Euler(0f, -Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg, 0f);
            site.Deck(holder.gameObject, half, width, _ => surface);
            var deck = holder.GetComponent<MeshCollider>();
            deck.enabled = false;
            BoxCollider gap = site.TurtleBlock(holder, Vector3.up * 3f, new Vector3(half * 2f - 1.2f, 6f, width + 0.8f));

            GameObject leaf = BuildKit.Model(holder, "Leaf", site.MeshName("BridgeLeaf"), new Vector3(hinge, 0f, 0f), 0f, m =>
            {
                int planks = Mathf.RoundToInt(reach / 0.4f);
                for (int i = 0; i < planks; i++)
                    m.Slab(new Vector3(-(i + 0.5f) * reach / planks, surface - 0.06f, (i % 3 - 1) * 0.03f), new Vector3(reach / planks * 0.94f, 0.13f, width - i * 5 % 4 * 0.05f), (i % 3 - 1) * 1.2f, Shade(i % 4 == 0 ? Structures.WoodLight : Structures.Wood, 0.88f + i % 3 * 0.1f), i, 0.025f, 0.02f);
                for (int s = -1; s <= 1; s += 2)
                {
                    m.Tube(new Vector3(0f, -0.06f, s * width * 0.36f), new Vector3(-reach, -0.06f, s * width * 0.36f), 0.1f, 0.09f, 6, Structures.Wood, Structures.WoodLight);
                    m.Tube(new Vector3(-reach + 0.25f, 0.02f, s * width * 0.5f), new Vector3(-reach + 0.25f, 0.2f, s * width * 0.5f), 0.09f, 0.09f, 8, Structures.Iron, Structures.Iron);
                }
            });
            leaf.transform.localRotation = Quaternion.Euler(0f, 0f, raised);

            // 다리를 매단 문틀
            GameObject frame = BuildKit.Model(holder, "Frame", site.MeshName("BridgeFrame"), new Vector3(hinge + 0.25f, 0f, 0f), 0f, m =>
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float z = s * (width * 0.5f + 0.42f);
                    m.Slab(new Vector3(0f, 0.2f, z), new Vector3(0.8f, 0.6f, 0.7f), 0f, Shade(stone, 0.85f), 5 + s, 0.07f, 0.04f);
                    m.Slab(new Vector3(0f, postHeight * 0.5f, z), new Vector3(0.34f, postHeight, 0.34f), 0f, Structures.Wood, 9 + s, 0.04f, 0.02f);
                    m.Tube(new Vector3(0.1f, 0.5f, z), new Vector3(1.2f, -0.1f, z), 0.1f, 0.1f, 6, Structures.Wood, Structures.WoodLight);
                }

                m.Slab(new Vector3(0f, postHeight + 0.1f, 0f), new Vector3(0.4f, 0.26f, width + 1.6f), 0f, Structures.WoodLight, 14, 0.04f, 0.02f);
            });
            for (int s = -1; s <= 1; s += 2) site.Block(frame, new Vector3(0f, 1.6f, s * (width * 0.5f + 0.42f)), new Vector3(0.7f, 3.3f, 0.6f));
            GameObject drum = BuildKit.Model(holder, "Drum", site.MeshName("BridgeDrum"), new Vector3(hinge + 0.25f, postHeight - 0.22f, 0f), 0f, m =>
            {
                m.Tube(Vector3.back * (width * 0.5f + 0.2f), Vector3.forward * (width * 0.5f + 0.2f), 0.13f, 0.13f, 8, Structures.WoodLight, Structures.WoodLight);
                for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(0f, 0f, s * width * 0.5f - 0.13f), new Vector3(0f, 0f, s * width * 0.5f + 0.13f), 0.21f, 0.21f, 8, Rope, Shade(Rope, 0.85f));
            });

            var ropes = new List<Object>();
            var ends = new List<Object>();
            for (int s = -1; s <= 1; s += 2)
            {
                Transform end = BuildKit.Child(leaf.transform, "RopeEnd", new Vector3(-reach + 0.25f, 0.18f, s * width * 0.5f));
                Transform rope = BuildKit.Model(holder, "Rope", site.MeshName("BridgeRope"), new Vector3(hinge + 0.05f, postHeight - 0.2f, s * width * 0.5f), 0f, m => m.Tube(Vector3.zero, Vector3.forward, 0.045f, 0.045f, 6, Rope, Shade(Rope, 0.85f))).transform;
                Vector3 span = end.position - rope.position;
                rope.rotation = Quaternion.LookRotation(span);
                rope.localScale = new Vector3(1f, 1f, span.magnitude);
                ropes.Add(rope);
                ends.Add(end);
            }

            Transform stand = JarDevices.StandingWheel(site, wheel, stone, out Transform blades);
            // 바람개비와 문틀을 잇는 쇠관
            Vector3 post = holder.localPosition + holder.localRotation * new Vector3(hinge + 0.25f, 0.1f, width * 0.5f + 0.7f), foot = stand.localPosition + Vector3.up * 0.1f;
            BuildKit.Model(site.Root, "BridgeShaft", site.MeshName("BridgeShaft"), Vector3.zero, 0f, m => m.Tube(foot + (post - foot).normalized * 0.4f, post, 0.12f, 0.12f, 8, Structures.Gold, Structures.Gold));

            Transform hold = BuildKit.Child(site.Root, "BridgeLatch", site.Plan.OnGround(latch, 0.02f));
            Transform plate = JarDevices.Plate(site, hold);
            HangingWeights.Groove(site, hold.localPosition, post, stone);
            BoxCollider onLatch = site.Trigger(hold, "Sensor", Vector3.up * 0.6f, new Vector3(1.9f, 1.3f, 1.9f));
            BoxCollider onBridge = site.Trigger(holder, "OnBridge", Vector3.up * 0.7f, new Vector3(half * 2f - 0.3f, 1.8f, width + 0.6f));

            var bridge = stand.gameObject.AddComponent<WindBridge>();
            BuildKit.SetFields(bridge, ("latch", onLatch), ("latchPlate", plate), ("onBridge", onBridge),("blades", blades), ("drum", drum.transform), ("bridge", leaf.transform), ("deck", deck), ("gapBlocker", gap), ("zone", zone), ("dust", site.Dust(holder, new Vector3(-hinge, 0.2f, 0f), 2f)));
            BuildKit.SetArray(bridge, "ropes", ropes);
            BuildKit.SetArray(bridge, "ropeEnds", ends);
        }
    }
}
