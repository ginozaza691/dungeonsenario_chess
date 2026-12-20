using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ปุ่ม Ultimate — SkillUIManager จะแสดงปุ่มนี้เฉพาะเมื่อพร้อมใช้ (IsReady) ไม่งั้นซ่อน
/// พร้อมใช้ = มี ultimate + ชาร์จเต็ม + mana พอ + ยังมี action point
/// </summary>
public class UltimateButton : MonoBehaviour, IPointerClickHandler
{
    [Header("References")]
    [Tooltip("SkillButtonUI ที่ใช้เลือกสกิล/highlight ระยะ")]
    public SkillButtonUI skillButton;

    [Tooltip("Image ของไอคอน")]
    public Image iconImage;

    [Tooltip("Glow รอบไอคอน")]
    public UIGlowOutline glow;

    [Header("Aura")]
    [Tooltip("สีของ aura")]
    public Color auraColor = new Color(1f, 0.85f, 0.3f, 1f);

    [Tooltip("ความหนา glow ต่ำสุด")]
    public float auraMinThickness = 2f;

    [Tooltip("ความหนา glow สูงสุด")]
    public float auraMaxThickness = 6f;

    [Tooltip("ความเร็วการเต้นของ aura")]
    public float auraPulseSpeed = 3f;

    private SkillHolder _holder;
    private Sprite _defaultIcon;

    private void Awake()
    {
        if (skillButton == null) skillButton = GetComponent<SkillButtonUI>();
        if (iconImage != null) _defaultIcon = iconImage.sprite;
    }

    /// <summary>ใช้ ultimate ได้ตอนนี้หรือไม่</summary>
    public static bool IsReady(ChessPiece piece, SkillHolder holder)
    {
        if (piece == null || holder == null || holder.ultimate == null) return false;
        if (!piece.TryGetComponent(out UltimateCharge charge) || !charge.IsFull) return false;
        if (piece.TryGetComponent(out PlayerMana mana) && !mana.CanUseSkill(2)) return false;
        return ActionPoint.Instance == null || ActionPoint.Instance.HasPoints(piece.playerIndex);
    }

    public void SetHolder(SkillHolder holder)
    {
        _holder = holder;
        if (iconImage == null) return;
        Sprite icon = holder != null && holder.ultimate != null ? holder.ultimate.skillIcon : null;
        iconImage.sprite = icon != null ? icon : _defaultIcon;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (skillButton == null || _holder == null || _holder.ultimate == null) return;
        skillButton.skillData = _holder.ultimate;
        skillButton.ToggleSelection();
    }

    private void Update()
    {
        if (glow == null) return;
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * auraPulseSpeed);
        glow.Thickness = Mathf.Lerp(auraMinThickness, auraMaxThickness, pulse);
        Color c = auraColor;
        c.a *= Mathf.Lerp(0.6f, 1f, pulse);
        glow.GlowColor = c;
    }
}
