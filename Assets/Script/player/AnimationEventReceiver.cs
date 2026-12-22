using UnityEngine;

/// <summary>
/// รับ Animation Events จาก animations (normakAttack, kingSkill, etc.)
/// ใส่บน visualroot หรือ object ที่มี Animator
/// </summary>
public class AnimationEventReceiver : MonoBehaviour
{
    [Header("References")]
    [Tooltip("ChessPiece ของตัวละครนี้ (ถ้าไม่ใส่จะหาอัตโนมัติจาก parent)")]
    public ChessPiece chessPiece;

    [Tooltip("ChessPieceManager (ถ้าไม่ใส่จะหาอัตโนมัติ)")]
    public ChessPieceManager pieceManager;

    private void Awake()
    {
        if (chessPiece == null)
            chessPiece = GetComponentInParent<ChessPiece>();
        
        if (pieceManager == null)
            pieceManager = FindFirstObjectByType<ChessPieceManager>();
    }

    /// <summary>
    /// เรียกจาก Animation Event เมื่อต้องการปิดการเคลื่อนที่ (ระหว่าง attack animation)
    /// </summary>
    public void closeMovement()
    {
        if (pieceManager != null)
        {
            pieceManager.isSliding = true;
            Debug.Log("[AnimationEventReceiver] closeMovement - blocking input");
        }
    }

    /// <summary>
    /// เรียกจาก Animation Event เมื่อ attack animation จบ → เปิดให้เคลื่อนที่ได้
    /// </summary>
    public void openMovement()
    {
        if (pieceManager != null)
        {
            pieceManager.isSliding = false;
            Debug.Log("[AnimationEventReceiver] openMovement - input enabled");
        }
    }

    /// <summary>
    /// Animation Event สำหรับ attack hit (ถ้ามี)
    /// </summary>
    public void onAttackHit()
    {
        Debug.Log("[AnimationEventReceiver] onAttackHit");
    }

    /// <summary>
    /// Animation Event สำหรับจบ animation
    /// </summary>
    public void onAnimationEnd()
    {
        Debug.Log("[AnimationEventReceiver] onAnimationEnd");
    }
}
