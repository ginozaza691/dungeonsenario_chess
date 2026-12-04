using UnityEngine;
using UnityEditor;
using System.IO;

public class AddSkillHolderEditor
{
    [MenuItem("Tools/Process Skill Holder")]
    public static void Execute()
    {
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new string[] { "Assets/prefab" });
        Debug.Log($"Found {prefabGuids.Length} prefabs to process.");
        
        int addedCount = 0;
        int removedCount = 0;
        int skippedCount = 0;

        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            
            // Check if path is under Assets/prefab/player/
            bool isPlayerPrefab = path.Replace('\\', '/').Contains("Assets/prefab/player/");
            
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null)
            {
                if (isPlayerPrefab)
                {
                    // Should have SkillHolder
                    if (prefab.GetComponent<SkillHolder>() == null)
                    {
                        GameObject prefabRoot = PrefabUtility.LoadPrefabContents(path);
                        if (prefabRoot.GetComponent<SkillHolder>() == null)
                        {
                            prefabRoot.AddComponent<SkillHolder>();
                            PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
                            addedCount++;
                            Debug.Log($"Added SkillHolder to player prefab: {path}");
                        }
                        else
                        {
                            skippedCount++;
                        }
                        PrefabUtility.UnloadPrefabContents(prefabRoot);
                    }
                    else
                    {
                        skippedCount++;
                    }
                }
                else
                {
                    // Should NOT have SkillHolder
                    if (prefab.GetComponent<SkillHolder>() != null)
                    {
                        GameObject prefabRoot = PrefabUtility.LoadPrefabContents(path);
                        SkillHolder comp = prefabRoot.GetComponent<SkillHolder>();
                        if (comp != null)
                        {
                            Object.DestroyImmediate(comp, true);
                            PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
                            removedCount++;
                            Debug.Log($"Removed SkillHolder from non-player prefab: {path}");
                        }
                        else
                        {
                            skippedCount++;
                        }
                        PrefabUtility.UnloadPrefabContents(prefabRoot);
                    }
                    else
                    {
                        skippedCount++;
                    }
                }
            }
        }
        Debug.Log($"Finished. Added to {addedCount} player prefabs. Removed from {removedCount} non-player prefabs. Skipped {skippedCount}.");
    }
}
