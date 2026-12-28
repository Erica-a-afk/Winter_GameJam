using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>마지막 장면에 나오는, 다섯 섬을 업은 거대 거북이. 등딱지 테두리가 섬들 둘레에 산호초처럼 솟는다.</summary>
    public static class WorldTurtleBuilder
    {
        private static readonly Color ShellDark = Hex("4A3324"), Shell = Hex("7A5434"), ShellLight = Hex("B8874C"), Skin = Hex("55763F"), SkinLight = Hex("8FA95A");

        /// <summary>size는 등딱지의 반지름(x, z). 머리는 화면 아래쪽(-z)을 본다.</summary>
        public static WorldTurtle Create(Transform parent, Vector3 center, Vector2 size)
        {
            Transform root = BuildKit.Child(parent, "WorldTurtle", center);
            BuildKit.Model(root, "Shell", "WorldTurtle_Shell", Vector3.zero, 0f, m => Rim(m, size));

            Transform head = BuildKit.Child(root, "Head", new Vector3(0f, 0f, -size.y));
            BuildKit.Model(head, "HeadModel", "WorldTurtle_Head", Vector3.zero, 0f, m =>
            {
                m.Tube(new Vector3(0f, -6f, 6f), new Vector3(0f, 3f, -26f), 19f, 15f, 16, Skin, SkinLight);
                m.Blob(new Vector3(0f, 6f, -42f), new Vector3(21f, 15f, 24f), Skin, SkinLight, 3, 0.03f, 4);
                m.Blob(new Vector3(0f, 1f, -58f), new Vector3(14f, 9f, 11f), SkinLight, Shade(SkinLight, 1.1f), 5, 0.02f, 3);
                // 이마를 덮은 넓은 비늘
                for (int i = 0; i < 7; i++)
                {
                    float a = i * 1.047f, reach = i == 6 ? 0f : 7f;
                    var at = new Vector3(Mathf.Cos(a) * reach, 20.4f - reach * 0.24f, -38f + Mathf.Sin(a) * reach);
                    m.Tube(at + Vector3.down * 1.4f, at + Vector3.up * 0.5f, 3.9f, 3.2f, 6, Shade(Skin, 0.85f), Shade(SkinLight, 1.08f));
                }
            });

            var lids = new List<Object>();
            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Model(head, "Eye", "WorldTurtle_Eye", new Vector3(s * 14.6f, 11.4f, -49f), 0f, m =>
                {
                    m.Blob(Vector3.zero, Vector3.one * 4.6f, Hex("F2E7BE"), Hex("FFF6D8"), 1, 0f, 3);
                    m.Blob(new Vector3(0f, 2f, -1.8f), new Vector3(3.2f, 3.2f, 3.2f), Glow(Hex("2C8F86"), 0.3f), Glow(Hex("5FD1BE"), 0.45f), 2, 0f, 3);
                    m.Blob(new Vector3(0f, 3.4f, -2.8f), new Vector3(1.7f, 2.2f, 1.7f), Hex("0F1716"), Hex("0F1716"), 3, 0f, 3);
                    m.Blob(new Vector3(-1f, 5.2f, -3f), Vector3.one * 0.6f, Glow(Color.white, 0.4f), Glow(Color.white, 0.4f), 4, 0f, 2);
                });
                Transform lid = BuildKit.Child(head, "Lid", new Vector3(s * 14.6f, 9.4f, -49f));
                BuildKit.Model(lid, "LidModel", "WorldTurtle_Lid", Vector3.up * 2f, 0f, m => m.Blob(Vector3.zero, Vector3.one * 5.4f, Skin, SkinLight, 6, 0.02f, 3));
                lids.Add(lid);
            }

            // 앞 지느러미 둘, 뒷 지느러미 둘
            var flippers = new List<Object>();
            for (int i = 0; i < 4; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f, front = i < 2 ? 1f : 0f, length = Mathf.Lerp(34f, 62f, front);
                Transform flipper = BuildKit.Child(root, "Flipper", new Vector3(side * size.x * 0.78f, -1f, Mathf.Lerp(size.y * 0.72f, -size.y * 0.7f, front)));
                GameObject paddle = BuildKit.Model(flipper, "FlipperModel", "WorldTurtle_Flipper_" + i, Vector3.zero, 0f, m =>
                {
                    // 어깨에서 넓었다가 끝으로 갈수록 얇아지는 노
                    m.Blob(new Vector3(side * length * 0.42f, -0.5f, 0f), new Vector3(length * 0.62f, 6f, 15f), Skin, SkinLight, i + 3, 0.02f, 4);
                    m.Blob(new Vector3(side * length * 0.86f, -1f, 3f), new Vector3(length * 0.34f, 3.6f, 9f), Skin, Shade(SkinLight, 0.94f), i + 9, 0.02f, 4);
                    for (int k = 0; k < 5; k++) m.Tube(new Vector3(side * length * (0.28f + k * 0.13f), 3.6f - k * 0.5f, (k % 2 - 0.5f) * 8f), new Vector3(side * length * (0.28f + k * 0.13f), 5.6f - k * 0.7f, (k % 2 - 0.5f) * 8f), 5f - k * 0.5f, 3.8f - k * 0.4f, 6, Shade(Skin, 0.84f), Shade(SkinLight, 1.06f));
                });
                paddle.transform.localRotation = Quaternion.Euler(0f, side * Mathf.Lerp(-34f, 20f, front), 0f);
                flippers.Add(flipper);
            }

            BuildKit.Model(root, "Tail", "WorldTurtle_Tail", new Vector3(0f, -2f, size.y), 0f, m => m.Tube(Vector3.zero, new Vector3(0f, -1f, 34f), 11f, 1f, 12, Skin, SkinLight));

            var turtle = root.gameObject.AddComponent<WorldTurtle>();
            BuildKit.SetFields(turtle, ("head", head));
            BuildKit.SetArray(turtle, "lids", lids);
            BuildKit.SetArray(turtle, "flippers", flippers);
            root.gameObject.SetActive(false);
            return turtle;
        }

        // 둥글게 솟았다가 바깥으로 기울어 물에 잠기는 등딱지. 안쪽 줄과 바깥 줄의 큼직한 판이 엇갈려 겹친다
        private static void Rim(LowPolyMesh m, Vector2 size)
        {
            const int plates = 22, steps = 6;
            Vector3 At(float t, float grow, float height)
            {
                float a = t * Mathf.PI * 2f;
                return new Vector3(Mathf.Cos(a) * size.x * grow, height, Mathf.Sin(a) * size.y * grow);
            }

            void Band(float shift, float[] grow, float[] height, Color color, int seed)
            {
                for (int i = 0; i < plates; i++)
                {
                    Color plate = Shade(Color.Lerp(color, ShellLight, (i * 5 + seed) % 4 * 0.12f), 0.92f + (i * 7 + seed) % 5 * 0.04f);
                    for (int s = 0; s < steps; s++)
                    {
                        float from = (i + shift + s / (float)steps) / plates, to = (i + shift + (s + 1f) / steps) / plates;
                        // 판의 양 끝은 낮고 가운데가 불룩하다
                        float swell = Mathf.Sin(s / (float)steps * Mathf.PI), swellNext = Mathf.Sin((s + 1f) / steps * Mathf.PI);
                        for (int k = 0; k < grow.Length - 1; k++)
                        {
                            float edge = k + 1 == grow.Length - 1 ? 0.018f : 0f, inner = k == 0 ? -0.022f : 0f;
                            Vector3 p = At(from, grow[k] + inner * swell, height[k] + swell * 2.4f), q = At(to, grow[k] + inner * swellNext, height[k] + swellNext * 2.4f);
                            Vector3 r = At(to, grow[k + 1] + edge * swellNext, height[k + 1] + swellNext * 2.4f), t = At(from, grow[k + 1] + edge * swell, height[k + 1] + swell * 2.4f);
                            Color face = k == 0 ? Shade(plate, 0.62f) : k == grow.Length - 2 ? Shade(plate, 0.74f) : plate;
                            // 양면으로 그려 어느 쪽에서 봐도 비지 않게 한다
                            m.Quad(p, t, r, q, face);
                            m.Quad(p, q, r, t, face);
                        }
                    }
                }
            }

            Band(0f, new[] { 0.9f, 0.93f, 1.02f, 1.05f }, new[] { -5f, 5f, 9f, 3f }, Shell, 1);
            Band(0.5f, new[] { 1f, 1.03f, 1.13f, 1.17f }, new[] { 0f, 7f, 3.6f, -6f }, ShellDark, 2);
        }
    }
}
