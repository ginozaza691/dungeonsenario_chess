using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;

[System.Serializable]
public class WalkablePathEntry
{
    [Tooltip("Prefab ของพื้นที่จะแสดงผล (ถ้าไม่ใส่ จะถือว่าเป็นช่องว่างแต่เดินได้)")]
    public GameObject prefab;

    [Tooltip("ตำแหน่ง X บนกระดาน")]
    public int cellX = 0;

    [Tooltip("ตำแหน่ง Y บนกระดาน")]
    public int cellY = 0;
}

/// <summary>
/// จัดการ GameObject บนกระดาน Chess Tilemap
/// - วาง Piece ลงช่อง
/// - คลิกเลือก Piece
/// - แสดงช่องที่เดินได้ (Highlight)
/// - ย้าย Piece ไปช่องที่เลือก
/// </summary>
public class ChessPieceManager : MonoBehaviour
{
    [Header("อ้างอิง Tilemap")]
    [Tooltip("ลาก chessGround (Tilemap) มาใส่")]
    public Tilemap boardTilemap;

    [Header("Tile สำหรับ Highlight")]
    [Tooltip("Tile สีเขียวแสดงช่องที่เดินได้ — ถ้าไม่ใส่จะสร้างอัตโนมัติ")]
    public TileBase movableTile;
    [Tooltip("Tile สีเหลืองแสดงช่องที่เลือกอยู่ — ถ้าไม่ใส่จะสร้างอัตโนมัติ")]
    public TileBase selectedTile;
    [Tooltip("Tile สีแดงแสดงช่องที่เดินไม่ได้ — ถ้าไม่ใส่จะสร้างอัตโนมัติ")]
    public TileBase unwalkableTile;

    [Header("พื้นที่เดินได้ (Walkable Path)")]
    [Tooltip("ระบุ X, Y ของช่องที่อนุญาตให้เดินได้ พร้อมลาก Prefab บล็อกพื้นมาใส่ (ระบบจะเสกพื้นให้อัตโนมัติ)")]
    public List<WalkablePathEntry> walkablePaths = new List<WalkablePathEntry>();

    [Header("Tilemap แยกสำหรับ Highlight (สร้างอัตโนมัติได้)")]
    [Tooltip("ลาก Tilemap Layer สำหรับแสดง Highlight — ถ้าไม่ใส่จะสร้างอัตโนมัติ")]
    public Tilemap highlightTilemap;

    [Header("ตั้งค่ากระดาน (0,0 = มุมล่างซ้าย)")]
    public int boardMinX = 0;
    public int boardMaxX = 7;
    public int boardMinY = 0;
    public int boardMaxY = 7;

    // เก็บ Piece ที่อยู่แต่ละช่อง key = Vector2Int(x, y)
    private Dictionary<Vector2Int, ChessPiece> pieceMap = new Dictionary<Vector2Int, ChessPiece>();

    // ช่อง + Piece ที่กำลังเลือกอยู่
    private ChessPiece selectedPiece = null;
    private Vector2Int selectedCell;

    // Tile สีที่สร้าง runtime
    private TileBase runtimeMovableTile;
    private TileBase runtimeSelectedTile;
    private TileBase runtimeUnwalkableTile;

    // Attack range highlight tiles (keyed by color hash)
    private Dictionary<Color, TileBase> runtimeAttackTileCache = new Dictionary<Color, TileBase>();
    // เก็บ cells ที่ highlight attack range อยู่ เพื่อ clear แยกได้
    private List<Vector2Int> currentAttackHighlightCells = new List<Vector2Int>();

    // เก็บข้อมูล movement highlight ปัจจุบัน (เพื่อ restore ตอน ClearAttackHighlight)
    // เพราะ attack tile จะเขียนทับ movement tile บนช่องที่ซ้อนกัน — ถ้าไม่คืนค่า
    // ช่องที่เดินได้และอยู่ในระยะ skill จะหายไปทั้งคู่ตอนยกเลิกสกิล
    private bool hasMoveHighlight = false;
    private Vector2Int currentSelectedCell;
    private List<Vector2Int> currentMovableCells = new List<Vector2Int>();
    private List<Vector2Int> currentUnwalkableCells = new List<Vector2Int>();

    /// <summary>
    /// สกิลที่กำลังถูกเลือกอยู่ (set โดย SkillButtonUI ตอนกดเลือกสกิล)
    /// ใช้ใน AttackPiece เพื่อคำนวณดาเมจสกิล = BaseDamage ของ PlayerStatus × skillDamageMultiplier + skillDamageBonus
    /// (null = กำลังโจมตีปกติ → ใช้ดาเมจจาก AttackManager ตามเดิม)
    /// </summary>
    [System.NonSerialized] public SkillDatabaseSO currentSelectedSkill;

    [Header("Slide Animation")]
    [Tooltip("ความเร็วในการสไลด์ (units/sec)")]
    public float slideSpeed = 6f;
    // true ขณะมี piece กำลังสไลด์อยู่ — บล็อก input
    [System.NonSerialized] public bool isSliding;

    private Camera mainCamera;

