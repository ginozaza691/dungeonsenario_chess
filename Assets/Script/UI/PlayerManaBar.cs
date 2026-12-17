using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// หลอด mana 1 อัน (ตรงกับโครงสร้าง Border > mana > submana)
/// </summary>
[Serializable]
public class PlayerManaSlot
{
    [Tooltip("หลอดพื้นหลัง (Border) — ใช้เปิด/ปิดเมื่อมี/ไม่มีหมากในช่องนี้")]
    public RectTransform border;

    [Tooltip("หลอด mana หลัก (Image แบบ Filled)")]
    public Image manaFill;

    [Tooltip("หลอด mana หน่วง (sub)")]
    public Image subManaFill;
}

/// <summary>
/// จัดการหลอด Mana ของหมากฝ่ายผู้เล่นทั้ง 4 ตัว
///
/// โครงสร้าง UI ที่รองรับ:
///   PlayerManaBar (Canvas + Component นี้)
///     ├─ ManaBorder (1) > mana > submana
///     ├─ ManaBorder (2) > mana > submana
///     ├─ ManaBorder (3) > mana > submana
///     └─ ManaBorder (4) > mana > submana
///
/// - ดึงหมากผู้เล่นจาก playerGroup (เรียงตามลำดับ child)
/// - ใช้ mana ตอน "ใช้สกิล" ทั้ง 3 สกิล โดยมีต้นทุนแยกต่อสกิล (default 25%)
/// - ถ้าไม่ได้ assign slots ใน Inspector จะค้นหา "mana" / "submana" ให้อัตโนมัติ
/// </summary>
public class PlayerManaBar : MonoBehaviour
{
    public static PlayerManaBar Instance { get; private set; }

    [Header("อ้างอิงกลุ่มหมากผู้เล่น")]
    [Tooltip("เว้นว่าง = หา playerGroup จาก ChessSetup / GameObject ชื่อ playerGroup อัตโนมัติ")]
    public Transform playerGroup;

    [Header("หลอด mana 4 อัน (เว้นว่าง = หาในลูกอัตโนมัติ)")]
    public PlayerManaSlot[] slots = new PlayerManaSlot[4];

    [Header("ค่า Mana")]
    [Tooltip("ค่า mana สูงสุดของหมากแต่ละตัว")]
    public float maxMana = 100f;

    [Tooltip("เปอร์เซ็นต์ mana ที่ใช้ต่อ Normal Attack (25 = 25%)")]
    [Range(0f, 100f)]
    public float normalAttackCostPercent = 0f;

    [Tooltip("เปอร์เซ็นต์ mana ที่ใช้ต่อ Skill 2 (25 = 25%)")]
    [Range(0f, 100f)]
    public float skill2CostPercent = 10f;

    [Tooltip("เปอร์เซ็นต์ mana ที่ใช้ต่อ Ultimate (25 = 25%)")]
    [Range(0f, 100f)]
    public float ultimateCostPercent = 20f;

    [Tooltip("เปอร์เซ็นต์ mana ที่ได้คืนเมื่อโจมตีปกติ")]
    [Range(0f, 100f)]
    public float attackManaGainPercent = 10f;

    [Tooltip("เมื่อ mana ไม่พอ ห้ามใช้สกิลนั้น")]
    public bool preventSkillWhenInsufficient = true;

    [Tooltip("เติม mana อัตโนมัติเมื่อเริ่มเทิร์นผู้เล่น")]
    public bool regenOnPlayerTurn = true;

    [Tooltip("เปอร์เซ็นต์ mana ที่เติมต่อเทิร์น (10 = 10%)")]
    [Range(0f, 100f)]
    public float regenPercentPerTurn = 10f;

    [Header("Animation")]
    [Tooltip("ความเร็วในการ lerp หลอด submana")]
    public float lerpSpeed = 2f;

    // ─── Runtime cache ──────────────────────────────────────────────────────
    private const int SlotCount = 4;

    private readonly GameObject[] _pieces = new GameObject[SlotCount];
    private readonly PlayerMana[] _manas = new PlayerMana[SlotCount];

