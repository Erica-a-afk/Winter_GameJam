using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>던진 항아리로 끊어진 길을 잇는 것들. 쓰러지는 죽은 나무와, 건너편 바람개비가 내리는 도개교.</summary>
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
                const int parts = 9;
                for (int i = 0; i < parts; i++)
                {
                    float a = length * i / parts, b = length * (i + 1) / parts;
                    m.Tube(new Vector3(Mathf.Sin(a * 0.9f) * 0.07f, a, 0f), new Vector3(Mathf.Sin(b * 0.9f) * 0.07f, b + 0.03f, 0f), Girth(a), Girth(b), 9, Shade(DeadBark, 0.85f + i % 3 * 0.1f), Color.Lerp(DeadBark, DeadLight, i / (float)parts), i * 0.06f);
                }

                // 쓰러질 쪽이 도끼로 찍은 듯 깊게 패어 속살이 보인다
                m.Slab(new Vector3(0f, 1.1f, 0.4f), new Vector3(1.02f, 0.4f, 0.5f), 0f, FreshWood, 3, 0.12f, 0.08f, Quaternion.Euler(-24f, 0f, 0f));
                m.Slab(new Vector3(0f, 1.32f, 0.44f), new Vector3(0.94f, 0.2f, 0.42f), 0f, Shade(FreshWood, 0.72f), 4, 0.08f, 0.06f, Quaternion.Euler(20f, 0f, 0f));
                for (int side = 0; side < 4; side++)
                {
                    Quaternion turn = Quaternion.Euler(0f, side * 90f + 45f, 0f);
                    Fracture.Hairline(m, new Vector3(0f, 1.15f, 0f) + turn * new Vector3(0f, 0f, -0.63f), turn, Mathf.PI * 0.5f + (side - 1.5f) * 0.2f, 1.7f, 0.04f, Shade(DeadBark, 0.3f), 11 + side);
                }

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

        /// <summary>B 쪽에 세워져 있다가 wheel의 바람개비를 맞히면 A 쪽으로 내려오는 도개교.</summary>
        public static void Drawbridge(IslandSite site, IslandPlan.Passage passage, Vector2 wheel, WalkZone zone, Color stone)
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

            var bridge = stand.gameObject.AddComponent<WindBridge>();
            BuildKit.SetFields(bridge, ("blades", blades), ("drum", drum.transform), ("bridge", leaf.transform), ("deck", deck), ("gapBlocker", gap), ("zone", zone), ("dust", site.Dust(holder, new Vector3(-hinge, 0.2f, 0f), 2f)));
            BuildKit.SetArray(bridge, "ropes", ropes);
            BuildKit.SetArray(bridge, "ropeEnds", ends);
        }
    }
}
