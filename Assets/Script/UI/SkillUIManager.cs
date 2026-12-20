using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// จัดการบาร์สกิล/แอ็กชันของหมากฝ่ายผู้เล่น (แสดงเมื่อเลือกหมาก)
///
/// ลำดับปุ่ม: Normal Attack → บล็อก → Skill อาวุธ 1 → Skill อาวุธ 2 → Skill ตัวละคร → Ultimate
///
/// - บล็อก (ManaRefillButton): ใช้ action แล้วได้ mana +10%
/// - Skill อาวุธ : Skill 1 / Skill 2 ของอาวุธที่สวมใส่
/// - Skill ตัวละคร: สกิลประจำตัว + หลอดชาร์จ Ultimate
/// - Ultimate     : โผล่เฉพาะตอนพร้อมใช้ (UltimateButton.IsReady)
/// </summary>
public class SkillUIManager : MonoBehaviour
{
    public static SkillUIManager Instance;

    [Header("Skill Action Bar")]
    [Tooltip("GameObject รากของบาร์ (เก็บปุ่มทั้ง 4)")]
    public GameObject skillBarRoot;

    [Tooltip("ปุ่มสกิลอาวุธ (ซ้ายสุด)")]
    public WeaponSkillButton weaponSkillButton;

    [Tooltip("ปุ่มสกิลอาวุธช่องที่ 2")]
    public WeaponSkillButton weaponSkill2Button;

    [Tooltip("ปุ่มเติม mana 10%")]
    public ManaRefillButton manaRefillButton;

    [Tooltip("ปุ่มโจมตีปกติ")]
    public SkillButtonUI normalAttackButton;

    [Tooltip("ปุ่มสกิลตัวละคร")]
    public PlayerSkillButton playerSkillButton;

    [Tooltip("ปุ่ม Ultimate (ซ่อนจนกว่าจะพร้อมใช้)")]
    public UltimateButton ultimateButton;

    [Header("Skill Bar เปิด/ปิด")]
    [Tooltip("เปิดบาร์อัตโนมัติเมื่อเลือกตัวละคร และปิดเมื่อไม่ได้เลือก")]
    public bool autoOpenOnSelection = true;

    [Header("Keyboard Toggle (ทางเลือก)")]
    [Tooltip("เปิดใช้ปุ่มคีย์บอร์ดสำหรับเปิด/ปิดบาร์")]
    public bool enableKeyboardToggle = true;
    [Tooltip("ปุ่มที่ใช้เปิด/ปิดบาร์")]
    public KeyCode toggleKey = KeyCode.Tab;

    private ChessPiece _currentPiece;
    private SkillHolder _currentHolder;

    /// <summary>หมากที่กำลังถูกเลือกอยู่ (null = ไม่มี)</summary>
    public ChessPiece CurrentPiece => _currentPiece;

    /// <summary>หมากที่เลือกใช้ action ไปแล้วในเทิร์นนี้หรือยัง</summary>
    public bool ActionUsedThisTurn => _currentPiece != null && _currentPiece.hasUsedActionThisTurn;

    /// <summary>สถานะว่าตอนนี้บาร์เปิดอยู่หรือไม่</summary>
    public bool IsSkillBarOpen { get; private set; }

    private void Awake()
    {
        Instance = this;
        HideAll();
    }

    private void Update()
    {
        if (enableKeyboardToggle && Input.GetKeyDown(toggleKey))
            ToggleSkillBar();
    }

    // ─── เปิด / ปิด / สลับบาร์ ──────────────────────────────────────

    /// <summary>เปิดบาร์ (แสดงปุ่มทั้งชุด)</summary>
    public void OpenSkillBar()
    {
        if (skillBarRoot != null && !skillBarRoot.activeSelf)
            skillBarRoot.SetActive(true);

        IsSkillBarOpen = true;
    }

    /// <summary>ปิดบาร์</summary>
    public void CloseSkillBar()
    {
        if (skillBarRoot != null && skillBarRoot.activeSelf)
            skillBarRoot.SetActive(false);

        IsSkillBarOpen = false;
    }

    /// <summary>สลับเปิด/ปิดบาร์</summary>
    public void ToggleSkillBar()
    {
        if (IsSkillBarOpen) CloseSkillBar();
        else OpenSkillBar();
    }

    // ─── อัปเดตตามหมากที่เลือก ──────────────────────────────────────

