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
