using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))] // บังคับว่า GameObject นี้ต้องมี Button
public class UIButtonNavigate : MonoBehaviour
{
    public UInavigate uiManager;

    [Header("ตั้งค่าหน้าต่างที่จะสลับ")]
    public UIPanelType panelToClose;
    public UIPanelType panelToOpen;

    private void Start()
    {   uiManager = UInavigate.Instance;
        // สั่งให้ปุ่มนี้เรียกฟังก์ชันสลับหน้าต่างอัตโนมัติเมื่อโดนกด
        Button btn = GetComponent<Button>();
        btn.onClick.AddListener(OnButtonClicked);
    }
//
    public void OnButtonClicked()
    {
        if (uiManager != null)
        {
            uiManager.SwitchPanel(panelToClose, panelToOpen);
        }
        else
        {
            Debug.LogWarning("ลืมลาก UInavigate ใส่ในปุ่มหรือเปล่าครับ?");
        }
    }
}