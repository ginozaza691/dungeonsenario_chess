using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// 📦 1. สร้าง "กล่อง" สำหรับเก็บข้อมูลที่เราต้องการเซฟ
[System.Serializable]
public class SaveData
{
    public bool firstStart;
    public bool goToTurea;
    public int healthPotion;
    public int money;
    public bool Bishop;
    public bool knight;
    public bool hotEvent;
    // ตัวแปรใหม่ที่เพิ่มเข้ามา
    public bool shopUnlock;
    public bool BishopEvent1;
    public bool BishopEvent2;
    public bool KnightEvent1;
    public bool level1;
    public bool level2;
    public bool level3;
    public bool level4;
}

public class GameSaveManager : MonoBehaviour
{
    [Header("สถานะผู้เล่นปัจจุบัน (Current Stats)")]
    public int currentHealthPotion;
    public int money;
    public bool isBishopUnlocked;
    public bool isKnightUnlocked;
    public bool hotEvent;

    [Header("สถานะระบบและอีเวนต์ (Systems & Events)")]
    public bool isShopUnlocked;
    public bool isBishopEvent1Done;
    public bool isBishopEvent2Done;
    public bool isKnightEvent1Done;

    [Header("สถานะด่าน (Level Unlocks)")]
    public bool isLevel1Unlocked = true; // ด่าน 1 ให้เป็น true ไว้เสมอเพื่อให้ผู้เล่นเริ่มเล่นได้
    public bool isLevel2Unlocked;
    public bool isLevel3Unlocked;
    public bool isLevel4Unlocked;
    public bool firstStart;
    public bool goToTurea;
    public static GameSaveManager instance;
    
    private string saveFilePath;

