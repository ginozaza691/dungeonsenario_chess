using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;

/// <summary>
/// Editor script สำหรับสร้าง Tornado Effect Prefab อัตโนมัติ
/// จะโหลด sprites จาก Assets/sprite/skill/tornado/ และสร้าง prefab พร้อม TornadoSkillEffect component
/// </summary>
public class TornadoPrefabSetup : EditorWindow
{
    private const string TORNADO_SPRITES_PATH = "Assets/sprite/skill/tornado";
    private const string PREFAB_OUTPUT_PATH = "Assets/prefab/skill/tornado";
    private const string PREFAB_NAME = "TornadoEffect.prefab";

    [MenuItem("Tools/Tornado/Create Tornado Effect Prefab")]
    public static void CreateTornadoPrefab()
    {
        // 1. โหลด sprites ทั้งหมดจาก tornado folder
        string[] spritePaths = Directory.GetFiles(TORNADO_SPRITES_PATH, "*.png")
            .OrderBy(p => ExtractFrameNumber(p))
            .ToArray();

        if (spritePaths.Length == 0)
        {
            EditorUtility.DisplayDialog("Error", 
                $"ไม่พบ sprites ใน {TORNADO_SPRITES_PATH}\nกรุณา unzip tornado.zip ก่อน", "OK");
            return;
        }

        Sprite[] sprites = new Sprite[spritePaths.Length];
        for (int i = 0; i < spritePaths.Length; i++)
        {
            // แปลง path ให้เป็น relative path สำหรับ AssetDatabase
            string relativePath = spritePaths[i].Replace("\\", "/");
            
            // ตั้งค่า import settings ก่อน load
            TextureImporter importer = AssetImporter.GetAtPath(relativePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 32; // ปรับตามขนาด pixel art
                importer.filterMode = FilterMode.Point; // สำหรับ pixel art
                importer.SaveAndReimport();
            }

            sprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(relativePath);
            if (sprites[i] == null)
            {
                Debug.LogWarning($"ไม่สามารถโหลด sprite: {relativePath}");
            }
        }

        // 2. สร้าง prefab folder ถ้ายังไม่มี
        if (!Directory.Exists(PREFAB_OUTPUT_PATH))
        {
            Directory.CreateDirectory(PREFAB_OUTPUT_PATH);
            AssetDatabase.Refresh();
        }

        // 3. สร้าง GameObject พร้อม components
        GameObject tornadoObj = new GameObject("TornadoEffect");
        
        SpriteRenderer sr = tornadoObj.AddComponent<SpriteRenderer>();
        sr.sprite = sprites.Length > 0 ? sprites[0] : null;
        sr.sortingOrder = 100; // ให้แสดงทับตัวละคร

        TornadoSkillEffect effect = tornadoObj.AddComponent<TornadoSkillEffect>();
        effect.tornadoFrames = sprites.Where(s => s != null).ToArray();
        effect.frameRate = 15f; // 15 fps สำหรับ animation

        // 4. บันทึกเป็น prefab
        string prefabPath = Path.Combine(PREFAB_OUTPUT_PATH, PREFAB_NAME).Replace("\\", "/");
        
        // ลบ prefab เดิมถ้ามี
        if (File.Exists(prefabPath))
        {
            AssetDatabase.DeleteAsset(prefabPath);
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(tornadoObj, prefabPath);
        
        // 5. ลบ GameObject ชั่วคราว
        DestroyImmediate(tornadoObj);

        // 6. แสดงผลลัพธ์
        EditorUtility.DisplayDialog("สำเร็จ!", 
            $"สร้าง Tornado Prefab เรียบร้อยแล้ว!\n\nPath: {prefabPath}\nFrames: {sprites.Length}\n\nต่อไป:\n1. ลาก prefab ไปใส่ effectPrefab ของ SwordSkill2_Tornado.asset", 
            "OK");

        // เลือก prefab ที่สร้าง
        Selection.activeObject = prefab;
        EditorGUIUtility.PingObject(prefab);
    }

    [MenuItem("Tools/Tornado/Setup SwordSkill2_Tornado Asset")]
    public static void SetupSwordSkill2()
    {
        // หา Tornado prefab
        string prefabPath = Path.Combine(PREFAB_OUTPUT_PATH, PREFAB_NAME).Replace("\\", "/");
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

        if (prefab == null)
        {
            EditorUtility.DisplayDialog("Error", 
                "ไม่พบ Tornado Prefab!\nกรุณารัน 'Create Tornado Effect Prefab' ก่อน", "OK");
            return;
        }

        // หา SwordSkill2_Tornado.asset
        string[] guids = AssetDatabase.FindAssets("SwordSkill2_Tornado t:SkillDatabaseSO");
        if (guids.Length == 0)
        {
            EditorUtility.DisplayDialog("Error", 
                "ไม่พบ SwordSkill2_Tornado.asset!", "OK");
            return;
        }

        string skillPath = AssetDatabase.GUIDToAssetPath(guids[0]);
        SkillDatabaseSO skill = AssetDatabase.LoadAssetAtPath<SkillDatabaseSO>(skillPath);

        if (skill == null)
        {
            EditorUtility.DisplayDialog("Error", 
                "ไม่สามารถโหลด SwordSkill2_Tornado.asset!", "OK");
            return;
        }

        // ตั้งค่า effectPrefab
        skill.effectPrefab = prefab;
        skill.effectAnchor = SkillEffectAnchor.Caster;
        skill.effectLifetime = 0f; // TornadoSkillEffect จัดการเอง
        skill.effectScale = 1f;

        EditorUtility.SetDirty(skill);
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog("สำเร็จ!", 
            $"ตั้งค่า SwordSkill2_Tornado.asset เรียบร้อยแล้ว!\n\neffectPrefab: {prefab.name}", 
            "OK");

        Selection.activeObject = skill;
    }

    /// <summary>
    /// แยกหมายเลข frame จากชื่อไฟล์ (เช่น pixil-frame-10.png → 10)
    /// </summary>
    private static int ExtractFrameNumber(string path)
    {
        string fileName = Path.GetFileNameWithoutExtension(path);
        string[] parts = fileName.Split('-');
        if (parts.Length > 0)
        {
            if (int.TryParse(parts[parts.Length - 1], out int num))
                return num;
        }
        return 0;
    }
}
