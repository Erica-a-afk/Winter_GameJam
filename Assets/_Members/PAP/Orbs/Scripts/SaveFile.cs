using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>저장되는 진행. 판을 풀어 열린 문은 적지 않고 푼 판에서 다시 이끌어 낸다.</summary>
    [Serializable]
    public class SaveData
    {
        public int version;
        [Tooltip("거북이가 있는 섬. 바다에 떠 있으면 -1")]
        public int isle;
        public Vector3 place;
        public Quaternion facing;
        public List<PuzzleNote> puzzles = new List<PuzzleNote>();
        public List<OrbNote> orbs = new List<OrbNote>();
        [Tooltip("안쪽에서 연 지름길 문의 차례")]
        public List<int> latches = new List<int>();
    }

    [Serializable]
    public class PuzzleNote
    {
        public string id;
        public bool isSolved;
        [Tooltip("돌, 수레, 물길 칸이 놓인 모습. 판마다 뜻이 다르다")]
        public int[] pieces;
    }

    public enum OrbPlace { Caged, Ground, Held, Seat, Heart }

    [Serializable]
    public class OrbNote
    {
        public OrbPlace place;
        [Tooltip("꽂혀 있으면 섬의 차례, 업혀 있으면 밑에서부터의 차례")]
        public int index;
        public Vector3 ground;
    }

    /// <summary>진행을 담은 파일 하나를 읽고 쓰고 지운다.</summary>
    public static class SaveFile
    {
        // 판의 모양이나 차례가 바뀌어 옛 저장을 못 쓰게 되면 올린다
        private const int Version = 1;

        private static string FilePath => Path.Combine(Application.persistentDataPath, "wortle_save.json");

        /// <summary>저장이 없거나 깨졌거나 옛것이면 null</summary>
        public static SaveData Read()
        {
            try
            {
                if (!File.Exists(FilePath)) return null;
                var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
                return data != null && data.version == Version ? data : null;
            }
            catch (Exception error)
            {
                Debug.LogWarning("저장을 읽지 못해 처음부터 시작한다: " + error.Message);
                return null;
            }
        }

        public static void Write(SaveData data)
        {
            data.version = Version;
            try
            {
                // 쓰다가 꺼져도 앞의 저장이 깨지지 않게 다 쓴 다음에 바꿔치기한다
                string draft = FilePath + ".tmp";
                File.WriteAllText(draft, JsonUtility.ToJson(data));
                if (File.Exists(FilePath)) File.Replace(draft, FilePath, null);
                else File.Move(draft, FilePath);
            }
            catch (Exception error)
            {
                Debug.LogWarning("저장하지 못했다: " + error.Message);
            }
        }

        public static void Delete()
        {
            if (File.Exists(FilePath)) File.Delete(FilePath);
        }
    }
}
