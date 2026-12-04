using System.Collections.Generic;
using UnityEngine;

// 1. สร้าง Enum กำหนดชื่อหน้าต่าง UI
public enum UIPanelType
{
    None,
    StateSelect,
    AllLevel,
    Allevent,
    chareterSelect,
    dialog,
    event1,
    event2,
    Bishop,
    Knight,
    shop,
    exit,
    areyousure
}

// 2. สร้าง Struct สำหรับจับคู่ Enum กับ GameObject
[System.Serializable]
public struct UIPanelMapping
{
    public UIPanelType panelType;
    public GameObject panelObject; // เปลี่ยนจาก CanvasGroup เป็น GameObject
}

public class UInavigate : MonoBehaviour
{
    public static UInavigate Instance;

    [Header("ตั้งค่า UI Panels")]
    [Tooltip("กดปุ่ม + แล้วเลือกชื่อหน้าต่าง พร้อมลาก GameObject มาใส่")]
    public List<UIPanelMapping> uiPanels;

    private void Awake() 
    {
        // ระบบป้องกัน Singleton ซ้ำซ้อน
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this); // ถ้ามีตัวซ้ำให้ทำลายทิ้ง ป้องกันบั๊ก
        }
    }

    /// <summary>
    /// ฟังก์ชันสลับหน้าต่าง UI (ปิดอันแรก, เปิดอันที่สอง)
    /// </summary>
    public void SwitchPanel(UIPanelType panelToClose, UIPanelType panelToOpen)
    {
        // 1. จัดการปิดหน้าต่างเก่า
        GameObject objClose = GetPanelObject(panelToClose);
        if (objClose != null)
        {
            objClose.SetActive(false); // สั่งปิด GameObject
        }

        // 2. จัดการเปิดหน้าต่างใหม่
        GameObject objOpen = GetPanelObject(panelToOpen);
        if (objOpen != null)
        {
            objOpen.SetActive(true); // สั่งเปิด GameObject
        }
    }

    // ฟังก์ชันย่อยสำหรับค้นหา GameObject จาก List ที่เราตั้งค่าไว้
    private GameObject GetPanelObject(UIPanelType type)
    {
        if (type == UIPanelType.None) return null;

        foreach (var panel in uiPanels)
        {
            if (panel.panelType == type)
            {
                return panel.panelObject;
            }
        }
        
        Debug.LogWarning($"หา GameObject ของ {type} ไม่เจอ! ลืมลากใส่ List หรือเปล่าครับ?");
        return null;
    }
    public void NewGame()
    {
       // Debug.Log("ffff");
        GameSaveManager.instance.DeleteSaveFile();
        GameSaveManager.instance.LoadGame();
        clickScnceHQ.Instance.LoadMyScene(5);
    }
}