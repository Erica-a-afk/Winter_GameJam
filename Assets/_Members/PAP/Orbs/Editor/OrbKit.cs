using System.Collections.Generic;
using PAP.EditorTools;
using UnityEditor;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>구슬 세계의 섬들이 함께 쓰는 것. 소품, 제단, 유리구슬.</summary>
    public static class OrbKit
    {
        public static GameObject Prop(string name) => AssetDatabase.LoadAssetAtPath<GameObject>($"{BuildKit.Root}/Prefabs/Props/{name}.prefab");

        private static readonly Color Stone = Hex("8E8980"), Gold = Hex("D2A24A");

        // ---------------------------------------------------------------- 구슬을 꽂는 받침

        /// <summary>구슬이 앉는 높이. 받침 바닥에서 구슬 한가운데까지</summary>
        private const float SeatHeight = 1.46f;

        /// <summary>구슬이 꼭 맞게 앉는 낮은 돌받침. 잘린 자리 쪽으로 물길 같은 홈이 이어진다.</summary>
        public static Transform Seat(IslandSite site, Vector2 at, Vector2 hole)
        {
            float yaw = Mathf.Atan2(hole.x - at.x, hole.y - at.y) * Mathf.Rad2Deg, reach = 2f;
            while (reach < Vector2.Distance(at, hole) && site.Plan.SocketInside(Vector2.MoveTowards(at, hole, reach)) < -0.6f) reach += 0.2f;
            GameObject stand = site.Place("OrbSeat", at.x, at.y, yaw, m =>
            {
                m.Turned(Vector3.zero, Vector3.up, Stone, 32, new Vector2(0f, -0.3f), new Vector2(1.9f, -0.3f), new Vector2(1.9f, 0.1f), new Vector2(1.8f, 0.16f), new Vector2(1.2f, 0.18f), new Vector2(0f, 0.18f));
                m.Turned(Vector3.zero, Vector3.up, Shade(Stone, 1.08f), 28, new Vector2(0.86f, 0.1f), new Vector2(0.72f, 0.3f), new Vector2(0.5f, 0.42f), new Vector2(0.46f, 0.6f), new Vector2(0.62f, 0.78f), new Vector2(0.8f, 0.92f), new Vector2(0.78f, 1f), new Vector2(0.66f, 0.98f), new Vector2(0.4f, 0.8f), new Vector2(0f, 0.76f));
                m.Turned(Vector3.zero, Vector3.up, Gold, 28, new Vector2(0.77f, 0.99f), new Vector2(0.75f, 1.04f), new Vector2(0.67f, 1.02f), new Vector2(0.65f, 0.98f));
                // 잘린 자리까지 이어지는 돌 홈
                for (float d = 2.2f; d < reach; d += 0.9f)
                    for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 0.42f, 0.03f, d), new Vector3(0.34f, 0.24f, 0.82f), 0f, Shade(Stone, 0.86f + (int)(d * 7f) % 4 * 0.05f), (int)(d * 10f) + s, 0.06f, 0.04f);
            });
            site.Block(stand, new Vector3(0f, 0.7f, 0f), new Vector3(1.3f, 1.4f, 1.3f));
            return BuildKit.Child(stand.transform, "Seat", Vector3.up * SeatHeight);
        }

        // ---------------------------------------------------------------- 문

        /// <summary>
        /// 능선을 뚫고 선 돌문. 문짝은 널빤지가 따로 떨어져 있어 내려가거나 부서진다.
        /// deep은 계단 옆으로 꺼진 땅까지 기둥을 내리는 깊이.
        /// </summary>
        public static OrbGate Gate(IslandSite site, Vector2 at, float yaw, float width, Color stone, float deep = 0f, float tall = 5.6f)
        {
            float doorTall = tall - 1.2f;
            GameObject frame = site.Place("RidgeGate", at.x, at.y, yaw, m =>
            {
                int rows = Mathf.CeilToInt(tall / 0.86f);
                for (int s = -1; s <= 1; s += 2)
                    for (int i = -Mathf.CeilToInt(deep / 0.86f); i < rows; i++) m.Slab(new Vector3(s * (width * 0.5f + 0.7f), 0.4f + i * 0.86f, 0f), new Vector3(1.6f - i * 0.04f, 0.84f, 1.9f - i * 0.06f), i % 2 * 3f, Shade(stone, 0.84f + (i * 3 + s + 1) % 4 * 0.06f), i + s * 20, 0.09f, 0.05f);
                m.Slab(new Vector3(0f, tall, 0f), new Vector3(width + 3.6f, 0.95f, 2f), 1f, Shade(stone, 1.02f), 60, 0.12f, 0.05f);
                m.Slab(new Vector3(0f, tall + 0.7f, 0f), new Vector3(width + 1.6f, 0.5f, 1.6f), -1f, Shade(stone, 0.92f), 61, 0.1f, 0.05f);
            });
            for (int s = -1; s <= 1; s += 2) site.Block(frame, new Vector3(s * (width * 0.5f + 0.75f), 2f, 0f), new Vector3(1.5f, 4f, 1.6f));

            Transform door = BuildKit.Child(frame.transform, "Door", Vector3.zero);
            const int count = 10;
            var planks = new List<Object>();
            for (int i = 0; i < count; i++)
            {
                int index = i;
                planks.Add(BuildKit.Model(door, "Plank", $"Orb_Plank_{width:0.0}_{tall:0.0}_{i}", new Vector3((i - (count - 1) * 0.5f) * width / count, doorTall * 0.5f, 0f), 0f, m =>
                {
                    float half = doorTall * 0.5f - index % 3 * 0.05f;
                    m.Timber(Vector3.down * half, Vector3.up * half, width / count * 0.96f, 0.28f, Shade(Structures.Wood, 0.85f + index % 3 * 0.12f), index);
                    for (int k = 0; k < 2; k++) m.Slab(new Vector3(0f, doorTall * (k * 0.5f - 0.25f), -0.18f), new Vector3(width / count * 1.02f, 0.3f, 0.12f), 0f, Structures.Iron, index + k * 20, 0.02f, 0f);
                }).transform);
            }

            BoxCollider blocker = site.Block(frame, new Vector3(0f, 2f, 0f), new Vector3(width + 0.2f, 4f, 0.9f), 0f, true);
            var gate = frame.AddComponent<OrbGate>();
            BuildKit.SetFields(gate, ("door", door), ("blocker", blocker), ("dust", site.Dust(frame.transform, Vector3.up * 0.3f, 2.6f)));
            BuildKit.SetArray(gate, "planks", planks);
            return gate;
        }

        // ---------------------------------------------------------------- 던지는 곳과 받는 곳

        /// <summary>바다 쪽으로 트인 반달 돌마루. 양옆의 큰 돌 둘이 건너편 섬을 액자처럼 두른다.</summary>
        public static LaunchSpot Launch(IslandSite site, string target, Color stone)
        {
            Vector2 at = Straits.LaunchStand(site.Plan, target, out float yaw);
            GameObject floor = site.Place("LaunchSpot", at.x, at.y, yaw, m =>
            {
                for (int ring = 0; ring < 3; ring++)
                {
                    int count = 5 + ring * 6;
                    for (int i = 0; i < count; i++)
                    {
                        float angle = (i + ring % 2 * 0.5f) * 360f / count, reach = 0.5f + ring * 1.02f;
                        m.Slab(Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0.01f, reach), new Vector3(Mathf.PI * 2f * reach / count * 0.95f, 0.18f, 0.97f), angle, Shade(stone, 0.86f + (i * 5 + ring * 3) % 5 * 0.05f), i + ring * 30, 0.05f, 0.03f);
                    }
                }

                // 구슬이 굴러 나가는 닳은 홈
                for (int i = 0; i < 4; i++)
                    for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 0.62f, 0.1f, 2.4f + i * 0.62f), new Vector3(0.3f, 0.3f + i * 0.06f, 0.58f), 0f, Shade(stone, 1f + i % 2 * 0.08f), i + s * 10 + 90, 0.06f, 0.03f);
            });
            for (int s = -1; s <= 1; s += 2)
            {
                GameObject horn = BuildKit.Model(floor.transform, "Horn", site.MeshName("LaunchHorn"), new Vector3(s * 3.5f, 0f, 1.7f), 0f, m =>
                {
                    for (int i = 0; i < 4; i++) m.Slab(new Vector3(-s * i * i * 0.09f, 0.6f + i * 1.02f, 0f), new Vector3(1.15f - i * 0.2f, 1.08f, 1.2f - i * 0.2f), i * 4f, Shade(stone, 0.9f + i % 2 * 0.08f), i + s, 0.12f, 0.06f, Quaternion.Euler(0f, 0f, s * i * 5f));
                    m.Blob(new Vector3(0f, 0.14f, 0f), new Vector3(0.95f, 0.26f, 0.95f), stone == Structures.Sandstone ? Hex("A8875A") : Hex("4E6B35"), stone == Structures.Sandstone ? Hex("CDAA74") : Hex("8A9A4C"), 5, 0.2f, 3);
                });
                site.Block(horn, Vector3.up * 1.6f, new Vector3(1.1f, 3.2f, 1.1f));
            }

            return floor.AddComponent<LaunchSpot>();
        }

        /// <summary>날아온 구슬이 떨어지는 폭신한 둥지. 낮은 돌이 둥글게 둘러 있다.</summary>
        public static Transform Nest(IslandSite site, string source, string soft, Color stone)
        {
            Vector2 at = Straits.NestStand(site.Plan, source);
            GameObject nest = site.Place("OrbNest", at.x, at.y, 0f, m =>
            {
                for (int i = 0; i < 15; i++)
                {
                    float angle = i * 24f;
                    if (i % 5 == 2) continue;
                    m.Slab(Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0.02f, 2.5f + i % 3 * 0.1f), new Vector3(0.86f, 0.2f + i % 4 * 0.05f, 0.5f), angle + i * 7 % 9 - 4f, Shade(stone, 0.88f + i % 4 * 0.05f), i, 0.09f, 0.05f);
                }
            });
            for (int i = 0; i < 14; i++)
            {
                float angle = i * 2.399f, reach = 0.7f + Mathf.Sqrt(i / 14f) * 1.4f;
                GameObject tuft = BuildKit.Spawn(Prop(soft), nest.transform);
                tuft.transform.localPosition = new Vector3(Mathf.Cos(angle) * reach, -0.03f, Mathf.Sin(angle) * reach);
                tuft.transform.localRotation = Quaternion.Euler(0f, i * 77f, 0f);
                tuft.transform.localScale = Vector3.one * (0.6f + i % 3 * 0.12f);
            }

            return BuildKit.Child(nest.transform, "Landing", Vector3.zero);
        }

        // ---------------------------------------------------------------- 섬의 심장

        /// <summary>
        /// 섬마다 하나씩 부서져 있는 큰 돌고리. theme 구슬의 퍼즐을 풀면 조각이 맞춰진다.
        /// 고리의 돌빛과 가운데 매달린 유리알이 어느 구슬의 짝인지 보여 준다.
        /// </summary>
        public static HeartResult Heart(IslandSite site, Vector2 at, OrbTheme theme, float yaw, float distance = 30f, float lift = 0f, float scale = 1f)
        {
            Color[] tones = { Hex("7E8A5C"), Hex("C39A68"), Hex("5E7F84"), Hex("A9CDE2"), Hex("4A3E46") }, beads = { Hex("5F8A34"), Hex("E0B05A"), Hex("2F7F98"), Hex("DDF1FA"), Hex("D2501E") };
            Color tone = tones[(int)theme];
            GameObject foot = site.Place("IslandHeart", at.x, at.y, yaw, m =>
            {
                m.Turned(Vector3.zero, Vector3.up, Stone, 36, new Vector2(0f, -0.4f), new Vector2(2.3f, -0.4f), new Vector2(2.3f, 0.22f), new Vector2(2.2f, 0.3f), new Vector2(1.5f, 0.32f), new Vector2(1.45f, 0.62f), new Vector2(1.35f, 0.68f), new Vector2(0f, 0.68f));
                m.Turned(Vector3.zero, Vector3.up, Shade(tone, 1.05f), 36, new Vector2(1.9f, 0.31f), new Vector2(1.86f, 0.36f), new Vector2(1.7f, 0.36f), new Vector2(1.66f, 0.31f));
            }, lift);
            foot.transform.localScale = Vector3.one * scale;
            site.Block(foot, Vector3.up * 1f, new Vector3(3.4f, 2f, 3.4f));
            Transform ring = BuildKit.Child(foot.transform, "Ring", Vector3.up * 2.9f);
            const int count = 6;
            const float reach = 1.75f;
            var pieces = new List<Object>();
            var fallen = new List<Object>();
            for (int i = 0; i < count; i++)
            {
                int index = i;
                float middle = (i + 0.5f) * 360f / count;
                Vector3 seat = Quaternion.Euler(0f, 0f, middle) * Vector3.up * reach;
                Transform piece = BuildKit.Model(ring, "HeartPiece", site.MeshName("HeartPiece"), seat, 0f, m =>
                {
                    for (int k = 0; k < 3; k++)
                    {
                        Quaternion turn = Quaternion.Euler(0f, 0f, middle + (k - 1) * 19.6f);
                        m.Slab(turn * Vector3.up * reach - seat, new Vector3(0.66f, 0.62f + k % 2 * 0.1f, 0.6f), 0f, Shade(tone, 0.88f + (index + k) % 3 * 0.09f), index * 3 + k, 0.1f, 0.05f, turn);
                        m.Slab(turn * Vector3.up * (reach - 0.33f) - seat, new Vector3(0.6f, 0.08f, 0.3f), 0f, Gold, index * 3 + k + 30, 0.02f, 0.01f, turn);
                    }
                }).transform;
                pieces.Add(piece);
                // 받침 둘레에 떨어져 반쯤 묻힌 자리
                float angle = i * 360f / count + 20f, far = 2.9f + i % 3 * 0.5f;
                Vector3 spot = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, far);
                Vector3 ground = foot.transform.TransformPoint(spot);
                ground.y = site.Plan.Height(new Vector2(ground.x, ground.z)) + 0.18f;
                Transform rest = BuildKit.Child(foot.transform, "Fallen", foot.transform.InverseTransformPoint(ground));
                rest.localRotation = Quaternion.Euler(74f + i * 9f % 30f, angle * 1.7f, i * 31f);
                fallen.Add(rest);
            }

            GameObject bead = BuildKit.Model(ring, "Bead", site.MeshName("HeartBead"), Vector3.zero, 0f, m => m.Blob(Vector3.zero, Vector3.one * 0.62f, Shade(beads[(int)theme], 0.75f), beads[(int)theme], 5, 0.03f, 4));
            bead.transform.localPosition = Vector3.zero;
            var heart = foot.AddComponent<HeartResult>();
            Vector3 look = foot.transform.localPosition + Vector3.up * 2f;
            BuildKit.SetFields(heart, ("ring", ring), ("scene", site.Scene(site.Root, look, distance, 34f)));
            BuildKit.SetArray(heart, "pieces", pieces);
            BuildKit.SetArray(heart, "fallen", fallen);
            BuildKit.SetChoice(heart, "theme", (int)theme);
            return heart;
        }

        /// <summary>문이 열리는 결과. 그 문을 distance만큼 떨어져 비춘다.</summary>
        public static GateResult Opens(IslandSite site, OrbGate gate, float distance = 32f, float pitch = 50f)
        {
            var result = gate.gameObject.AddComponent<GateResult>();
            BuildKit.SetFields(result, ("gate", gate), ("scene", site.Scene(site.Root, gate.transform.localPosition, distance, pitch)));
            return result;
        }

        // ---------------------------------------------------------------- 유리구슬

        /// <summary>업고 다니는 구슬. 속에는 world를 그대로 줄인 작은 땅이 들어 있다.</summary>
        public static WorldOrb Orb(OrbTheme theme, OrbWorlds world, Color tint)
        {
            const float radius = 0.5f;
            var root = new GameObject("Orb_" + theme);
            var body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            var sphere = root.AddComponent<SphereCollider>();
            sphere.radius = radius;
            sphere.isTrigger = true; // 좁은 길에 놓여도 거북이를 막지 않는다
            Transform model = BuildKit.Child(root.transform, "Model", Vector3.zero);
            GameObject globe = Globe(model, "Orb_" + theme, Vector3.zero, world, tint);
            globe.transform.localPosition = Vector3.zero;
            globe.transform.localScale = Vector3.one * (radius / GlobeRadius);

            var shell = new LowPolyMesh();
            shell.Blob(Vector3.zero, Vector3.one * radius, Color.white, Color.white, 1, 0f, 4);
            var outline = BuildKit.Part(model, "Outline", BuildKit.SaveMesh("Orb_Outline", shell.ToMesh(true)), BuildKit.Outline).GetComponent<Renderer>();
            outline.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            outline.enabled = false;

            ParticleSystem dust = BuildKit.CreateBurst(root.transform, "Dust", new Color(0.78f, 0.74f, 0.62f, 0.5f), 26, 1.3f);
            ParticleSystem bubbles = BuildKit.CreateBurst(root.transform, "Bubbles", new Color(0.86f, 0.97f, 1f, 0.35f), 26);
            ParticleSystem glint = BuildKit.CreateGlint(root.transform);
            glint.transform.localPosition = Vector3.up * 9f;
            var orb = root.AddComponent<WorldOrb>();
            BuildKit.SetFields(orb, ("body", body), ("sphere", sphere), ("model", model), ("bubbles", bubbles), ("embers", bubbles), ("outline", outline), ("dust", dust), ("glint", glint));
            BuildKit.SetNumber(orb, "restHeight", radius);
            BuildKit.SetChoice(orb, "theme", (int)theme);
            return orb;
        }

        public const float GlobeRadius = 0.78f;

        /// <summary>펼쳐진 세계를 그대로 줄여 담은 유리구슬. seat는 구슬의 맨 아래.</summary>
        public static GameObject Globe(Transform parent, string name, Vector3 seat, OrbWorlds world, Color tint)
        {
            Transform globe = BuildKit.Child(parent, name, seat + Vector3.up * (GlobeRadius - 0.3f));
            Transform scenery = BuildKit.Child(globe, "Scenery", Vector3.zero);
            float scale = GlobeRadius * 0.86f / world.Radius;
            foreach (MeshRenderer source in world.Root.GetComponentsInChildren<MeshRenderer>())
            {
                // 구슬 안에서 보이지도 않을 만큼 작은 것은 담지 않는다
                if (source.bounds.size.magnitude < world.Radius * 0.045f) continue;
                var copy = new GameObject(source.name);
                copy.transform.SetParent(scenery, false);
                copy.transform.SetPositionAndRotation(source.transform.position - world.Center, source.transform.rotation);
                copy.transform.localScale = source.transform.lossyScale;
                copy.transform.localPosition = source.transform.position - world.Center;
                copy.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
                var renderer = copy.AddComponent<MeshRenderer>();
                renderer.sharedMaterials = source.sharedMaterials;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            scenery.localPosition = Vector3.down * 0.16f;
            scenery.localScale = Vector3.one * scale;
            // 작은 땅덩이의 흙과 바위 밑동
            BuildKit.Model(globe, "Earth", "Orb_Globe_Earth", Vector3.zero, 0f, m => m.Turned(Vector3.zero, Vector3.up, Hex("6F5A45"), 36, new Vector2(0f, -0.62f), new Vector2(0.24f, -0.58f), new Vector2(0.44f, -0.46f), new Vector2(0.6f, -0.28f), new Vector2(0.665f, -0.17f), new Vector2(0f, -0.175f)));

            var ball = new LowPolyMesh();
            ball.Blob(Vector3.zero, Vector3.one * GlobeRadius, Color.white, Color.white, 1, 0f, 5);
            Material glass = BuildKit.GetMaterial("Orb_Glass_" + name, "PAP/Globe");
            glass.SetColor("_Tint", tint);
            glass.SetFloat("_Fill", 0.04f);
            glass.SetFloat("_Glow", 0.6f);
            BuildKit.NoShadow(BuildKit.Part(globe, "Glass", BuildKit.SaveMesh("Orb_Globe", ball.ToMesh()), glass));
            return globe.gameObject;
        }

        public static void GreatAltar(LowPolyMesh m)
        {
            Color stone = Hex("A29A8C");
            for (int tier = 0; tier < 3; tier++)
                m.Turned(new Vector3(0f, tier * 0.34f, 0f), Vector3.up, Shade(stone, 0.9f + tier * 0.06f), 40, new Vector2(0f, -0.2f), new Vector2(2.9f - tier * 0.55f, -0.2f), new Vector2(2.9f - tier * 0.55f, 0.3f), new Vector2(2.8f - tier * 0.55f, 0.36f), new Vector2(0f, 0.36f));
            for (int i = 0; i < 5; i++)
            {
                Vector3 at = Quaternion.Euler(0f, i * 72f, 0f) * new Vector3(0f, 1.02f, 1.25f);
                m.Turned(at, Vector3.up, Hex("8E8980"), 18, new Vector2(0f, 0f), new Vector2(0.4f, 0f), new Vector2(0.3f, 0.2f), new Vector2(0.42f, 0.42f), new Vector2(0.44f, 0.5f), new Vector2(0.32f, 0.48f), new Vector2(0f, 0.4f));
            }
        }
    }
}
