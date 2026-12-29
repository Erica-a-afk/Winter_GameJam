using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;
using Object = UnityEngine.Object;

namespace PAP.Orbs.EditorTools
{
    /// <summary>바위 더미 밑으로 난 거북이 굴의 입구 두 개와, 그 앞을 막은 쇠창살.</summary>
    public static class BurrowKit
    {
        // 어귀는 화면 쪽(남쪽)을 본다
        private const float Width = 2f, Tall = 1.7f, BarDepth = -0.05f;
        private const int Bars = 6;
        private static readonly Color Dark = Hex("08090B");

        public static YardResult Build(IslandSite site, BurrowSite burrow, Color stone, Color soft)
        {
            (Burrow Mouth, OrbGate Gate)[] ends = burrow.Mouths.Select((at, i) => Mouth(site, at, stone, soft, (int)(at.x * 7f) + i)).ToArray();
            for (int i = 0; i < 2; i++) BuildKit.SetFields(ends[i].Mouth, ("other", ends[1 - i].Mouth));
            var result = ends[0].Gate.gameObject.AddComponent<BurrowResult>();
            BuildKit.SetFields(result, ("near", ends[0].Gate), ("far", ends[1].Gate), ("scene", OrbKit.Reveal(site, ends[0].Gate.transform.localPosition, 180f, burrow.Mouths[0])));
            return result;
        }

        private static (Burrow, OrbGate) Mouth(IslandSite site, Vector2 at, Color stone, Color soft, int seed)
        {
            GameObject frame = site.Place("Burrow", at.x, at.y, 0f, m =>
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    Rock(m, new Vector3(s * 1.55f, 0.75f, 0.1f), new Vector3(0.72f, 1.15f, 0.8f), s * 7f, seed + s);
                    Rock(m, new Vector3(s * 1.5f, 0.7f, 1.2f), new Vector3(0.9f, 1.25f, 0.9f), s * 24f, seed + 4 + s);
                }

                // 이마에 걸친 바위와 뒤를 덮은 바위. 비스듬히 내려다보아도 어귀가 보이게 이마를 뒤로 물렸다
                Rock(m, new Vector3(0.05f, 2f, 0.72f), new Vector3(1.7f, 0.4f, 0.72f), 3f, seed + 9);
                Rock(m, new Vector3(-0.1f, 1f, 1.7f), new Vector3(1.5f, 1.3f, 0.7f), -8f, seed + 12);
                // 굴 안은 빛이 들지 않는다
                m.Slab(new Vector3(0f, 0.9f, 0.86f), new Vector3(2.4f, 2f, 0.1f), 0f, Dark, 1, 0f, 0f);
                m.Slab(new Vector3(0f, 0.02f, 0.25f), new Vector3(2f, 0.07f, 1.5f), 0f, Dark, 2, 0f, 0f);
                m.Slab(new Vector3(0f, 1.66f, 0.5f), new Vector3(2.1f, 0.06f, 0.8f), 0f, Dark, 3, 0f, 0f);
                for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 1.02f, 0.85f, 0.5f), new Vector3(0.06f, 1.8f, 0.8f), 0f, Dark, 4 + s, 0f, 0f);
                // 닳은 디딤돌
                m.Slab(new Vector3(0f, -0.02f, -0.95f), new Vector3(1.9f, 0.14f, 0.8f), 2f, Shade(stone, 0.92f), seed + 20, 0.06f, 0.03f);
            });

            void Rock(LowPolyMesh m, Vector3 center, Vector3 half, float yaw, int look)
            {
                var rock = new Chunk(center, half, Quaternion.Euler(0f, yaw, 0f), look, 6, 28);
                rock.Draw(m, Shade(stone, 0.78f + Mathf.Abs(look) % 4 * 0.05f), look);
                rock.Cover(m, soft, 0.72f, 0.04f, 0.8f, look);
            }

            for (int s = -1; s <= 1; s += 2) site.Block(frame, new Vector3(s * 1.65f, 1f, 0.7f), new Vector3(1.25f, 2.2f, 2.4f));
            site.Block(frame, new Vector3(0f, 1f, 1.5f), new Vector3(3f, 2.2f, 1f));

            Transform door = BuildKit.Child(frame.transform, "Door", Vector3.zero);
            var bars = new List<Object>();
            for (int i = 0; i < Bars; i++)
                bars.Add(BuildKit.Model(door, "Bar", "Orb_BurrowBar", new Vector3((i - (Bars - 1) * 0.5f) * Width / Bars, Tall * 0.5f, BarDepth), 0f, m =>
                {
                    m.Tube(Vector3.down * (Tall * 0.5f), Vector3.up * (Tall * 0.5f), 0.06f, 0.06f, 8, Shade(Structures.Iron, 1.1f), Structures.Iron);
                    for (int k = -1; k <= 1; k += 2) m.Slab(new Vector3(0f, k * 0.42f, 0f), new Vector3(Width / Bars * 1.02f, 0.11f, 0.1f), 0f, Shade(Structures.Iron, 1.2f), k + 3, 0.02f, 0f);
                }).transform);

            BoxCollider blocker = site.Block(frame, new Vector3(0f, 1f, BarDepth), new Vector3(Width + 0.2f, 2f, 0.4f), 0f, true);
            var gate = frame.AddComponent<OrbGate>();
            BuildKit.SetFields(gate, ("door", door), ("blocker", blocker), ("dust", site.Dust(frame.transform, new Vector3(0f, 0.1f, BarDepth - 0.3f), 1.4f)));
            BuildKit.SetArray(gate, "planks", bars);

            Transform sensor = BuildKit.Child(frame.transform, "Sensor", new Vector3(0f, 0.6f, 0.35f));
            var box = sensor.gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(1.8f, 1.2f, 0.7f);
            Transform inside = BuildKit.Child(frame.transform, "Inside", new Vector3(0f, 0.02f, 0.45f));
            Transform exit = BuildKit.Child(frame.transform, "Exit", new Vector3(0f, 0.05f, -1.9f));
            exit.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var mouth = sensor.gameObject.AddComponent<Burrow>();
            BuildKit.SetFields(mouth, ("gate", gate), ("inside", inside), ("exit", exit));
            return (mouth, gate);
        }
    }
}
