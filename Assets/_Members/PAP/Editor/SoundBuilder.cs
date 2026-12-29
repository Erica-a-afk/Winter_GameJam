using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using Object = UnityEngine.Object;

namespace PAP.EditorTools
{
    /// <summary>
    /// 소리 믹서와 음원 목록을 만들고 스피커를 놓는다. 믹서는 없을 때만 새로 만들어, 손으로 맞춘 크기가 남는다.
    /// 음원 목록의 효과음은 Audio 폴더에서 매번 새로 채우고, 배경음악 자리에 넣어 둔 것은 건드리지 않는다.
    /// </summary>
    public static class SoundBuilder
    {
        public const string Folder = BuildKit.Root + "/Audio";
        private const string MixerPath = Folder + "/PAP_Mixer.mixer", BankPath = Folder + "/SoundBank.asset";
        private const string Music = "BGM", Nature = "Ambience", Effects = "SFX";
        // 폴더 이름이 곧 효과음 그룹 이름이다
        private static readonly string[] EffectGroups = { "Turtle", "Orb", "Island", "Puzzle", "Gate", "UI" };
        private const int Speakers = 20;

        public static AudioMixer Mixer { get; private set; }
        public static SoundBank Bank { get; private set; }

        /// <summary>믹서와 음원 목록을 갖춘다. 씬을 짓기 전에 한 번 부른다.</summary>
        public static void Prepare()
        {
            Mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
            if (Mixer == null) Mixer = CreateMixer();
            Bank = AssetDatabase.LoadAssetAtPath<SoundBank>(BankPath);
            if (Bank == null)
            {
                Bank = ScriptableObject.CreateInstance<SoundBank>();
                AssetDatabase.CreateAsset(Bank, BankPath);
            }

            FillBank();
        }

        public static AudioClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>($"{Folder}/{Nature}/{name}.ogg");

        public static AudioMixerGroup Group(string name) => Mixer.FindMatchingGroups("").First(group => group.name == name);

        /// <summary>자연 소리로 이어지는 스피커.</summary>
        public static AudioSource Loop(Transform parent, string name, AudioClip clip, string group = Nature)
        {
            AudioSource source = Speaker(parent, name, group);
            source.clip = clip;
            source.loop = true;
            source.volume = 0f;
            source.priority = 32;
            return source;
        }

        /// <summary>모닥불이나 폭포처럼 가까이 가면 들리는 소리.</summary>
        public static void Near(Transform thing, Vector3 at, string clip, float volume, float reach)
        {
            AudioSource source = Loop(thing, "NearSound", Clip(clip));
            source.transform.position = at;
            source.playOnAwake = true;
            source.volume = volume;
            source.spatialBlend = 1f;
            source.dopplerLevel = 0f;
            source.spread = 80f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 2.5f;
            source.maxDistance = reach;
            source.priority = 160;
        }

        public static SoundPlayer Player(Transform root, Camera view)
        {
            var player = root.gameObject.AddComponent<SoundPlayer>();
            BuildKit.SetFields(player, ("bank", Bank), ("view", view), ("roll", Loop(root, "CartRoll", Clip("Loop_Cart"), "Puzzle")));
            BuildKit.SetArray(player, "sources", Enumerable.Range(0, Speakers).Select(i => (Object)Speaker(root, "Speaker_" + i, Effects)).ToList());
            return player;
        }

        public static AudioSource Track(Transform root, int index) => Loop(root, "Music_" + index, null, Music);

        private static AudioSource Speaker(Transform parent, string name, string group)
        {
            var source = BuildKit.Child(parent, name, Vector3.zero).gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.outputAudioMixerGroup = Group(group);
            return source;
        }

        private static void FillBank()
        {
            var clips = AssetDatabase.FindAssets("t:AudioClip", new[] { Folder }).Select(AssetDatabase.GUIDToAssetPath).Where(path => !path.Contains($"/{Music}/"))
                .OrderBy(path => path, StringComparer.Ordinal).ToLookup(path => Regex.Replace(System.IO.Path.GetFileNameWithoutExtension(path), @"_\d+$", ""));
            var serialized = new SerializedObject(Bank);
            SerializedProperty entries = serialized.FindProperty("entries");
            string[] names = Enum.GetNames(typeof(Sound));
            entries.arraySize = names.Length;
            for (int i = 0; i < names.Length; i++)
            {
                string[] paths = clips[names[i]].ToArray();
                if (paths.Length == 0) throw new InvalidOperationException("음원이 없다: " + names[i]);
                SerializedProperty entry = entries.GetArrayElementAtIndex(i), list = entry.FindPropertyRelative("clips");
                entry.FindPropertyRelative("name").stringValue = names[i];
                entry.FindPropertyRelative("group").objectReferenceValue = Group(paths[0].Split('/')[^2]);
                list.arraySize = paths.Length;
                for (int k = 0; k < paths.Length; k++) list.GetArrayElementAtIndex(k).objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(paths[k]);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(Bank);
        }

        // 믹서를 만드는 길은 유니티 편집기 안쪽에만 있어서 리플렉션으로 부른다
        private static AudioMixer CreateMixer()
        {
            const BindingFlags any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            Assembly editor = typeof(Editor).Assembly;
            Type type = editor.GetType("UnityEditor.Audio.AudioMixerController"), pathType = editor.GetType("UnityEditor.Audio.AudioGroupParameterPath");
            object mixer = type.GetMethod("CreateMixerControllerAtPath", any).Invoke(null, new object[] { MixerPath });
            object master = type.GetProperty("masterGroup", any).GetValue(mixer);

            object Add(string name, object parent)
            {
                object group = type.GetMethod("CreateNewGroup", any).Invoke(mixer, new object[] { name, false });
                type.GetMethod("AddChildToParent", any).Invoke(mixer, new[] { group, parent });
                return group;
            }

            object music = Add(Music, master), nature = Add(Nature, master), effects = Add(Effects, master);
            foreach (string name in EffectGroups) Add(name, effects);

            // 설정창의 소리 줄이 이 이름으로 크기를 바꾼다
            var names = new Dictionary<object, string>();
            foreach ((object group, string name) in new[] { (master, "MasterVolume"), (music, "MusicVolume"), (nature, "NatureVolume"), (effects, "EffectVolume") })
            {
                object id = group.GetType().GetMethod("GetGUIDForVolume", any).Invoke(group, null);
                type.GetMethod("AddExposedParameter", any).Invoke(mixer, new[] { Activator.CreateInstance(pathType, any, null, new[] { group, id }, null) });
                names[id] = name;
            }

            PropertyInfo exposed = type.GetProperty("exposedParameters", any);
            var list = (Array)exposed.GetValue(mixer);
            for (int i = 0; i < list.Length; i++)
            {
                object parameter = list.GetValue(i);
                FieldInfo guid = parameter.GetType().GetField("guid", any), label = parameter.GetType().GetField("name", any);
                label.SetValue(parameter, names[guid.GetValue(parameter)]);
                list.SetValue(parameter, i);
            }

            exposed.SetValue(mixer, list);
            EditorUtility.SetDirty((Object)mixer);
            AssetDatabase.SaveAssets();
            return (AudioMixer)mixer;
        }
    }
}