    /// <summary>อัปเดตบาร์เมื่อเลือกหมาก (เรียกจาก ChessPieceManager.SelectPiece)</summary>
    public void UpdateSkillUI(SkillHolder holder)
    {
        ResetAllSkillButtons();

        ChessPiece piece = holder != null ? holder.GetComponent<ChessPiece>() : null;
        if (holder == null || piece == null || !piece.isPlayerPiece)
        {
            HideAll();
            return;
        }

        _currentPiece = piece;
        _currentHolder = holder;

        // เปิดบาร์ก่อน เพื่อให้ Awake ของปุ่มทำงานเสร็จ แล้วค่อยเซ็ตค่าตามหมาก
        if (autoOpenOnSelection) OpenSkillBar();

        if (normalAttackButton != null)
        {
            normalAttackButton.useAttackStyle = true;
            normalAttackButton.currentAttackManager = holder.GetComponent<AttackManager>();
        }

        if (weaponSkillButton != null)
            weaponSkillButton.SetHolder(holder);

        if (weaponSkill2Button != null)
            weaponSkill2Button.SetHolder(holder);

        if (playerSkillButton != null)
            playerSkillButton.SetPiece(piece, holder);

        if (ultimateButton != null)
            ultimateButton.SetHolder(holder);

        RefreshActionLock();

        // แสดง action point dots
        if (ActionPoint.Instance != null)
        {
            ActionPoint.Instance.ShowDots();
            ActionPoint.Instance.RefreshDots(piece.playerIndex);
        }
    }

    /// <summary>ซ่อนบาร์ทั้งหมด</summary>
    public void HideAll()
    {
        ResetAllSkillButtons();

        _currentPiece = null;
        _currentHolder = null;

        if (playerSkillButton != null)
            playerSkillButton.SetPiece(null, null);

        if (ultimateButton != null)
            ultimateButton.gameObject.SetActive(false);

        ActionPoint.Instance?.HideDots();

        if (autoOpenOnSelection) CloseSkillBar();
    }

    /// <summary>แจ้งว่าใช้ action ไปแล้ว → ลด action point 1 จุด + ล็อกปุ่มถ้าหมดจุด</summary>
    public void NotifyActionUsed(ChessPiece piece)
    {
        if (piece == null) return;

        // ลด action point
        if (ActionPoint.Instance != null)
        {
            ActionPoint.Instance.UsePoint(piece.playerIndex);
            ActionPoint.Instance.RefreshDots(piece.playerIndex);

            // หมดจุด → ล็อก action
            if (!ActionPoint.Instance.HasPoints(piece.playerIndex))
                piece.hasUsedActionThisTurn = true;
        }
        else
        {
            piece.hasUsedActionThisTurn = true;
        }

        RefreshActionLock();
    }

    /// <summary>เรียกเมื่อเริ่มเทิร์นผู้เล่น → ปลดล็อก action + รีเซ็ต action point</summary>
    public void OnPlayerTurnStart()
    {
        ActionPoint.Instance?.OnPlayerTurnStart();
        RefreshActionLock();
    }

    /// <summary>ล้างสถานะเลือกของปุ่มสกิลทั้งหมด</summary>
    public void ResetAllSkillButtons()
    {
        SkillButtonUI[] allButtons = FindObjectsByType<SkillButtonUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (SkillButtonUI btn in allButtons)
        {
            if (btn == null) continue;

            if (btn.IsSelected())
                btn.ToggleSelection();
            else
                btn.SetSelected(false);
        }

        // ล้างสี Highlight ที่ค้างอยู่ใน EventSystem
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    // ─── ภายใน ──────────────────────────────────────────────────────

    /// <summary>ปุ่ม action จะเทาเมื่อ action point หมด</summary>
    private void RefreshActionLock()
    {
        bool hasAP = true;
        if (_currentPiece != null && ActionPoint.Instance != null)
            hasAP = ActionPoint.Instance.HasPoints(_currentPiece.playerIndex);

        bool interactable = hasAP && !ActionUsedThisTurn;

        if (weaponSkillButton != null) weaponSkillButton.SetInteractable(interactable);
        if (weaponSkill2Button != null) weaponSkill2Button.SetInteractable(interactable);
        if (manaRefillButton != null) manaRefillButton.SetInteractable(interactable);
        if (normalAttackButton != null) normalAttackButton.SetInteractable(interactable);

        // สกิลตัวละครล็อกเมื่อหมด action point / Ultimate โผล่เฉพาะตอนพร้อมใช้
        if (playerSkillButton != null) playerSkillButton.SetInteractable(hasAP);
        if (ultimateButton != null)
            ultimateButton.gameObject.SetActive(UltimateButton.IsReady(_currentPiece, _currentHolder));
    }
}
