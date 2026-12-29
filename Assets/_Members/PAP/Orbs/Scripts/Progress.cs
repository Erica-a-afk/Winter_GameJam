using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>
    /// 지금의 진행을 적고, 적어 둔 진행으로 되돌린다. 거북이와 구슬의 자리, 판에 놓인 돌과 수레, 푼 판을 담는다.
    /// 판을 풀어 열린 문과 돌고리의 조각은 푼 판에서 다시 이끌어 낸다.
    /// </summary>
    public class Progress : MonoBehaviour
    {
        [SerializeField] private Turtle turtle;
        [Tooltip("섬 차례대로")]
        [SerializeField] private Island[] isles;
        [SerializeField] private MergeSite[] sites;
        [SerializeField] private HeartResult[] hearts;
        [SerializeField] private WorldOrb[] orbs;
        [SerializeField] private MergePuzzle[] puzzles;
        [SerializeField] private GateLatch[] latches;
        [Tooltip("판마다 하나뿐인 이름. 섬과 이음매와 구슬로 짓는다")]
        [SerializeField, HideInInspector] private string[] ids;

        private readonly Dictionary<string, PuzzleNote> notes = new Dictionary<string, PuzzleNote>();

        /// <summary>합쳐지던 섬이 모두 제 모습을 갖췄는지</summary>
        public bool IsSettled => sites.All(site => !site.IsBusy);

        /// <summary>isle은 거북이가 있는 섬. 바다에 있으면 null.</summary>
        public void Save(Island isle)
        {
            for (int i = 0; i < puzzles.Length; i++)
            {
                // 돌이 미끄러지는 중이면 앞서 적은 것을 그대로 둔다
                if (!puzzles[i].IsStill) continue;
                if (puzzles[i].IsSolved || puzzles[i].IsMerged) notes[ids[i]] = new PuzzleNote { id = ids[i], isSolved = puzzles[i].IsSolved, pieces = puzzles[i].Note() };
                else notes.Remove(ids[i]);
            }

            SaveFile.Write(new SaveData
            {
                isle = Array.IndexOf(isles, isle), place = turtle.DryPosition, facing = turtle.DryRotation, puzzles = notes.Values.ToList(),
                orbs = orbs.Select(orb => orb.Note(sites, hearts, turtle)).ToList(), latches = Enumerable.Range(0, latches.Length).Where(i => latches[i].IsOpen).ToList()
            });
        }

        /// <summary>섬과 판과 구슬을 되돌린다. 다른 부품이 시작하기 전에 불러야 한다.</summary>
        public void Restore(SaveData data)
        {
            foreach (PuzzleNote note in data.puzzles)
            {
                int index = Array.IndexOf(ids, note.id);
                if (index < 0) continue;
                notes[note.id] = note;
                puzzles[index].Restore(note.isSolved, note.pieces);
            }

            foreach (int latch in data.latches.Where(i => i < latches.Length)) latches[latch].OpenNow();
            for (int i = 0; i < orbs.Length && i < data.orbs.Count; i++) orbs[i].Restore(data.orbs[i], sites, hearts);
        }

        /// <summary>거북이를 있던 자리에 세우고 업고 있던 구슬을 다시 업힌다. 어느 섬인지 돌려준다.</summary>
        public Island PlaceTurtle(SaveData data)
        {
            Island isle = isles[data.isle];
            turtle.WakeAt(isle, data.place, data.facing);
            foreach ((WorldOrb orb, OrbNote _) in orbs.Zip(data.orbs, (orb, note) => (orb, note)).Where(pair => pair.note.place == OrbPlace.Held).OrderBy(pair => pair.note.index))
            {
                // 갇혀 있던 먼 섬에서 날아오지 않게 곁에 두고 업힌다
                orb.transform.position = turtle.transform.position + Vector3.up;
                turtle.Take(orb);
            }

            return isle;
        }
    }
}
