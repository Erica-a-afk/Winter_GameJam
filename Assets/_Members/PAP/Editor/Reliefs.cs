using System;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>
    /// 글도 UI도 없이 할 일을 알려 주는 것들. 옛사람이 새긴 그림 비석, 항아리를 인 거북 석상,
    /// 두 섬을 잇는 밝은 디딤돌, 이미 뚫린 벽.
    /// </summary>
    public static class Reliefs
    {
        public static readonly Color Pale = Hex("DDD3BB");
        private static readonly Color Clay = Hex("B5623C"), ClayLight = Hex("DB9560"), Sea = Hex("2F6C8C"), Spray = Hex("8CC3D3");
        private const float Lean = 24f;
        // 그림은 돌 앞면에서 이만큼 떠 있다
        private const float Front = -0.215f;

        // ---------------------------------------------------------------- 그림 비석

        /// <summary>뒤로 비스듬히 누워 위에서 내려다보는 화면에서도 읽히는 비석. 그림 좌표는 가운데 아래가 (0, 0).</summary>
        private static void Tablet(IslandSite site, string name, Vector2 at, float yaw, float width, float height, Color stone, Action<LowPolyMesh, Color> picture)
        {
            GameObject tablet = site.Place(name, at.x, at.y, yaw, m =>
            {
                m.Slab(new Vector3(0f, height * 0.5f, 0f), new Vector3(width, height, 0.4f), 0f, Shade(stone, 0.94f), 3, 0.09f, 0.04f);
                // 닳은 테두리
                for (int s = -1; s <= 1; s += 2)
                {
                    m.Slab(new Vector3(s * (width * 0.5f - 0.1f), height * 0.5f, -0.05f), new Vector3(0.24f, height + 0.14f, 0.46f), 0f, Shade(stone, 1.08f), 5 + s, 0.06f, 0.04f);
                    m.Slab(new Vector3(0f, height * 0.5f + s * (height * 0.5f - 0.06f), -0.05f), new Vector3(width - 0.2f, 0.2f, 0.45f), 0f, Shade(stone, 1.03f), 9 + s, 0.05f, 0.03f);
                }

                Fracture.Hairline(m, new Vector3(width * 0.44f, height * 0.92f, Front), Quaternion.identity, -2.3f, height * 0.5f, 0.02f, Shade(stone, 0.4f), 21);
                picture(m, Shade(stone, 0.34f));
            });
            tablet.transform.localRotation = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(Lean, 0f, 0f);
            GameObject foot = site.Place(name + "Foot", at.x, at.y, yaw, m =>
            {
                m.Slab(Vector3.up * 0.06f, new Vector3(width + 0.5f, 0.3f, 1f), 0f, Shade(stone, 0.8f), 13, 0.08f, 0.05f);
                for (int s = -1; s <= 1; s += 2) m.Rock(new Vector3(s * width * 0.32f, 0.5f, 0.72f), new Vector3(0.45f, 0.75f, 0.4f), Shade(stone, 0.72f), 15 + s, 11, 30f, 2);
            });
            site.Block(foot, new Vector3(0f, height * 0.45f, 0.35f), new Vector3(width + 0.2f, height * 0.9f, 1.3f));
        }

        /// <summary>항아리를 바다 건너로 던져 금 간 벽을 깨는 그림.</summary>
        public static void ThrowTale(IslandSite site, Vector2 at, float yaw, Color stone) => Tablet(site, "ThrowTale", at, yaw, 4.8f, 2.2f, stone, (m, ink) =>
        {
            Isle(m, new Vector2(-1.55f, 0.42f), 0.62f, ink);
            Turtle(m, new Vector2(-1.62f, 0.72f), 0.3f, ink);
            Waves(m, new Vector2(-0.25f, 0.5f), 1.15f);
            Jar(m, new Vector2(-1.55f, 1.32f), 0.27f, 12f);
            Arc(m, new Vector2(-1.15f, 1.5f), new Vector2(0.92f, 1.24f), 0.42f, ink);
            Isle(m, new Vector2(1.4f, 0.42f), 0.78f, ink);
            Wall(m, new Vector2(1.52f, 1.02f), 0.5f, ink);
        });

        // ---------------------------------------------------------------- 그림 조각

        private static Vector3 At(Vector2 p, float lift = 0f) => new Vector3(p.x, p.y, Front - lift);

        private static void Jar(LowPolyMesh m, Vector2 at, float size, float tilt)
        {
            Quaternion turn = Quaternion.Euler(0f, 0f, -tilt);
            Structures.Flat(m, At(at), turn, size, Clay, new Vector2(-0.42f, 1f), new Vector2(-0.3f, 0.72f), new Vector2(-0.78f, 0.3f), new Vector2(-0.82f, -0.2f), new Vector2(-0.42f, -0.9f),
                new Vector2(0.42f, -0.9f), new Vector2(0.82f, -0.2f), new Vector2(0.78f, 0.3f), new Vector2(0.3f, 0.72f), new Vector2(0.42f, 1f));
            Structures.Bar(m, At(at, 0.01f), turn, new Vector3(-0.76f, 0.1f, 0f) * size, new Vector3(0.76f, 0.1f, 0f) * size, size * 0.1f, ClayLight);
            Structures.Bar(m, At(at, 0.01f), turn, new Vector3(-0.44f, 0.98f, 0f) * size, new Vector3(0.44f, 0.98f, 0f) * size, size * 0.09f, ClayLight);
        }

        private static void Waves(LowPolyMesh m, Vector2 at, float width)
        {
            for (int row = 0; row < 3; row++)
            {
                Vector2 last = default;
                for (int i = 0; i <= 12; i++)
                {
                    float t = i / 12f;
                    var p = new Vector2(at.x + (t - 0.5f) * width, at.y - row * 0.13f + Mathf.Sin(t * 12.6f + row * 1.4f) * 0.035f);
                    if (i > 0) Structures.Bar(m, At(Vector2.zero), Quaternion.identity, last, p, 0.028f, row == 0 ? Spray : Sea);
                    last = p;
                }
            }
        }

        // 점점이 이어지는 던지는 길. 끝에는 화살촉
        private static void Arc(LowPolyMesh m, Vector2 from, Vector2 to, float rise, Color ink)
        {
            Vector2 Point(float t) => Vector2.Lerp(from, to, t) + Vector2.up * (rise * 4f * t * (1f - t));
            const int dots = 9;
            for (int i = 0; i < dots; i++)
            {
                Vector2 a = Point(i / (float)dots), b = Point((i + 0.55f) / dots);
                Structures.Bar(m, At(Vector2.zero), Quaternion.identity, a, b, 0.03f, ink);
            }

            Vector2 way = (Point(1f) - Point(0.93f)).normalized;
            Structures.Flat(m, At(to), Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg), 0.15f, ink, new Vector2(1f, 0f), new Vector2(-0.6f, 0.8f), new Vector2(-0.6f, -0.8f));
        }

        private static void Isle(LowPolyMesh m, Vector2 at, float half, Color ink) =>
            Structures.Flat(m, At(at), Quaternion.identity, half, ink, new Vector2(-1f, 0.22f), new Vector2(-0.6f, 0.34f), new Vector2(0.6f, 0.34f), new Vector2(1f, 0.22f), new Vector2(0.62f, -0.3f), new Vector2(-0.62f, -0.3f));

        private static void Turtle(LowPolyMesh m, Vector2 at, float size, Color ink)
        {
            Structures.Flat(m, At(at), Quaternion.identity, size, ink, new Vector2(-1.1f, 0f), new Vector2(-0.9f, 0.6f), new Vector2(0f, 1f), new Vector2(0.9f, 0.6f), new Vector2(1.1f, 0f));
            Structures.Flat(m, At(at), Quaternion.identity, size, ink, new Vector2(1f, 0.1f), new Vector2(1.3f, 0.75f), new Vector2(1.75f, 0.7f), new Vector2(1.75f, 0.35f), new Vector2(1.35f, 0f));
            for (int s = -1; s <= 1; s += 2) Structures.Bar(m, At(at), Quaternion.identity, new Vector3(s * 0.65f, 0f, 0f) * size, new Vector3(s * 0.75f, -0.45f, 0f) * size, size * 0.2f, ink);
        }

        private static void Wall(LowPolyMesh m, Vector2 at, float half, Color ink)
        {
            Structures.Flat(m, At(at), Quaternion.identity, half, Hex("8E7C60"), new Vector2(-0.8f, 0.95f), new Vector2(0.8f, 0.85f), new Vector2(0.8f, -1f), new Vector2(-0.8f, -1f));
            for (int i = 0; i < 7; i++) Fracture.Hairline(m, At(at + new Vector2(-0.22f, 0.12f) * half, 0.012f), Quaternion.identity, i * 0.898f + 0.3f, half * 0.85f, 0.026f, Shade(ink, 0.6f), 60 + i);
        }

        // ---------------------------------------------------------------- 석상, 디딤돌, 뚫린 벽

        /// <summary>등에 항아리를 인 돌거북. 보는 쪽(-z를 yaw만큼 돌린 방향)으로 던지라는 뜻이다.</summary>
        public static void Statue(IslandSite site, Vector2 at, float yaw, Color stone)
        {
            GameObject statue = site.Place("JarTurtle", at.x, at.y, yaw, m =>
            {
                m.Slab(Vector3.up * 0.14f, new Vector3(1.7f, 0.42f, 2.2f), 0f, Shade(stone, 0.78f), 1, 0.08f, 0.05f);
                m.Slab(Vector3.up * 0.42f, new Vector3(1.4f, 0.2f, 1.86f), 0f, Shade(stone, 0.9f), 2, 0.06f, 0.03f);
                m.Blob(new Vector3(0f, 0.92f, 0.12f), new Vector3(0.6f, 0.44f, 0.72f), Shade(stone, 0.72f), stone, 3, 0.03f, 3);
                m.Tube(new Vector3(0f, 0.9f, -0.42f), new Vector3(0f, 1.3f, -0.76f), 0.2f, 0.17f, 8, Shade(stone, 0.8f), stone);
                m.Blob(new Vector3(0f, 1.42f, -0.88f), new Vector3(0.24f, 0.22f, 0.3f), Shade(stone, 0.8f), Shade(stone, 1.05f), 4, 0.03f, 2);
                for (int s = -1; s <= 1; s += 2)
                    for (int z = -1; z <= 1; z += 2) m.Tube(new Vector3(s * 0.42f, 0.85f, z * 0.42f + 0.1f), new Vector3(s * 0.52f, 0.5f, z * 0.5f + 0.1f), 0.17f, 0.2f, 7, Shade(stone, 0.75f), Shade(stone, 0.9f));
                // 항아리만 실제 항아리와 같은 흙빛으로 칠해져 있다
                m.Tube(Vector3.up * 1.28f, new Vector3(0f, 1.52f, 0.14f), 0.17f, 0.34f, 12, Clay, Clay);
                m.Tube(new Vector3(0f, 1.52f, 0.14f), new Vector3(0f, 1.78f, 0.14f), 0.34f, 0.2f, 12, Clay, ClayLight);
                m.Tube(new Vector3(0f, 1.78f, 0.14f), new Vector3(0f, 1.9f, 0.14f), 0.2f, 0.27f, 12, ClayLight, ClayLight);
            });
            site.Block(statue, Vector3.up * 0.9f, new Vector3(1.6f, 1.8f, 2.1f));
        }

        /// <summary>던지는 자리에서 할 일까지 이어지는 밝은 디딤돌.</summary>
        public static void Lane(IslandSite site, params Vector2[] line)
        {
            var random = new System.Random(line.Length * 7 + 3);
            BuildKit.NoShadow(BuildKit.Model(site.Root, "PaleLane", site.MeshName("PaleLane"), Vector3.zero, 0f, m =>
            {
                float left = 0f;
                for (int i = 0; i < line.Length - 1; i++)
                {
                    Vector2 way = line[i + 1] - line[i];
                    float length = way.magnitude, d = left;
                    for (; d < length; d += 1.15f)
                    {
                        Vector2 p = line[i] + way * (d / length);
                        // 돌바닥이나 앞서 놓은 돌과 겹치지 않게 하고, 둘레의 길돌도 조금 떨어뜨린다
                        if (!site.Plan.ClaimStone(p, 0.55f)) continue;
                        m.Slab(site.Plan.OnGround(p, 0.035f), new Vector3(Range(random, 0.62f, 0.8f), 0.12f, Range(random, 0.55f, 0.7f)), Range(random, -30f, 30f), Shade(Pale, Range(random, 0.88f, 1.04f)), random.Next(), 0.04f, 0.05f);
                    }

                    left = d - length;
                }
            }));
        }

        /// <summary>이미 한 번 맞아 가운데가 뚫린 벽. 옆의 금 간 벽도 이렇게 된다는 것을 보여 준다.</summary>
        public static void HoledWall(IslandSite site, Vector2 at, float yaw, Color stone)
        {
            const float width = 3.8f, height = 2.7f, thickness = 0.7f, hole = 0.72f;
            var impact = new Vector2(0.1f, 1.45f);
            var fracture = new Fracture(width, height, thickness, impact, 19);
            var random = new System.Random(5);
            GameObject wall = site.Place("HoledWall", at.x, at.y, yaw, m =>
            {
                for (int i = 0; i < fracture.Shards.Count; i++)
                {
                    Fracture.Shard shard = fracture.Shards[i];
                    bool isLost = Vector2.Distance(shard.Center, impact) < hole || (shard.Center.y > impact.y && Mathf.Abs(shard.Center.x - impact.x) < 0.5f);
                    var part = new LowPolyMesh();
                    fracture.Build(part, i, stone);
                    // 뚫린 자리의 조각은 뒤쪽 풀밭에 나뒹군다
                    if (isLost) m.Append(part, new Vector3(shard.Center.x * 1.7f + Range(random, -0.5f, 0.5f), 0.12f, Range(random, 0.9f, 2.1f)), Quaternion.Euler(Range(random, 60f, 120f), Range(random, 0f, 360f), 0f));
                    else m.Append(part, new Vector3(shard.Center.x, shard.Center.y - 0.1f, 0f), Quaternion.identity);
                }
            });
            site.Block(wall, Vector3.up * height * 0.5f, new Vector3(width, height, thickness));
        }
    }
}
