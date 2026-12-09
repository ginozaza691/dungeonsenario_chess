using System.Collections.Generic;
using UnityEngine;

// ─────────────────────────────────────────
//  ข้อมูล Piece แต่ละตัวที่ต้องการ Spawn (ฝ่ายผู้เล่น — มี isPlayer ให้เลือก)
// ─────────────────────────────────────────
[System.Serializable]
public class PieceSpawnEntry
{
    [Tooltip("Prefab ของ Piece ที่ต้องการ Spawn")]
    public GameObject prefab;

    [Tooltip("ตำแหน่ง X บนกระดาน (0 = ซ้ายสุด, 7 = ขวาสุด)")]
    public int cellX = 0;

    [Tooltip("ตำแหน่ง Y บนกระดาน (0 = ล่างสุด, 7 = บนสุด)")]
    public int cellY = 0;

    [Tooltip("true = ฝ่ายผู้เล่น, false = ฝ่ายศัตรู")]
    public bool isPlayer = true;

    [Tooltip("ประเภท Piece")]
    public PieceType pieceType = PieceType.Pawn;
}

// ─────────────────────────────────────────
//  ข้อมูล Piece ฝ่ายศัตรูโดยเฉพาะ (ไม่มี isPlayer — เป็นศัตรูเสมอ)
// ─────────────────────────────────────────
[System.Serializable]
public class EnemySpawnEntry
{
    [Tooltip("Prefab ของ Piece ศัตรูที่ต้องการ Spawn")]
    public GameObject prefab;

    [Tooltip("ตำแหน่ง X บนกระดาน (0 = ซ้ายสุด, 7 = ขวาสุด)")]
    public int cellX = 0;

    [Tooltip("ตำแหน่ง Y บนกระดาน (0 = ล่างสุด, 7 = บนสุด)")]
    public int cellY = 0;

    [Tooltip("ประเภท Piece")]
    public PieceType pieceType = PieceType.Pawn;
}

/// <summary>
/// Script สำหรับวาง Piece เริ่มต้นลงบนกระดาน
/// กำหนดตำแหน่ง + Prefab + ฝ่ายได้เองใน Inspector ผ่าน Piece Spawn List
/// </summary>
public class ChessSetup : MonoBehaviour
{
    [Header("อ้างอิง Manager")]
    public ChessPieceManager pieceManager;

    [Header("Group Container (Parent สำหรับ Spawn)")]
    [Tooltip("GameObject ที่จะเป็น parent ของ Player Pieces ทุกตัวที่ Spawn")]
    public Transform playerGroup;

    [Tooltip("GameObject ที่จะเป็น parent ของ Enemy Pieces ทุกตัวที่ Spawn")]
    public Transform enemyGroup;

    [Header("รายการ Piece ฝ่ายผู้เล่น ที่ต้องการ Spawn")]
    [Tooltip("เพิ่ม Entry แล้วกำหนด Prefab + ตำแหน่ง + ประเภทได้เลย (isPlayer = true เสมอในลิสต์นี้)")]
    public List<PieceSpawnEntry> pieceSpawnList = new List<PieceSpawnEntry>();

    [Header("รายการ Piece ฝ่ายศัตรู ที่ต้องการ Spawn")]
    [Tooltip("เพิ่ม Entry แล้วกำหนด Prefab + ตำแหน่ง + ประเภทได้เลย (isPlayer = false เสมอในลิสต์นี้)")]
    public List<EnemySpawnEntry> enemySpawnList = new List<EnemySpawnEntry>();

    [Header("ตั้งค่าเริ่มต้น (Default Setup)")]
    [Tooltip("ถ้าเปิด และทั้ง pieceSpawnList กับ enemySpawnList ว่างเปล่า จะใช้ตำแหน่ง Default แทน")]
    public bool useDefaultSetupIfEmpty = true;

    [Tooltip("Prefab ฝ่ายผู้เล่น — ใช้กับ Default Setup เท่านั้น")]
    public GameObject defaultPlayerPrefab;

    [Tooltip("Prefab ฝ่ายศัตรู — ใช้กับ Default Setup เท่านั้น")]
    public GameObject defaultEnemyPrefab;

    // ─────────────────────────────────────────

