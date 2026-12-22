using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Script สำหรับจัดการปุ่ม Skill 
/// กดครั้งแรกเพื่อเลือก (เปลี่ยนสีเป็นสีฟ้า) และหากเลือกแล้วจะ highlight ช่องที่ตีถึงบนกระดาน
/// กดอีกครั้งเพื่อยกเลิกการเลือก (เปลี่ยนสีเป็นสีเขียว)
/// </summary>
public class SkillButtonUI : MonoBehaviour, IPointerClickHandler
{
    private Image skillImage;
    [SerializeField, Tooltip("สถานะการเลือกปุ่ม (แสดงผลให้ดูใน Inspector)")]
    private bool isSelected = false;

    [Header("Skill Cover")]
    public GameObject skillCover;

    [Header("Skill Data")]
    [Tooltip("ลาก SkillDatabaseSO ที่ตรงกันกับปุ่มนี้มาใส่ (ใช้สำหรับคำนวณ attack range)")]
    public SkillDatabaseSO skillData;

    [Header("Normal Attack Mode")]
    [Tooltip("เปิดเมื่อปุ่มนี้คือ Normal Attack — จะดึง range จาก AttackManager.attackStyle แทน skillData.attackRange")]
    public bool useAttackStyle = false;

    [Tooltip("สีที่ใช้ highlight normal attack range")]
    public Color attackStyleColor = new Color(1f, 0.5f, 0f, 0.75f); // สีส้ม

    // เก็บ reference AttackManager ของ piece ที่ถูกเลือก (set โดย SkillUIManager)
    [System.NonSerialized]
    public AttackManager currentAttackManager;

    [Header("Colors")]
    [Tooltip("สีเริ่มต้นตอนที่ยังไม่ได้เลือก (สีเขียว)")]
    public Color unselectedColor = Color.green;
    
    [Tooltip("สีตอนที่กดเลือกแล้ว (สีฟ้า)")]
    public Color selectedColor = Color.cyan; // ใช้ Cyan หรือ Blue

    [Tooltip("สีตอนปุ่มถูกปิด (เทา) — ใช้เมื่อล็อกกลุ่ม action")]
    public Color disabledColor = new Color(0.45f, 0.45f, 0.45f, 1f);

    [System.NonSerialized] private bool interactable = true;

    /// <summary>ปุ่มยังกดได้อยู่หรือไม่ (false = ถูกล็อก/สีเทา)</summary>
    public bool IsInteractable => interactable;

    [Header("Input")]
    [Tooltip("ให้ปุ่มนี้รับคลิกเองหรือไม่ (ปิดเมื่อมีสคริปต์อื่นจัดการคลิก)")]
    public bool handlePointerClick = true;

    private void Awake()
    {
        skillImage = GetComponent<Image>();
        
        // ตั้งค่าเริ่มต้นเป็นสีที่ยังไม่ได้เลือก
        if (skillImage != null)
        {
            skillImage.color = unselectedColor;
            if (skillCover != null) skillCover.SetActive(true);
        }
        else
        {
            Debug.LogWarning("SkillButtonUI requires an Image component on " + gameObject.name);
        }
    }

