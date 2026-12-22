using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// เอฟเฟกต์ Tornado สำหรับ Skill 2 ของ Sword
/// - เล่น animation จาก sprite frames ที่ตำแหน่ง caster (King หมุนตัวเป็นพายุ)
/// - ซ่อน sprite ของ caster ระหว่างเล่น animation
/// - ทำดาเมจต่อเนื่องทุก frame ต่อศัตรูในระยะ
/// - คืน sprite ของ caster เมื่อ animation จบ
/// </summary>
public class TornadoSkillEffect : MonoBehaviour
{
    [Header("Animation Frames")]
    [Tooltip("Sprite frames ของ tornado (เรียงจาก 0 ถึง frame สุดท้าย)")]
    public Sprite[] tornadoFrames;

    [Tooltip("ความเร็วในการเล่น animation (frames per second)")]
    public float frameRate = 15f;

    [Header("Damage Settings")]
    [Tooltip("ดาเมจต่อ frame (จะถูก override จาก skill damage ถ้าตั้งค่าไว้)")]
    public float damagePerFrame = 5f;

    [Tooltip("ระยะโจมตี (offset จากตัว caster) — ถ้าว่างจะใช้จาก SkillDatabaseSO")]
    public Vector2Int[] attackRange;

    [Header("References (Auto-assigned)")]
    [Tooltip("Caster ที่ใช้ skill นี้")]
    public GameObject caster;

    [Tooltip("ChessPieceManager สำหรับหาศัตรูในระยะ")]
    public ChessPieceManager pieceManager;

    [Tooltip("SkillDatabaseSO ของ skill นี้ (สำหรับอ่าน attackRange)")]
    public SkillDatabaseSO skillData;

    private SpriteRenderer spriteRenderer;
    private SpriteRenderer[] casterRenderers;
    private bool[] casterRenderersState;
    private ChessPiece casterPiece;
    private int currentFrame = 0;
    private float frameTimer = 0f;
    private bool isPlaying = false;
    private HashSet<ChessPiece> damagedThisFrame = new HashSet<ChessPiece>();
    private List<Vector2Int> deadPieces = new List<Vector2Int>();

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (tornadoFrames == null || tornadoFrames.Length == 0)
        {
            Debug.LogError("[TornadoSkillEffect] ไม่มี tornado frames! กรุณา assign sprites ใน Inspector");
            Destroy(gameObject);
            return;
        }

        // หา ChessPieceManager ถ้าไม่ได้ assign
        if (pieceManager == null)
            pieceManager = FindFirstObjectByType<ChessPieceManager>();

        // หา ChessPiece ของ caster
        if (caster != null)
            casterPiece = caster.GetComponent<ChessPiece>();

        // ใช้ attackRange จาก skillData ถ้าไม่ได้ตั้งค่าไว้
        if ((attackRange == null || attackRange.Length == 0) && skillData != null)
            attackRange = skillData.attackRange;

        // ซ่อน sprite ของ caster
        HideCasterSprite();