    private void Awake()
    {
        // กำหนดที่อยู่ของไฟล์เซฟ (จะถูกบันทึกในเครื่องของผู้เล่นอย่างปลอดภัย)
        saveFilePath = Application.persistentDataPath + "/MyGameSave.json";
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject); 
        }
    }

    // ==========================================
    // 💾 ฟังก์ชันสำหรับ เซฟข้อมูล (Save)
    // ==========================================
    private void Start() {
        LoadGame();
    }
    public void SaveGame()
    {
        // 1. เอาข้อมูลปัจจุบันในเกม ยัดใส่กล่อง SaveData
        SaveData dataToSave = new SaveData();
        dataToSave.healthPotion = currentHealthPotion;
        dataToSave.money = money;
        dataToSave.Bishop = isBishopUnlocked;
        dataToSave.knight = isKnightUnlocked;
        dataToSave.firstStart = firstStart;
        dataToSave.goToTurea = goToTurea;
        dataToSave.hotEvent = hotEvent;

        // 🌟 เซฟตัวแปรใหม่ลงกล่อง
        dataToSave.shopUnlock = isShopUnlocked;
        dataToSave.BishopEvent1 = isBishopEvent1Done;
        dataToSave.BishopEvent2 = isBishopEvent2Done;
        dataToSave.KnightEvent1 = isKnightEvent1Done;
        dataToSave.level1 = isLevel1Unlocked;
        dataToSave.level2 = isLevel2Unlocked;
        dataToSave.level3 = isLevel3Unlocked;
        dataToSave.level4 = isLevel4Unlocked;

        // 2. แปลงกล่องข้อมูลเป็นตัวหนังสือ JSON
        string json = JsonUtility.ToJson(dataToSave);

        // 3. นำ JSON ไปเข้ารหัสป้องกันคนแอบแก้ไฟล์
        string encryptedData = EncryptionHelper.Encrypt(json);

        // 4. เขียนไฟล์ลงในเครื่อง
        File.WriteAllText(saveFilePath, encryptedData);
        
        Debug.Log("✅ เซฟเกมสำเร็จ! บันทึกไว้ที่: " + saveFilePath);
    }

    // ==========================================
    // 📂 ฟังก์ชันสำหรับ โหลดข้อมูล (Load)
    // ==========================================
    public void LoadGame()
    {
        // 1. เช็คก่อนว่ามีไฟล์เซฟอยู่จริงไหม
        if (File.Exists(saveFilePath))
        {
            try
            {
     
                string encryptedData = File.ReadAllText(saveFilePath);


                string json = EncryptionHelper.Decrypt(encryptedData);


                SaveData loadedData = JsonUtility.FromJson<SaveData>(json);


                currentHealthPotion = loadedData.healthPotion;
                money = loadedData.money;
                isBishopUnlocked = loadedData.Bishop;
                isKnightUnlocked = loadedData.knight;
                firstStart = loadedData.firstStart;
                goToTurea = loadedData.goToTurea;
                isShopUnlocked = loadedData.shopUnlock;
                isBishopEvent1Done = loadedData.BishopEvent1;
                isBishopEvent2Done = loadedData.BishopEvent2;
                isKnightEvent1Done = loadedData.KnightEvent1;
                isLevel1Unlocked = loadedData.level1;
                isLevel2Unlocked = loadedData.level2;
                isLevel3Unlocked = loadedData.level3;
                isLevel4Unlocked = loadedData.level4;
                hotEvent = loadedData.hotEvent;

                Debug.Log("✅ โหลดเกมสำเร็จ! ได้ขวดยามา: " + currentHealthPotion + " ขวด");
            }
            catch (System.Exception e)
            {
                Debug.LogError("❌ ไฟล์เซฟเสียหายหรือถูกดัดแปลง!: " + e.Message);
            }
        }
        else
        {
            Debug.Log("⚠️ ไม่พบไฟล์เซฟ เริ่มต้นเกมใหม่ด้วยค่าเริ่มต้น");
            ResetValuesToDefault();
        }
    
    }

    // ==========================================
    // 🛠️ เมนูลัดสำหรับนักพัฒนา (Developer Tools)
    // ==========================================
    
    [ContextMenu("🗑️ Delete Save File (ลบไฟล์เซฟทิ้ง)")]
    public void DeleteSaveFile()
    {
        if (File.Exists(saveFilePath))
        {
            File.Delete(saveFilePath);
            Debug.Log("🗑️ ลบไฟล์เซฟเก่าทิ้งแล้ว! คราวนี้เกมจะใช้ค่าจากที่ตั้งไว้ใน Inspector ครับ");
        }
        else
        {
            Debug.Log("⚠️ ไม่มีไฟล์เซฟเก่าอยู่ในเครื่องครับ");
        }
    }

    [ContextMenu("💾 Force Save Game (บังคับเซฟค่าปัจจุบันลงไฟล์)")]
    public void ForceSave()
    {
        SaveGame();
        Debug.Log("💾 บังคับเซฟค่าจาก Inspector ลงไฟล์ JSON แล้ว!");
    }
    // ==========================================
    // 🔄 ฟังก์ชันสำหรับ รีเซ็ตค่าเริ่มต้น (New Game)
    // ==========================================
    public void ResetValuesToDefault()
    {
        currentHealthPotion = 10; // หรือใส่จำนวนเริ่มต้นที่ต้องการ
        money = 500;
        
        isBishopUnlocked = false;
        isKnightUnlocked = false;
        hotEvent = false;

        isShopUnlocked = false;
        isBishopEvent1Done = false;
        isBishopEvent2Done = false;
        isKnightEvent1Done = false;

        isLevel1Unlocked = true; // ด่าน 1 ต้องเปิดไว้เสมอ
        isLevel2Unlocked = false;
        isLevel3Unlocked = false;
        isLevel4Unlocked = false;

        firstStart = false; // สมมติว่า true คือเริ่มเกมครั้งแรก
        goToTurea = false;

        Debug.Log("🔄 รีเซ็ตตัวแปรทั้งหมดกลับเป็นค่าเริ่มต้นของ New Game แล้ว!");
    }
}