    private void OnDisable()
    {
        isSelected = false;
        UpdateColor();
        if (skillCover != null) skillCover.SetActive(true);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!handlePointerClick) return;
        if (!interactable) return;
        ToggleSelection();
    }

    /// <summary>
    /// สลับสถานะการเลือกและเปลี่ยนสี (และเช็คไม่ให้เลือกซ้ำกับปุ่มอื่น)
    /// </summary>
    public void ToggleSelection()
    {
        bool wasSelected = isSelected;

        // ถ้าปุ่มนี้ถูกเลือกอยู่แล้ว กดอีกครั้งจะเป็นการยกเลิก
        if (wasSelected)
        {
            SetSelected(false);
            return;
        }

        // ถ้ากำลังจะเลือกปุ่มนี้ ให้ไปปิดปุ่มอื่น ๆ ที่อยู่ภายใต้ Parent เดียวกันก่อน
        if (transform.parent != null)
        {
            foreach (Transform child in transform.parent)
            {
                SkillButtonUI otherBtn = child.GetComponent<SkillButtonUI>();
                if (otherBtn != null && otherBtn != this)
                {
                    otherBtn.SetSelected(false);
                }
            }
        }

        // เลือกปุ่มนี้
        SetSelected(true);
    }

    /// <summary>
    /// กำหนดสถานะการเลือกโดยตรง
    /// </summary>
    public void SetSelected(bool state)
    {
        isSelected = state;
        UpdateColor();
        if (skillCover != null) skillCover.SetActive(!state);

        // ─── PieceStateManager: toggle ATK / IDLE ───
        if (PieceStateManager.Instance != null)
        {
            if (state)
                PieceStateManager.Instance.SetATK();
            else
                PieceStateManager.Instance.SetIDLE();
        }

        // Highlight attack range บนกระดาน
        ApplyAttackRangeHighlight(state);
    }

    /// <summary>
    /// เรียก ChessPieceManager เพื่อ highlight / clear attack range
    /// - ถ้า useAttackStyle = true → ดึง range จาก AttackManager.attackStyle ของ piece ที่เลือก
    /// - ถ้า useAttackStyle = false → ดึง range จาก skillData.attackRange ตามปกติ
    /// </summary>
    private void ApplyAttackRangeHighlight(bool show)
    {
        ChessPieceManager manager = Object.FindFirstObjectByType<ChessPieceManager>();
        if (manager == null) return;

        if (!show)
        {
            manager.ClearAttackHighlight();
            manager.currentSelectedSkill = null; // ยกเลิกสกิล → กลับไปใช้ดาเมจปกติ
            // คืน movement highlight กลับมา
            ChessPiece sel = manager.GetSelectedPiece();
            if (sel != null)
                manager.ShowMoveHighlight(sel); // เช็ค stamina/สตันในตัว
            return;
        }

        // ล้าง movement highlight ก่อนโชว์ attack range เพื่อไม่ซ้อนกัน
        manager.ClearHighlight();

        // ต้องมี piece ที่เลือกอยู่
        ChessPiece selected = manager.GetSelectedPiece();
        if (selected == null)
        {
            manager.ClearAttackHighlight();
            manager.currentSelectedSkill = null;
            return;
        }

        // ─── Normal Attack Mode: ดึง range จาก AttackStyle ───
        if (useAttackStyle)
        {
            // ลอง reference ที่ inject มา ถ้าไม่มีก็หาจาก piece เอง
            AttackManager atk = currentAttackManager != null
                ? currentAttackManager
                : selected.GetComponent<AttackManager>();

            if (atk == null)
            {
                manager.ClearAttackHighlight();
                manager.currentSelectedSkill = null;
                Debug.LogWarning("[SkillButtonUI] ไม่พบ AttackManager บน piece ที่เลือก");
                return;
            }

            // Normal Attack ไม่ใช่สกิล → ดาเมจใช้จาก AttackManager ตามเดิม
            manager.currentSelectedSkill = null;
            // Design: โจมตีปกติ 1 ช่องซ้าย/ขวา (ตัวยิงเช่น Bishop ใช้แนวตาม attackStyle)
            Vector2Int[] normalOffsets = manager.GetNormalAttackOffsets(selected); // ซ้าย/ขวา หรือแนวยิงของตัวยิง
            manager.ShowAttackRangeHighlight(selected.cell, normalOffsets, attackStyleColor);

            // ตรวจหา enemy ในระยะโจมตีและเปลี่ยนสีเป็นสีเขียว
            atk.HighlightEnemiesInAttackRange(manager, selected.cell, selected.isPlayerPiece, normalOffsets);
            
            return;
        }

        // ─── Skill Mode: ดึง range จาก skillData.attackRange ───
        if (skillData == null)
        {
            manager.ClearAttackHighlight();
            manager.currentSelectedSkill = null;
            return;
        }

        if (skillData.attackRange == null || skillData.attackRange.Length == 0)
        {
            // fallback: สกิลที่ยังไม่ได้ตั้ง attackRange → ใช้ระยะจาก AttackStyle ของตัวละคร
            // แต่ยังคงเป็น "สกิล" (คิดดาเมจสกิล/ชาร์จ ultimate/หัก mana)
            AttackManager atk = currentAttackManager != null
                ? currentAttackManager
                : selected.GetComponent<AttackManager>();

            if (atk == null)
            {
                manager.ClearAttackHighlight();
                manager.currentSelectedSkill = null;
                return;
            }

            manager.currentSelectedSkill = skillData;
            manager.ShowAttackRangeByStyle(selected.cell, atk.attackStyle, skillData.attackRangeColor);
            atk.HighlightEnemiesInAttackRange(manager, selected.cell, selected.isPlayerPiece);
            return;
        }

        // จำสกิลที่เลือกไว้ → AttackPiece จะคำนวณดาเมจสกิลจาก BaseDamage ของ PlayerStatus
        manager.currentSelectedSkill = skillData;
        manager.ShowAttackRangeHighlight(selected.cell, skillData.attackRange, skillData.attackRangeColor);
    }

    /// <summary>
    /// เปิด/ปิดการกดปุ่ม (ปิด = สีเทา) — เรียกจาก ActionPieceMenu เมื่อล็อกกลุ่ม action
    /// </summary>
    public void SetInteractable(bool value)
    {
        interactable = value;
        if (skillImage == null) skillImage = GetComponent<Image>();
        UpdateColor();
        if (skillCover != null) skillCover.SetActive(interactable && !isSelected);
    }

    private void UpdateColor()
    {
        if (skillImage != null)
        {
            skillImage.color = !interactable
                ? disabledColor
                : (isSelected ? selectedColor : unselectedColor);
        }
    }

    /// <summary>
    /// เช็คสถานะว่ากำลังถูกเลือกอยู่หรือไม่
    /// </summary>
    public bool IsSelected()
    {
        return isSelected;
    }
}
