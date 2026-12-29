using System;
using System.Collections.Generic;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬을 꾸밀 때 가져다 놓는 작은 장소 부품. 함수 하나가 부품 하나이고 부모, 자리, 방향만 받는다.
    /// 앞은 -z다. 막는 상자도 함께 붙으므로 놓은 뒤에는 길을 다시 점검한다.
    /// </summary>
    public static class PlaceKit
    {
        private static readonly Color Moss = Shade(Hex("6F8440"), 0.66f), Straw = Hex("D0AE5C"), Sand = Structures.Sandstone, Hemp = Hex("8C7A5A");
        private static readonly Color Basalt = Hex("4A464E"), Snow = Hex("DDE7EF"), Ice = Hex("9CC3D6"), Bone = Hex("CFC4AC"), Hide = Hex("B59A6A"), Rust = Hex("6B4436");

        // ---------------------------------------------------------------- 평야

        /// <summary>무너진 돌담과 문. 가운데로 지나갈 수 있다.</summary>
        public static GameObject BrokenWall(Transform parent, Vector3 position, float yaw) => Put(parent, "BrokenWall", position, yaw, m =>
        {
            Structures.Masonry(m, new Vector3(-1.7f, -0.1f, 0f), 1f, 2.1f, 0.55f, Structures.Stone, 4, 0.2f);
            Structures.Masonry(m, new Vector3(1.7f, -0.1f, 0f), 1f, 1.5f, 0.55f, Structures.Stone, 9, 0.35f);
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < (s < 0 ? 6 : 4); i++)
                    m.Slab(new Vector3(s * 1.18f, 0.1f + i * 0.42f, 0f), new Vector3(0.52f, 0.41f, 0.66f), i * 5 % 4 - 2f, Shade(Structures.Stone, 0.88f + i * 3 % 4 * 0.06f), i + s * 9, 0.05f, 0.03f);
            // 떨어진 상인방은 길 밖에 누워 있다
            m.Slab(new Vector3(1.68f, 0.3f, -0.68f), new Vector3(1.5f, 0.4f, 0.48f), 12f, Shade(Structures.Stone, 0.95f), 31, 0.06f, 0.04f, Quaternion.Euler(-14f, 12f, 7f));
            // 돌쩌귀 하나로 버티는 문짝
            for (int i = 0; i < 4; i++) m.Slab(new Vector3(-0.94f - i * 0.02f, 0.92f - i * 0.03f, -0.42f - i * 0.21f), new Vector3(0.06f, 1.6f - i % 2 * 0.16f, 0.2f), 5f, Shade(Structures.Wood, 0.8f + i % 3 * 0.1f), 40 + i, 0.01f, 0.01f);
            for (int i = 0; i < 2; i++) m.Slab(new Vector3(-0.89f, 0.5f + i * 0.8f, -0.72f), new Vector3(0.05f, 0.13f, 0.86f), 5f, Structures.WoodLight, 46 + i, 0.01f, 0.01f);
            Rubble(m, Structures.Stone, new Vector3(-1.75f, 0f, -0.6f), 0.45f, 0.2f, 6, 3);
            Rubble(m, Structures.Stone, new Vector3(1.75f, 0f, 0.65f), 0.4f, 0.18f, 6, 7);
        }, Box(-1.7f, 0f, 1.6f, 2f, 0.8f), Box(1.7f, -0.2f, 1.6f, 1.6f, 1.2f));

        /// <summary>윗부분이 무너진 풍차의 밑동. 부러진 날개 하나가 기대어 있다.</summary>
        public static GameObject MillBase(Transform parent, Vector3 position, float yaw) => Put(parent, "MillBase", position, yaw, m =>
        {
            RoundWall(m, 1.72f, 1.5f, 8, 0.34f, 0.42f, Hex("A69C8C"), 5, 18f, 5, 0.42f);
            m.Tube(Vector3.down * 0.1f, Vector3.up * 0.1f, 1.6f, 1.6f, 18, Hex("4A4038"), Hex("4A4038"));
            Hoop(m, new Vector3(0.15f, 0.22f, 0.2f), Vector3.up, 0.12f, 0.62f, 0.12f, Shade(Structures.Stone, 0.85f), 20);
            m.Timber(new Vector3(-0.3f, 0.1f, 1.1f), new Vector3(0.75f, 2.3f, -0.3f), 0.2f, 0.2f, Structures.Wood, 3);
            m.Timber(new Vector3(-1.2f, 0.25f, 0.4f), new Vector3(0.9f, 0.42f, 0.9f), 0.17f, 0.17f, Structures.Wood, 4);
            Vector3 foot = new Vector3(2.35f, -0.05f, -1.05f), top = new Vector3(1.28f, 3.3f, -0.1f), way = (top - foot).normalized, across = Vector3.Cross(way, new Vector3(1f, 0.2f, -0.6f)).normalized;
            m.Timber(foot, top, 0.12f, 0.12f, Structures.WoodLight, 5);
            for (int i = 0; i < 6; i++) m.Timber(foot + way * (0.7f + i * 0.44f), foot + way * (0.7f + i * 0.44f) + across * (i == 3 ? 0.4f : 0.82f), 0.05f, 0.04f, Shade(Structures.Wood, 1.1f), 10 + i);
            m.Timber(foot + way * 0.65f + across * 0.78f, foot + way * 1.75f + across * 0.8f, 0.045f, 0.045f, Structures.WoodLight, 20);
            Rubble(m, Hex("A69C8C"), new Vector3(-1.5f, 0f, -1.6f), 0.6f, 0.22f, 8, 11);
        }, Box(0f, 0f, 3.4f, 2.4f, 3.4f));

        /// <summary>밀단을 세워 말리는 낟가리.</summary>
        public static GameObject WheatStack(Transform parent, Vector3 position, float yaw) => Put(parent, "WheatStack", position, yaw, m =>
        {
            for (int i = 0; i < 9; i++)
            {
                float a = i * 0.785f + i % 2 * 0.12f, reach = i == 8 ? 0f : 0.56f;
                Sheaf(m, new Vector3(Mathf.Cos(a) * reach, 0f, Mathf.Sin(a) * reach), new Vector3(-Mathf.Cos(a) * reach * 0.62f, 1.25f, -Mathf.Sin(a) * reach * 0.62f), i);
            }

            // 한 단은 쓰러졌다
            Sheaf(m, new Vector3(-0.5f, 0.13f, -0.8f), new Vector3(1f, 0.06f, 0.05f), 11);
        }, Box(0f, 0f, 1.3f, 1.3f, 1.3f));

        /// <summary>서로 기댄 선돌 셋과 쓰러진 하나.</summary>
        public static GameObject MenhirPile(Transform parent, Vector3 position, float yaw) => Put(parent, "MenhirPile", position, yaw, m =>
        {
            Chunk[] stones =
            {
                Cut(new Vector3(0.08f, 0.72f, 0.25f), new Vector3(0.4f, 1.35f, 0.27f), new Vector3(3f, 12f, -5f), 61),
                Cut(new Vector3(-0.42f, 0.48f, 0.05f), new Vector3(0.29f, 0.98f, 0.23f), new Vector3(-7f, -28f, -12f), 64),
                Cut(new Vector3(0.52f, 0.36f, -0.02f), new Vector3(0.27f, 0.76f, 0.21f), new Vector3(-6f, 34f, 13f), 67),
                Cut(new Vector3(-0.04f, 0.14f, -0.55f), new Vector3(0.7f, 0.22f, 0.26f), new Vector3(4f, 14f, 3f), 70)
            };
            for (int i = 0; i < stones.Length; i++)
            {
                stones[i].Draw(m, Shade(Structures.Stone, 0.92f - i * 0.04f), i);
                stones[i].Cover(m, Moss, 0.62f, 0.014f, 0.8f, i);
            }

            Rubble(m, Structures.Stone, new Vector3(0.5f, 0f, -0.6f), 0.3f, 0.1f, 4, 5);
        }, Box(0f, 0.1f, 1.6f, 1.6f, 0.8f));

        // ---------------------------------------------------------------- 사막

        /// <summary>기울어 묻힌 기둥 셋.</summary>
        public static GameObject BuriedColumns(Transform parent, Vector3 position, float yaw) => Put(parent, "BuriedColumns", position, yaw, m =>
        {
            Column(m, new Vector3(-1.6f, -0.3f, 0.3f), new Vector3(-0.07f, 1f, 0.05f), 0.4f, 4, Sand, 3, true);
            Column(m, new Vector3(0.1f, -0.3f, -0.1f), new Vector3(0.12f, 1f, -0.06f), 0.4f, 3, Shade(Sand, 0.94f), 6, false);
            Column(m, new Vector3(1.55f, -0.5f, 0.2f), new Vector3(0.34f, 1f, 0.1f), 0.4f, 2, Sand, 9, false);
            m.Slab(new Vector3(0.85f, 0.12f, -1.1f), new Vector3(1.15f, 0.36f, 1.05f), 28f, Shade(Sand, 0.96f), 12, 0.07f, 0.05f, Quaternion.Euler(12f, 28f, -9f));
            Rubble(m, Sand, new Vector3(-0.8f, 0f, -0.8f), 0.6f, 0.17f, 7, 15);
        }, Box(-1.65f, 0.3f, 1f, 3.2f, 1f), Box(0.15f, -0.1f, 1f, 2.4f, 1f), Box(1.7f, 0.2f, 1.1f, 1.4f, 1f), Box(0.85f, -1.1f, 1.1f, 0.4f, 1f));

        /// <summary>앞이 트인 유목민의 천막.</summary>
        public static GameObject NomadTent(Transform parent, Vector3 position, float yaw) => Put(parent, "NomadTent", position, yaw, m =>
        {
            const float half = 1.6f;
            Cloth(m, 18, 9, (u, v) =>
            {
                float x = Mathf.Lerp(-2.15f, 2.15f, u), z = Mathf.Lerp(-1.25f, 1.45f, v);
                float y = z < 0f ? Mathf.Lerp(2f, 1.62f, z / -1.25f) : Mathf.Lerp(2f, 0.06f, Mathf.Pow(z / 1.45f, 1.15f));
                // 장대 사이에서 처지고 양 끝은 땅으로 내려온다
                y -= 0.17f * Mathf.Pow(Mathf.Sin(x / half * Mathf.PI), 2f) * Mathf.Clamp01(y);
                y = Mathf.Lerp(y, 0.05f, Mathf.Pow(Mathf.Clamp01((Mathf.Abs(x) - half) / 0.55f), 1.3f));
                return new Vector3(x, y + 0.02f * Mathf.Sin(x * 9f + z * 4f), z);
            }, (i, _) => Shade(i % 7 == 2 ? Hex("A6523A") : Hex("B79A68"), 0.7f + i * 5 % 4 * 0.05f));
            for (int i = -1; i <= 1; i++)
            {
                m.Tube(new Vector3(i * half, -0.2f, 0f), new Vector3(i * half, 2.12f, 0f), 0.05f, 0.04f, 7, Structures.Wood, Structures.WoodLight);
                m.Tube(new Vector3(i * half, -0.2f, -1.3f), new Vector3(i * half, 1.74f, -1.22f), 0.04f, 0.035f, 7, Structures.Wood, Structures.WoodLight);
                m.Tube(new Vector3(i * half, 1.66f, -1.24f), new Vector3(i * half * 1.12f, 0.02f, -2.1f), 0.013f, 0.013f, 5, Hemp, Hemp);
                m.Tube(new Vector3(i * half * 1.12f, -0.1f, -2.08f), new Vector3(i * half * 1.13f, 0.16f, -2.16f), 0.03f, 0.022f, 5, Structures.Wood, Structures.WoodLight);
            }

            m.Slab(new Vector3(0f, 0.03f, 0f), new Vector3(2.7f, 0.05f, 1.7f), 0f, Shade(Hex("A6523A"), 0.75f), 4, 0.01f, 0.02f);
            m.Slab(new Vector3(-0.9f, 0.14f, 0.45f), new Vector3(0.9f, 0.2f, 0.4f), 8f, Shade(Hex("CDB888"), 0.8f), 5, 0.08f, 0.03f);
        }, Box(0f, 0.1f, 4f, 1.8f, 2.6f));

        /// <summary>바퀴가 빠져 주저앉은 수레.</summary>
        public static GameObject BrokenCart(Transform parent, Vector3 position, float yaw) => Put(parent, "BrokenCart", position, yaw, m =>
        {
            var cart = new LowPolyMesh();
            for (int i = 0; i < 5; i++)
                if (i != 3) cart.Slab(new Vector3(0f, 0f, -0.5f + i * 0.25f), new Vector3(2.1f - i % 2 * 0.1f, 0.06f, 0.235f), 0f, Shade(Structures.WoodLight, 0.75f + i * 3 % 4 * 0.08f), i, 0.01f, 0.01f);
            for (int s = -1; s <= 1; s += 2)
            {
                cart.Timber(new Vector3(-1.05f, -0.09f, s * 0.42f), new Vector3(1.9f, -0.09f, s * 0.34f), 0.1f, 0.12f, Structures.Wood, 6 + s);
                cart.Timber(new Vector3(s * 0.75f, 0f, 0.6f), new Vector3(s * 0.75f, 0.5f, 0.66f), 0.07f, 0.07f, Structures.Wood, 9 + s);
                cart.Slab(new Vector3(0f, 0.16f + (s + 1) * 0.12f, 0.64f), new Vector3(2f, 0.2f, 0.04f), 0f, Shade(Structures.WoodLight, 0.85f), 12 + s, 0.01f, 0.01f);
            }

            cart.Timber(new Vector3(-0.15f, -0.18f, -0.85f), new Vector3(-0.15f, -0.18f, 0.85f), 0.11f, 0.11f, Structures.Wood, 15);
            Wheel(cart, new Vector3(-0.15f, -0.18f, 0.78f), Vector3.forward, 0.58f);
            m.Append(cart, new Vector3(-0.35f, 0.5f, 0.1f), Quaternion.Euler(-20f, 0f, -4f));
            Wheel(m, new Vector3(0.75f, 0.1f, -1.05f), new Vector3(0.1f, 1f, -0.06f), 0.58f);
        }, Box(0f, 0.1f, 2.8f, 1.1f, 1.7f));

        /// <summary>쌓아 둔 침목과 녹슨 선로.</summary>
        public static GameObject RailPile(Transform parent, Vector3 position, float yaw) => Put(parent, "RailPile", position, yaw, m =>
        {
            for (int i = 0; i < 4; i++) m.Timber(new Vector3(-0.6f + i * 0.4f, 0.09f, -0.62f), new Vector3(-0.58f + i * 0.4f, 0.09f, 0.6f), 0.22f, 0.17f, Shade(Structures.Wood, 0.6f + i % 3 * 0.1f), i);
            for (int i = 0; i < 3; i++) m.Timber(new Vector3(-0.75f, 0.26f, -0.4f + i * 0.4f), new Vector3(0.78f, 0.26f, -0.42f + i * 0.4f), 0.22f, 0.17f, Shade(Structures.Wood, 0.65f + i % 2 * 0.12f), 5 + i);
            for (int i = 0; i < 4; i++) Rail(m, new Vector3(-0.92f, 0.345f + i / 3 * 0.12f, -0.3f + i % 3 * 0.24f), new Vector3(0.92f, 0.345f + i / 3 * 0.12f, -0.38f + i % 3 * 0.3f));
            m.Timber(new Vector3(0.95f, 0.07f, -0.8f), new Vector3(-0.2f, 0.1f, -0.88f), 0.2f, 0.16f, Shade(Structures.Wood, 0.7f), 9);
        }, Box(0f, 0f, 1.7f, 0.6f, 1.3f));

        /// <summary>층진 바위가 이룬 문. 가운데로 지나갈 수 있다.</summary>
        public static GameObject RockGate(Transform parent, Vector3 position, float yaw) => Put(parent, "RockGate", position, yaw, m =>
        {
            PropModels.Strata(m, new Vector3(-1.7f, 0f, 0f), new Vector2(0.68f, 0.72f), 2.85f, 0.86f, 21);
            PropModels.Strata(m, new Vector3(1.72f, 0f, 0.06f), new Vector2(0.62f, 0.68f), 2.85f, 0.9f, 24);
            m.Slab(new Vector3(0f, 2.8f, 0f), new Vector3(4.1f, 0.2f, 1f), 0f, Hex("AC7550"), 5, 0.08f, 0.05f);
            PropModels.Strata(m, new Vector3(0f, 2.9f, 0f), new Vector2(2.4f, 0.74f), 0.85f, 0.8f, 27);
            Rubble(m, Hex("B07E55"), new Vector3(-1.9f, 0f, -0.85f), 0.45f, 0.2f, 6, 8);
            Rubble(m, Hex("B07E55"), new Vector3(2f, 0f, -0.8f), 0.4f, 0.16f, 4, 9);
        }, Box(-1.7f, 0f, 1.3f, 3f, 1.4f), Box(1.72f, 0.06f, 1.2f, 3f, 1.3f));

        /// <summary>쓰러져 토막 난 기둥.</summary>
        public static GameObject FallenColumn(Transform parent, Vector3 position, float yaw) => Put(parent, "FallenColumn", position, yaw, m =>
        {
            Drum(m, new Vector3(-0.92f, 0.24f, 0.12f), new Vector3(1f, 0f, -0.08f), 0.34f, 0.58f, Sand, 2);
            Drum(m, new Vector3(-0.24f, 0.22f, 0f), new Vector3(1f, 0.03f, 0.1f), 0.335f, 0.56f, Shade(Sand, 0.93f), 3);
            Drum(m, new Vector3(0.44f, 0.18f, -0.16f), new Vector3(0.9f, -0.06f, -0.42f), 0.33f, 0.45f, Sand, 4);
            Rubble(m, Sand, new Vector3(0.4f, 0f, 0.4f), 0.35f, 0.12f, 6, 6);
        }, Box(-0.1f, 0f, 1.8f, 0.6f, 0.8f));

        // ---------------------------------------------------------------- 강

        /// <summary>돌받침에 걸린 물방앗간 바퀴. 물받이 판이 군데군데 빠졌다.</summary>
        public static GameObject MillWheel(Transform parent, Vector3 position, float yaw) => Put(parent, "MillWheel", position, yaw, m =>
        {
            const float radius = 1.45f;
            Vector3 axle = new Vector3(0f, 1.5f, 0f);
            for (int s = -1; s <= 1; s += 2)
            {
                Hoop(m, axle + Vector3.forward * (s * 0.36f), Vector3.forward, radius - 0.17f, radius, 0.045f, Shade(Structures.Wood, 0.85f), 30);
                for (int i = 0; i < 8; i++)
                {
                    Vector3 way = Quaternion.Euler(0f, 0f, i * 45f + 10f) * Vector3.up;
                    m.Timber(axle + way * 0.12f + Vector3.forward * (s * 0.36f), axle + way * (radius - 0.1f) + Vector3.forward * (s * 0.36f), 0.08f, 0.07f, Shade(Structures.Wood, 0.95f), i + s * 9);
                }

                Structures.Masonry(m, new Vector3(0f, -0.1f, s * 0.95f), 1.35f, 1.4f, 0.42f, Structures.Stone, 5 + s, 0.05f);
                m.Timber(new Vector3(-0.42f, 1.38f, s * 0.95f), new Vector3(0.42f, 1.38f, s * 0.95f), 0.3f, 0.16f, Structures.Wood, 20 + s);
            }

            for (int i = 0; i < 16; i++)
            {
                if (i % 7 == 4) continue;
                Quaternion turn = Quaternion.Euler(0f, 0f, i * 22.5f);
                m.Slab(axle + turn * new Vector3(0.06f, radius - 0.1f, 0f), new Vector3(0.05f, 0.36f, 0.74f), 0f, Shade(Structures.WoodLight, 0.65f + i * 3 % 4 * 0.09f), i, 0.01f, 0.01f, turn * Quaternion.Euler(0f, 0f, -18f));
            }

            m.Turned(axle - Vector3.forward * 1.2f, Vector3.forward, Structures.Wood, 12, new Vector2(0.11f, 0f), new Vector2(0.12f, 0.75f), new Vector2(0.2f, 0.78f), new Vector2(0.2f, 1.62f), new Vector2(0.12f, 1.65f), new Vector2(0.11f, 2.4f));
            for (int i = 0; i < 5; i++) Cut(new Vector3(-1.1f + i * 0.55f, 0.04f, i % 2 * 0.24f - 0.12f), new Vector3(0.26f, 0.16f, 0.24f), new Vector3(0f, i * 50f, 6f), 30 + i).Draw(m, Shade(Structures.StoneDark, 0.85f), i);
        }, Box(0f, 0f, 2.8f, 2.8f, 2.2f));

        /// <summary>밧줄이 감긴 나루 기둥들.</summary>
        public static GameObject MooringPosts(Transform parent, Vector3 position, float yaw) => Put(parent, "MooringPosts", position, yaw, m =>
        {
            Vector3[] tops = { new Vector3(-0.72f, 1.05f, 0.06f), new Vector3(0.7f, 0.86f, -0.05f), new Vector3(0.12f, 0.62f, 0.72f) };
            for (int i = 0; i < tops.Length; i++)
            {
                Vector3 foot = new Vector3(tops[i].x * 0.94f, -0.35f, tops[i].z + 0.04f), way = (tops[i] - foot).normalized;
                m.Tube(foot, tops[i], 0.135f, 0.115f, 10, Shade(Hex("6E5846"), 0.7f), Hex("8C7660"));
                m.Coil(tops[i] - way * 0.2f, way, 0.118f, 0.021f, i == 0 ? 5 : 3, Hemp);
            }

            // 두 기둥 사이로 늘어진 밧줄과 땅에 사려 둔 나머지
            var slack = new List<Vector3>();
            for (int i = 0; i <= 12; i++) slack.Add(Vector3.Lerp(tops[0] + Vector3.down * 0.2f, tops[1] + Vector3.down * 0.2f, i / 12f) + new Vector3(0f, -0.4f * Mathf.Sin(i / 12f * Mathf.PI), -0.13f));
            m.Bar(slack, _ => 0.022f, Hemp, 6);
            for (int i = 0; i < 3; i++) m.Coil(new Vector3(0.2f, 0.05f, -0.5f), Vector3.up, 0.13f + i * 0.055f, 0.024f, 2, Shade(Hemp, 0.9f + i * 0.06f));
            for (int i = 0; i < 4; i++) m.Slab(new Vector3(-0.44f + i * 0.3f, 0.05f, 0.24f), new Vector3(0.27f, 0.06f, 0.82f - i % 2 * 0.14f), i * 2f - 3f, Shade(Structures.WoodLight, 0.65f + i % 3 * 0.1f), i, 0.01f, 0.01f);
        }, Box(0f, 0.2f, 1.7f, 1f, 1f));

        /// <summary>갈대가 두른 얕은 웅덩이.</summary>
        public static GameObject ReedPool(Transform parent, Vector3 position, float yaw)
        {
            const float radius = 1.5f, level = 0.17f;
            Color mud = Hex("5B5040");
            GameObject pool = Put(parent, "ReedPool", position, yaw, m =>
            {
                m.Turned(Vector3.zero, Vector3.up, mud, 30, new Vector2(radius + 0.55f, -0.3f), new Vector2(radius + 0.4f, 0.05f), new Vector2(radius + 0.12f, 0.23f), new Vector2(radius - 0.1f, 0.18f), new Vector2(radius - 0.5f, 0.04f), new Vector2(0f, 0.02f));
                var random = new System.Random(4);
                for (int i = 0; i < 17; i++)
                {
                    float a = i * 0.37f + Range(random, -0.1f, 0.1f), size = Range(random, 0.13f, 0.3f);
                    Cut(new Vector3(Mathf.Cos(a) * (radius + 0.1f), 0.13f, Mathf.Sin(a) * (radius + 0.1f)), new Vector3(size * 1.2f, size * 0.8f, size), new Vector3(Range(random, -12f, 12f), i * 70f, 0f), i).Draw(m, Shade(Structures.StoneDark, Range(random, 0.8f, 1.1f)), i);
                }

                for (int i = 0; i < 150; i++)
                {
                    // 앞쪽은 물이 보이게 비워 둔다
                    float a = Range(random, -0.5f, 3.65f), reach = radius + Range(random, -0.3f, 0.45f), tall = Range(random, 0.7f, 1.5f);
                    Vector3 root = new Vector3(Mathf.Cos(a) * reach, 0.05f, Mathf.Sin(a) * reach), tip = root + new Vector3(Range(random, -0.22f, 0.22f), tall, Range(random, -0.22f, 0.22f));
                    m.Leaves.GrassBlade(root, tip, new Vector3(Mathf.Sin(i), 0f, Mathf.Cos(i)) * 0.028f, Hex("3F5636"), Shade(Hex("93A05E"), Range(random, 0.75f, 1.1f)));
                    if (i % 9 != 0) continue;
                    Vector3 head = root + (tip - root) * 1.05f, way = (tip - root).normalized;
                    m.Tube(root, head, 0.011f, 0.008f, 4, Hex("6B7F4A"), Hex("8A9560"));
                    m.Tube(head, head + way * 0.17f, 0.027f, 0.024f, 7, Hex("4F3B33"), Hex("6B4A2F"));
                }
            }, Box(0f, 0f, 3f, 0.6f, 3f));

            var water = new LowPolyMesh();
            const int sides = 24, rings = 5;
            for (int r = 0; r < rings; r++)
                for (int i = 0; i < sides; i++) water.FlowQuad(At(r, i), At(r, i + 1), At(r + 1, i + 1), At(r + 1, i), Flow(r, i), Flow(r, i + 1), Flow(r + 1, i + 1), Flow(r + 1, i));
            GameObject surface = BuildKit.Part(pool.transform, "PoolSurface", BuildKit.SaveMesh("Place_ReedPool_Water", water.ToMesh(true)), BuildKit.Puddle);
            surface.transform.localPosition = Vector3.up * level;
            BuildKit.NoShadow(surface);
            return pool;

            Vector3 At(int r, int i) => Quaternion.Euler(0f, i * 360f / sides, 0f) * Vector3.forward * (radius * r / rings);
            Vector2 Flow(int r, int i) => new Vector2(At(r, i).x, At(r, i).z) * 0.3f;
        }

        /// <summary>끊긴 돌 수로 한 토막. 아치 밑으로 지나갈 수 있다.</summary>
        public static GameObject StoneChannel(Transform parent, Vector3 position, float yaw) => Put(parent, "StoneChannel", position, yaw, m =>
        {
            const float spring = 1.15f, inner = 1.05f;
            for (int s = -1; s <= 1; s += 2) Structures.Masonry(m, new Vector3(s * 1.55f, -0.1f, 0f), 0.95f, spring + 0.1f, 0.95f, Structures.Stone, 8 + s, 0f);
            for (int i = 0; i < 11; i++)
            {
                float a = (i + 0.5f) * 180f / 11f;
                Quaternion turn = Quaternion.Euler(0f, 0f, a - 90f);
                m.Slab(new Vector3(0f, spring, 0f) + turn * Vector3.up * (inner + 0.17f), new Vector3(0.36f, 0.36f, 0.96f), 0f, Shade(Structures.Stone, 0.95f + i % 3 * 0.06f), 20 + i, 0.03f, 0.02f, turn);
            }

            for (int r = 0; r < 4; r++)
                for (int i = 0; i < 9; i++)
                {
                    Vector3 at = new Vector3(-1.84f + i * 0.46f, spring + 0.17f + r * 0.33f, 0f);
                    if (new Vector2(Mathf.Max(0f, Mathf.Abs(at.x) - 0.1f), at.y - spring).magnitude < inner + 0.36f) continue;
                    m.Slab(at, new Vector3(0.45f, 0.32f, 0.9f), 0f, Shade(Structures.Stone, 0.85f + (i * 5 + r * 3) % 5 * 0.05f), i + r * 11, 0.04f, 0.03f);
                }

            for (int i = 0; i < 7; i++)
            {
                float x = -1.92f + i * 0.62f;
                m.Slab(new Vector3(x, 2.62f, 0f), new Vector3(0.61f, 0.2f, 1.15f), 0f, Shade(Structures.Stone, 0.85f + i * 3 % 4 * 0.05f), 40 + i, 0.04f, 0.03f);
                for (int s = -1; s <= 1; s += 2)
                    if (i < 6 || s < 0) m.Slab(new Vector3(x, 2.9f, s * 0.47f), new Vector3(0.61f, 0.4f, 0.22f), 0f, Shade(Structures.Stone, 0.92f + (i + s + 1) % 3 * 0.06f), 50 + i + s * 20, 0.04f, 0.03f);
            }

            Rubble(m, Structures.Stone, new Vector3(2f, 0f, -0.75f), 0.4f, 0.22f, 7, 3);
        }, Box(-1.55f, 0f, 1f, 2.6f, 1f), Box(1.55f, 0f, 1f, 2.6f, 1f));

        /// <summary>그물을 널어 말리는 틀.</summary>
        public static GameObject NetRack(Transform parent, Vector3 position, float yaw) => Put(parent, "NetRack", position, yaw, m =>
        {
            for (int s = -1; s <= 1; s += 2)
            {
                m.Tube(new Vector3(s * 0.84f, -0.2f, -0.34f), new Vector3(s * 0.8f, 1.72f, 0.05f), 0.045f, 0.036f, 7, Hex("6E5846"), Hex("8C7660"));
                m.Tube(new Vector3(s * 0.84f, -0.2f, 0.34f), new Vector3(s * 0.8f, 1.72f, -0.05f), 0.045f, 0.036f, 7, Hex("6E5846"), Hex("8C7660"));
                m.Coil(new Vector3(s * 0.805f, 1.56f, 0f), Vector3.right, 0.07f, 0.014f, 4, Hemp);
            }

            m.Tube(new Vector3(-0.98f, 1.6f, 0f), new Vector3(0.98f, 1.63f, 0f), 0.04f, 0.034f, 7, Hex("8C7660"), Hex("8C7660"));
            const int columns = 13, rows = 8;
            for (int i = 0; i <= columns; i++)
                for (int k = 0; k <= rows; k++)
                {
                    if (i < columns) m.Tube(Knot(i, k), Knot(i + 1, k), 0.006f, 0.006f, 3, Hemp, Hemp);
                    if (k < rows) m.Tube(Knot(i, k), Knot(i, k + 1), 0.006f, 0.006f, 3, Hemp, Hemp);
                    if (k == rows && i % 3 == 0) m.Blob(Knot(i, k), new Vector3(0.05f, 0.036f, 0.036f), Shade(Structures.WoodLight, 0.8f), Structures.WoodLight, i, 0.05f, 1);
                }

            // 장대에 걸쳐 가운데가 처진 그물
            Vector3 Knot(int i, int k)
            {
                float u = i / (float)columns, v = k / (float)rows;
                return new Vector3(Mathf.Lerp(-0.72f, 0.72f, u) * (1f - v * 0.12f), 1.62f - v * (0.9f + 0.28f * Mathf.Sin(u * Mathf.PI)), -0.045f - 0.1f * v + 0.05f * Mathf.Sin(u * 11f + v * 3f) * v);
            }
        }, Box(0f, 0f, 1.8f, 1.7f, 0.6f));

        // ---------------------------------------------------------------- 얼음

        /// <summary>눈 벽돌로 쌓은 집.</summary>
        public static GameObject SnowHouse(Transform parent, Vector3 position, float yaw) => Put(parent, "SnowHouse", position, yaw, m =>
        {
            var house = new LowPolyMesh();
            Landmarks.Igloo(house);
            m.Append(house, new Vector3(0f, -0.05f, 0.35f), Quaternion.identity);
            // 쓰고 남은 눈 벽돌
            for (int i = 0; i < 4; i++) m.Slab(new Vector3(1.5f + i % 2 * 0.1f, 0.14f + i / 2 * 0.28f, -1.5f + i % 2 * 0.52f), new Vector3(0.42f, 0.27f, 0.48f), 14f + i * 5f, Shade(Snow, 0.92f + i % 2 * 0.05f), 60 + i, 0.05f, 0.03f);
        }, Box(0f, 0.35f, 3.2f, 1.6f, 3.2f), Box(0f, -1.7f, 1.6f, 1f, 1f));

        /// <summary>눈에 반쯤 묻힌 고래의 뼈. 갈비 사이로 지나갈 수 있다.</summary>
        public static GameObject WhaleRibs(Transform parent, Vector3 position, float yaw) => Put(parent, "WhaleRibs", position, yaw, m =>
        {
            for (int i = 0; i < 5; i++)
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = -1.9f + i * 0.92f, size = 1f - Mathf.Abs(i - 1.7f) * 0.13f;
                    // 하나는 부러졌고 끝의 하나는 쓰러졌다
                    float end = i == 1 && s < 0 ? 0.45f : 1f;
                    if (i == 4 && s > 0) continue;
                    var line = new List<Vector3>();
                    for (int k = 0; k <= 12; k++)
                    {
                        float t = k / 12f * end, a = Mathf.Lerp(-0.25f, 1.42f, t);
                        line.Add(new Vector3(x + 0.3f * t * t, Mathf.Sin(a) * 3f * size, s * (Mathf.Cos(a) * 1.5f * size + 0.12f)));
                    }

                    m.Bar(line, t => Mathf.Lerp(0.125f, end < 1f ? 0.1f : 0.04f, t) * size, Shade(Bone, 0.86f + (i * 3 + s + 1) % 4 * 0.05f), 9);
                }

            for (int i = 0; i < 6; i++)
            {
                float x = -2.1f + i * 0.8f;
                m.Turned(new Vector3(x, 0.02f, 0f), Vector3.right, Shade(Bone, 0.85f), 12, new Vector2(0.17f, -0.17f), new Vector2(0.13f, 0f), new Vector2(0.17f, 0.17f));
                m.Slab(new Vector3(x, 0.17f, 0f), new Vector3(0.12f, 0.22f, 0.07f), 0f, Shade(Bone, 0.9f), i, 0.03f, 0.02f, Quaternion.Euler(0f, 0f, -14f));
            }

            m.Bar(new[] { new Vector3(1.2f, 0.06f, -1.7f), new Vector3(1.75f, 0.1f, -1.42f), new Vector3(2.2f, 0.08f, -0.95f), new Vector3(2.4f, 0.04f, -0.4f) }, t => Mathf.Lerp(0.1f, 0.045f, t), Shade(Bone, 0.95f), 8);
        }, Box(0f, 1.4f, 4.4f, 1.6f, 0.5f), Box(0f, -1.4f, 4.4f, 1.6f, 0.5f));

        /// <summary>얼음에 갇힌 뱃머리.</summary>
        public static GameObject IceBow(Transform parent, Vector3 position, float yaw) => Put(parent, "IceBow", position, yaw, m =>
        {
            Quaternion tilt = Quaternion.Euler(7f, 0f, 5f);
            Color tar = Hex("4F4540"), plank = Hex("776A60");
            const int rows = 8;
            for (int s = -1; s <= 1; s += 2)
            {
                for (int r = 0; r < rows; r++)
                {
                    int row = r;
                    // 부러진 뒤쪽은 널마다 끝나는 자리가 다르다
                    float start = 0.02f + (r * 5 + s + 1) % 4 * 0.055f;
                    if (r == 4 && s < 0) start = 0.42f;
                    Color color = Shade(r % 3 == 0 ? tar : plank, 0.8f + (r * 3 + s + 1) % 4 * 0.08f);
                    Cloth(m, 10, 1, (u, v) => Hull(Mathf.Lerp(start, 1f, u), (row + v * 0.97f) / rows, s) + tilt * new Vector3(0f, 0f, s * (row % 2 * 0.018f)), (_, _) => color);
                }

                for (int i = 0; i < 5; i++)
                {
                    var rib = new List<Vector3>();
                    for (int k = 0; k <= 7; k++) rib.Add(Hull(0.04f + i * 0.2f, k / 7f * (i == 0 ? 0.8f : 1f), s * 0.93f));
                    m.Bar(rib, _ => 0.05f, Shade(tar, 0.9f), 5);
                }

                var rail = new List<Vector3>();
                for (int k = 0; k <= 10; k++) rail.Add(Hull(Mathf.Lerp(0.1f, 1f, k / 10f), 1.01f, s));
                m.Bar(rail, _ => 0.06f, Shade(plank, 1.1f), 6);
            }

            var stem = new List<Vector3>();
            for (int k = 0; k <= 8; k++) stem.Add(Hull(1f, k / 8f * 1.12f, 0f) + tilt * Vector3.right * 0.04f);
            m.Bar(stem, _ => 0.09f, tar, 7);
            m.Timber(tilt * new Vector3(0.5f, 2.15f, 0f), tilt * new Vector3(2.35f, 3.35f, 0f), 0.14f, 0.14f, plank, 5);
            for (int i = 0; i < 6; i++)
            {
                float t = 0.3f + i * 0.1f;
                Vector3 a = Hull(t, 0.84f, -0.94f), b = Hull(t, 0.84f, 0.94f);
                if (i != 1) m.Timber(a, b, 0.3f, 0.05f, Shade(plank, 0.85f + i % 3 * 0.1f), 30 + i);
            }

            for (int i = 0; i < 11; i++)
            {
                float a = i * 0.571f + 0.2f, size = 0.34f + i * 7 % 5 * 0.07f;
                Chunk block = Cut(new Vector3(Mathf.Cos(a) * 1.75f, 0.1f, Mathf.Sin(a) * 1.2f), new Vector3(size * 1.15f, size, size * 0.85f), new Vector3(i * 23 % 30 - 15f, i * 50f, i * 17 % 26 - 13f), 80 + i);
                block.Draw(m, Shade(Ice, 0.9f + i % 3 * 0.07f), i);
                block.Cover(m, Snow, 0.72f, 0.035f, 1f, i);
            }

            Vector3 Hull(float t, float r, float side)
            {
                float x = -1.7f + 3.4f * t + 0.45f * r * t * t, wide = 1.12f * (1f - Mathf.Pow(t, 2.3f)) * (0.3f + 0.7f * Mathf.Sqrt(r));
                return tilt * new Vector3(x, -0.25f + r * 2.45f + t * t * t * 0.4f, side * wide);
            }
        }, Box(0f, 0f, 4f, 2.4f, 2.6f));

        /// <summary>가죽을 두른 사냥꾼의 천막.</summary>
        public static GameObject HunterTent(Transform parent, Vector3 position, float yaw) => Put(parent, "HunterTent", position, yaw, m =>
        {
            const float radius = 1.55f, height = 2.75f, gap = 0.24f;
            Cloth(m, 36, 9, (u, v) =>
            {
                float a = -Mathf.PI * 0.5f + Mathf.Lerp(gap * (1f - v), Mathf.PI * 2f - gap * (1f - v), u);
                float reach = Mathf.Lerp(radius, 0.1f, v) * (1f + 0.035f * Mathf.Sin(a * 9f) * (1f - v) - 0.05f * Mathf.Sin(v * Mathf.PI));
                return new Vector3(Mathf.Cos(a) * reach, v * height + 0.02f, Mathf.Sin(a) * reach);
            }, (i, k) => Shade(Hide, 0.55f + (i / 5 * 3 + k / 3 * 5) % 4 * 0.07f));
            for (int i = 0; i < 9; i++)
            {
                float a = i * 0.698f + 0.1f;
                Vector3 foot = new Vector3(Mathf.Cos(a) * (radius - 0.06f), -0.1f, Mathf.Sin(a) * (radius - 0.06f)), top = new Vector3(-Mathf.Cos(a) * 0.24f, height + 0.45f + i % 3 * 0.12f, -Mathf.Sin(a) * 0.24f);
                m.Tube(foot, top, 0.036f, 0.022f, 6, Hex("6E5846"), Hex("8C7660"));
            }

            for (int i = 0; i < 15; i++)
            {
                float a = -Mathf.PI * 0.5f + Mathf.Lerp(0.35f, Mathf.PI * 2f - 0.35f, i / 14f);
                Chunk stone = Cut(new Vector3(Mathf.Cos(a) * (radius + 0.1f), 0.07f, Mathf.Sin(a) * (radius + 0.1f)), new Vector3(0.2f, 0.15f, 0.16f), new Vector3(0f, i * 40f, 0f), 100 + i);
                stone.Draw(m, Hex("6F7F93"), i);
                if (i % 3 != 1) stone.Cover(m, Snow, 0.6f, 0.03f, 1f, i);
            }

            m.Coil(new Vector3(0f, height - 0.12f, 0f), Vector3.up, 0.17f, 0.02f, 4, Hemp);
        }, Box(0f, 0f, 2.6f, 2f, 2.6f));

        /// <summary>짐을 묶은 썰매.</summary>
        public static GameObject Sled(Transform parent, Vector3 position, float yaw) => Put(parent, "Sled", position, yaw, m =>
        {
            for (int s = -1; s <= 1; s += 2)
            {
                m.Bar(new[] { new Vector3(-0.92f, 0.04f, s * 0.3f), new Vector3(0.45f, 0.04f, s * 0.3f), new Vector3(0.72f, 0.1f, s * 0.3f), new Vector3(0.88f, 0.26f, s * 0.29f), new Vector3(0.84f, 0.42f, s * 0.28f) }, _ => 0.032f, Hex("6E5846"), 6);
                for (int i = 0; i < 4; i++) m.Tube(new Vector3(-0.8f + i * 0.42f, 0.04f, s * 0.3f), new Vector3(-0.8f + i * 0.42f, 0.27f, s * 0.26f), 0.024f, 0.022f, 5, Hex("6E5846"), Hex("8C7660"));
                m.Bar(new[] { new Vector3(-0.88f, 0.28f, s * 0.26f), new Vector3(0.5f, 0.28f, s * 0.26f), new Vector3(0.84f, 0.42f, s * 0.28f) }, _ => 0.024f, Hex("8C7660"), 6);
            }

            for (int i = 0; i < 8; i++) m.Slab(new Vector3(-0.8f + i * 0.18f, 0.31f, 0f), new Vector3(0.1f, 0.025f, 0.6f), i % 3 - 1f, Shade(Structures.WoodLight, 0.7f + i % 3 * 0.08f), i, 0.005f, 0.005f);
            for (int i = 0; i < 3; i++) m.Turned(new Vector3(-0.62f + i * 0.4f, 0.47f, -0.27f), Vector3.forward, Shade(Hide, 0.55f + i * 0.09f), 12, new Vector2(0.11f, 0f), new Vector2(0.16f, 0.06f), new Vector2(0.17f, 0.27f), new Vector2(0.155f, 0.48f), new Vector2(0.1f, 0.54f));
            for (int s = -1; s <= 1; s += 2)
            {
                var strap = new List<Vector3>();
                // 둥근 짐의 등을 타고 넘어 썰매 바닥에 묶인다
                for (int k = 0; k <= 24; k++)
                {
                    float x = Mathf.Lerp(-0.84f, 0.4f, k / 24f), top = 0.33f;
                    for (int i = 0; i < 3; i++)
                    {
                        float off = x + 0.62f - i * 0.4f;
                        top = Mathf.Max(top, 0.47f + Mathf.Sqrt(Mathf.Max(0f, 0.033f - off * off)));
                        if (i < 2 && off > 0f && off < 0.4f) top = Mathf.Max(top, 0.6f);
                    }

                    strap.Add(new Vector3(x, top, s * 0.13f));
                }

                m.Bar(strap, _ => 0.014f, Hemp, 5);
            }
        }, Box(0f, 0f, 1.7f, 0.7f, 0.7f));

        /// <summary>가죽을 팽팽히 당겨 말리는 틀.</summary>
        public static GameObject HideFrame(Transform parent, Vector3 position, float yaw) => Put(parent, "HideFrame", position, yaw, m =>
        {
            Vector3 Lean(float x, float y) => new Vector3(x, y, -0.3f + y * 0.24f);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Tube(Lean(s * 0.76f, -0.15f), Lean(s * 0.72f, 1.85f), 0.042f, 0.034f, 7, Hex("6E5846"), Hex("8C7660"));
                m.Tube(new Vector3(s * 0.68f, -0.15f, 0.72f), Lean(s * 0.72f, 1.6f), 0.034f, 0.028f, 6, Hex("6E5846"), Hex("8C7660"));
                m.Tube(Lean(-0.86f, s > 0 ? 1.68f : 0.28f), Lean(0.86f, s > 0 ? 1.7f : 0.25f), 0.034f, 0.032f, 7, Hex("8C7660"), Hex("8C7660"));
            }

            Cloth(m, 18, 12, (u, v) => Skin(u * 2f - 1f, v * 2f - 1f), (i, k) => Shade(Hide, 0.72f + (i / 4 + k / 3) % 3 * 0.05f));
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI / 8f + 0.12f, x = Mathf.Cos(a), y = Mathf.Sin(a), grow = 1f / Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
                Vector3 hem = Skin(x * grow, y * grow), post = Lean(Mathf.Clamp(x * grow, -1f, 1f) * 0.73f, 0.98f + y * grow * 0.7f);
                m.Tube(hem, post, 0.008f, 0.008f, 4, Hemp, Hemp);
            }

            // 네 다리 쪽이 길게 당겨진 가죽
            Vector3 Skin(float x, float y)
            {
                float pull = 0.86f + 0.14f * Mathf.Pow(Mathf.Abs(x * y), 0.7f) + 0.02f * Mathf.Sin(x * 7f + y * 9f);
                return Lean(x * (0.56f + 0.05f * y * y) * pull, 0.98f + y * 0.62f * pull) + new Vector3(0f, 0f, 0.012f * Mathf.Sin(x * 5f + y * 4f));
            }
        }, Box(0f, 0.15f, 1.7f, 1.7f, 0.9f));

        // ---------------------------------------------------------------- 화산

        /// <summary>불이 꺼진 화로와 굴뚝.</summary>
        public static GameObject Furnace(Transform parent, Vector3 position, float yaw) => Put(parent, "Furnace", position, yaw, m =>
        {
            RoundWall(m, 1.15f, 0.92f, 6, 0.33f, 0.44f, Shade(Basalt, 1.15f), 6, 24f, 3, 0f);
            m.Tube(Vector3.down * 0.1f, Vector3.up * 1.95f, 0.98f, 0.76f, 14, Hex("1C1819"), Hex("1C1819"));
            m.Slab(new Vector3(0f, 1.12f, -1.1f), new Vector3(1.25f, 0.28f, 0.5f), 0f, Shade(Basalt, 1.3f), 3, 0.05f, 0.03f);
            RoundWall(m, 0.8f, 0.7f, 2, 0.24f, 0.4f, Basalt, 7, 0f, 0, 0f, 1.98f);
            RoundWall(m, 0.46f, 0.36f, 6, 0.24f, 0.26f, Shade(Basalt, 1.1f), 8, 0f, 0, 0.12f, 2.42f);
            m.Tube(Vector3.up * 1.9f, Vector3.up * 3.6f, 0.62f, 0.3f, 12, Hex("1C1819"), Hex("1C1819"));
            // 쇠띠 둘이 배가 부른 돌을 조인다
            for (int i = 0; i < 2; i++) Hoop(m, new Vector3(0f, 1.42f + i * 0.4f, 0f), Vector3.up, 1.1f - i * 0.06f, 1.26f - i * 0.075f, 0.035f, Structures.Iron, 26);
            m.Slab(new Vector3(0.95f, 0.42f, -1.32f), new Vector3(0.78f, 0.86f, 0.06f), 24f, Shade(Structures.Iron, 1.1f), 12, 0.02f, 0.01f, Quaternion.Euler(16f, 24f, 0f));
            Rubble(m, Hex("2E2A2D"), new Vector3(-1.05f, 0f, -1.25f), 0.45f, 0.17f, 16, 14);
            for (int i = 0; i < 6; i++) m.Tube(new Vector3(-0.32f + i * 0.13f, 0.04f + i % 2 * 0.06f, -1.2f), new Vector3(-0.2f + i * 0.08f, 0.1f, -0.6f), 0.045f, 0.04f, 6, Hex("231E22"), Hex("3D353A"));
        }, Box(0f, 0f, 2.6f, 3.4f, 2.6f));

        /// <summary>끊긴 선로 위에 선 광차.</summary>
        public static GameObject OreCart(Transform parent, Vector3 position, float yaw) => Put(parent, "OreCart", position, yaw, m =>
        {
            for (int i = 0; i < 7; i++) m.Timber(new Vector3(-1.55f + i * 0.52f, 0.02f, -0.62f), new Vector3(-1.55f + i * 0.52f + (i % 3 - 1) * 0.04f, 0.02f, 0.62f), 0.2f, 0.13f, Shade(Structures.Wood, 0.55f + i % 3 * 0.09f), i);
            for (int s = -1; s <= 1; s += 2)
            {
                Rail(m, new Vector3(-1.75f, 0.08f, s * 0.42f), new Vector3(s > 0 ? 1.7f : 1.25f, 0.08f, s * 0.42f));
                for (int e = -1; e <= 1; e += 2)
                    m.Turned(new Vector3(e * 0.44f, 0.39f, s * 0.36f), Vector3.forward * s, Shade(Structures.Iron, 1.1f), 18, new Vector2(0.05f, -0.03f), new Vector2(0.25f, -0.03f), new Vector2(0.25f, 0f), new Vector2(0.2f, 0.02f), new Vector2(0.19f, 0.1f), new Vector2(0.12f, 0.08f), new Vector2(0.06f, 0.14f), new Vector2(0f, 0.14f));
            }

            for (int e = -1; e <= 1; e += 2) m.Tube(new Vector3(e * 0.44f, 0.39f, -0.42f), new Vector3(e * 0.44f, 0.39f, 0.42f), 0.04f, 0.04f, 8, Structures.Iron, Structures.Iron);
            m.Timber(new Vector3(-0.78f, 0.55f, -0.24f), new Vector3(0.78f, 0.55f, -0.24f), 0.1f, 0.12f, Structures.Wood, 20);
            m.Timber(new Vector3(-0.78f, 0.55f, 0.24f), new Vector3(0.78f, 0.55f, 0.24f), 0.1f, 0.12f, Structures.Wood, 21);
            // 위로 벌어진 쇠 상자. 안벽까지 이어 속이 비어 보인다
            Color plate = Shade(Rust, 0.85f);
            m.Loft(new[] { Rim(0.6f, 0.56f, 0.36f), Rim(0.95f, 0.72f, 0.45f), Rim(1.28f, 0.82f, 0.52f), Rim(1.28f, 0.78f, 0.48f), Rim(1.02f, 0.7f, 0.42f) }, plate);
            m.Loft(new[] { Rim(1.23f, 0.81f, 0.51f), Rim(1.23f, 0.85f, 0.55f), Rim(1.32f, 0.86f, 0.56f), Rim(1.32f, 0.81f, 0.51f) }, Structures.Iron, false, false);
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 3; i++)
                {
                    m.Slab(new Vector3(-0.5f + i * 0.5f, 0.93f, s * 0.46f), new Vector3(0.07f, 0.62f, 0.03f), 0f, Structures.Iron, 30 + i, 0.005f, 0.003f, Quaternion.Euler(s * 13f, 0f, 0f));
                    m.Rivet(new Vector3(-0.5f + i * 0.5f, 1.1f, s * 0.51f), Vector3.forward * s, 0.026f, Shade(Structures.Iron, 1.3f));
                }

            for (int i = 0; i < 13; i++)
            {
                float size = 0.13f + i * 5 % 4 * 0.03f;
                Cut(new Vector3(-0.54f + i % 5 * 0.27f, 1.18f + i / 5 * 0.09f, -0.26f + i / 5 * 0.25f), new Vector3(size * 1.1f, size * 0.85f, size), new Vector3(i * 31f, i * 53f, 0f), 130 + i).Draw(m, i % 4 == 1 ? Hex("5C3F3B") : Shade(Hex("3A3438"), 0.9f + i % 3 * 0.12f), i);
            }

            Vector3[] Rim(float y, float x, float z) => Shapes.Rounded(new Vector3(0f, y, 0f), Vector3.right * x, Vector3.forward * z, 0.07f);
        }, Box(0f, 0f, 1.8f, 1.4f, 1.1f));

        /// <summary>기운 현무암 기둥들이 맞댄 문. 가운데로 지나갈 수 있다.</summary>
        public static GameObject BasaltGate(Transform parent, Vector3 position, float yaw) => Put(parent, "BasaltGate", position, yaw, m =>
        {
            const float side = 0.23f;
            var random = new System.Random(12);
            for (int s = -1; s <= 1; s += 2)
                for (int row = -1; row <= 1; row++)
                    for (int column = -1; column <= 1; column++)
                    {
                        if (row != 0 && column == s) continue;
                        Vector3 foot = new Vector3(s * 1.72f + (column + (row & 1) * 0.5f) * side * 1.732f, -0.2f, row * side * 1.5f);
                        float tall = row == 0 && column == 0 ? 3.05f : Range(random, 0.9f, 2.7f);
                        Color color = Shade(Basalt, Range(random, 0.85f, 1.2f));
                        m.Tube(foot, foot + new Vector3(-s * 0.05f * tall, tall, 0f), side, side * 0.97f, 6, Shade(color, 0.7f), Shade(color, 1.15f));
                    }

            // 위에 걸쳐 누운 기둥 셋
            for (int i = 0; i < 3; i++)
            {
                Vector3 at = new Vector3(0.1f * i - 0.1f, 2.98f + (i == 1 ? 0.36f : 0f), (i - 1) * 0.215f);
                float reach = i == 1 ? 1.75f : 2.15f;
                m.Tube(at + new Vector3(-reach, -0.03f, 0f), at + new Vector3(reach, 0.05f, 0f), side, side * 0.96f, 6, Shade(Basalt, 0.95f), Shade(Basalt, 1.15f), 0.52f);
            }

            Rubble(m, Basalt, new Vector3(-1.95f, 0f, -0.8f), 0.45f, 0.2f, 6, 4);
            Rubble(m, Basalt, new Vector3(1.9f, 0f, -0.75f), 0.4f, 0.17f, 5, 5);
        }, Box(-1.65f, 0f, 1.4f, 3f, 1.2f), Box(1.65f, 0f, 1.4f, 3f, 1.2f));

        /// <summary>흘러내리다 주름진 채 식은 용암.</summary>
        public static GameObject LavaLump(Transform parent, Vector3 position, float yaw) => Put(parent, "LavaLump", position, yaw, m =>
        {
            Lobe(new Vector3(0.1f, 0f, 0.3f), new Vector3(0.72f, 0.5f, 0.6f), 0f, 1);
            Lobe(new Vector3(-0.42f, -0.02f, -0.2f), new Vector3(0.52f, 0.34f, 0.5f), 35f, 2);
            Lobe(new Vector3(0.38f, -0.02f, -0.32f), new Vector3(0.5f, 0.27f, 0.5f), -20f, 3);

            // 앞으로 밀려 나온 덩이. 겉에 밧줄 같은 주름이 겹겹이 휜다
            void Lobe(Vector3 at, Vector3 size, float turn, int seed)
            {
                Color skin = Shade(Hex("46414A"), 0.9f + seed * 0.06f);
                m.Blob(at, size, Shade(skin, 0.75f), skin, seed, 0.05f, 3, Surface.Stone);
                for (int i = 0; i < 6; i++)
                {
                    var fold = new List<Vector3>();
                    float reach = 0.34f + i * 0.11f;
                    for (int k = 0; k <= 14; k++)
                    {
                        float a = Mathf.Lerp(-1.25f, 1.25f, k / 14f), wave = reach * (1f + 0.05f * Mathf.Sin(k * 1.9f + i));
                        Vector3 on = Quaternion.Euler(0f, turn, 0f) * new Vector3(Mathf.Sin(a) * wave, 0f, 0.2f - Mathf.Cos(a) * wave);
                        fold.Add(at + Vector3.Scale(new Vector3(on.x, Mathf.Sqrt(Mathf.Max(0.02f, 1f - on.sqrMagnitude)), on.z), size));
                    }

                    m.Bar(fold, t => 0.05f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(t * Mathf.PI)), 0.5f) + 0.006f, Shade(skin, 0.95f + i % 2 * 0.08f), 9);
                }
            }
        }, Box(0f, 0f, 1.5f, 0.5f, 1.3f));

        /// <summary>긁어낸 쇠찌꺼기 더미와 버려진 삽.</summary>
        public static GameObject SlagHeap(Transform parent, Vector3 position, float yaw) => Put(parent, "SlagHeap", position, yaw, m =>
        {
            var random = new System.Random(8);
            for (int i = 0; i < 26; i++)
            {
                float a = i * 2.4f, reach = 0.155f * Mathf.Sqrt(i), size = Range(random, 0.11f, 0.24f);
                Cut(new Vector3(Mathf.Cos(a) * reach, 0.46f * (1f - reach / 0.85f), Mathf.Sin(a) * reach), new Vector3(size * 1.2f, size * 0.85f, size), new Vector3(Range(random, -30f, 30f), i * 47f, Range(random, -30f, 30f)), 160 + i).Draw(m, Shade(i % 5 == 2 ? Hex("5C3F3B") : Hex("3A3438"), Range(random, 0.8f, 1.25f)), i);
            }

            Vector3 blade = new Vector3(0.3f, 0.42f, -0.36f), grip = new Vector3(0.62f, 1.4f, -0.62f);
            m.Tube(blade, grip, 0.024f, 0.02f, 7, Structures.Wood, Structures.WoodLight);
            m.Tube(grip + new Vector3(-0.09f, 0f, -0.03f), grip + new Vector3(0.09f, 0f, 0.03f), 0.02f, 0.02f, 6, Structures.WoodLight, Structures.WoodLight);
            m.Slab(blade + (blade - grip).normalized * 0.1f, new Vector3(0.24f, 0.3f, 0.03f), 0f, Structures.Iron, 5, 0.02f, 0.01f, Quaternion.FromToRotation(Vector3.up, grip - blade));
        }, Box(0f, 0f, 1.4f, 0.6f, 1.4f));

        // ---------------------------------------------------------------- 함께 쓰는 모양

        // 같은 부품은 어디에 놓아도 메시 하나를 나눠 쓴다
        private static GameObject Put(Transform parent, string name, Vector3 position, float yaw, Action<LowPolyMesh> build, params Bounds[] solids)
        {
            GameObject place = BuildKit.Model(parent, name, "Place_" + name, position, yaw, build);
            foreach (Bounds solid in solids)
                BuildKit.Child(place.transform, "Block", solid.center).gameObject.AddComponent<BoxCollider>().size = solid.size;
            return place;
        }

        private static Bounds Box(float x, float z, float width, float height, float depth) => new Bounds(new Vector3(x, height * 0.5f, z), new Vector3(width, height, depth));

        private static Chunk Cut(Vector3 center, Vector3 half, Vector3 angles, int seed) => new Chunk(center, half, Quaternion.Euler(angles), seed, 9, 10);

        private static void Rubble(LowPolyMesh m, Color color, Vector3 around, float spread, float largest, int count, int seed)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < count; i++)
            {
                float a = i * 2.4f + seed, away = spread * Mathf.Sqrt((i + 0.5f) / count), size = Range(random, largest * 0.45f, largest);
                new Chunk(around + new Vector3(Mathf.Cos(a) * away, size * 0.35f, Mathf.Sin(a) * away), new Vector3(size * 1.2f, size * 0.8f, size), Quaternion.Euler(Range(random, -18f, 18f), Range(random, 0f, 360f), 0f), seed + i, 6, 4).Draw(m, Shade(color, Range(random, 0.82f, 1.05f)), i);
            }
        }

        // 위로 갈수록 좁아지는 둥근 돌벽. 앞쪽(-z)으로 gap도만큼 양옆을 gapRows줄까지 비우고, ragged만큼 위가 들쭉날쭉 무너진다
        private static void RoundWall(LowPolyMesh m, float low, float high, int rows, float row, float thick, Color color, int seed, float gap, int gapRows, float ragged, float foot = 0f)
        {
            for (int r = 0; r < rows; r++)
            {
                float radius = Mathf.Lerp(low, high, r / Mathf.Max(1f, rows - 1f));
                int count = Mathf.RoundToInt(radius * Mathf.PI * 2f / 0.5f);
                for (int i = 0; i < count; i++)
                {
                    float angle = (i + r % 2 * 0.5f) * 360f / count, tooth = Mathf.PerlinNoise(seed + 5f + Mathf.Cos(angle * Mathf.Deg2Rad) * 1.6f, seed + 5f + Mathf.Sin(angle * Mathf.Deg2Rad) * 1.6f);
                    if (r < gapRows && Mathf.Abs(Mathf.DeltaAngle(angle, 180f)) < gap || r >= rows * (1f - ragged * tooth * 2f)) continue;
                    m.Slab(Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, foot + (r + 0.45f) * row, radius), new Vector3(radius * Mathf.PI * 2f / count * 1.05f, row * 0.98f, thick * (0.94f + (i * 5 + r) % 4 * 0.04f)), angle + i * 7 % 5 - 2f, Shade(color, 0.84f + (i * 7 + r * 5) % 6 * 0.055f), i + r * 40 + seed, 0.045f, 0.03f);
                }
            }
        }

        // 가운데가 뚫린 테
        private static void Hoop(LowPolyMesh m, Vector3 center, Vector3 axis, float inner, float outer, float half, Color color, int sides)
        {
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, axis);
            Vector3[] Ring(float radius, float y)
            {
                var ring = new Vector3[sides];
                for (int i = 0; i < sides; i++) ring[i] = center + turn * new Vector3(Mathf.Cos(i * Mathf.PI * 2f / sides) * radius, y, Mathf.Sin(i * Mathf.PI * 2f / sides) * radius);
                return ring;
            }

            m.Loft(new[] { Ring(inner, -half), Ring(outer, -half), Ring(outer, half), Ring(inner, half), Ring(inner, -half) }, color, false, false);
        }

        private static void Wheel(LowPolyMesh m, Vector3 center, Vector3 axis, float radius)
        {
            axis = axis.normalized;
            Hoop(m, center, axis, radius * 0.83f, radius * 0.97f, 0.04f, Structures.Wood, 24);
            Hoop(m, center, axis, radius * 0.97f, radius, 0.045f, Structures.Iron, 24);
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, axis);
            for (int i = 0; i < 10; i++)
            {
                Vector3 way = turn * new Vector3(Mathf.Cos(i * 0.628f), 0f, Mathf.Sin(i * 0.628f));
                m.Tube(center + way * 0.06f, center + way * (radius * 0.85f), 0.028f, 0.02f, 6, Structures.WoodLight, Structures.Wood);
            }

            m.Turned(center - axis * 0.12f, axis, Structures.Wood, 12, new Vector2(0.06f, 0f), new Vector2(0.1f, 0.07f), new Vector2(0.1f, 0.17f), new Vector2(0.06f, 0.24f));
        }

        // 위가 좁고 밑이 넓은 쇠 선로
        private static void Rail(LowPolyMesh m, Vector3 from, Vector3 to)
        {
            Vector3 way = (to - from).normalized, right = Vector3.Cross(Vector3.up, way);
            m.Loft(new[] { Section(from), Section(to) }, Rust);

            Vector3[] Section(Vector3 at) => new[]
            {
                at - right * 0.055f, at + right * 0.055f, at + right * 0.055f + Vector3.up * 0.02f, at + right * 0.014f + Vector3.up * 0.03f, at + right * 0.014f + Vector3.up * 0.075f, at + right * 0.032f + Vector3.up * 0.085f,
                at + right * 0.032f + Vector3.up * 0.11f, at - right * 0.032f + Vector3.up * 0.11f, at - right * 0.032f + Vector3.up * 0.085f, at - right * 0.014f + Vector3.up * 0.075f, at - right * 0.014f + Vector3.up * 0.03f, at - right * 0.055f + Vector3.up * 0.02f
            };
        }

        // 허리를 묶은 밀단
        private static void Sheaf(LowPolyMesh m, Vector3 foot, Vector3 way, int seed)
        {
            var random = new System.Random(seed);
            way = way.normalized;
            m.Turned(foot, way, Shade(Straw, 0.72f + seed % 3 * 0.06f), 9, new Vector2(0.17f, 0f), new Vector2(0.14f, 0.3f), new Vector2(0.1f, 0.62f), new Vector2(0.15f, 0.86f), new Vector2(0.06f, 0.98f));
            m.Coil(foot + way * 0.62f, way, 0.1f, 0.014f, 2, Shade(Straw, 0.55f));
            Vector3 right = Vector3.Cross(way, new Vector3(0.3f, 0.2f, 1f)).normalized, forward = Vector3.Cross(right, way);
            for (int i = 0; i < 34; i++)
            {
                float a = i * 2.4f, wide = Range(random, 0.04f, 0.15f);
                Vector3 side = right * Mathf.Cos(a) + forward * Mathf.Sin(a), root = foot + way * 0.6f + side * (wide * 0.6f), tip = foot + way * Range(random, 1.05f, 1.32f) + side * (wide * 1.7f);
                Color grain = Shade(Straw, Range(random, 0.8f, 1.12f));
                m.Leaves.GrassBlade(root, tip, Vector3.Cross(way, side) * 0.014f, Shade(grain, 0.7f), grain);
                m.Leaves.Leaf(tip, way * 0.075f, Vector3.Cross(way, side) * 0.02f, side, Shade(grain, 0.8f), grain);
                if (i % 2 == 0) m.Leaves.GrassBlade(foot + way * 0.55f + side * 0.1f, foot - way * 0.02f + side * Range(random, 0.17f, 0.23f), Vector3.Cross(way, side) * 0.018f, grain, Shade(grain, 0.75f));
            }
        }

        // 세로 홈이 닳은 기둥 토막. from에서 way로 length만큼
        private static void Drum(LowPolyMesh m, Vector3 from, Vector3 way, float radius, float length, Color color, int seed)
        {
            const int flutes = 14;
            way = way.normalized;
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, way) * Quaternion.Euler(0f, seed * 37f, 0f);
            m.Loft(new[] { Ring(0f, 0.93f), Ring(0.04f, 1f), Ring(length - 0.04f, 0.99f), Ring(length, 0.92f) }, Shade(color, 0.9f + seed * 7 % 4 * 0.05f));

            Vector3[] Ring(float y, float size)
            {
                var ring = new Vector3[flutes * 2];
                for (int i = 0; i < ring.Length; i++)
                {
                    float a = i * Mathf.PI / flutes, reach = radius * size * (i % 2 == 0 ? 1f : 0.93f);
                    ring[i] = from + turn * new Vector3(Mathf.Cos(a) * reach, y, Mathf.Sin(a) * reach);
                }

                return ring;
            }
        }

        private static void Column(LowPolyMesh m, Vector3 foot, Vector3 way, float radius, int drums, Color color, int seed, bool hasCapital)
        {
            const float length = 0.74f;
            way = way.normalized;
            var random = new System.Random(seed);
            for (int i = 0; i < drums; i++) Drum(m, foot + way * (i * length) + new Vector3(Range(random, -0.025f, 0.025f), 0f, Range(random, -0.025f, 0.025f)), way, radius * (1f - i * 0.02f), length, color, seed + i);
            Vector3 top = foot + way * (drums * length);
            Quaternion lean = Quaternion.FromToRotation(Vector3.up, way);
            if (hasCapital)
            {
                m.Turned(top, way, color, 20, new Vector2(radius * 0.88f, 0f), new Vector2(radius * 0.95f, 0.06f), new Vector2(radius * 1.28f, 0.2f), new Vector2(radius * 1.28f, 0.24f));
                m.Slab(top + way * 0.33f, new Vector3(radius * 2.8f, 0.2f, radius * 2.8f), 0f, Shade(color, 1.04f), seed, 0.04f, 0.03f, lean);
            }
            else new Chunk(top, new Vector3(radius * 0.98f, 0.34f, radius * 0.98f), lean, seed, 8, 14).Draw(m, Shade(color, 0.95f), seed);
        }

        // 앞뒤가 다 보이는 휘어진 면. at은 0~1의 두 값을 받아 자리를 준다
        private static void Cloth(LowPolyMesh m, int columns, int rows, Func<float, float, Vector3> at, Func<int, int, Color> color)
        {
            const float step = 0.004f;
            for (int i = 0; i < columns; i++)
                for (int k = 0; k < rows; k++)
                {
                    Color tone = color(i, k);
                    Triangle((i, k), (i + 1, k), (i + 1, k + 1), tone);
                    Triangle((i, k), (i + 1, k + 1), (i, k + 1), tone);
                }

            Vector3 Point((int I, int K) p) => at(p.I / (float)columns, p.K / (float)rows);

            Vector3 Normal((int I, int K) p)
            {
                float u = Mathf.Clamp(p.I / (float)columns, step, 1f - step), v = Mathf.Clamp(p.K / (float)rows, step, 1f - step);
                return Vector3.Cross((at(u + step, v) - at(u - step, v)) * 1000f, (at(u, v + step) - at(u, v - step)) * 1000f).normalized;
            }

            void Triangle((int I, int K) a, (int I, int K) b, (int I, int K) c, Color tone)
            {
                Vector3 pa = Point(a), pb = Point(b), pc = Point(c), na = Normal(a), nb = Normal(b), nc = Normal(c);
                Color back = Shade(tone, 0.72f);
                m.SmoothTri(pa, pb, pc, na, nb, nc, tone, tone, tone);
                m.SmoothTri(pa, pc, pb, -na, -nc, -nb, back, back, back);
            }
        }
    }
}
