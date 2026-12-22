using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// จัดการการโจมตีของ Player piece
/// ดึง base damage จาก PlayerStatus และรับ AttackStyle แบบ Chess piece
/// </summary>
public class AttackManager : MonoBehaviour
{
    // ─── Attack Style Enum ──────────────────────────────────────────────────

    /// <summary>
    /// รูปแบบการโจมตีที่อิงจากหมากรุก
    /// </summary>
    public enum AttackStyle
    {
        Pawn,    // โจมตีแนวทแยง 1 ช่อง (ไปข้างหน้า)
        Rook,    // โจมตีแนวตรง แนวนอน/แนวตั้ง ไม่จำกัดช่อง
        Bishop,  // โจมตีแนวทแยง ไม่จำกัดช่อง
        Knight,  // โจมตีรูป L (2+1 ช่อง) ข้ามผ่านได้
        Queen,   // โจมตีทุกทิศทาง ไม่จำกัดช่อง
        King,    // โจมตีรอบตัว 1 ช่อง
    }

    // ─── Inspector Fields ───────────────────────────────────────────────────

    [Header("References")]
    [Tooltip("อ้างอิง PlayerStatus เพื่อดึง base damage — ถ้าว่างจะ auto-find บน GameObject เดียวกัน")]
    public PlayerStatus_chess playerStatus_Chess;

    [Header("Attack Style")]
    [Tooltip("เลือกสไตล์การโจมตีแบบหมากรุก")]
    public AttackStyle attackStyle = AttackStyle.Pawn;

    [Header("Damage Modifier")]
    [Tooltip("ตัวคูณ damage เพิ่มเติม (1 = ไม่มีผล, 1.5 = +50%)")]
    public float damageMultiplier = 1f;

    [Tooltip("ค่า flat bonus ที่บวกเพิ่มหลังจากคูณแล้ว")]
    public float damageBonus = 0f;

    [Header("Ranged Normal Attack")]
    [Tooltip("โจมตีปกติเป็นการยิงกระสุนตามแนว attackStyle")]
    public bool rangedNormalAttack = false;

    [Tooltip("Prefab กระสุน ว่าง = ก้อนสี่เหลี่ยมสีเหลือง")]
    public GameObject projectilePrefab;

    [Tooltip("ความเร็วกระสุน ช่อง/วินาที")]
    public float projectileSpeed = 12f;

    // ─── Read-only Info ─────────────────────────────────────────────────────

    [Header("Debug Info (อ่านอย่างเดียว)")]
    [SerializeField] private float _finalDamage;
    [SerializeField] private string _attackerName;

    // ─── Lifecycle ──────────────────────────────────────────────────────────

    private void Awake()
    {
        if (playerStatus_Chess == null)
            playerStatus_Chess = GetComponent<PlayerStatus_chess>();

        if (playerStatus_Chess == null)
            Debug.LogWarning($"[AttackManager] {gameObject.name}: ไม่พบ PlayerStatus บน GameObject นี้!", this);
    }

    private void Start()
    {
        RefreshInfo();
    }

    // ─── Public API ─────────────────────────────────────────────────────────

    /// <summary>
    /// คำนวณ total damage จาก base damage ของ PlayerStatus × multiplier + bonus
    /// </summary>
    public float GetFinalDamage()
    {
        if (playerStatus_Chess == null) return 0f;

        float baseDmg = playerStatus_Chess.BaseDamage;
        _finalDamage = (baseDmg * damageMultiplier) + damageBonus;
        return _finalDamage;
    }

    /// <summary>
    /// คืน attacker name จาก PlayerStatus (chaName) หรือ gameObject.name ถ้าไม่มี CharacterSO
    /// </summary>
    public string GetAttackerName()
    {
        if (playerStatus_Chess != null && !string.IsNullOrEmpty(playerStatus_Chess.CharaName))
            _attackerName = playerStatus_Chess.CharaName;
        else
            _attackerName = gameObject.name;

        return _attackerName;
    }

    /// <summary>
    /// ส่งคืน payload ครบชุด: damage สุดท้าย, ชื่อผู้โจมตี, และ style ที่เลือก
    /// เหมาะสำหรับส่งต่อไปให้ระบบ combat อื่น ๆ
    /// </summary>
    public AttackPayload PrepareAttack()
    {
        return new AttackPayload
        {
            attackerName  = GetAttackerName(),
            finalDamage   = GetFinalDamage(),
            style         = attackStyle,
        };
    }

    /// <summary>
    /// รีเฟรช debug info ใน Inspector
    /// </summary>
    public void RefreshInfo()
    {
        GetFinalDamage();
        GetAttackerName();
    }

    // ─── Style Description ───────────────────────────────────────────────────

    /// <summary>
    /// คำอธิบายสั้น ๆ ของ AttackStyle ที่เลือก
    /// </summary>
    public string GetStyleDescription()
    {
        return attackStyle switch
        {
            AttackStyle.Pawn   => "โจมตีแนวทแยง 1 ช่อง (เดินไปข้างหน้า)",
            AttackStyle.Rook   => "โจมตีแนวตรง ไม่จำกัดช่อง",
            AttackStyle.Bishop => "โจมตีแนวทแยง ไม่จำกัดช่อง",
            AttackStyle.Knight => "โจมตีรูป L ข้ามผ่านตัวอื่นได้",
            AttackStyle.Queen  => "โจมตีทุกทิศทาง ไม่จำกัดช่อง",
            AttackStyle.King   => "โจมตีรอบตัว 1 ช่อง",
            _                  => "ไม่ทราบ style",
        };
    }

    // ─── Enemy Detection & Highlight ────────────────────────────────────────
    
    private TileBase _enemyHighlightTile;

    /// <summary>
    /// ตรวจหา Enemy ในระยะโจมตีและเปลี่ยนสี Highlight ของช่องที่มี Enemy เป็นสีเขียว
    /// </summary>
    public void HighlightEnemiesInAttackRange(ChessPieceManager manager, Vector2Int casterCell, bool isPlayerPiece, Vector2Int[] offsets = null)
    {
        if (manager == null || manager.highlightTilemap == null) return;

        if (offsets == null) offsets = manager.GetAttackStyleOffsets(attackStyle);
        if (offsets == null || offsets.Length == 0) return;

        if (_enemyHighlightTile == null)
        {
            _enemyHighlightTile = CreateColorTile(Color.green);
        }

        foreach (var offset in offsets)
        {
            Vector2Int target = casterCell + offset;
            if (!manager.IsInsideBoard(target)) continue;

            ChessPiece piece = manager.GetPieceAt(target);
            if (piece != null && piece.isPlayerPiece != isPlayerPiece)
            {
                // เปลี่ยน Tile สีเป็นสีเขียวบนช่องที่มี Enemy
                manager.highlightTilemap.SetTile(new Vector3Int(target.x, target.y, 0), _enemyHighlightTile);
            }
        }
    }

    private TileBase CreateColorTile(Color color)
    {
        Texture2D tex = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
        tex.SetPixels(pixels);
        tex.Apply();

        Sprite spr = Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64);

        var tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = spr;
        tile.color = Color.white;
        return tile;
    }
}

// ─── Attack Payload (Data Transfer Object) ──────────────────────────────────

/// <summary>
/// ข้อมูลการโจมตีที่ส่งต่อไปยังระบบ combat
/// </summary>
[System.Serializable]
public class AttackPayload
{
    public string                       attackerName;
    public float                        finalDamage;
    public AttackManager.AttackStyle    style;
}