    void Start()
    {
        if (pieceManager == null)
        {
            // Auto-find ChessPieceManager ถ้าไม่ได้ Assign
            pieceManager = FindFirstObjectByType<ChessPieceManager>();
            if (pieceManager == null)
            {
                Debug.LogError("[ChessSetup] ไม่พบ ChessPieceManager ในฉาก!");
                return;
            }
            Debug.Log("[ChessSetup] Auto-found ChessPieceManager");
        }

        bool hasPlayerList = pieceSpawnList != null && pieceSpawnList.Count > 0;
        bool hasEnemyList  = enemySpawnList  != null && enemySpawnList.Count  > 0;

        if (hasPlayerList || hasEnemyList)
        {
            // ── มีรายการใดรายการหนึ่งอยู่ → Spawn ทั้งสองฝ่าย ──
            if (hasPlayerList) SpawnFromList();
            if (hasEnemyList)  SpawnEnemyList();
        }
        else if (useDefaultSetupIfEmpty)
        {
            // ── ทั้งสองลิสต์ว่าง → ใช้ Default ──
            SetupDefaultBoard();
        }
        else
        {
            Debug.LogWarning("[ChessSetup] pieceSpawnList และ enemySpawnList ว่างเปล่า และไม่ได้เปิด useDefaultSetupIfEmpty");
        }

        // ลงทะเบียนตัวละครผู้เล่นที่ spawn แล้วกับ playerSwich + เริ่ม health bar
        RegisterPlayersAfterSpawn();
    }

    private void RegisterPlayersAfterSpawn()
    {
        if (playerGroup == null || playerSwich.Instance == null) return;

        var ps = playerSwich.Instance;
        ps.partyMembers.Clear();
        foreach (Transform child in playerGroup)
            ps.partyMembers.Add(child.gameObject);

        ps.countplayer = ps.partyMembers.Count;

        if (ps.countplayer > 0)
        {
            ps.player = ps.partyMembers[0];
            ps.playerMovement = ps.player.GetComponent<PlayerMovement>();
            ps.playerAttack = ps.player.GetComponent<playerAttack>();
            ps.playerTranform = ps.player.transform;
        }
        if (ps.countplayer > 1)
        {
            ps.player1 = ps.partyMembers[1];
            ps.playerMovement1 = ps.player1.GetComponent<PlayerMovement>();
            ps.playerAttack1 = ps.player1.GetComponent<playerAttack>();
            ps.playerTranform1 = ps.player1.transform;
        }
        if (ps.countplayer > 2)
        {
            ps.player2 = ps.partyMembers[2];
            ps.playerMovement2 = ps.player2.GetComponent<PlayerMovement>();
            ps.playerAttack2 = ps.player2.GetComponent<playerAttack>();
            ps.playerTranform2 = ps.player2.transform;
        }
        if (ps.countplayer > 3)
        {
            ps.player3 = ps.partyMembers[3];
            ps.playerMovement3 = ps.player3.GetComponent<PlayerMovement>();
            ps.playerAttack3 = ps.player3.GetComponent<playerAttack>();
            ps.playerTranform3 = ps.player3.transform;
        }

        // เริ่ม health bar
        if (HealthPotionManager.Instance != null)
            HealthPotionManager.Instance.maxHealthUpdate();

        // เชื่อม health bar + portrait กับ pieces ที่ spawn
        SetupHealthUI();
    }

    private void SetupHealthUI()
    {
        var info = FindFirstObjectByType<infoUIsc>();
        var ingameUI = info != null ? info.transform : null;
        if (ingameUI == null) return;

        // --- portraits ---
        var playerPortrait = ingameUI.Find("Playerpotail")?.GetComponent<charecterpotail>();
        var enemyPortrait  = ingameUI.Find("Enemypotail")?.GetComponent<charecterpotail>();

        // --- reparent health bars ---
        ReparentHealthBars(ingameUI, "Playerhealthbar", playerPortrait, playerGroup, true);
        ReparentHealthBars(ingameUI, "Enemyhealthbar",  enemyPortrait,  enemyGroup,  false);
    }

