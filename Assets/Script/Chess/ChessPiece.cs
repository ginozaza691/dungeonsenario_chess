using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Component ที่ติดอยู่บน GameObject ของ Chess Piece แต่ละตัว
/// เก็บตำแหน่ง, ประเภท, และคำนวณช่องที่เดินได้
/// </summary>
public class ChessPiece : MonoBehaviour
{
    // ─────────────────────────────────────────
    //  ข้อมูลพื้นฐาน
    // ─────────────────────────────────────────

    [Header("ข้อมูล Piece")]
    [Tooltip("ตำแหน่งบนกระดาน (อัปเดตอัตโนมัติ)")]
    public Vector2Int cell;

    [Tooltip("true = ฝ่ายผู้เล่น, false = ฝ่ายศัตรู")]
    public bool isPlayerPiece = true;

    [Tooltip("ประเภทของ Piece")]
    public PieceType pieceType = PieceType.Custom;

    [Header("Custom Move Rules (ใช้เมื่อ pieceType = Custom)")]
    [Tooltip("ระยะที่เดินได้ตรง (0 = ไม่จำกัด)")]
    public int straightRange = 1;
    [Tooltip("ระยะที่เดินได้แนวทแยง (0 = ไม่จำกัด)")]
    public int diagonalRange = 0;
    [Tooltip("เดินแนวตรง (ขึ้น/ลง/ซ้าย/ขวา)?")]
    public bool canMoveStraight = true;
    [Tooltip("เดินแนวทแยง?")]
    public bool canMoveDiagonal = false;
    [Tooltip("เดินแบบ L (Knight)?")]
    public bool canMoveKnightStyle = false;

    // ─────────────────────────────────────────
    //  Reference
    // ─────────────────────────────────────────
    [HideInInspector] public ChessPieceManager manager;
    [HideInInspector] public bool hasMovedThisTurn = false;

    [Tooltip("ใช้ action (โจมตีปกติ / เพิ่ม stamina) ไปแล้วในเทิร์นนี้หรือยัง — รีเซ็ตตอนเริ่มเทิร์นของผู้เล่น")]
    [HideInInspector] public bool hasUsedActionThisTurn = false;

    // ถูกสตัน = เลือกหมากตัวนี้ไม่ได้ (เตรียมไว้สำหรับระบบสถานะในอนาคต)
    [HideInInspector] public int stunTurns = 0;
    public bool isStunned => stunTurns > 0;

    [Tooltip("ลำดับของผู้เล่น (0-3) สำหรับผูกกับ Stamina Point — กำหนดอัตโนมัติตอนวางหมาก")]
    [HideInInspector] public int playerIndex = -1;

    // ─────────────────────────────────────────
    //  คำนวณช่องที่เดินได้
    // ─────────────────────────────────────────

    /// <summary>
    /// คืนค่า List ของช่องทั้งหมดที่ Piece นี้สามารถเดินได้ (เฉพาะที่เดินได้จริง)
    /// </summary>
    public List<Vector2Int> GetMovableCells()
    {
        CalculateMoves(out var walkable, out var unwalkable);
        return walkable;
    }

    /// <summary>
    /// ตรวจสอบว่าเดินไปช่องนั้นได้ไหม
    /// </summary>
    public bool CanMoveTo(Vector2Int target)
    {
        return GetMovableCells().Contains(target);
    }

    /// <summary>
    /// คำนวณช่องที่เดินได้ และช่องที่เป็นอุปสรรค
    /// </summary>
    public void CalculateMoves(out List<Vector2Int> walkable, out List<Vector2Int> unwalkable)
    {
        walkable = new List<Vector2Int>();
        unwalkable = new List<Vector2Int>();
        
        switch (pieceType)
        {
            case PieceType.Pawn:   
                GetPawnMoves(walkable, unwalkable); break;
            case PieceType.Rook:   
                GetSlidingMoves(true, false, 0, walkable, unwalkable); break;
            case PieceType.Bishop: 
                GetSlidingMoves(false, true, 0, walkable, unwalkable); break;
            case PieceType.Queen:  
                GetSlidingMoves(true, true, 0, walkable, unwalkable); break;
            case PieceType.King:   
                GetSlidingMoves(true, false, 1, walkable, unwalkable); break;
            case PieceType.Knight: 
                GetKnightMoves(walkable, unwalkable); break;
            case PieceType.Custom: 
                GetCustomMoves(walkable, unwalkable); break;
        }
    }

    // ─────────────────────────────────────────
    //  Move Patterns
    // ─────────────────────────────────────────

