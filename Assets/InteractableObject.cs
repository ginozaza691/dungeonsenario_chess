using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("UI ที่ต้องการเปิด")]
    public GameObject uiPanel;

    [Header("สัญลักษณ์แจ้งเตือน (เช่น ไอคอนปุ่ม E) - ใส่หรือไม่ใส่ก็ได้")]
    public GameObject interactIndicator;

    // ตัวแปรเช็คว่าผู้เล่นอยู่ในระยะหรือไม่
    [SerializeField]public bool isPlayerInRange = false;

    private void Start()
    {
        // ปิด UI และสัญลักษณ์แจ้งเตือนไว้ก่อนตอนเริ่มเกม
        if (uiPanel != null) uiPanel.SetActive(false);
        if (interactIndicator != null) interactIndicator.SetActive(false);
    }

    private void Update()
    {
        // ถ้าผู้เล่นอยู่ในระยะ และ กดปุ่ม E
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (uiPanel != null)
            {
                // สลับการเปิด/ปิด UI (ถ้าปิดอยู่จะเปิด ถ้าเปิดอยู่จะปิด)
                bool isUIOpen = uiPanel.activeSelf;
                uiPanel.SetActive(!isUIOpen);
            }
        }
    }

    // ---------------------------------------------------
    // เมื่อผู้เล่นเดินเข้ามาในระยะ Trigger
    // ---------------------------------------------------
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // เช็คว่าคนที่ชนคือ Player ใช่ไหม (อย่าลืมตั้ง Tag เป็น Player ที่ตัวละครด้วยนะ)
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            
            // เปิดไอคอนแจ้งเตือนให้กด E
            if (interactIndicator != null) interactIndicator.SetActive(true);
        }
    }

    // ---------------------------------------------------
    // เมื่อผู้เล่นเดินออกจากระยะ Trigger
    // ---------------------------------------------------
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            
            // ปิดไอคอนแจ้งเตือน
            if (interactIndicator != null) interactIndicator.SetActive(false);
            
            // (ตัวเลือกเสริม) ปิดหน้า UI อัตโนมัติเผื่อผู้เล่นเดินหนีไปทั้งที่ยังไม่ปิด
            if (uiPanel != null) uiPanel.SetActive(false);
        }
    }
}