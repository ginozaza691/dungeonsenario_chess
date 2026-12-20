using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ปุ่ม Skill 1 หรือ 2 ของอาวุธที่สวมใส่ (SkillHolder.Skill1 / Skill2 ตาม weaponSkillSlot)
/// ไม่มีอาวุธ = ไม่มีสกิล ปุ่มเป็นสีเทาและกดไม่ได้
/// </summary>
public class WeaponSkillButton : MonoBehaviour, IPointerClickHandler
{
    [Header("Weapon Skill (เตรียมไว้สำหรับระบบ item)")]
    [Tooltip("สกิลอาวุธที่สวมใส่อยู่ (ว่าง = ยังไม่มี)")]
    public SkillDatabaseSO weaponSkill;

    [Tooltip("ไอคอนของสกิลอาวุธ")]
    public Sprite icon;

    [Tooltip("ช่องสกิลอาวุธที่ปุ่มนี้ใช้")]
    [Range(1, 2)] public int weaponSkillSlot = 1;

    [Header("References")]
    [Tooltip("Image ของไอคอน")]
    public Image iconImage;

    [Tooltip("SkillButtonUI ที่ใช้เลือกสกิล/highlight ระยะ")]
    public SkillButtonUI skillButton;

    [Header("Colors")]
    [Tooltip("สีไอคอนตอนกดได้")]
    public Color normalColor = Color.white;

    [Tooltip("สีไอคอนตอนถูกปิด")]
    public Color disabledColor = new Color(0.45f, 0.45f, 0.45f, 1f);

    private bool _interactable = true;
    private SkillHolder _holder;
    private Sprite _defaultIcon;

    public bool IsInteractable => _interactable;

    private void Awake()
    {
        if (skillButton == null) skillButton = GetComponent<SkillButtonUI>();
        _defaultIcon = icon;
        ApplyIcon();
    }

    /// <summary>ผูกกับ SkillHolder ของหมาก → ใช้ Skill ของอาวุธตาม weaponSkillSlot</summary>
    public void SetHolder(SkillHolder holder)
    {
        _holder = holder;
        SkillDatabaseSO skill = _holder == null ? null : weaponSkillSlot == 2 ? _holder.Skill2 : _holder.Skill1;
        weaponSkill = skill;
        icon = skill != null && skill.skillIcon != null ? skill.skillIcon : _defaultIcon;
        ApplyIcon();
    }

    /// <summary>ผูกสกิลอาวุธ (เรียกจากระบบ item ได้)</summary>
    public void SetWeaponSkill(SkillDatabaseSO skill, Sprite iconOverride = null)
    {
        weaponSkill = skill;
        if (iconOverride != null) icon = iconOverride;
        ApplyIcon();
    }

    /// <summary>ลบสกิลอาวุธออก (ไม่มี item สวมใส่)</summary>
    public void ClearWeaponSkill()
    {
        weaponSkill = null;
        ApplyIcon();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!_interactable) return;
        if (weaponSkill == null) return;
        if (skillButton == null) return;

        skillButton.skillData = weaponSkill;
        skillButton.ToggleSelection();
    }

    /// <summary>เปิด/ปิดปุ่มพร้อมเปลี่ยนสี (เทาเมื่อปิด)</summary>
    public void SetInteractable(bool value)
    {
        _interactable = value && weaponSkill != null; // ไม่มีอาวุธ = เทาเสมอ
        value = _interactable;
        if (iconImage != null)
            iconImage.color = value ? normalColor : disabledColor;
    }

    private void ApplyIcon()
    {
        if (iconImage != null && icon != null)
            iconImage.sprite = icon;
    }
}
