using UnityEngine;
using UnityEngine.UI;

public class UltimateManager : MonoBehaviour
{
    public static UltimateManager Instance;
    [Header("Ultimate Settings")]
    public int maxBars = 4;           // จำนวนหลอดสูงสุด
    public float timePerBar = 2f;     // เวลาที่ใช้ชาร์จต่อ 1 หลอด (วินาที)
    public float currentUltValue = 0f; // ค่าเกจรวมปัจจุบัน (0 ถึง 4)

    [Header("UI Reference")]
    [Tooltip("ลาก Image ของหลอดเกจทั้ง 4 หลอดมาใส่เรียงตามลำดับ (ต้องตั้ง Image Type เป็น Filled)")]
    public Image[] ultBarsUI;
    void Awake()
    {
        UltimateManager.Instance = this;
    }

    void Update()
    {
        ChargeUltimate();
        UpdateUI();
    }

    private void ChargeUltimate()
    {
        // ถ้าเกจยังไม่เต็ม ให้ชาร์จเพิ่มเรื่อยๆ
        if (currentUltValue < maxBars)
        {
            // อัตราการเพิ่ม: 1 หลอด / 2 วินาที (หรือ 0.5 หน่วยต่อวินาที)
            currentUltValue += Time.deltaTime / timePerBar;

            // ล็อกค่าไม่ให้เกินจำนวนหลอดสูงสุด
            if (currentUltValue > maxBars)
            {
                currentUltValue = maxBars;
            }
        }
    }

    /// <summary>
    /// ฟังก์ชันเช็คและหักหลอด Ultimate ตามจำนวนที่ต้องการ
    /// </summary>
    /// <param name="barsRequired">จำนวนหลอดที่ต้องการใช้</param>
    /// <returns>คืนค่า true ถ้ามีเกจพอและหักเกจสำเร็จ, false ถ้าเกจไม่พอ</returns>
    public void UseUltimate(int barsRequired)
    {
        if(TryUseUltimate(barsRequired)){
            currentUltValue -= barsRequired;}
    }

    // ฟังก์ชันเสริมสำหรับใช้เรียกจากปุ่มหรือคีย์บอร์ดแล้วมี Effect/Log
    public bool TryUseUltimate(int barsRequired)
    {
        int fullBarsReady = Mathf.FloorToInt(currentUltValue);
        if (fullBarsReady >= barsRequired)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void UpdateUI()
    {
        if (ultBarsUI == null || ultBarsUI.Length == 0) return;

        for (int i = 0; i < ultBarsUI.Length; i++)
        {
            if (ultBarsUI[i] != null)
            {
                ultBarsUI[i].fillAmount = Mathf.Clamp01(currentUltValue - i);
            }
        }
    }
}