    private bool _wasPlayerTurn;

    // cache ค่าตั้งต้นล่าสุด เพื่อไม่ต้องเรียก Configure ทุกเฟรม
    private float _lastMaxMana = float.NaN;
    private float _lastNormalCost = float.NaN;
    private float _lastSkill2Cost = float.NaN;
    private float _lastUltimateCost = float.NaN;
    private bool _lastPreventSkill;
    private bool _configDirty = true;

    // ─── Lifecycle ──────────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this) Debug.LogWarning("[PlayerManaBar] มีหลาย Instance ในฉาก — จะใช้ตัวล่าสุด");

        PrepareSlots();
    }

    private void Start()
    {
        FindPlayerGroup();
        _wasPlayerTurn = ChessTurnManager.Instance != null && ChessTurnManager.Instance.isPlayerTurn;
    }

    private void Update()
    {
        if (playerGroup == null) FindPlayerGroup();

        TrackConfigChanges();
        SyncPieces();
        SyncBars();
        HandleTurnRefill();
    }

    /// <summary>ตรวจว่าค่าตั้งต้นใน Inspector เปลี่ยนหรือไม่ (ถูกกว่าการ Configure ทุกเฟรม)</summary>
    private void TrackConfigChanges()
    {
        if (!Mathf.Approximately(_lastMaxMana, maxMana) ||
            !Mathf.Approximately(_lastNormalCost, normalAttackCostPercent) ||
            !Mathf.Approximately(_lastSkill2Cost, skill2CostPercent) ||
            !Mathf.Approximately(_lastUltimateCost, ultimateCostPercent) ||
            _lastPreventSkill != preventSkillWhenInsufficient)
        {
            _lastMaxMana = maxMana;
            _lastNormalCost = normalAttackCostPercent;
            _lastSkill2Cost = skill2CostPercent;
            _lastUltimateCost = ultimateCostPercent;
            _lastPreventSkill = preventSkillWhenInsufficient;
            _configDirty = true;
        }
    }

    // ─── Setup / Auto-find ──────────────────────────────────────────────────

    /// <summary>เตรียม slots + ค้นหา Image อัตโนมัติถ้าไม่ได้ assign</summary>
    private void PrepareSlots()
    {
        if (slots == null || slots.Length < SlotCount)
            Array.Resize(ref slots, SlotCount);

        for (int i = 0; i < SlotCount; i++)
            if (slots[i] == null) slots[i] = new PlayerManaSlot();

        // ค้นหา Border (ลูกโดยตรงของ Canvas) + mana / submana ในแต่ละหลอด
        int slotIndex = 0;
        for (int c = 0; c < transform.childCount && slotIndex < SlotCount; c++)
        {
            Transform child = transform.GetChild(c);
            if (child == null) continue;

            PlayerManaSlot slot = slots[slotIndex];

            if (slot.border == null) slot.border = child as RectTransform;
            if (slot.manaFill == null) slot.manaFill = FindImageByName(child, "mana");
            if (slot.subManaFill == null) slot.subManaFill = FindImageByName(child, "submana");

            slotIndex++;
        }
    }

    /// <summary>หา Image ที่ชื่อตรงกับ name (ไม่สนตัวพิมพ์) ในลูกหลานทั้งหมด</summary>
    private static Image FindImageByName(Transform root, string name)
    {
        Image[] images = root.GetComponentsInChildren<Image>(true);
        foreach (Image img in images)
        {
            if (img != null && string.Equals(img.name, name, StringComparison.OrdinalIgnoreCase))
                return img;
        }
        return null;
    }

    private void FindPlayerGroup()
    {
        if (playerGroup != null) return;

        ChessSetup setup = FindFirstObjectByType<ChessSetup>();
        if (setup != null && setup.playerGroup != null)
        {
            playerGroup = setup.playerGroup;
            return;
        }

        GameObject go = GameObject.Find("playerGroup");
        if (go != null) playerGroup = go.transform;
    }

    // ─── Sync ───────────────────────────────────────────────────────────────

    /// <summary>ผูกหลอดแต่ละอันกับหมากผู้เล่นตามลำดับ child ของ playerGroup</summary>
    private void SyncPieces()
    {
        if (playerGroup == null) return;

        for (int i = 0; i < SlotCount; i++)
        {
            GameObject piece = i < playerGroup.childCount ? playerGroup.GetChild(i).gameObject : null;

            if (_pieces[i] != piece)
            {
                _pieces[i] = piece;
                _manas[i] = null;

                if (piece != null)
                {
                    _manas[i] = piece.GetComponent<PlayerMana>();
                    if (_manas[i] == null)
                        _manas[i] = piece.AddComponent<PlayerMana>();

                    _configDirty = true; // หมากใหม่ต้องได้ค่าตั้งต้นจาก Inspector
                }
            }

            if (_manas[i] != null && _configDirty)
                _manas[i].Configure(maxMana,
                                    normalAttackCostPercent, skill2CostPercent, ultimateCostPercent,
                                    preventSkillWhenInsufficient);
        }

        _configDirty = false;
    }

    /// <summary>อัปเดต fillAmount ของหลอด mana + submana</summary>
    private void SyncBars()
    {
        for (int i = 0; i < SlotCount; i++)
        {
            PlayerManaSlot slot = slots[i];
            if (slot == null) continue;

            bool hasPiece = _pieces[i] != null && _manas[i] != null;

            if (slot.border != null && slot.border.gameObject.activeSelf != hasPiece)
                slot.border.gameObject.SetActive(hasPiece);

            if (!hasPiece) continue;

            float fill = _manas[i].Normalized;

            if (slot.manaFill != null && !Mathf.Approximately(slot.manaFill.fillAmount, fill))
                slot.manaFill.fillAmount = fill;

            if (slot.subManaFill != null)
            {
                float sub = slot.subManaFill.fillAmount;

                if (sub > fill)
                {
                    float next = Mathf.Lerp(sub, fill, Time.deltaTime * lerpSpeed);
                    if (!Mathf.Approximately(sub, next)) slot.subManaFill.fillAmount = next;
                }
                else if (!Mathf.Approximately(sub, fill))
                {
                    slot.subManaFill.fillAmount = fill;
                }
            }
        }
    }

    /// <summary>เติม mana ให้ทุกตัวเมื่อเริ่มเทิร์นผู้เล่น (ตามเปอร์เซ็นต์ที่ตั้งไว้)</summary>
    private void HandleTurnRefill()
    {
        if (!regenOnPlayerTurn || ChessTurnManager.Instance == null) return;

        bool isPlayerTurn = ChessTurnManager.Instance.isPlayerTurn;
        if (isPlayerTurn && !_wasPlayerTurn)
            RegenAll(regenPercentPerTurn);

        _wasPlayerTurn = isPlayerTurn;
    }

    // ─── Public API ─────────────────────────────────────────────────────────

    /// <summary>เติม mana ให้หมากผู้เล่นทุกตัวจนเต็ม</summary>
    public void RefillAll()
    {
        for (int i = 0; i < SlotCount; i++)
            _manas[i]?.Refill();
    }

    /// <summary>เติม mana ให้หมากผู้เล่นทุกตัวตามเปอร์เซ็นต์ของ max</summary>
    public void RegenAll(float percent)
    {
        for (int i = 0; i < SlotCount; i++)
            _manas[i]?.RegenPercent(percent);
    }

    /// <summary>เติม mana ให้หมากช่องที่ระบุตามเปอร์เซ็นต์ของ max</summary>
    public void RegenSlot(int index, float percent)
    {
        if (index < 0 || index >= SlotCount) return;
        _manas[index]?.RegenPercent(percent);
    }

    /// <summary>รีเซ็ต mana ให้หมากทุกตัว (alias ของ RefillAll)</summary>
    public void ResetMana() => RefillAll();

    /// <summary>ดึง PlayerMana ของช่องที่ระบุ (null ถ้าไม่มีหมาก)</summary>
    public PlayerMana GetMana(int index)
    {
        return index >= 0 && index < SlotCount ? _manas[index] : null;
    }
}
