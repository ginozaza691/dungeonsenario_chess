/// <summary>
/// Singleton ที่จัดการ State ของ Piece ที่ถูกเลือกอยู่
/// - IDLE  : พร้อมเดิน
/// - ATK   : กดปุ่ม Skill/Ultimate/NormalAttack แล้ว พร้อมโจมตีเป้าหมาย
/// </summary>
public class PieceStateManager
{
    // ─── Singleton ──────────────────────────────────────────────────────────

    private static PieceStateManager _instance;
    public static PieceStateManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new PieceStateManager();
            return _instance;
        }
    }

    // ─── State Enum ─────────────────────────────────────────────────────────

    public enum PieceState
    {
        IDLE,   // กำลังจะเดิน (default)
        ATK,    // กดปุ่มสกิล/โจมตีแล้ว รอคลิก target เพื่อโจมตี
    }

    // ─── Current State ──────────────────────────────────────────────────────

    private PieceState _current = PieceState.IDLE;

    public PieceState Current => _current;

    public bool IsATK  => _current == PieceState.ATK;
    public bool IsIDLE => _current == PieceState.IDLE;

    // ─── API ────────────────────────────────────────────────────────────────

    /// <summary>
    /// เข้าสู่โหมดโจมตี — เรียกเมื่อกดปุ่ม skill / ultimate / normalAttack
    /// </summary>
    public void SetATK()
    {
        _current = PieceState.ATK;
        UnityEngine.Debug.Log("[PieceStateManager] State → ATK");
    }

    /// <summary>
    /// รีเซ็ตกลับ IDLE — เรียกเมื่อ deselect piece หรือหลังโจมตีเสร็จ
    /// </summary>
    public void SetIDLE()
    {
        _current = PieceState.IDLE;
        UnityEngine.Debug.Log("[PieceStateManager] State → IDLE");
    }
}