    private void ReparentHealthBars(Transform ingameUI, string barContainerName,
        charecterpotail portrait, Transform group, bool isPlayer)
    {
        // Borders อาจอยู่ใต้ portrait แล้ว (scene edit) หรืออยู่ใน container เดิม (runtime reparent)
        // หา Borders จาก portrait slots ก่อน ถ้าไม่เจอค่อยหาจาก container
        if (portrait == null || group == null) return;

        // หา Borders: อาจอยู่ใต้ portrait slots แล้ว (scene edit) หรือยังอยู่ใน container
        var container = ingameUI.Find(barContainerName);
        Transform[] borders = new Transform[4];
        for (int i = 0; i < 4 && i < portrait.SlotCount; i++)
        {
            var slot = portrait.GetSlotRoot(i);
            if (slot != null)
            {
                // หา Border ที่อยู่ใต้ slot แล้ว (scene edit)
                var existing = slot.transform.Find($"Border ({i + 1})");
                if (existing != null) { borders[i] = existing; continue; }
            }
            // fallback: ดึงจาก container เดิม
            if (container != null && i < container.childCount)
                borders[i] = container.GetChild(i);
        }

        int pieceIdx = 0;
        foreach (Transform child in group)
        {
            if (pieceIdx >= 4 || pieceIdx >= portrait.SlotCount) break;

            // set icon
            Sprite icon = null;
            if (isPlayer)
            {
                var status = child.GetComponent<PlayerStatus_chess>();
                if (status != null) icon = status.Icon;
            }
            else
            {
                var ms = child.GetComponent<MonsterStatus>();
                if (ms != null) icon = ms.monsterIcon;
                if (icon == null) icon = ms?.monsterSO?.monsterIcon;
            }
            portrait.SetIcon(pieceIdx, icon);

            // ถ้า Border ยังไม่อยู่ใต้ portrait → reparent
            var slotRoot = portrait.GetSlotRoot(pieceIdx);
            if (slotRoot == null || borders[pieceIdx] == null) { pieceIdx++; continue; }

            var border = borders[pieceIdx];
            if (border.parent != slotRoot.transform)
            {
                border.SetParent(slotRoot.transform, false);
                var le = border.gameObject.GetComponent<UnityEngine.UI.LayoutElement>();
                if (le == null) le = border.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
                le.ignoreLayout = true;
            }

            // ตั้ง RectTransform
            var rt = border.GetComponent<RectTransform>();
            rt.localScale = Vector3.one;
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.anchoredPosition = new Vector2(0, -4f);
            rt.sizeDelta = new Vector2(0, 10f);

            var healthTr = border.Find("health");
            if (healthTr != null)
            {
                var hrt = healthTr.GetComponent<RectTransform>();
                hrt.localScale = Vector3.one;
                hrt.anchorMin = Vector2.zero;
                hrt.anchorMax = Vector2.one;
                hrt.offsetMin = Vector2.zero;
                hrt.offsetMax = Vector2.zero;
            }

            // bind piece ให้ setHealthBar
            var shb = border.GetComponent<setHealthBar>();
            if (shb != null)
            {
                if (isPlayer)
                {
                    var hm = child.GetComponent<HealthManager>();
                    if (hm != null) shb.Bind(hm);
                }
                else
                {
                    var mhb = child.GetComponent<MonsterHealthBar>();
                    if (mhb != null) shb.Bind(mhb);
                }
            }
            pieceIdx++;
        }

        // ซ่อน slot ที่ไม่ได้ใช้
        for (int i = pieceIdx; i < portrait.SlotCount; i++)
            portrait.HideSlot(i);

        // ซ่อน container เดิม
        container.gameObject.SetActive(false);
    }

    // ─────────────────────────────────────────
    //  Spawn ฝ่ายผู้เล่น จาก pieceSpawnList
    // ─────────────────────────────────────────

    private void SpawnFromList()
    {
        int spawned = 0;
        foreach (var entry in pieceSpawnList)
        {
            if (entry.prefab == null)
            {
                Debug.LogWarning($"[ChessSetup] Player Entry ที่ ({entry.cellX},{entry.cellY}) ไม่มี Prefab — ข้ามไป");
                continue;
            }

            ChessPiece p = pieceManager.PlacePiece(entry.prefab, entry.cellX, entry.cellY, entry.isPlayer);
            if (p != null)
            {
                p.pieceType = entry.pieceType;

                // Re-parent ไปยัง group ที่กำหนด
                Transform group = entry.isPlayer ? playerGroup : enemyGroup;
                if (group != null) p.transform.SetParent(group, worldPositionStays: true);

                spawned++;
                Debug.Log($"[ChessSetup] Spawn {entry.pieceType} ที่ ({entry.cellX},{entry.cellY}) ฝ่าย: {(entry.isPlayer ? "ผู้เล่น" : "ศัตรู")}");
            }
        }
        Debug.Log($"[ChessSetup] Spawn ฝ่ายผู้เล่นเสร็จ {spawned}/{pieceSpawnList.Count} ตัว");

        // อัปเดต UI stamina point ให้แสดงเฉพาะผู้เล่นที่มีตัวละครจริง
        StaminaPoint.Instance?.RefreshVisibility();
    }

    // ─────────────────────────────────────────
    //  Spawn ฝ่ายศัตรู จาก enemySpawnList
    // ─────────────────────────────────────────

    private void SpawnEnemyList()
    {
        int spawned = 0;
        foreach (var entry in enemySpawnList)
        {
            if (entry.prefab == null)
            {
                Debug.LogWarning($"[ChessSetup] Enemy Entry ที่ ({entry.cellX},{entry.cellY}) ไม่มี Prefab — ข้ามไป");
                continue;
            }

            // isPlayer = false เสมอ เพราะเป็น enemySpawnList
            ChessPiece p = pieceManager.PlacePiece(entry.prefab, entry.cellX, entry.cellY, isPlayer: false);
            if (p != null)
            {
                p.pieceType = entry.pieceType;

                // Re-parent ไปยัง enemyGroup
                if (enemyGroup != null) p.transform.SetParent(enemyGroup, worldPositionStays: true);

                spawned++;
                Debug.Log($"[ChessSetup] Spawn Enemy {entry.pieceType} ที่ ({entry.cellX},{entry.cellY})");
            }
        }
        Debug.Log($"[ChessSetup] Spawn ฝ่ายศัตรูเสร็จ {spawned}/{enemySpawnList.Count} ตัว");
    }

