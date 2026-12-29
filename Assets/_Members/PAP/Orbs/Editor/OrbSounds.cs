using System.Linq;
using PAP.EditorTools;
using UnityEditor;
using UnityEngine;

namespace PAP.Orbs.EditorTools
{
    /// <summary>구슬 세계의 소리. 섬마다 깔리는 자연 소리와, 모닥불·물·용암 곁에서 들리는 소리를 놓는다.</summary>
    public static class OrbSounds
    {
        // 이름이 이것인 물건 곁에서 나는 소리. 물과 용암의 길은 길이를 따라 여러 곳에 둔다
        private static readonly (string Name, string Clip, float Volume, float Reach, int Count)[] Near =
        {
            ("Campfire", "Loop_Fire", 0.9f, 11f, 1), ("Forge", "Loop_Fire", 1f, 14f, 1),
            ("Brook", "Loop_Stream", 0.5f, 15f, 3), ("LavaRiver", "Loop_Lava", 0.8f, 16f, 2), ("CraterLava", "Loop_Lava", 1f, 24f, 1),
            ("PitLava", "Loop_Lava", 0.5f, 10f, 1), ("SlabLava", "Loop_Lava", 0.6f, 12f, 1)
        };

        public static void Build(Island[] isles, MergeSite[] sites, OrbGame game, Transform turtle, Camera view)
        {
            Transform root = new GameObject("Sound").transform;
            SoundBuilder.Player(root, view);
            Transform ears = BuildKit.Child(root, "Ears", Vector3.zero);
            Object.DestroyImmediate(view.GetComponent<AudioListener>());
            ears.gameObject.AddComponent<AudioListener>();

            var scape = root.gameObject.AddComponent<Soundscape>();
            BuildKit.SetFields(scape, ("bank", SoundBuilder.Bank), ("ears", ears), ("turtle", turtle), ("view", view), ("sea", SoundBuilder.Loop(root, "Bed_Sea", SoundBuilder.Clip("Bed_Sea"))));
            BuildKit.SetArray(scape, "beds", System.Enum.GetNames(typeof(OrbTheme)).Select(name => (Object)SoundBuilder.Loop(root, "Bed_" + name, SoundBuilder.Clip("Bed_" + name))).ToList());
            BuildKit.SetArray(scape, "music", new Object[] { SoundBuilder.Track(root, 0), SoundBuilder.Track(root, 1) });
            BuildKit.SetArray(scape, "isles", isles);
            BuildKit.SetArray(scape, "sites", sites);
            BuildKit.SetFields(game, ("soundscape", scape));
            BuildKit.SetFields(Object.FindFirstObjectByType<Ending>(), ("soundscape", scape));

            for (int i = 0; i < isles.Length; i++)
            {
                foreach (MeshCollider ground in isles[i].GetComponentsInChildren<MeshCollider>(true).Where(part => part.name is "Terrain" or "OrbBridge"))
                {
                    var step = ground.gameObject.AddComponent<IsleGround>();
                    BuildKit.SetFields(step, ("site", sites[i]));
                    BuildKit.SetChoice(step, "theme", i);
                }

                foreach (MeshFilter thing in isles[i].GetComponentsInChildren<MeshFilter>(true))
                    foreach ((string name, string clip, float volume, float reach, int count) in Near)
                        if (thing.name == name || (thing.transform.parent.name == name && thing.transform.GetSiblingIndex() == 0)) Place(thing, clip, volume, reach, count);
            }
        }

        // 넓은 물은 한가운데가 물 밖일 수 있어서 메시의 점 위에 놓는다
        private static void Place(MeshFilter thing, string clip, float volume, float reach, int count)
        {
            Vector3[] points = thing.sharedMesh.vertices;
            for (int i = 0; i < count; i++)
            {
                Vector3 at = count == 1 ? thing.GetComponent<Renderer>().bounds.center : thing.transform.TransformPoint(points[points.Length * (i * 2 + 1) / (count * 2)]);
                SoundBuilder.Near(thing.transform, at, clip, volume, reach);
            }
        }
    }
}