        // เริ่มเล่น animation
        StartAnimation();
    }

    private void Update()
    {
        if (!isPlaying) return;

        frameTimer += Time.deltaTime;
        float frameDuration = 1f / frameRate;

        if (frameTimer >= frameDuration)
        {
            frameTimer -= frameDuration;
            NextFrame();
        }
    }

    private void StartAnimation()
    {
        isPlaying = true;
        currentFrame = 0;
        frameTimer = 0f;

        if (tornadoFrames.Length > 0)
            spriteRenderer.sprite = tornadoFrames[0];

        // ทำดาเมจ frame แรก
        DealDamageToEnemiesInRange();
    }

    private void NextFrame()
    {
        currentFrame++;

        if (currentFrame >= tornadoFrames.Length)
        {
            // Animation จบ
            EndAnimation();
            return;
        }

        // เปลี่ยน sprite
        spriteRenderer.sprite = tornadoFrames[currentFrame];

        // ทำดาเมจทุก frame
        DealDamageToEnemiesInRange();
    }

    private void DealDamageToEnemiesInRange()
    {
        if (pieceManager == null || casterPiece == null) return;
        if (attackRange == null || attackRange.Length == 0) return;

        damagedThisFrame.Clear();
        deadPieces.Clear();

        foreach (var offset in attackRange)
        {
            Vector2Int targetCell = casterPiece.cell + offset;
            ChessPiece target = pieceManager.GetPieceAt(targetCell);

            // ตรวจสอบว่าเป็นศัตรู และยังไม่ได้โดนดาเมจใน frame นี้
            if (target != null && target.isPlayerPiece != casterPiece.isPlayerPiece && !damagedThisFrame.Contains(target))
            {
                ApplyDamage(target);
                damagedThisFrame.Add(target);
            }
        }

        // ลบมอนสเตอร์ที่ตายทีเดียว (หลังจากทำ damage หมดแล้ว)
        foreach (var cell in deadPieces)
        {
            pieceManager.RemovePiece(cell);
        }
    }

    private void ApplyDamage(ChessPiece target)
    {
        if (target == null) return;

        float damage = damagePerFrame;

        // ถ้ามี skillData ให้คำนวณดาเมจจาก caster base damage
        if (skillData != null && caster != null)
        {
            AttackManager atk = caster.GetComponent<AttackManager>();
            if (atk != null && atk.playerStatus_Chess != null)
            {
                float baseDmg = atk.playerStatus_Chess.BaseDamage;
                // ดาเมจต่อ frame = (base × multiplier + bonus) / จำนวน frames
                float totalDamage = (baseDmg * skillData.skillDamageMultiplier) + skillData.skillDamageBonus;
                damage = totalDamage / tornadoFrames.Length;
            }
        }

        // ลดเลือด
        MonsterHealthBar mhb = target.GetComponent<MonsterHealthBar>();
        MonsterStatus targetStatus = target.GetComponent<MonsterStatus>();

        if (mhb != null)
        {
            float actualDamage = targetStatus != null ? targetStatus.ApplyDefense(damage) : damage;
            mhb.takingDamage(actualDamage);

            // ตรวจสอบว่าตายหรือไม่
            if (mhb.healthAmount <= 0)
            {
                // เก็บ cell ไว้ลบทีหลัง (ไม่เล่น hit effect เพื่อกันสีแดงค้าง)
                deadPieces.Add(target.cell);
            }
            else
            {
                // เล่น hit effect เฉพาะตอนยังไม่ตาย
                CombatEffect.PlayHit(pieceManager, target.gameObject);
            }
        }
        else
        {
            // กรณีเป็น player (ไม่น่าจะเกิดแต่ safe)
            HealthManager hm = target.GetComponent<HealthManager>();
            if (hm != null)
            {
                hm.takingDamage(damage);
                if (hm.healthAmount <= 0)
                {
                    deadPieces.Add(target.cell);
                }
                else
                {
                    CombatEffect.PlayHit(pieceManager, target.gameObject);
                }
            }
        }
    }

    private void EndAnimation()
    {
        isPlaying = false;

        // คืน sprite ของ caster
        RestoreCasterSprite();

        // ทำลายตัวเอง
        Destroy(gameObject);
    }

    private void HideCasterSprite()
    {
        if (caster == null) return;

        // เก็บสถานะและซ่อน renderers ของ caster
        casterRenderers = caster.GetComponentsInChildren<SpriteRenderer>(true);
        casterRenderersState = new bool[casterRenderers.Length];

        for (int i = 0; i < casterRenderers.Length; i++)
        {
            casterRenderersState[i] = casterRenderers[i].enabled;
            casterRenderers[i].enabled = false;
        }
    }

    private void RestoreCasterSprite()
    {
        if (casterRenderers == null || casterRenderersState == null) return;

        for (int i = 0; i < casterRenderers.Length; i++)
        {
            if (casterRenderers[i] != null)
                casterRenderers[i].enabled = casterRenderersState[i];
        }
    }

    private void OnDestroy()
    {
        // คืน sprite ของ caster ถ้ายังไม่ได้คืน
        RestoreCasterSprite();
    }

    /// <summary>
    /// สร้าง Tornado effect ที่ตำแหน่ง caster
    /// </summary>
    public static TornadoSkillEffect Create(
        GameObject caster,
        ChessPieceManager manager,
        SkillDatabaseSO skill,
        Sprite[] frames,
        float frameRate = 15f)
    {
        if (caster == null) return null;

        GameObject effectObj = new GameObject("TornadoEffect");
        effectObj.transform.position = caster.transform.position;

        TornadoSkillEffect effect = effectObj.AddComponent<TornadoSkillEffect>();
        effect.caster = caster;
        effect.pieceManager = manager;
        effect.skillData = skill;
        effect.tornadoFrames = frames;
        effect.frameRate = frameRate;

        // ตั้ง sorting order ให้สูงกว่า caster
        SpriteRenderer sr = effectObj.GetComponent<SpriteRenderer>();
        if (sr == null) sr = effectObj.AddComponent<SpriteRenderer>();
        
        SpriteRenderer casterSr = caster.GetComponentInChildren<SpriteRenderer>();
        if (casterSr != null)
        {
            sr.sortingLayerID = casterSr.sortingLayerID;
            sr.sortingOrder = casterSr.sortingOrder + 1;
        }

        return effect;
    }
}