    // นับลำดับหมากฝ่ายผู้เล่น (0,1,2,3) สำหรับผูกกับ Stamina Point
    private int _playerPieceCounter = 0;

    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null) mainCamera = FindFirstObjectByType<Camera>();

        // Auto-find boardTilemap ถ้าไม่ได้ Assign ใน Inspector
        if (boardTilemap == null)
        {
            // หา Tilemap ที่มีชื่อ "chessGround" ก่อน
            foreach (var tm in FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
            {
                if (tm.name.ToLower().Contains("chessground") || tm.name.ToLower().Contains("chess"))
                {
                    boardTilemap = tm;
                    Debug.Log($"[ChessPieceManager] Auto-found boardTilemap: {tm.name}");
                    break;
                }
            }

            // ถ้ายังไม่เจอ ใช้ Tilemap ตัวแรกที่เจอ
            if (boardTilemap == null)
            {
                boardTilemap = FindFirstObjectByType<Tilemap>();
                if (boardTilemap != null)
                    Debug.Log($"[ChessPieceManager] Auto-found boardTilemap (fallback): {boardTilemap.name}");
                else
                    Debug.LogWarning("[ChessPieceManager] ไม่พบ Tilemap! Piece จะ Spawn ที่ตำแหน่ง fallback");
            }
        }

        // สร้าง Highlight Tilemap อัตโนมัติถ้าไม่ได้ assign
        if (highlightTilemap == null)
        {
            highlightTilemap = CreateHighlightLayer();
        }
        else
        {
            // ตรวจว่า highlightTilemap (assign จาก Inspector) อยู่ใต้ Grid เดียวกับ boardTilemap ไหม
            // ถ้าไม่ cell coordinates จะ map ไปยัง world position ที่ต่างกัน → highlight ผิดตำแหน่ง
            if (boardTilemap != null)
            {
                UnityEngine.Grid boardGrid = boardTilemap.GetComponentInParent<UnityEngine.Grid>();
                UnityEngine.Grid hlGrid   = highlightTilemap.GetComponentInParent<UnityEngine.Grid>();
                if (boardGrid != hlGrid)
                    Debug.LogWarning("[ChessPieceManager] highlightTilemap ไม่ได้อยู่ใต้ Grid เดียวกับ boardTilemap → highlight อาจผิดตำแหน่ง! ให้วาง highlightTilemap ไว้ใต้ Grid เดียวกัน");
            }
        }

        // สร้าง Tile runtime ถ้าไม่ได้ assign ใน Inspector
        if (movableTile == null)
            runtimeMovableTile = CreateColorTile(new Color(0.2f, 0.9f, 0.2f, 0.6f));
        else
            runtimeMovableTile = movableTile;

        if (selectedTile == null)
            runtimeSelectedTile = CreateColorTile(new Color(1f, 0.9f, 0.1f, 0.7f));
        else
            runtimeSelectedTile = selectedTile;

        if (unwalkableTile == null)
            runtimeUnwalkableTile = CreateColorTile(new Color(1f, 0.2f, 0.2f, 0.6f));
        else
            runtimeUnwalkableTile = unwalkableTile;

        // วางบล็อกพื้นจาก walkablePaths
        if (walkablePaths != null)
        {
            foreach (var path in walkablePaths)
            {
                if (path.prefab != null)
                {
                    Vector3 pos = CellToWorld(new Vector2Int(path.cellX, path.cellY));
                    Instantiate(path.prefab, pos, Quaternion.identity, transform);
                }
            }
        }
    }

    void Update()
    {
        if (!isSliding && Input.GetMouseButtonDown(0))
            HandleClick();
    }

    public ChessPiece PlacePiece(GameObject prefabOrObject, int cellX, int cellY, bool isPlayer = true)
    {
        Vector2Int cell = new Vector2Int(cellX, cellY);

        if (!IsInsideBoard(cell))
        {
            Debug.LogWarning($"[ChessPieceManager] ช่อง ({cellX},{cellY}) อยู่นอกกระดาน");
            return null;
        }

        // ถ้าช่องนั้นมี Piece อยู่แล้ว ให้ทำลายก่อน
        if (pieceMap.ContainsKey(cell))
            RemovePiece(cell);

        // คำนวณ World Position จากพิกัด Cell
        Vector3 worldPos = CellToWorld(cell);

        // Instantiate หรือวางตรงๆ
        GameObject obj = Instantiate(prefabOrObject, worldPos, Quaternion.identity, transform);

        // ติด Component ChessPiece เพื่อเก็บข้อมูล
        ChessPiece piece = obj.GetComponent<ChessPiece>();
        if (piece == null)
            piece = obj.AddComponent<ChessPiece>();

        piece.cell = cell;
        piece.isPlayerPiece = isPlayer;
        piece.manager = this;
        piece.hasMovedThisTurn = false;
        piece.hasUsedActionThisTurn = false;

        // หมากฝ่ายผู้เล่นมี mana (ใช้ตอนใช้สกิล) + ค่าชาร์จ ultimate + ลำดับผู้เล่นสำหรับ stamina point
        if (isPlayer)
        {
            if (obj.GetComponent<PlayerMana>() == null)
                obj.AddComponent<PlayerMana>();

            if (obj.GetComponent<UltimateCharge>() == null)
                obj.AddComponent<UltimateCharge>();

            piece.playerIndex = _playerPieceCounter++;
        }
        else
        {
            piece.playerIndex = -1;
        }

        pieceMap[cell] = piece;

        return piece;
    }

    public List<ChessPiece> GetAllPieces()
    {
        return new System.Collections.Generic.List<ChessPiece>(pieceMap.Values);
    }

    /// <summary>
    /// ลบ Piece ออกจากช่อง
    /// </summary>
    public void RemovePiece(Vector2Int cell)
    {
        if (pieceMap.TryGetValue(cell, out ChessPiece piece))
        {
            bool wasPlayer = piece != null && piece.isPlayerPiece;
            if (piece != null) Destroy(piece.gameObject);
            pieceMap.Remove(cell);

            // ถ้าเป็นหมากผู้เล่น → อัปเดต UI stamina point (ซ่อน UI ถ้าไม่เหลือตัวละคร index นั้นแล้ว)
            if (wasPlayer) StaminaPoint.Instance?.RefreshVisibility();
        }
    }

    /// <summary>ย้าย piece + slide โดยไม่มี stamina/turn logic (ใช้กับ knockback)</summary>
    public void ForceMovePiece(ChessPiece piece, Vector2Int targetCell)
    {
        if (piece == null || !IsInsideBoard(targetCell)) return;
        pieceMap.Remove(piece.cell);
        piece.cell = targetCell;
        pieceMap[targetCell] = piece;
        StartCoroutine(SlideCoroutineSimple(piece, CellToWorld(targetCell)));
    }

    /// <summary>
    /// ย้าย Piece ไปช่องใหม่ (ไม่เช็ค Rule — เพียงย้าย)
    /// </summary>
    public void MovePiece(ChessPiece piece, Vector2Int targetCell)
    {
        if (piece == null || !IsInsideBoard(targetCell)) return;

        // หมากผู้เล่นใช้ stamina point ในการเดิน — ถ้าไม่พอให้เดินไม่ได้
        if (piece.isPlayerPiece && StaminaPoint.Instance != null &&
            !StaminaPoint.Instance.CanAfford(piece.playerIndex, 1))
        {
            Debug.Log($"[ChessPieceManager] {piece.name} stamina point ไม่พอ — เดินไม่ได้");
            return;
        }

        // ถ้าช่องปลายทางมี Piece อยู่ให้กำจัดทิ้ง (กิน)
        if (pieceMap.ContainsKey(targetCell))
            RemovePiece(targetCell);

        // อัปเดต Map
        pieceMap.Remove(piece.cell);
        piece.cell = targetCell;
        pieceMap[targetCell] = piece;

        // เคลื่อน GameObject ด้วย slide animation
        ClearHighlight();
        selectedPiece = null;

        Debug.Log($"[ChessPieceManager] ย้าย Piece ไปช่อง {targetCell}");

        Vector3 targetPos = CellToWorld(targetCell);
        Face(piece, targetPos.x - piece.transform.position.x);
        StartCoroutine(SlideCoroutine(piece, targetPos));
    }

    private System.Collections.IEnumerator SlideCoroutine(ChessPiece piece, Vector3 targetPos)
    {
        isSliding = true;
        SetAnim(piece, "walking", true);
        Transform t = piece.transform;
        while (Vector3.Distance(t.position, targetPos) > 0.01f)
        {
            t.position = Vector3.MoveTowards(t.position, targetPos, slideSpeed * Time.deltaTime);
            yield return null;
        }
        t.position = targetPos;
        SetAnim(piece, "walking", false);
        isSliding = false;

        // เดิน 1 ครั้งใช้ stamina point 1 point (เฉพาะหมากฝ่ายผู้เล่น)
        if (piece.isPlayerPiece)
            StaminaPoint.Instance?.RemoveStaminaPoint(piece.playerIndex, 1);

        if (ChessTurnManager.Instance != null)
            ChessTurnManager.Instance.OnPieceMoved(piece);

        // เลือกตัวนั้นใหม่เสมอหลังเดิน: ถ้า stamina เหลือจะโชว์ช่องเดินต่อ, ถ้าหมดก็คงเลือกไว้ใช้สกิล (ไม่มี highlight ช่องเดิน)
        if (piece.isPlayerPiece && !piece.isStunned)
        {
            SelectPiece(piece);
        }
        else
        {
            PieceStateManager.Instance.SetIDLE();
            if (SkillUIManager.Instance != null) SkillUIManager.Instance.HideAll();
        }
    }

    /// <summary>Slide อย่างเดียว ไม่มี logic หลัง (ใช้กับ knockback)</summary>
    private System.Collections.IEnumerator SlideCoroutineSimple(ChessPiece piece, Vector3 targetPos)
    {
        if (piece == null) yield break;
        Transform t = piece.transform;
        // t อาจถูก Destroy ระหว่าง slide (โดนกระเด็นแล้วตายในการตีเดียวกัน)
        while (t != null && Vector3.Distance(t.position, targetPos) > 0.01f)
        {
            t.position = Vector3.MoveTowards(t.position, targetPos, slideSpeed * 1.5f * Time.deltaTime);
            yield return null;
        }
        if (t != null) t.position = targetPos;
    }

    /// <summary>
    /// ดึง Piece ที่อยู่ในช่องนั้น (null ถ้าว่าง)
    /// </summary>
    public ChessPiece GetPieceAt(Vector2Int cell)
    {
        pieceMap.TryGetValue(cell, out ChessPiece piece);
        return piece;
    }

    /// <summary>
    /// แปลงพิกัด Cell เป็น World Position (จุดกลางช่อง)
    /// </summary>
    public Vector3 CellToWorld(Vector2Int cell)
    {
        if (boardTilemap != null)
            return boardTilemap.GetCellCenterWorld(new Vector3Int(cell.x, cell.y, 0));

        // Fallback ถ้าไม่มี Tilemap
        return new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0);
    }

    /// <summary>
    /// แปลง World Position เป็นพิกัด Cell
    /// </summary>
    public Vector2Int WorldToCell(Vector3 worldPos)
    {
        if (boardTilemap != null)
        {
            Vector3Int cell3 = boardTilemap.WorldToCell(worldPos);
            return new Vector2Int(cell3.x, cell3.y);
        }
        return new Vector2Int(Mathf.FloorToInt(worldPos.x), Mathf.FloorToInt(worldPos.y));
    }

    public bool IsInsideBoard(Vector2Int cell)
    {
        return cell.x >= boardMinX && cell.x <= boardMaxX &&
               cell.y >= boardMinY && cell.y <= boardMaxY;
    }

    public bool IsCellEmpty(Vector2Int cell) => !pieceMap.ContainsKey(cell);

    public bool IsWalkablePath(Vector2Int cell)
    {
        if (walkablePaths == null || walkablePaths.Count == 0) return true; // ถ้าไม่ได้ใส่เลย ให้อนุโลมเดินได้หมดตามขนาดกระดาน
        
        foreach (var path in walkablePaths)
        {
            if (path.cellX == cell.x && path.cellY == cell.y)
                return true;
        }
        return false;
    }

    // ─────────────────────────────────────────
    //  Highlight
    // ─────────────────────────────────────────

    /// <summary>
    /// แสดง Highlight บนช่องที่ระบุ (List ของ Vector2Int)
    /// </summary>
    public void ShowHighlight(Vector2Int selected, List<Vector2Int> movableCells, List<Vector2Int> unwalkableCells = null)
    {
        ClearHighlight();

        if (highlightTilemap == null) return;

        // บันทึก state ของ movement highlight ไว้เพื่อ restore ภายหลัง
        hasMoveHighlight = true;
        currentSelectedCell = selected;
        currentMovableCells.Clear();
        if (movableCells != null) currentMovableCells.AddRange(movableCells);
        currentUnwalkableCells.Clear();
        if (unwalkableCells != null) currentUnwalkableCells.AddRange(unwalkableCells);

        // ช่องที่เลือก
        highlightTilemap.SetTile(new Vector3Int(selected.x, selected.y, 0), runtimeSelectedTile);

        // ช่องที่เดินได้
        if (movableCells != null)
        {
            foreach (var cell in movableCells)
                highlightTilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), runtimeMovableTile);
        }

        // ช่องอุปสรรคที่เดินไม่ได้
        if (unwalkableCells != null)
        {
            foreach (var cell in unwalkableCells)
                highlightTilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), runtimeUnwalkableTile);
        }
    }

    /// <summary>
    /// แสดง highlight ช่องเดินของหมาก — ถ้าเดินไม่ได้ (stamina หมด/สตัน) โชว์แค่ช่องที่เลือก คืนจำนวนช่องที่เดินได้
    /// </summary>
    public int ShowMoveHighlight(ChessPiece piece)
    {
        piece.CalculateMoves(out List<Vector2Int> moves, out List<Vector2Int> unwalkable);

        bool canMove = !piece.isStunned;
        if (piece.isPlayerPiece && StaminaPoint.Instance != null &&
            !StaminaPoint.Instance.CanAfford(piece.playerIndex, 1))
            canMove = false;
        if (!canMove) { moves.Clear(); unwalkable?.Clear(); }

        ShowHighlight(piece.cell, moves, unwalkable);
        return moves.Count;
    }

    public void ClearHighlight()
    {
        if (highlightTilemap != null)
            highlightTilemap.ClearAllTiles();
        // Sync attack highlight list เนื่องจาก ClearAllTiles ลบทุก tile รวมถึง attack range
        currentAttackHighlightCells.Clear();

        // เคลียร์ movement highlight state ที่บันทึกไว้
        hasMoveHighlight = false;
        currentMovableCells.Clear();
        currentUnwalkableCells.Clear();

        // ไม่มีหมากถูกเลือกแล้ว → เคลียร์ไฮไลต์ UI ของผู้เล่นที่เคยเลือก
        PlayerUIHighlight.Instance?.ClearHighlight();
    }

    // ─────────────────────────────────────────
    //  Click Handler
    // ─────────────────────────────────────────

    private void HandleClick()
    {
        if (mainCamera == null) return;

        // ถ้าคลิกอยู่บน UI Element (เช่น ปุ่ม Skill) ให้หยุด ไม่ deselect piece
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        if (ChessTurnManager.Instance != null && !ChessTurnManager.Instance.isPlayerTurn) return;

        Vector3 worldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        worldPos.z = 0;
        Vector2Int clickedCell = WorldToCell(worldPos);

        if (!IsInsideBoard(clickedCell))
        {
            // คลิกนอกกระดาน → deselect
            ClearHighlight();
            selectedPiece = null;
            PieceStateManager.Instance.SetIDLE();
            if (SkillUIManager.Instance != null) SkillUIManager.Instance.HideAll();
            return;
        }

        ChessPiece clickedPiece = GetPieceAt(clickedCell);

        if (selectedPiece != null)
        {
            // 1. คลิกช่องเดิม → ยกเลิกเลือก
            if (clickedCell == selectedCell)
            {
                ClearHighlight();
                selectedPiece = null;
                PieceStateManager.Instance.SetIDLE();
                if (SkillUIManager.Instance != null) SkillUIManager.Instance.HideAll();
            }
            // 2. คลิก Piece ฝ่ายเดียวกัน → เปลี่ยนไปเลือก Piece ใหม่เสมอ
            else if (clickedPiece != null && clickedPiece.isPlayerPiece == selectedPiece.isPlayerPiece)
            {
                // เลือกได้เสมอ (ถึง stamina หมดก็ยังใช้สกิลได้) — บล็อกเฉพาะตอนสตัน
                if (!clickedPiece.isStunned)
                {
                    SelectPiece(clickedPiece);
                }
            }
            // 3. สถานะ ATK และคลิกศัตรูที่อยู่ในระยะโจมตีตาม AttackStyle (highlight ระยะสกิล) เท่านั้น → โจมตี
            //    (ไม่ใช้ CanMoveTo เพราะจะทำให้ตีศัตรูที่อยู่นอก attack style ได้ เช่น Pawn ตีบล็อกตรงหน้าแทนแนวทแยง)
            else if (PieceStateManager.Instance.IsATK && clickedPiece != null && !clickedPiece.isPlayerPiece &&
                     currentAttackHighlightCells.Contains(clickedCell))
            {
                AttackPiece(selectedPiece, clickedPiece);
            }
            // 3b. สกิล AOE (เช่น Tornado) → คลิกช่องใดก็ได้ในระยะเพื่อร่าย ไม่ต้องมีศัตรูอยู่ก่อน
            else if (PieceStateManager.Instance.IsATK && currentSelectedSkill != null && currentSelectedSkill.isAOE &&
                     currentAttackHighlightCells.Contains(clickedCell))
            {
                AttackPiece(selectedPiece, null);
            }
            // 4. สถานะ IDLE และคลิกช่องว่างในระยะเดิน → เดินปกติ
            else if (PieceStateManager.Instance.IsIDLE && clickedPiece == null && selectedPiece.CanMoveTo(clickedCell))
            {
                MovePiece(selectedPiece, clickedCell);
            }
            // 5. สถานะ ATK แต่คลิกพื้นที่อื่นที่ไม่ใช่ศัตรูในระยะ → ไม่ทำอะไร (ป้องกันการเดินผิดพลาด)
            else if (PieceStateManager.Instance.IsATK)
            {
                Debug.Log("[ChessPieceManager] State ATK แต่เป้าหมายไม่ใช่ศัตรูในระยะ — ไม่ดำเนินการ");
            }
            // 6. คลิกช่องที่เดินไม่ได้ / อยู่นอกระยะ → deselect
            else
            {
                ClearHighlight();
                selectedPiece = null;
                PieceStateManager.Instance.SetIDLE();
                if (SkillUIManager.Instance != null) SkillUIManager.Instance.HideAll();
            }
        }
        else
        {
            // ยังไม่มี Piece ที่เลือก
            if (clickedPiece != null && clickedPiece.isPlayerPiece && !clickedPiece.isStunned)
                SelectPiece(clickedPiece);
        }
    }

    private void SelectPiece(ChessPiece piece)
    {
        if (piece == null) return;

        selectedPiece = piece;
        selectedCell = piece.cell;

        // ทุกครั้งที่เลือก Piece ใหม่ รีเซ็ต state เป็น IDLE
        PieceStateManager.Instance.SetIDLE();

        int moveCount = ShowMoveHighlight(piece);

        Debug.Log($"[ChessPieceManager] เลือก Piece ที่ช่อง {piece.cell} | เดินได้ {moveCount} ช่อง");

        // Clear attack range highlight เมื่อเปลี่ยน piece
        ClearAttackHighlight();

        // ไฮไลต์ UI ทั้งหมด (พอร์ตเทรต/เลือด/mana/stamina) ของผู้เล่นที่ถูกเลือก
        PlayerUIHighlight.Instance?.SetHighlight(piece.playerIndex);

        // อัปเดต SkillUI ตาม SkillHolder ของ piece ที่เลือก
        if (SkillUIManager.Instance != null)
        {
            SkillHolder holder = piece.GetComponent<SkillHolder>();
            SkillUIManager.Instance.UpdateSkillUI(holder);
        }
    }

    // ─────────────────────────────────────────
    //  Attack Logic
    // ─────────────────────────────────────────

    /// <summary>
    /// หา index ของสกิลที่กำลังเลือก (0=Normal, 1=Skill 1, 2=Ultimate, 3=Skill 2)
    /// Skill 1, 2 มาจากอาวุธที่สวมใส่ (SkillHolder.Skill1/Skill2)
    /// </summary>
    private int ResolveSkillIndex(ChessPiece attacker)
    {
        // currentSelectedSkill == null → Normal Attack
        if (currentSelectedSkill == null) return 0;

        SkillHolder holder = attacker.GetComponent<SkillHolder>();
        if (holder != null)
        {
            if (currentSelectedSkill == holder.ultimate) return 2;
            if (currentSelectedSkill == holder.Skill1) return 1;
            if (currentSelectedSkill == holder.Skill2) return 3;
        }

        // ไม่ตรงกับช่องใดของ holder (เช่น holder == null) — ไม่ควรเกิด นับเป็น Skill 1 (หัก mana + ชาร์จ) และเตือนไว้
        Debug.LogWarning($"[ChessPieceManager] สกิล '{currentSelectedSkill.skillName}' ไม่ตรงกับ SkillHolder ของ {attacker.name} — นับเป็น Skill 1");
        return 1;
    }

    private static bool IsSkillIndex(int skillIndex) => skillIndex == 1 || skillIndex == 3;

    /// <summary>ชื่อ trigger ใน Animator ตามสกิล (0=attack, 2=ultimate, อื่นๆ=skill)</summary>
    private static string AttackAnim(int skillIndex) => skillIndex == 0 ? "attack" : skillIndex == 2 ? "ultimate" : "skill";

    /// <summary>
    /// หันหมากฝ่ายผู้เล่นซ้าย/ขวาตาม dx (0 = ไม่เปลี่ยน) — กลับ localScale.x ของ Animator root (visualroot)
    /// แบบเดียวกับ playerMovement.Flip, sprite เริ่มต้นหันขวา / ศัตรูใช้ flipX ของตัวเอง
    /// </summary>
    private static void Face(ChessPiece piece, float dx)
    {
        if (piece == null || !piece.isPlayerPiece || Mathf.Abs(dx) < 0.001f) return;
        Animator anim = piece.GetComponentInChildren<Animator>();
        if (anim == null || anim.transform == piece.transform) return;

        Vector3 scale = anim.transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (dx > 0f ? 1f : -1f);
        anim.transform.localScale = scale;
    }

    /// <summary>
    /// สั่ง Animator ของหมาก: value = null → trigger, มีค่า → bool
    /// ข้ามเงียบๆ ถ้าไม่มี Animator/parameter (หมากแต่ละตัวใช้ controller ต่างกัน)
    /// </summary>
    private static void SetAnim(ChessPiece piece, string param, bool? value = null)
    {
        if (piece == null) return;
        Animator anim = piece.GetComponentInChildren<Animator>();
        if (anim == null || anim.runtimeAnimatorController == null) return;

        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.name != param) continue;
            if (value.HasValue && p.type == AnimatorControllerParameterType.Bool) anim.SetBool(param, value.Value);
            else if (!value.HasValue && p.type == AnimatorControllerParameterType.Trigger) anim.SetTrigger(param);
            return;
        }
    }

    /// <summary>ระยะโจมตีปกติตาม Design: 1 ช่องซ้ายหรือขวา (แกน X)</summary>
    public static readonly Vector2Int[] NormalAttackOffsets = { new Vector2Int(-1, 0), new Vector2Int(1, 0) };

    /// <summary>โจมตี/ใช้สกิล — สกิล AOE ส่ง target = null ได้ (ร่ายรอบตัว)</summary>
    public void AttackPiece(ChessPiece attacker, ChessPiece target)
    {
        if (attacker == null) return;

        // action = 0 → โจมตี/สกิล/อัลติไม่ได้ (กันกรณีเลือกสกิลค้างไว้ก่อนจุดหมด)
        if (attacker.isPlayerPiece && ActionPoint.Instance != null &&
            !ActionPoint.Instance.HasPoints(attacker.playerIndex))
            return;

        // หาว่ากำลังใช้สกิลไหน (0=Normal, 1=Skill 1, 2=Ultimate, 3=Skill 2)
        int skillIndex = ResolveSkillIndex(attacker);

        // เช็ค mana ก่อนใช้สกิล (รวมสกิล AOE) — mana ไม่พอ→ยกเลิก
        PlayerMana attackerMana = attacker.GetComponent<PlayerMana>();
        if (attackerMana != null && !attackerMana.CanUseSkill(skillIndex))
        {
            Debug.Log($"[ChessPieceManager] {attacker.name} mana ไม่พอสำหรับสกิล index {skillIndex} — ยกเลิก");
            return;
        }

        // AOE: ตี enemy ทั้งหมดในระยะ (+ ดูด / instant kill / debuff ตาม SO)
        if (currentSelectedSkill != null && currentSelectedSkill.isAOE)
        {
            ExecuteAOESkill(attacker, skillIndex);
            return;
        }

        if (target == null) return;

        // 1. คำนวณดาเมจ
        float damage = 10f; // Default fallback
        AttackManager atk = attacker.GetComponent<AttackManager>();
        if (atk != null) damage = atk.GetFinalDamage();

        // ถ้ากำลังใช้สกิล (มีปุ่มสกิลถูกเลือก) → ดาเมจสกิล = BaseDamage ของ PlayerStatus × skillDamageMultiplier + skillDamageBonus
        if (currentSelectedSkill != null)
        {
            if (atk != null && atk.playerStatus_Chess != null)
            {
                float baseDmg = atk.playerStatus_Chess.BaseDamage;
                damage = (baseDmg * currentSelectedSkill.skillDamageMultiplier) + currentSelectedSkill.skillDamageBonus;
            }
            else
            {
                // Fallback ถ้าหา PlayerStatus ไม่เจอ → ใช้ดาเมจปกติ (ที่คำนวณไว้แล้ว) เป็น base
                damage = (damage * currentSelectedSkill.skillDamageMultiplier) + currentSelectedSkill.skillDamageBonus;
            }
            Debug.Log($"[ChessPieceManager] {attacker.name} ใช้สกิล '{currentSelectedSkill.skillName}' โจมตี {target.name} ด้วยดาเมจ {damage}");
        }
        else
        {
            Debug.Log($"[ChessPieceManager] {attacker.name} โจมตีปกติ {target.name} ด้วยดาเมจ {damage}");
        }

        // 2. visual effect + animation ของผู้โจมตี (หันไปทางเป้าหมายก่อน)
        Face(attacker, target.cell.x - attacker.cell.x);
        SetAnim(attacker, AttackAnim(skillIndex));

        // 3-4. โดน (กระเด็น + ดาเมจ) — โจมตีปกติแบบยิงจะโดนตอนกระสุนถึงเป้า ส่วน mana/action หักตอนยิง
        SkillDatabaseSO usedSkill = currentSelectedSkill;
        if (skillIndex == 0 && atk != null && atk.rangedNormalAttack)
        {
            // กระสุนคือ effect ของการยิงแล้ว — ไม่เสก effect ของ normalAttack SO (เช่นเลเซอร์ของ Bishop) ซ้ำ
            CombatEffect.Play(this, attacker.gameObject, null);
            StartCoroutine(FireProjectile(attacker, target, atk, damage));
        }
        else
        {
            SpawnSkillEffect(attacker, target, skillIndex);
            CombatEffect.Play(this, attacker.gameObject, target.gameObject);
            ResolveHit(attacker, target, damage, usedSkill);
        }

        // หัก mana ของสกิลที่ใช้ / โจมตีปกติได้ mana คืน
        attackerMana?.ConsumeForSkill(skillIndex);
        if (skillIndex == 0 && PlayerManaBar.Instance != null)
            attackerMana?.RegenPercent(PlayerManaBar.Instance.attackManaGainPercent);

        // ชาร์จ ultimate: ใช้ Skill 1/2 +25% / ใช้ Ultimate แล้วรีเซ็ต
        UltimateCharge attackerCharge = attacker.GetComponent<UltimateCharge>();
        if (IsSkillIndex(skillIndex))
            attackerCharge?.AddSkillCharge();
        else if (skillIndex == 2)
            attackerCharge?.ConsumeUltimate();

        // 5. จบเทิร์น หรือซ่อน highlight
        ClearHighlight();
        selectedPiece = null;
        PieceStateManager.Instance.SetIDLE();
        if (SkillUIManager.Instance != null) SkillUIManager.Instance.HideAll();

        // ใช้ action (ปกติ/สกิล/อัลติ) → ลด action dot 1 จุดของหมากตัวนี้ + ล็อกเมื่อหมดจุด
        if (SkillUIManager.Instance != null)
            SkillUIManager.Instance.NotifyActionUsed(attacker);

        if (ChessTurnManager.Instance != null)
        {
            ChessTurnManager.Instance.OnPieceMoved(attacker); // สั่งสลับเทิร์น
        }
    }

    /// <summary>กระสุนบินจากผู้โจมตีไปเป้าหมาย แล้วค่อย ResolveHit — กันกดระหว่างบินด้วย isSliding</summary>
    private System.Collections.IEnumerator FireProjectile(ChessPiece attacker, ChessPiece target, AttackManager atk, float damage)
    {
        isSliding = true;
        GameObject bullet = atk.projectilePrefab != null ? Instantiate(atk.projectilePrefab) : CreatePlaceholderBullet();
        Vector3 to = CellToWorld(target.cell);
        bullet.transform.position = CellToWorld(attacker.cell);

        while (target != null && Vector3.Distance(bullet.transform.position, to) > 0.01f)
        {
            bullet.transform.position = Vector3.MoveTowards(bullet.transform.position, to, atk.projectileSpeed * Time.deltaTime);
            yield return null;
        }

        Destroy(bullet);
        isSliding = false;
        if (target == null) yield break; // เป้าหมายตายไปก่อนกระสุนถึง

        CombatEffect.PlayHit(this, target.gameObject);
        ResolveHit(attacker, target, damage, null);
    }

    // shortcut: ก้อนสี่เหลี่ยมสีเหลืองแทน sprite กระสุน, เลิกใช้เมื่อใส่ projectilePrefab ใน AttackManager
    private static Sprite _bulletSprite;
    private static GameObject CreatePlaceholderBullet()
    {
        if (_bulletSprite == null)
            _bulletSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        var go = new GameObject("Bullet");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = _bulletSprite;
        sr.color = new Color(1f, 0.9f, 0.1f, 1f);
        sr.sortingOrder = 100;
        go.transform.localScale = Vector3.one * 0.3f;
        return go;
    }

    /// <summary>ช่วง "โดน": กระเด็น knockbackDistance ช่อง + ดาเมจ (+ โดนซ้ำเมื่อชน) + ตาย — skill = null คือโจมตีปกติ</summary>
    private void ResolveHit(ChessPiece attacker, ChessPiece target, float damage, SkillDatabaseSO skill)
    {
        // 3. กระเด็นไปทางตรงข้าม knockbackDistance ช่อง (ปกติ 1) — หยุดเมื่อติดขอบ/พื้นที่เดินไม่ได้/มีหมาก
        Vector2Int dir = target.cell - attacker.cell;
        Vector2Int step = new Vector2Int(dir.x == 0 ? 0 : (int)Mathf.Sign(dir.x), dir.y == 0 ? 0 : (int)Mathf.Sign(dir.y));
        int pushDistance = skill != null ? skill.knockbackDistance : 1;
        Vector2Int knockbackCell = target.cell;
        bool collided = false;
        for (int i = 0; i < pushDistance; i++)
        {
            Vector2Int next = knockbackCell + step;
            if (!IsInsideBoard(next) || !IsWalkablePath(next) || !IsCellEmpty(next)) { collided = true; break; }
            knockbackCell = next;
        }
        if (knockbackCell != target.cell)
        {
            ForceMovePiece(target, knockbackCell);
            Debug.Log($"[ChessPieceManager] เป้าหมายกระเด็นไปที่ {knockbackCell}");
        }

        // ชนสิ่งกีดขวาง + สกิลเปิด damageOnCollision → โดนดาเมจอีกรอบ
        int hits = collided && skill != null && skill.damageOnCollision ? 2 : 1;

        // 4. ลดเลือด Target
        bool isDead = false;
        MonsterHealthBar mhb = target.GetComponent<MonsterHealthBar>();
        MonsterStatus targetStatus = target.GetComponent<MonsterStatus>();
        HealthManager hm = target.GetComponent<HealthManager>();

        for (int h = 0; h < hits && !isDead; h++)
        {
            if (mhb != null)
            {
                // monster — ใช้ MonsterHealthBar (หัก defense ของศัตรูก่อน)
                mhb.takingDamage(targetStatus != null ? targetStatus.ApplyDefense(damage) : damage);
                if (mhb.healthAmount <= 0) isDead = true;
            }
            else if (hm != null)
            {
                // player — ใช้ HealthManager (ที่ setHealthBar อ่าน)
                hm.takingDamage(damage);
                if (hm.healthAmount <= 0) isDead = true;
            }
            else
            {
                isDead = true; // ไม่มีหลอดเลือด ถือว่าตาย
            }
        }
        if (hits > 1) Debug.Log($"[ChessPieceManager] {target.name} ชนสิ่งกีดขวาง — โดนดาเมจอีกรอบ");

        if (isDead)
        {
            RemovePiece(target.cell);
        }
    }

    /// <summary>
    /// ช่องโจมตีปกติของหมาก: ปกติ = ซ้าย/ขวา 1 ช่อง, ตัวยิง (rangedNormalAttack) = ไล่ตามแนว attackStyle
    /// จนสุดกระดานหรือหมากตัวแรกที่ขวาง (Bishop = ทแยง, Rook = ตรง, Queen = ทั้งคู่)
    /// </summary>
    public Vector2Int[] GetNormalAttackOffsets(ChessPiece piece)
    {
        AttackManager atk = piece != null ? piece.GetComponent<AttackManager>() : null;
        if (atk == null || !atk.rangedNormalAttack) return NormalAttackOffsets;

        bool diagonal = atk.attackStyle == AttackManager.AttackStyle.Bishop || atk.attackStyle == AttackManager.AttackStyle.Queen;
        bool straight = atk.attackStyle == AttackManager.AttackStyle.Rook || atk.attackStyle == AttackManager.AttackStyle.Queen;
        if (!diagonal && !straight) return NormalAttackOffsets;

        var dirs = new List<Vector2Int>();
        if (diagonal) dirs.AddRange(new[] { new Vector2Int(1, 1), new Vector2Int(-1, 1), new Vector2Int(1, -1), new Vector2Int(-1, -1) });
        if (straight) dirs.AddRange(new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down });

        var offsets = new List<Vector2Int>();
        foreach (var d in dirs)
        {
            for (Vector2Int c = piece.cell + d; IsInsideBoard(c); c += d)
            {
                offsets.Add(c - piece.cell);
                if (!IsCellEmpty(c)) break; // กระสุนหยุดที่หมากตัวแรก
            }
        }
        return offsets.ToArray();
    }

    // ─── AOE Ultimate ───

    private void ExecuteAOESkill(ChessPiece attacker, int skillIndex)
    {
        var skill = currentSelectedSkill;

        // Tornado: ดูดศัตรูเข้ามาก่อน แล้วค่อยหาเป้าในระยะ
        if (skill.pullAllEnemies) PullEnemiesToward(attacker);

        // ตรวจสอบว่าเป็น Continuous Damage Skill (เช่น Tornado) หรือไม่
        bool isContinuousDamage = ChessSkillEffectSpawner.IsContinuousDamageSkill(skill);

        // effect บนตัว caster (สำหรับ Tornado จะซ่อน caster และเล่น animation + ทำ damage เอง)
        CombatEffect.Play(this, attacker.gameObject, null);
        SpawnSkillEffect(attacker, attacker, skillIndex);
        SetAnim(attacker, AttackAnim(skillIndex));

        // ถ้าเป็น Continuous Damage Skill → ให้ effect component จัดการ damage เอง
        if (isContinuousDamage)
        {
            Debug.Log($"[AOE Skill] {attacker.name} ใช้ '{skill.skillName}' (Continuous Damage) — effect จัดการ damage");
        }
        else
        {
            // ไม่ใช่ Continuous Damage → ทำ damage ทันทีแบบเดิม
            AttackManager atk = attacker.GetComponent<AttackManager>();
            float baseDmg = 10f;
            if (atk != null && atk.playerStatus_Chess != null)
                baseDmg = atk.playerStatus_Chess.BaseDamage;
            float damage = (baseDmg * skill.skillDamageMultiplier) + skill.skillDamageBonus;

            // หา enemy ทั้งหมดในระยะ attackRange
            var targets = new List<ChessPiece>();
            Vector2Int[] range = skill.attackRange;
            if (range == null || range.Length == 0)
            {
                // fallback: ใช้ AttackStyle
                if (atk != null) range = GetAttackStyleOffsets(atk.attackStyle);
            }
            if (range != null)
            {
                foreach (var offset in range)
                {
                    Vector2Int cell = attacker.cell + offset;
                    ChessPiece p = GetPieceAt(cell);
                    if (p != null && p.isPlayerPiece != attacker.isPlayerPiece)
                        targets.Add(p);
                }
            }

            Debug.Log($"[AOE Ultimate] {attacker.name} ใช้ '{skill.skillName}' โจมตี {targets.Count} เป้าหมายด้วยดาเมจ {damage}");

            // ตีแต่ละตัว
            var dead = new List<Vector2Int>();
            foreach (var t in targets)
            {
                CombatEffect.PlayHit(this, t.gameObject);

                // ลดเลือด
                MonsterHealthBar mhb = t.GetComponent<MonsterHealthBar>();
                bool isDead = false;
                if (mhb != null)
                {
                    // instant kill check — ไม่ใช้กับศัตรู immune / บอส (โดนดาเมจปกติแทน)
                    float hpPercent = mhb.maxHealth > 0 ? mhb.healthAmount / mhb.maxHealth : 1f;
                    MonsterStatus status = t.GetComponent<MonsterStatus>();
                    bool canInstantKill = status == null || (!status.immune && !status.isBoss);
                    if (canInstantKill && skill.instantKillThreshold > 0 && hpPercent < skill.instantKillThreshold)
                    {
                        mhb.healthAmount = 0;
                        isDead = true;
                        Debug.Log($"[AOE Ultimate] {t.name} instant kill! (HP {hpPercent:P0})");
                    }
                    else
                    {
                        mhb.takingDamage(status != null ? status.ApplyDefense(damage) : damage);
                        if (mhb.healthAmount <= 0) isDead = true;
                    }
                }
                else
                {
                    // player target (shouldn't happen but safe)
                    var hm = t.GetComponent<HealthManager>();
                    if (hm != null) { hm.takingDamage(damage); if (hm.healthAmount <= 0) isDead = true; }
                }

                if (isDead)
                {
                    dead.Add(t.cell);
                }
                else
                {
                    // debuff ตัวที่รอด
                    if (skill.debuffDefenseReduction > 0 && skill.debuffTurns > 0)
                    {
                        var ms = t.GetComponent<MonsterStatus>();
                        if (ms != null)
                        {
                            ms.ApplyDebuff(skill.debuffDefenseReduction, skill.debuffTurns);
                            Debug.Log($"[AOE Ultimate] {t.name} อ่อนแอ! -{skill.debuffDefenseReduction:P0} defense for {skill.debuffTurns} turns");
                        }
                    }

                    // ชะงัก: ตัวที่รอดเสียเทิร์นถัดไป
                    if (skill.stunTurns > 0)
                    {
                        t.stunTurns = Mathf.Max(t.stunTurns, skill.stunTurns);
                        Debug.Log($"[AOE Ultimate] {t.name} stunned for {skill.stunTurns} turn(s)");
                    }
                }
            }

            // ลบตัวที่ตาย
            foreach (var cell in dead)
                RemovePiece(cell);
        }

        // หัก mana + ชาร์จ ultimate
        PlayerMana attackerMana = attacker.GetComponent<PlayerMana>();
        attackerMana?.ConsumeForSkill(skillIndex);
        UltimateCharge attackerCharge = attacker.GetComponent<UltimateCharge>();
        if (skillIndex == 2) attackerCharge?.ConsumeUltimate();
        else if (IsSkillIndex(skillIndex)) attackerCharge?.AddSkillCharge();

        // จบเทิร์น
        ClearHighlight();
        selectedPiece = null;
        currentSelectedSkill = null;
        PieceStateManager.Instance.SetIDLE();
        if (SkillUIManager.Instance != null) SkillUIManager.Instance.HideAll();
        // ใช้ action (อัลติ AOE) → ลด action dot 1 จุดของหมากตัวนี้
        if (SkillUIManager.Instance != null) SkillUIManager.Instance.NotifyActionUsed(attacker);
        if (ChessTurnManager.Instance != null)
            ChessTurnManager.Instance.OnPieceMoved(attacker);
    }

    /// <summary>
    /// ดูดศัตรูทุกตัวเข้าหา caster 1 ช่องตามแกน X (ตามภาพตัวอย่างใน Design)
    /// ตัวที่ติด caster แล้ว / ช่องถัดไปเดินไม่ได้หรือมีหมาก → ไม่ขยับ (ไม่ตก platform)
    /// </summary>
    private void PullEnemiesToward(ChessPiece caster)
    {
        var enemies = new List<ChessPiece>();
        foreach (var p in pieceMap.Values)
            if (p != null && p.isPlayerPiece != caster.isPlayerPiece) enemies.Add(p);

        // ตัวที่ใกล้กว่าขยับก่อน กันตัวหลังติดตัวหน้าที่ยังไม่ขยับ
        enemies.Sort((a, b) => Mathf.Abs(a.cell.x - caster.cell.x).CompareTo(Mathf.Abs(b.cell.x - caster.cell.x)));

        foreach (var e in enemies)
        {
            int dx = caster.cell.x - e.cell.x;
            if (dx == 0) continue;
            Vector2Int next = e.cell + new Vector2Int(dx > 0 ? 1 : -1, 0);
            if (!IsWalkablePath(next) || !IsCellEmpty(next)) continue;
            ForceMovePiece(e, next);
        }
    }

    /// <summary>
    /// เสกเอฟเฟกต์ของสกิลที่ใช้ (0=Normal จาก holder.normalAttack, อื่นๆ = สกิลที่เลือกอยู่)
    /// ค่าตำแหน่ง/การหมุน/อายุ มาจาก SkillDatabaseSO.effect* ทั้งหมด
    /// </summary>
    private void SpawnSkillEffect(ChessPiece attacker, ChessPiece target, int skillIndex)
    {
        SkillHolder holder = attacker.GetComponent<SkillHolder>();
        if (holder == null) return;

        SkillDatabaseSO usedSkill = skillIndex == 0 || currentSelectedSkill == null ? holder.normalAttack : currentSelectedSkill;

        if (usedSkill == null || usedSkill.effectPrefab == null) return;

        // ใช้ CellToWorld เพื่อให้ตรงกับพิกัดกระดานจริง (ไม่ขึ้นกับ transform ของ manager)
        // ส่ง this (ChessPieceManager) ไปด้วยสำหรับ Tornado/Continuous Damage skills
        ChessSkillEffectSpawner.Spawn(usedSkill, CellToWorld(attacker.cell), CellToWorld(target.cell), 
            attacker.gameObject, target.gameObject, this);
    }

    // ─────────────────────────────────────────
    //  Getters สำหรับ external scripts
    // ─────────────────────────────────────────

    /// <summary>
    /// คืนค่า Piece ที่กำลังถูกเลือกอยู่ (null ถ้าไม่มี)
    /// </summary>
    public ChessPiece GetSelectedPiece() => selectedPiece;

    // ─────────────────────────────────────────
    //  Attack Range Highlight
    // ─────────────────────────────────────────

    /// <summary>
    /// แสดง highlight ช่องที่ skill ตีถึง จากตำแหน่ง caster
    /// </summary>
    public void ShowAttackRangeHighlight(Vector2Int casterCell, Vector2Int[] offsets, Color color)
    {
        ClearAttackHighlight();
        if (highlightTilemap == null || offsets == null) return;

        // สร้าง/หา tile สีตาม color
        if (!runtimeAttackTileCache.TryGetValue(color, out TileBase attackTile))
        {
            attackTile = CreateColorTile(color);
            runtimeAttackTileCache[color] = attackTile;
        }

        foreach (var offset in offsets)
        {
            Vector2Int target = casterCell + offset;
            if (!IsInsideBoard(target)) continue;
            highlightTilemap.SetTile(new Vector3Int(target.x, target.y, 0), attackTile);
            currentAttackHighlightCells.Add(target);
        }
    }

    /// <summary>
    /// ลบ highlight attack range ออก (คืนค่า movement highlight ปกติ)
    /// </summary>
    public void ClearAttackHighlight()
    {
        if (highlightTilemap == null) return;
        foreach (var cell in currentAttackHighlightCells)
        {
            if (hasMoveHighlight)
            {
                // คืนค่า movement highlight เดิมที่ถูก attack tile เขียนทับไว้
                if (cell == currentSelectedCell)
                    highlightTilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), runtimeSelectedTile);
                else if (currentMovableCells.Contains(cell))
                    highlightTilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), runtimeMovableTile);
                else if (currentUnwalkableCells.Contains(cell))
                    highlightTilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), runtimeUnwalkableTile);
                else
                    highlightTilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), null);
            }
            else
            {
                highlightTilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), null);
            }
        }
        currentAttackHighlightCells.Clear();
    }

    /// <summary>
    /// แสดง highlight จาก AttackStyle ของ AttackManager (ใช้สำหรับปุ่ม Normal Attack)
    /// </summary>
    public void ShowAttackRangeByStyle(Vector2Int casterCell, AttackManager.AttackStyle style, Color color)
    {
        Vector2Int[] offsets = GetAttackStyleOffsets(style);
        if (offsets == null || offsets.Length == 0) return;
        ShowAttackRangeHighlight(casterCell, offsets, color);
    }

    /// <summary>
    /// แปลง AttackStyle เป็น array ของ offsets สำหรับ highlight บนกระดาน
    /// </summary>
    public Vector2Int[] GetAttackStyleOffsets(AttackManager.AttackStyle style)
    {
        switch (style)
        {
            case AttackManager.AttackStyle.Pawn:
                // โจมตีแนวทแยงข้างหน้า 1 ช่อง (ซ้าย-ขวา บน)
                return new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int(1, 1) };

            case AttackManager.AttackStyle.Rook:
            {
                // แนวตรงทุกช่องในกระดาน (แนวนอน + แนวตั้ง)
                var list = new System.Collections.Generic.List<Vector2Int>();
                for (int d = 1; d <= 8; d++)
                {
                    list.Add(new Vector2Int(d, 0));
                    list.Add(new Vector2Int(-d, 0));
                    list.Add(new Vector2Int(0, d));
                    list.Add(new Vector2Int(0, -d));
                }
                return list.ToArray();
            }

            case AttackManager.AttackStyle.Bishop:
            {
                // แนวทแยงทุกช่อง
                var list = new System.Collections.Generic.List<Vector2Int>();
                for (int d = 1; d <= 8; d++)
                {
                    list.Add(new Vector2Int(d, d));
                    list.Add(new Vector2Int(-d, d));
                    list.Add(new Vector2Int(d, -d));
                    list.Add(new Vector2Int(-d, -d));
                }
                return list.ToArray();
            }

            case AttackManager.AttackStyle.Knight:
                // รูป L
                return new Vector2Int[]
                {
                    new Vector2Int(2, 1), new Vector2Int(2, -1),
                    new Vector2Int(-2, 1), new Vector2Int(-2, -1),
                    new Vector2Int(1, 2), new Vector2Int(-1, 2),
                    new Vector2Int(1, -2), new Vector2Int(-1, -2),
                };

            case AttackManager.AttackStyle.Queen:
            {
                // ทุกทิศทาง ไม่จำกัดช่อง (Rook + Bishop)
                var list = new System.Collections.Generic.List<Vector2Int>();
                for (int d = 1; d <= 8; d++)
                {
                    list.Add(new Vector2Int(d, 0));
                    list.Add(new Vector2Int(-d, 0));
                    list.Add(new Vector2Int(0, d));
                    list.Add(new Vector2Int(0, -d));
                    list.Add(new Vector2Int(d, d));
                    list.Add(new Vector2Int(-d, d));
                    list.Add(new Vector2Int(d, -d));
                    list.Add(new Vector2Int(-d, -d));
                }
                return list.ToArray();
            }

            case AttackManager.AttackStyle.King:
                // รอบตัว 1 ช่อง
                return new Vector2Int[]
                {
                    new Vector2Int(1, 0), new Vector2Int(-1, 0),
                    new Vector2Int(0, 1), new Vector2Int(0, -1),
                    new Vector2Int(1, 1), new Vector2Int(-1, 1),
                    new Vector2Int(1, -1), new Vector2Int(-1, -1),
                };

            default:
                return new Vector2Int[0];
        }
    }

    // ─────────────────────────────────────────
    //  Helper สร้าง Runtime Tile / Layer
    // ─────────────────────────────────────────

    private Tilemap CreateHighlightLayer()
    {
        GameObject go = new GameObject("HighlightLayer");

        // ต้อง parent ไว้ใต้ Grid component เดียวกับ boardTilemap
        // เพื่อให้ cell coordinates (Vector3Int) map ไปยัง world position เดียวกัน
        Transform highlightParent = transform; // fallback
        if (boardTilemap != null)
        {
            // หา Grid ที่ boardTilemap อยู่ใต้
            UnityEngine.Grid parentGrid = boardTilemap.GetComponentInParent<UnityEngine.Grid>();
            if (parentGrid != null)
                highlightParent = parentGrid.transform;
            else
                highlightParent = boardTilemap.transform.parent != null
                    ? boardTilemap.transform.parent
                    : transform;
        }

        go.transform.SetParent(highlightParent);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;

        Tilemap tm = go.AddComponent<Tilemap>();
        TilemapRenderer tr = go.AddComponent<TilemapRenderer>();

        // ใช้ sortingLayerName และ sortingOrder เดียวกับ boardTilemap เพื่อให้แน่ใจว่า render อยู่บน
        TilemapRenderer boardRenderer = boardTilemap != null ? boardTilemap.GetComponent<TilemapRenderer>() : null;
        if (boardRenderer != null)
        {
            tr.sortingLayerID = boardRenderer.sortingLayerID;
            tr.sortingOrder = boardRenderer.sortingOrder + 1;
        }
        else
        {
            tr.sortingOrder = 1;
        }

        return tm;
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
