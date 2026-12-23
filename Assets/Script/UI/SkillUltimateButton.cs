using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ปุ่มรวม Skill + Ultimate
///
/// - ยังชาร์จไม่เต็ม → กดแล้วเลือก Skill ประจำตัว (index 1)
/// - ชาร์จเต็ม 100% → กดแล้วเลือก Ultimate (index 2)
/// - หลอดเทาด้านล่างแสดงค่าชาร์จ (0..100%)
/// - เมื่อเต็ม ไอคอนจะสว่างขึ้นและมี aura เรืองแสง
/// </summary>
public class SkillUltimateButton : MonoBehaviour, IPointerClickHandler
{
    [Header("References")]
    [Tooltip("SkillButtonUI ที่ใช้เลือกสกิล/highlight ระยะ")]
    public SkillButtonUI skillButton;

    [Tooltip("Image ของไอคอนสกิล")]
    public Image iconImage;

    [Tooltip("หลอดเทาแสดงค่าชาร์จ (Image แบบ Filled)")]
    public Image chargeFill;

    [Tooltip("Glow รอบไอคอน (เปิดเฉพาะตอนชาร์จเต็ม)")]
    public UIGlowOutline glow;

    [Header("Colors")]
    [Tooltip("ใช้ไอคอนสกิลของตัวละคร (ปิด = ใช้ไอคอนเริ่มต้นของปุ่ม)")]
    public bool useCharacterSkillIcon = true;

    [Tooltip("สีไอคอนตอนยังชาร์จไม่เต็ม")]
    public Color normalIconColor = Color.white;

    [Tooltip("สีไอคอนตอนชาร์จเต็ม")]
    public Color fullIconColor = new Color(1f, 0.92f, 0.55f, 1f);

    [Tooltip("สีของ aura ตอนชาร์จเต็ม")]
    public Color auraColor = new Color(1f, 0.85f, 0.3f, 1f);

    [Header("Aura")]
    [Tooltip("ความหนา glow ต่ำสุด")]
    public float auraMinThickness = 2f;

    [Tooltip("ความหนา glow สูงสุด")]
    public float auraMaxThickness = 6f;

    [Tooltip("ความเร็วการเต้นของ aura")]
    public float auraPulseSpeed = 3f;

    private ChessPiece _piece;
    private UltimateCharge _charge;
    private SkillHolder _holder;
    private bool _interactable = true;
    private float _lastFill = -1f;
    private bool _lastFull;
    private Sprite _defaultIcon;

    private void Awake()
    {
        if (skillButton == null) skillButton = GetComponent<SkillButtonUI>();
        if (iconImage != null) _defaultIcon = iconImage.sprite;
        SetFullVisual(false, 0f);
    }

    /// <summary>ผูกกับหมากที่ถูกเลือก (เรียกจาก SkillUIManager)</summary>
    public void SetPiece(ChessPiece piece, SkillHolder holder)
    {
        _piece = piece;
        _holder = holder;
        _charge = piece != null ? piece.GetComponent<UltimateCharge>() : null;

        // สกิลไม่มี icon / ไม่มีสกิล → กลับไปใช้ icon เริ่มต้น (กัน icon ของตัวก่อนค้าง)
        SkillDatabaseSO skill = ResolveSkill();
        if (useCharacterSkillIcon && iconImage != null)
            iconImage.sprite = skill != null && skill.skillIcon != null ? skill.skillIcon : _defaultIcon;

        Refresh();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!_interactable) return;
        if (skillButton == null || _piece == null || _holder == null) return;

        bool useUltimate = _charge != null && _charge.IsFull && _holder.ultimate != null;

        SkillDatabaseSO skill = useUltimate ? _holder.ultimate : ResolveSkill();
        if (skill == null) return;

        skillButton.skillData = skill;
        skillButton.ToggleSelection();
    }

    /// <summary>Skill 2 จากอาวุธที่สวมใส่ (ไม่มีอาวุธ = null)</summary>
    private SkillDatabaseSO ResolveSkill() => _holder != null ? _holder.Skill2 : null;

    /// <summary>เปิด/ปิดปุ่ม (ไม่ล็อกตาม action — จำกัดด้วย mana/ชาร์จ)</summary>
    public void SetInteractable(bool value)
    {
        _interactable = value;
        if (!value) SetFullVisual(false, 0f);
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        float fill = _charge != null ? _charge.Normalized : 0f;
        bool full = _charge != null && _charge.IsFull;

        if (!Mathf.Approximately(fill, _lastFill))
        {
            if (chargeFill != null) chargeFill.fillAmount = fill;
            _lastFill = fill;
        }

        if (full != _lastFull)
        {
            if (iconImage != null) iconImage.color = full ? fullIconColor : normalIconColor;
            if (glow != null) glow.enabled = full;
            _lastFull = full;
        }

        // aura เต้นเบา ๆ เฉพาะตอนชาร์จเต็ม
        if (full && glow != null)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * auraPulseSpeed);
            glow.Thickness = Mathf.Lerp(auraMinThickness, auraMaxThickness, pulse);

            Color c = auraColor;
            c.a *= Mathf.Lerp(0.6f, 1f, pulse);
            glow.GlowColor = c;
        }
    }

    private void SetFullVisual(bool full, float fill)
    {
        _lastFill = fill;
        _lastFull = full;

        if (chargeFill != null)
            chargeFill.fillAmount = fill;

        if (iconImage != null)
            iconImage.color = full ? fullIconColor : normalIconColor;

        if (glow != null)
            glow.enabled = full;
    }
}
