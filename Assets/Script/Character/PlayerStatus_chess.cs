using UnityEngine;

/// <summary>
/// ดึงข้อมูลทั้งหมดจาก CharacterSO แล้วเก็บเป็น runtime property ให้ script อื่น ๆ ใช้งานได้
/// </summary>
public class PlayerStatus_chess : MonoBehaviour
{
    [Header("Character Data (ScriptableObject)")]
    [Tooltip("ลาก CharacterSO ที่ต้องการมาใส่ที่นี่")]
    public CharacterSO characterData;

    // ─── Runtime Stats (อ่านได้จาก script อื่น) ───────────────────────────

    [Header("Runtime Stats (อ่านอย่างเดียว — auto-filled จาก CharacterSO)")]
    [SerializeField] private Sprite  _icon;
    [SerializeField] private string  _id;
    [SerializeField] private string  _chaName;
    [SerializeField] private float   _maxHp;
    [SerializeField] private float   _currentHp;
    [SerializeField] private float   _baseDamage;
    [SerializeField] private float   _baseDefense;
    [SerializeField] private float   _meleeSpeed;
    [SerializeField] private float   _walkSpeed;

    // ─── Public Properties ──────────────────────────────────────────────────

    public Sprite Icon        => _icon;
    public string Id          => _id;
    public string CharaName   => _chaName;
    public float  MaxHp       => _maxHp;
    public float  CurrentHp   => _currentHp;
    public float  BaseDamage  => _baseDamage;
    public float  BaseDefense => _baseDefense;
    public float  MeleeSpeed  => _meleeSpeed;
    public float  WalkSpeed   => _walkSpeed;

    // ─── Lifecycle ──────────────────────────────────────────────────────────

    private void Awake()
    {
        LoadFromSO();
    }

    // ─── Methods ────────────────────────────────────────────────────────────

    /// <summary>
    /// โหลดค่าทั้งหมดจาก CharacterSO เข้าสู่ตัวแปร runtime
    /// </summary>
    public void LoadFromSO()
    {
        if (characterData == null)
        {
            Debug.LogWarning($"[PlayerStatus] {gameObject.name}: ไม่ได้ Assign CharacterSO!", this);
            return;
        }

        _icon        = characterData.chaIcon;
        _id          = characterData.chaId;
        _chaName     = characterData.chaName;
        _maxHp       = characterData.chaBaseHp;
        _currentHp   = characterData.chaBaseHp;   // เริ่มต้นเต็ม HP
        _baseDamage  = characterData.chaBaseDmg;
        _baseDefense = characterData.chaBaseDfs;
        _meleeSpeed  = characterData.meleeSpeed;
        _walkSpeed   = characterData.walkSpeed;

        Debug.Log($"[PlayerStatus] {gameObject.name}: โหลด CharacterSO '{_chaName}' สำเร็จ " +
                  $"(HP:{_maxHp} / DMG:{_baseDamage} / DEF:{_baseDefense})");
    }

    /// <summary>
    /// รับ Damage — ลด HP และ clamp ไม่ให้ติดลบ
    /// </summary>
    public void TakeDamage(float dmg)
    {
        _currentHp = Mathf.Max(0f, _currentHp - dmg);
        Debug.Log($"[PlayerStatus] {gameObject.name} HP: {_currentHp}/{_maxHp}");
        
        // Record damage received in chess mode
        DungeonGame.DamageTracker.Instance?.RecordDamageReceived("Enemy", CharaName, dmg);
    }

    /// <summary>
    /// ฟื้น HP — clamp ไม่เกิน MaxHp
    /// </summary>
    public void Heal(float amount)
    {
        _currentHp = Mathf.Min(_maxHp, _currentHp + amount);
    }

    /// <summary>
    /// เช็คว่า HP หมดแล้วหรือยัง
    /// </summary>
    public bool IsDead() => _currentHp <= 0f;
}