    // ─────────────────────────────────────────
    //  Default Setup (ใช้เมื่อทั้งสองลิสต์ว่าง)
    // ─────────────────────────────────────────

    private void SetupDefaultBoard()
    {
        if (defaultPlayerPrefab == null || defaultEnemyPrefab == null)
        {
            Debug.LogWarning("[ChessSetup] ยังไม่ได้ Assign defaultPlayerPrefab / defaultEnemyPrefab!");
            return;
        }

        // ── ผู้เล่น (แถวล่าง, y=1) ──
        PlacePlayer(defaultPlayerPrefab, 2, 1, PieceType.Pawn);
        PlacePlayer(defaultPlayerPrefab, 3, 1, PieceType.Pawn);
        PlacePlayer(defaultPlayerPrefab, 4, 1, PieceType.Pawn);
        PlacePlayer(defaultPlayerPrefab, 5, 1, PieceType.Pawn);

        // ── ศัตรู (แถวบน, y=6) ──
        PlaceEnemy(defaultEnemyPrefab, 2, 6, PieceType.Pawn);
        PlaceEnemy(defaultEnemyPrefab, 3, 6, PieceType.Pawn);
        PlaceEnemy(defaultEnemyPrefab, 4, 6, PieceType.Pawn);
        PlaceEnemy(defaultEnemyPrefab, 5, 6, PieceType.Pawn);

        Debug.Log("[ChessSetup] ใช้ Default Setup (8 Pawn)");

        // อัปเดต UI stamina point ให้แสดงเฉพาะผู้เล่นที่มีตัวละครจริง
        StaminaPoint.Instance?.RefreshVisibility();
    }

    // ─────────────────────────────────────────
    //  Helper
    // ─────────────────────────────────────────

    private ChessPiece PlacePlayer(GameObject prefab, int x, int y, PieceType type)
    {
        ChessPiece p = pieceManager.PlacePiece(prefab, x, y, isPlayer: true);
        if (p != null)
        {
            p.pieceType = type;
            if (playerGroup != null) p.transform.SetParent(playerGroup, worldPositionStays: true);
        }
        return p;
    }

    private ChessPiece PlaceEnemy(GameObject prefab, int x, int y, PieceType type)
    {
        ChessPiece p = pieceManager.PlacePiece(prefab, x, y, isPlayer: false);
        if (p != null)
        {
            p.pieceType = type;
            if (enemyGroup != null) p.transform.SetParent(enemyGroup, worldPositionStays: true);
        }
        return p;
    }

    // ─────────────────────────────────────────
    //  Public API
    // ─────────────────────────────────────────

    /// <summary>
    /// วาง Piece เพิ่มเติมจากภายนอก (เรียกจาก Script อื่นได้)
    /// </summary>
    public ChessPiece AddPiece(GameObject prefab, int x, int y, bool isPlayer, PieceType type = PieceType.Custom)
    {
        ChessPiece p = pieceManager.PlacePiece(prefab, x, y, isPlayer);
        if (p != null)
        {
            p.pieceType = type;
            Transform group = isPlayer ? playerGroup : enemyGroup;
            if (group != null) p.transform.SetParent(group, worldPositionStays: true);

            // อัปเดต UI stamina point ให้แสดงเฉพาะผู้เล่นที่มีตัวละครจริง
            if (isPlayer) StaminaPoint.Instance?.RefreshVisibility();
        }
        return p;
    }

    /// <summary>
    /// Spawn จาก PieceSpawnEntry โดยตรง (เรียกจากภายนอกได้)
    /// </summary>
    public ChessPiece AddPieceFromEntry(PieceSpawnEntry entry)
    {
        if (entry == null || entry.prefab == null) return null;
        return AddPiece(entry.prefab, entry.cellX, entry.cellY, entry.isPlayer, entry.pieceType);
    }

    /// <summary>
    /// Spawn จาก EnemySpawnEntry โดยตรง (เรียกจากภายนอกได้)
    /// </summary>
    public ChessPiece AddEnemyFromEntry(EnemySpawnEntry entry)
    {
        if (entry == null || entry.prefab == null) return null;
        ChessPiece p = pieceManager.PlacePiece(entry.prefab, entry.cellX, entry.cellY, isPlayer: false);
        if (p != null)
        {
            p.pieceType = entry.pieceType;
            if (enemyGroup != null) p.transform.SetParent(enemyGroup, worldPositionStays: true);
        }
        return p;
    }
}