    private void GetPawnMoves(List<Vector2Int> walkable, List<Vector2Int> unwalkable)
    {
        int dir = isPlayerPiece ? 1 : -1; // ผู้เล่นเดินขึ้น, ศัตรูเดินลง

        Vector2Int forward = new Vector2Int(cell.x, cell.y + dir);
        if (manager.IsInsideBoard(forward))
        {
            if (!manager.IsWalkablePath(forward)) 
            {
                unwalkable.Add(forward);
            }
            else if (manager.IsCellEmpty(forward)) 
            {
                walkable.Add(forward);

                // เดิน 2 ก้าวได้ถ้ายังไม่เคยขยับ (อยู่แถวเริ่มต้น)
                bool atStart = isPlayerPiece ? cell.y == manager.boardMinY + 1 : cell.y == manager.boardMaxY - 1;
                Vector2Int doubleForward = new Vector2Int(cell.x, cell.y + dir * 2);
                if (atStart && manager.IsInsideBoard(doubleForward))
                {
                    if (!manager.IsWalkablePath(doubleForward))
                        unwalkable.Add(doubleForward);
                    else if (manager.IsCellEmpty(doubleForward))
                        walkable.Add(doubleForward);
                    else
                        unwalkable.Add(doubleForward);
                }
            } 
            else 
            {
                unwalkable.Add(forward); // มีหมากขวาง
            }
        }

        // กินแนวทแยง
        foreach (int dx in new[] { -1, 1 })
        {
            Vector2Int attackCell = new Vector2Int(cell.x + dx, cell.y + dir);
            if (manager.IsInsideBoard(attackCell))
            {
                if (!manager.IsWalkablePath(attackCell))
                {
                    // ไม่คิดเป็นช่องที่กินได้ หรืออาจจะให้แสดงสีแดงก็ได้
                    // unwalkable.Add(attackCell); 
                }
                else
                {
                    ChessPiece target = manager.GetPieceAt(attackCell);
                    if (target != null && target.isPlayerPiece != isPlayerPiece)
                        walkable.Add(attackCell);
                }
            }
        }
    }

    private void GetKnightMoves(List<Vector2Int> walkable, List<Vector2Int> unwalkable)
    {
        var offsets = new[] {
            new Vector2Int(1, 2), new Vector2Int(-1, 2),
            new Vector2Int(1,-2), new Vector2Int(-1,-2),
            new Vector2Int(2, 1), new Vector2Int(-2, 1),
            new Vector2Int(2,-1), new Vector2Int(-2,-1)
        };

        foreach (var offset in offsets)
        {
            Vector2Int target = cell + offset;
            if (manager.IsInsideBoard(target))
            {
                if (!manager.IsWalkablePath(target))
                {
                    unwalkable.Add(target);
                }
                else
                {
                    ChessPiece piece = manager.GetPieceAt(target);
                    if (piece == null || piece.isPlayerPiece != isPlayerPiece)
                        walkable.Add(target);
                    else
                        unwalkable.Add(target); // ฝั่งเดียวกัน
                }
            }
        }
    }

    /// <summary>
    /// Sliding Moves — Rook (straight), Bishop (diagonal), Queen (ทั้งคู่), King (range=1)
    /// </summary>
    private void GetSlidingMoves(bool straight, bool diagonal, int maxRange, List<Vector2Int> walkable, List<Vector2Int> unwalkable)
    {
        var directions = new List<Vector2Int>();

        if (straight)
        {
            directions.Add(new Vector2Int(1, 0));
            directions.Add(new Vector2Int(-1, 0));
            directions.Add(new Vector2Int(0, 1));
            directions.Add(new Vector2Int(0, -1));
        }
        if (diagonal)
        {
            directions.Add(new Vector2Int(1, 1));
            directions.Add(new Vector2Int(-1, 1));
            directions.Add(new Vector2Int(1, -1));
            directions.Add(new Vector2Int(-1, -1));
        }

        AddSlidingInDirections(walkable, unwalkable, directions.ToArray(), maxRange);
    }

    private void GetCustomMoves(List<Vector2Int> walkable, List<Vector2Int> unwalkable)
    {
        if (canMoveStraight)
        {
            var dirs = new[] {
                new Vector2Int(1,0), new Vector2Int(-1,0),
                new Vector2Int(0,1), new Vector2Int(0,-1)
            };
            AddSlidingInDirections(walkable, unwalkable, dirs, straightRange);
        }

        if (canMoveDiagonal)
        {
            var dirs = new[] {
                new Vector2Int(1,1), new Vector2Int(-1,1),
                new Vector2Int(1,-1), new Vector2Int(-1,-1)
            };
            AddSlidingInDirections(walkable, unwalkable, dirs, diagonalRange);
        }

        if (canMoveKnightStyle)
        {
            GetKnightMoves(walkable, unwalkable);
        }
    }

    private void AddSlidingInDirections(List<Vector2Int> walkable, List<Vector2Int> unwalkable, Vector2Int[] dirs, int maxRange)
    {
        foreach (var dir in dirs)
        {
            int steps = 0;
            Vector2Int current = cell;
            while (true)
            {
                current += dir;
                steps++;
                if (!manager.IsInsideBoard(current)) break;
                if (maxRange > 0 && steps > maxRange) break;

                if (!manager.IsWalkablePath(current))
                {
                    unwalkable.Add(current);
                    break;
                }

                ChessPiece piece = manager.GetPieceAt(current);
                if (piece != null)
                {
                    if (piece.isPlayerPiece != isPlayerPiece) 
                        walkable.Add(current);
                    else
                        unwalkable.Add(current);
                    break;
                }
                walkable.Add(current);
            }
        }
    }
}

// ─────────────────────────────────────────
//  Enum ประเภท Piece
// ─────────────────────────────────────────
public enum PieceType
{
    Custom,   // กำหนดเองผ่าน Inspector
    Pawn,     // เบี้ย
    Rook,     // เรือ
    Knight,   // ม้า
    Bishop,   // โคน
    Queen,    // ราชินี
    King      // กษัตริย์
}
