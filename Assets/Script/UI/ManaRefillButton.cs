using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ปุ่ม "ป้องกัน" ตาม Design: ใช้ action 1 จุด แล้วเติม mana ให้หมากที่เลือกอยู่ (default +10%)
/// ใช้ได้ 1 ครั้งต่อเทิร์นต่อหมาก (เหมือน action อื่น)
/// </summary>
public class ManaRefillButton : MonoBehaviour, IPointerClickHandler
{
    [Header("Refill")]
    [Tooltip("เปอร์เซ็นต์ mana ที่เติมเมื่อกด")]
    [Range(1f, 100f)]
    public float refillPercent = 10f;

    [Header("Colors")]
    [Tooltip("สีตอนกดได้")]
    public Color normalColor = new Color(0.2f, 0.6f, 1f, 1f);

    [Tooltip("สีตอนถูกปิด")]
    public Color disabledColor = new Color(0.45f, 0.45f, 0.45f, 1f);

    [Tooltip("Image พื้นหลังของปุ่ม")]
    public Image background;

    private bool _interactable = true;

    public bool IsInteractable => _interactable;

    private void Awake()
    {
        if (background == null) background = GetComponent<Image>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!_interactable) return;
        if (SkillUIManager.Instance == null) return;

        ChessPiece piece = SkillUIManager.Instance.CurrentPiece;
        if (piece == null) return;

        PlayerMana mana = piece.GetComponent<PlayerMana>();
        if (mana == null) return;

        mana.RegenPercent(refillPercent);
        SkillUIManager.Instance.NotifyActionUsed(piece);
    }

    /// <summary>เปิด/ปิดปุ่มพร้อมเปลี่ยนสี (เทาเมื่อปิด)</summary>
    public void SetInteractable(bool value)
    {
        _interactable = value;
        if (background != null)
            background.color = value ? normalColor : disabledColor;
    }
}
