using UnityEditor;
using UnityEngine;

/// <summary>
/// Temp Editor Script — รัน Menu > Tools > Add PlayerStatus + AttackManager
/// ลบไฟล์นี้ทิ้งได้หลังใช้งาน
/// </summary>
public static class AddComponentsToPlayerPrefabs
{
    [MenuItem("Tools/Add PlayerStatus + AttackManager to Player Prefabs")]
    public static void Run()
    {
        string[] prefabPaths = new[]
        {
            "Assets/prefab/player/pawn.prefab",
            "Assets/prefab/player/Bishop.prefab",
            "Assets/prefab/player/Knight.prefab",
            "Assets/prefab/player/King.prefab",
        };

        int success = 0;
        foreach (var path in prefabPaths)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogWarning($"[AddComponents] ไม่พบ prefab: {path}");
                continue;
            }

            using (var scope = new PrefabUtility.EditPrefabContentsScope(path))
            {
                GameObject root = scope.prefabContentsRoot;

                // PlayerStatus
                if (root.GetComponent<PlayerStatus>() == null)
                {
                    root.AddComponent<PlayerStatus>();
                    Debug.Log($"[AddComponents] เพิ่ม PlayerStatus → {path}");
                }
                else
                {
                    Debug.Log($"[AddComponents] PlayerStatus มีอยู่แล้ว → {path}");
                }

                // AttackManager
                if (root.GetComponent<AttackManager>() == null)
                {
                    root.AddComponent<AttackManager>();
                    Debug.Log($"[AddComponents] เพิ่ม AttackManager → {path}");
                }
                else
                {
                    Debug.Log($"[AddComponents] AttackManager มีอยู่แล้ว → {path}");
                }

                success++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[AddComponents] ✓ เสร็จสิ้น {success}/{prefabPaths.Length} prefabs — ลบไฟล์นี้ได้เลย");
    }
}
