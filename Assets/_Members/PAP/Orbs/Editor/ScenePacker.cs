using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using PAP.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 씬 파일을 줄인다. 파티클 하나가 씬에서 100KB를 넘게 먹는데 먼지와 물보라는 거의 다 같은 모양이라,
    /// 같은 것끼리 프리팹 하나로 묶고 씬에는 자리만 남긴다.
    /// </summary>
    public static class ScenePacker
    {
        private const string Folder = "Prefabs/Effects";

        public static void Pack(Scene scene)
        {
            BuildKit.EnsureFolder(Folder);
            var used = new HashSet<string>();
            var settings = new ConvertToPrefabInstanceSettings { objectMatchMode = ObjectMatchMode.ByHierarchy, componentsNotMatchedBecomesOverride = true, gameObjectsNotMatchedBecomesOverride = true, recordPropertyOverridesOfMatches = true, changeRootNameToAssetName = false };
            foreach (IGrouping<string, ParticleSystem> kind in scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<ParticleSystem>(true)).Where(IsPlain).ToList().GroupBy(Shape))
            {
                string path = $"{BuildKit.Root}/{Folder}/{kind.First().name}_{Hash128.Compute(kind.Key).ToString().Substring(0, 8)}.prefab";
                used.Add(path);
                GameObject copy = Object.Instantiate(kind.First().gameObject);
                copy.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                copy.transform.localScale = Vector3.one;
                copy.SetActive(true);
                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(copy, path);
                Object.DestroyImmediate(copy);
                foreach (ParticleSystem particles in kind) PrefabUtility.ConvertToPrefabInstance(particles.gameObject, prefab, settings, InteractionMode.AutomatedAction);
            }

            // 모양이 바뀌어 더는 안 쓰는 프리팹
            foreach (string old in AssetDatabase.FindAssets("t:Prefab", new[] { $"{BuildKit.Root}/{Folder}" }).Select(AssetDatabase.GUIDToAssetPath).Where(path => !used.Contains(path))) AssetDatabase.DeleteAsset(old);
        }

        private static bool IsPlain(ParticleSystem particles) =>
            particles.transform.childCount == 0 && particles.GetComponents<Component>().Length == 3 && !PrefabUtility.IsPartOfPrefabInstance(particles);

        // 자리와 씨앗값을 뺀 나머지가 같으면 같은 것으로 친다
        private static string Shape(ParticleSystem particles) => particles.name + particles.gameObject.layer
            + Regex.Replace(EditorJsonUtility.ToJson(particles) + EditorJsonUtility.ToJson(particles.GetComponent<ParticleSystemRenderer>()), "\"(m_GameObject|randomSeed)\":(\\{[^}]*\\}|-?\\d+)", "");
    }
}
