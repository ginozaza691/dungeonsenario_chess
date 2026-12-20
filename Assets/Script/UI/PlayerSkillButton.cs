using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ปุ่มสกิลตัวละคร (SkillHolder.PlayerSkill) + หลอดเทาแสดงค่าชาร์จ Ultimate (0..100%)
/// </summary>
public class PlayerSkillButton : MonoBehaviour, IPointerClickHandler
{
    [Header("References")]
    [Tooltip("SkillButtonUI ที่ใช้เลือกสกิล/highlight ระยะ")]
    public SkillButtonUI skillButton;

    [Tooltip("Image ของไอคอนสกิล")]
    public Image iconImage;

    [Tooltip("หลอดเทาแสดงค่าชาร์จ Ultimate (Image แบบ Filled)")]
    public Image chargeFill;

    [Header("Colors")]
    [Tooltip("สีไอคอนตอนกดได้")]
    public Color normalIconColor = Color.white;

    [Tooltip("สีไอคอนตอนถูกปิด")]
    public Color disabledColor = new Color(0.45f, 0.45f, 0.45f, 1f);

    private UltimateCharge _charge;
    private SkillHolder _holder;
    private Sprite _defaultIcon;
    private bool _interactable = true;
    private float _lastFill = -1f;

    private SkillDatabaseSO Skill => _holder != null ? _holder.PlayerSkill : null;

    private void Awake()
    {
        if (skillButton == null) skillButton = GetComponent<SkillButtonUI>();
        if (iconImage != null) _defaultIcon = iconImage.sprite;
    }

    /// <summary>ผูกกับหมากที่ถูกเลือก (เรียกจาก SkillUIManager)</summary>
    public void SetPiece(ChessPiece piece, SkillHolder holder)
    {
        _holder = holder;
        _charge = piece != null ? piece.GetComponent<UltimateCharge>() : null;

        SkillDatabaseSO skill = Skill;
        if (iconImage != null)
            iconImage.sprite = skill != null && skill.skillIcon != null ? skill.skillIcon : _defaultIcon;

        _lastFill = -1f;
        RefreshCharge();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!_interactable || skillButton == null) return;
        SkillDatabaseSO skill = Skill;
        if (skill == null) return;

        skillButton.skillData = skill;
        skillButton.ToggleSelection();
    }

    /// <summary>เปิด/ปิดปุ่ม (เทาเมื่อปิดหรือไม่มีสกิล)</summary>
    public void SetInteractable(bool value)
    {
        _interactable = value && Skill != null;
        if (iconImage != null) iconImage.color = _interactable ? normalIconColor : disabledColor;
    }

    private void Update() => RefreshCharge();

    private void RefreshCharge()
    {
        float fill = _charge != null ? _charge.Normalized : 0f;
        if (Mathf.Approximately(fill, _lastFill)) return;
        if (chargeFill != null) chargeFill.fillAmount = fill;
        _lastFill = fill;
    }
}
