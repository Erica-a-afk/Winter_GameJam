using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>항아리 무게를 못 버티는 얇은 얼음과, 땅 위와 지하를 잇는 계단.</summary>
    public static class ThinIce
    {
        private const float TileSize = 1.7f;
        private const float Thickness = 0.2f;
        // 얼음판의 윗면은 땅보다 이만큼 높다
        private const float Rise = 0.03f;
        // 얼음 한 칸을 나누는 줄 수. 줄마다 균열의 좌우로 한 조각씩이다
        private const int RowsPerTile = 2;

        /// <summary>
        /// a에서 b까지, 양쪽 눈턱 사이에 얼음을 count칸 깐다.
        /// 겉보기에는 큰 균열이 지나가는 얼음 한 장이고, 깨질 때는 한 칸씩 깨진다.
        /// </summary>
        public static void Walk(IslandSite site, Vector2 a, Vector2 b, int count)
        {
            Vector2 way = (b - a).normalized;
            float length = Vector2.Distance(a, b), lip = (length - count * TileSize) * 0.5f, level = site.BridgeBase(a, b);
            float yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
            Lip(site, a, way, lip, level);
            Lip(site, b, -way, lip, level);
            Row(site, a + way * lip, way, yaw, count, level);
        }

        // 땅에서 얼음까지 이어진, 눈 덮인 단단한 턱
        private static void Lip(IslandSite site, Vector2 at, Vector2 way, float length, float level)
        {
            const float root = 1.1f, tuck = 0.25f;
            var sheet = new IceSheet(site.Plan) { Width = 2.5f, Length = length + root + tuck, Seed = 5 + Mathf.RoundToInt(at.x * 3f + at.y), Ragged = 0.42f, Thickness = 0.9f, Cover = 0.3f, IsBuriedNear = true };
            Vector2 middle = at + way * ((length + tuck - root) * 0.5f);
            // 얼음의 끝을 덮으면서도 겹쳐 깜빡이지 않게 아주 조금 높다
            Transform lip = BuildKit.Child(site.Root, "LipBridge", new Vector3(middle.x, level + 0.015f, middle.y));
            lip.localRotation = Quaternion.LookRotation(new Vector3(way.x, 0f, way.y));
            BuildKit.Model(lip, "Snow", site.MeshName("IceLip"), sheet.Center(1, 0, 0), 0f, m => sheet.Build(m, 1, 0, 0));
            var box = lip.gameObject.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, -0.28f, -tuck * 0.5f);
            box.size = new Vector3(2.3f, 0.6f, length + root - 0.3f);
        }

        private static void Row(IslandSite site, Vector2 from, Vector2 way, float yaw, int count, float level)
        {
            var sheet = new IceSheet(site.Plan)
            {
                Width = TileSize, Length = count * TileSize, Crack = 0.13f, Rows = count * RowsPerTile, BranchEvery = 4,
                Seed = 11 + Mathf.RoundToInt(from.x * 3f + from.y), Cover = -0.3f
            };
            for (int i = 0; i < count; i++)
            {
                float middle = (i + 0.5f) * TileSize;
                Vector2 at = from + way * middle;
                Transform tile = BuildKit.Child(site.Root, "IceTile", new Vector3(at.x, level + Rise, at.y));
                tile.localRotation = Quaternion.Euler(0f, yaw, 0f);
                IceShards shards = Shards(site, tile, sheet, i * RowsPerTile, RowsPerTile, Vector3.forward * (sheet.Length * 0.5f - middle), new Vector2(TileSize, TileSize));
                BuildKit.SetFields(tile.gameObject.AddComponent<IceTile>(), ("shards", shards));
            }
        }

        /// <summary>통째로 꺼지는 넓은 바닥. 꺼진 뒤에는 name의 길로 떨어진다.</summary>
        public static void Floor(IslandSite site, Vector2 center, Vector2 size, string name)
        {
            const int rows = 6;
            float level = IslandPlans.Ground;
            Transform floor = BuildKit.Child(site.Root, "ThinFloor", new Vector3(center.x, level + Rise, center.y));
            // 앞뒤로는 눈밭 밑까지, 옆으로는 얼음 벽 밑까지 이어진다
            var sheet = new IceSheet(site.Plan)
            {
                Width = size.x + 0.5f, Length = size.y + 1.6f, Crack = 0.24f, Rows = rows, Columns = 2, BranchEvery = 4, Seed = 77, Ragged = 0.4f, IsBuriedNear = true, IsBuriedFar = true
            };
            IceShards shards = Shards(site, floor, sheet, 0, rows, Vector3.zero, size);
            BoxCollider hole = Way(site, name, new Vector3(center.x, 1.1f, center.y), new Vector3(size.x - 0.6f, 1f, size.y - 0.6f));
            BuildKit.SetFlag(hole.GetComponent<Passageway>(), "isDrop", true);
            hole.gameObject.SetActive(false);
            BuildKit.SetFields(floor.gameObject.AddComponent<ThinFloor>(), ("shards", shards), ("hole", hole.gameObject));
            Dark(site, center, size + Vector2.one * 1.2f);
        }

        // 구멍 밑은 끝이 보이지 않는다
        private static void Dark(IslandSite site, Vector2 center, Vector2 size) =>
            BuildKit.NoShadow(BuildKit.Model(site.Root, "HoleDark", site.MeshName("HoleDark"), new Vector3(center.x, 0.5f, center.y), 0f, m => m.Slab(Vector3.zero, new Vector3(size.x, 0.06f, size.y), 0f, Hex("070B10"), 1, 0.01f, 0f)));

        /// <summary>빙하에 뚫린 구멍. 뛰어들면 바로 밑의 지하로 떨어지고, 되올라올 수는 없다.</summary>
        public static void Shaft(IslandSite site, string name, Vector2 center, float radius)
        {
            BoxCollider hole = Way(site, name, new Vector3(center.x, 1.1f, center.y), new Vector3(radius * 2f, 1f, radius * 2f));
            BuildKit.SetFlag(hole.GetComponent<Passageway>(), "isDrop", true);
            Dark(site, center, Vector2.one * (radius * 2f + 0.8f));
        }

        /// <summary>
        /// 거북이 맨몸만 기어드는 낮은 굴. 처음에는 금 간 덩이로 막혀 있고, 항아리로 깨면 양쪽이 함께 뚫린다. isFirm이면 반대쪽에서만 깨진다.
        /// 입구는 남쪽을 보고, 건너편 섬의 같은 이름 굴과 이어진다.
        /// </summary>
        public static void Burrow(IslandSite site, string name, Vector2 at, Color stone, Color chunk, bool isFirm = false)
        {
            Hollow(site, at, stone);
            BoxCollider way = Way(site, name, new Vector3(at.x, IslandPlans.Ground + 0.6f, at.y - 1.2f), new Vector3(1.3f, 1.2f, 0.7f));
            BuildKit.SetFlag(way.GetComponent<Passageway>(), "isNarrow", true);
            way.gameObject.SetActive(false);
            Arrival(site, name, at + Vector2.down * 2.6f, Vector2.down);

            Transform mouth = BuildKit.Child(site.Root, "BurrowPlug_" + name, new Vector3(at.x, IslandPlans.Ground, at.y - 1f));
            // 굴에 꽉 낀 각진 덩이들. 틈으로 안쪽의 어둠이 보인다
            var pieces = new List<Object>();
            foreach ((float x, float y, float size) in new[] { (-0.52f, 0.24f, 0.44f), (0.1f, 0.2f, 0.4f), (0.6f, 0.26f, 0.42f), (-0.3f, 0.72f, 0.42f), (0.36f, 0.74f, 0.45f), (0.02f, 1.12f, 0.36f) })
            {
                int seed = 300 + pieces.Count;
                pieces.Add(BuildKit.Model(mouth, "Chunk", site.MeshName("BurrowChunk"), new Vector3(x, y, 0.1f + seed % 3 * 0.06f), 0f, m => m.Rock(Vector3.zero, new Vector3(size, size * 0.86f, size * 0.8f), Shade(chunk, 0.9f + seed % 4 * 0.07f), seed, 9, seed * 53f, 1)).transform);
            }

            Rubble rubble = site.FinishRubble(mouth, pieces, site.Block(mouth.gameObject, new Vector3(0f, 0.7f, 0f), new Vector3(1.9f, 1.5f, 0.7f), 0f, true));
            var plug = mouth.gameObject.AddComponent<BurrowPlug>();
            BuildKit.SetFields(plug, ("rubble", rubble), ("way", way.gameObject));
            BuildKit.SetFlag(plug, "isFirm", isFirm);
        }

        /// <summary>바위 더미 밑의 낮고 캄캄한 굴 입구. 남쪽을 본다.</summary>
        public static void Hollow(IslandSite site, Vector2 at, Color stone)
        {
            GameObject hollow = site.Place("CrawlHole", at.x, at.y, 0f, m =>
            {
                for (int i = 0; i < 7; i++)
                {
                    float a = i * Mathf.PI / 6f;
                    m.Rock(new Vector3(Mathf.Cos(a) * 1.15f, 0.3f + Mathf.Sin(a) * 0.95f, 0.1f), new Vector3(0.62f, 0.55f, 0.8f), Shade(stone, 0.95f + i % 3 * 0.1f), 160 + i, 12, i * 40f, 2);
                }

                m.Slab(new Vector3(0f, 0.45f, -0.05f), new Vector3(1.7f, 1.2f, 0.3f), 0f, Hex("070B10"), 3, 0.05f, 0f);
            });
            site.Block(hollow, Vector3.up * 0.8f, new Vector3(3f, 1.6f, 1.8f));
        }

        // 얼음 한 장에서 firstRow부터 rows줄을 떼어 parent의 조각으로 만든다. offset은 parent에서 본 한 장의 가운데
        private static IceShards Shards(IslandSite site, Transform parent, IceSheet sheet, int firstRow, int rows, Vector3 offset, Vector2 size)
        {
            Transform holder = BuildKit.Child(parent, "Shards", offset);
            var pieces = new List<Object>();
            string name = site.MeshName("IcePane");
            for (int row = firstRow; row < firstRow + rows; row++)
                for (int side = -1; side <= 1; side += 2)
                    for (int column = 0; column < sheet.Columns; column++)
                    {
                        (int r, int s, int c) = (row, side, column);
                        pieces.Add(BuildKit.Model(holder, "Shard", name + "_" + pieces.Count, sheet.Center(s, c, r), 0f, m => sheet.Build(m, s, c, r)).transform);
                    }

            var box = parent.gameObject.AddComponent<BoxCollider>();
            box.center = Vector3.down * Thickness * 0.5f;
            box.size = new Vector3(size.x, Thickness, size.y);
            var shards = parent.gameObject.AddComponent<IceShards>();
            bool isWide = size.x > 4f;
            ParticleSystem dust = BuildKit.CreateBurst(parent, "Splinters", new Color(0.86f, 0.94f, 1f, 0.15f), isWide ? 160 : 44, isWide ? 3f : 1.6f);
            BuildKit.SetFields(shards, ("floor", box), ("dust", dust));
            BuildKit.SetArray(shards, "pieces", pieces);
            return shards;
        }

        // ---------------------------------------------------------------- 지하로 오가는 길

        /// <summary>들어서면 건너편 땅의 같은 이름 자리로 옮겨 가는 곳. 어디로 가는지는 씬을 만들 때 잇는다.</summary>
        private static BoxCollider Way(IslandSite site, string name, Vector3 center, Vector3 size)
        {
            BoxCollider box = site.Trigger(site.Root, "Way_" + name, center, size);
            box.gameObject.AddComponent<Passageway>();
            return box;
        }

        /// <summary>건너편에서 온 거북이가 나타나는 자리.</summary>
        public static void Arrival(IslandSite site, string name, Vector2 at, Vector2 look) =>
            BuildKit.Child(site.Root, "Arrive_" + name, site.Plan.OnGround(at, 0.08f)).localRotation = Quaternion.LookRotation(new Vector3(look.x, 0f, look.y));

        /// <summary>방에서 far 쪽으로 난 계단의 끝에 돌문을 세우고, 그 앞에 서면 건너편으로 간다. isUp이면 바깥 빛이, 아니면 어둠이 보인다.</summary>
        public static void Stairs(IslandSite site, string name, Vector2 near, Vector2 far, float halfWidth, bool isUp, Color stone)
        {
            Vector2 way = (far - near).normalized;
            float yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, floor = site.Plan.Height(far - way * 0.3f);
            BuildKit.Model(site.Root, "StairDoor", site.MeshName("StairDoor"), new Vector3(far.x, floor, far.y), yaw, m =>
            {
                for (int s = -1; s <= 1; s += 2)
                    for (int k = 0; k < 3; k++) m.Slab(new Vector3(s * (halfWidth + 0.2f), 0.3f + k * 0.72f, 0f), new Vector3(0.62f, 0.7f, 0.7f), 0f, Shade(stone, 0.85f + k % 2 * 0.12f), k + s, 0.07f, 0.04f);
                m.Slab(new Vector3(0f, 2.36f, 0f), new Vector3(halfWidth * 2f + 1.4f, 0.44f, 0.84f), 0f, Shade(stone, 1.05f), 9, 0.08f, 0.04f);
                m.Slab(new Vector3(0f, 1.05f, 0.3f), new Vector3(halfWidth * 2f + 0.3f, 2.2f, 0.08f), 0f, isUp ? Glow(Hex("C9D6DC"), 0.35f) : Hex("08090C"), 10, 0.01f, 0f);
            });
            Vector2 at = far - way * 0.75f;
            BoxCollider box = Way(site, name, new Vector3(at.x, floor + 0.8f, at.y), new Vector3(halfWidth * 2f, 2f, 1.1f));
            box.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Arrival(site, name, near - way * 1.5f, -way);
        }
    }
}
