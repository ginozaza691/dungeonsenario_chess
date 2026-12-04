using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// ปุ่ม End Turn (ชื่อ GameObject: EndT)
/// กดเพื่อจบเทิร์นผู้เล่น แล้วเริ่มเทิร์น monster ทันที
///
/// รองรับการคลิก 2 แบบ (เผื่อไว้ทั้งคู่):
/// - IPointerClickHandler (แบบเดียวกับ SkillButtonUI ของโปรเจกต์นี้ — ใช้ Image เป็นปุ่ม)
/// - UnityEngine.UI.Button (ถ้ามี component Button อยู่ใน GameObject เดียวกัน)
///
/// ปุ่มจะกดได้เฉพาะตอนที่เป็นเทิร์นผู้เล่นเท่านั้น
/// </summary>
public class EndTurnButton : MonoBehaviour, IPointerClickHandler
{
    [Header("References (เว้นว่าง = หาจาก GameObject เองอัตโนมัติ)")]
    [SerializeField] private Button button;
    [SerializeField] private Image background;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("สีของปุ่มตามเทิร์น")]
    [SerializeField] private Color playerTurnColor = new Color(0.20f, 0.70f, 0.30f, 1f); // เขียว = กดได้
    [SerializeField] private Color enemyTurnColor = new Color(0.35f, 0.35f, 0.35f, 1f);  // เทา = รอเทิร์น monster

    private bool? lastCanPress;

    private void Awake()
    {
        if (button == null) button = GetComponent<Button>();
        if (background == null) background = GetComponent<Image>();
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnClick);
            button.onClick.AddListener(OnClick);
        }
        lastCanPress = null; // บังคับให้ RefreshVisual อัปเดตรอบแรก
    }

    private void OnDisable()
    {
        if (button != null) button.onClick.RemoveListener(OnClick);
    }

    private void Update()
    {
        RefreshVisual();
    }

    /// <summary>กดได้เฉพาะเทิร์นผู้เล่น (ถ้าไม่มี ChessTurnManager ให้ถือว่ากดได้)</summary>
    private bool CanPress()
    {
        return ChessTurnManager.Instance == null || ChessTurnManager.Instance.isPlayerTurn;
    }

    private void RefreshVisual()
    {
        bool canPress = CanPress();
        if (lastCanPress.HasValue && lastCanPress.Value == canPress) return;
        lastCanPress = canPress;

        if (button != null) button.interactable = canPress;
        if (canvasGroup != null) canvasGroup.interactable = canPress;
        if (background != null) background.color = canPress ? playerTurnColor : enemyTurnColor;
    }

    /// <summary>คลิกผ่าน EventSystem (Image + EndTurnButton)</summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!CanPress()) return;
        OnClick();
    }

    /// <summary>เรียกเมื่อกดปุ่ม (ผูกผ่าน Button.onClick อัตโนมัติ ถ้ามี Button)</summary>
    public void OnClick()
    {
        if (ChessTurnManager.Instance == null)
        {
            Debug.LogWarning("[EndTurnButton] ไม่พบ ChessTurnManager ในฉาก");
            return;
        }

        if (!ChessTurnManager.Instance.isPlayerTurn)
        {
            Debug.Log("[EndTurnButton] ไม่ใช่เทิร์นผู้เล่น — กด EndT ไม่ได้");
            return;
        }

        ChessTurnManager.Instance.EndPlayerTurn();
    }
}
