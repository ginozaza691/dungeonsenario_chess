using UnityEngine;
using TMPro;

public class TurnIndicatorUI : MonoBehaviour
{
    public static TurnIndicatorUI Instance;

    [Header("UI Elements")]
    public GameObject turnPanel; // ตัว Panel หรือแถบ UI
    public TextMeshProUGUI turnText; // ตัวอักษรที่จะแสดงชื่อ

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // แสดงแถบ UI ค้างไว้ตลอดว่าถึงเทิร์นใคร (ผู้เล่นเริ่มก่อน)
        if (turnPanel != null)
        {
            turnPanel.SetActive(true);
        }
        if (turnText != null)
        {
            turnText.text = "Player Phase";
        }
    }

    /// <summary>
    /// เรียกใช้ฟังก์ชันนี้เมื่อเปลี่ยนเทิร์น
    /// </summary>
    /// <param name="turnOwner">GameObject ของตัวละครที่ถึงเทิร์น</param>
    public void UpdateTurnIndicator(GameObject turnOwner)
    {
        if (turnOwner == null) return;

        // เปิดแสดงผลแถบ UI
        if (turnPanel != null && !turnPanel.activeSelf)
        {
            turnPanel.SetActive(true);
        }

        // อัปเดตข้อความให้เป็นชื่อของ GameObject นั้นๆ
        if (turnText != null)
        {
            turnText.text = "Turn : " + turnOwner.name;
        }
    }

    /// <summary>
    /// เรียกใช้ฟังก์ชันนี้เมื่อต้องการแสดงข้อความแบบกำหนดเอง (เช่น "Player Phase")
    /// </summary>
    /// <param name="text">ข้อความที่ต้องการแสดง</param>
    public void UpdateTurnText(string text)
    {
        if (turnPanel != null && !turnPanel.activeSelf)
        {
            turnPanel.SetActive(true);
        }

        if (turnText != null)
        {
            turnText.text = text;
        }
    }

    /// <summary>
    /// เรียกฟังก์ชันนี้เพื่อซ่อนแถบ UI
    /// </summary>
    public void HideTurnIndicator()
    {
        if (turnPanel != null)
        {
            turnPanel.SetActive(false);
        }
    }
}
