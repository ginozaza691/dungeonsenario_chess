using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ปุ่มสกิลอาวุธ (Weapon Skill)
///
/// ตอนนี้ยังไม่มีระบบ item จึงยังไม่ผูกสกิลจริง — เตรียม API ไว้ให้ระบบ item เรียก:
///   SetWeaponSkill(SkillDatabaseSO skill, Sprite icon)
///
/// เมื่อมีสกิลถูกผูก ปุ่มจะเลือกสกิลนั้น (ใช้ highlight/ยิงผ่าน SkillButtonUI)
/// </summary>
public class WeaponSkillButton : MonoBehaviour, IPointerClickHandler
{
    [Header("Weapon Skill (เตรียมไว้สำหรับระบบ item)")]
    [Tooltip("สกิลอาวุธที่สวมใส่อยู่ (ว่าง = ยังไม่มี)")]
    public SkillDatabaseSO weaponSkill;

    [Tooltip("ไอคอนของสกิลอาวุธ")]
    public Sprite icon;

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
    private SkillDatabaseSO _defaultWeaponSkill;
    private Sprite _defaultIcon;

    public bool IsInteractable => _interactable;

    private void Awake()
    {
        if (skillButton == null) skillButton = GetComponent<SkillButtonUI>();
        _defaultWeaponSkill = weaponSkill;
        _defaultIcon = icon;
        ApplyIcon();
    }

    /// <summary>ผูกกับ SkillHolder ของหมาก (ระบบ item จะ override สกิลภายหลังได้)</summary>
    public void SetHolder(SkillHolder holder)
    {
        _holder = holder;

        if (_holder != null && _holder.weaponSkill != null)
            SetWeaponSkill(_holder.weaponSkill, _holder.weaponSkill.skillIcon);
        else
            SetWeaponSkill(_defaultWeaponSkill, _defaultIcon);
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
        _interactable = value;
        if (iconImage != null)
            iconImage.color = value ? normalColor : disabledColor;
    }

    private void ApplyIcon()
    {
        if (iconImage != null && icon != null)
            iconImage.sprite = icon;
    }
}
