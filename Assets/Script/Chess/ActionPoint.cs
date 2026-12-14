using System;
using UnityEngine;

/// <summary>
/// Action Point System ตาม Design Document (Group 1.pdf)
///
/// - Action max = 2
/// - กลับมาเต็มเมื่อเริ่ม turn
/// - โจมตี/ป้องกัน/สกิล/Ultimate ใช้ 1 action
///
/// Component นี้ถูกเพิ่มอัตโนมัติโดย ChessPieceManager ตอนวางหมากฝ่ายผู้เล่น
/// </summary>
[DisallowMultipleComponent]
public class ActionPoint : MonoBehaviour
{
    [Header("Settings (Design: max = 2)")]
    [Tooltip("จำนวน action point สูงสุด")]
    public int maxAction = 2;

    [Tooltip("เริ่มเกมด้วย action เต็มหรือไม่")]
    public bool startFull = true;

    [Header("Runtime (อ่านอย่างเดียว)")]
    [SerializeField] private int currentAction = 2;

    // ─── Properties ─────────────────────────────────────────────────────────

    public int CurrentAction => currentAction;
    public int MaxAction => maxAction;

    /// <summary>ยังมี action เหลือหรือไม่</summary>
    public bool HasAction => currentAction > 0;

    /// <summary>action หมดแล้วหรือยัง</summary>
    public bool IsExhausted => currentAction <= 0;

    /// <summary>เรียกทุกครั้งที่ action เปลี่ยน</summary>
    public event Action<ActionPoint> OnActionChanged;

    // ─── Lifecycle ──────────────────────────────────────────────────────────

    private void Awake()
    {
        if (startFull)
            currentAction = maxAction;
        currentAction = Mathf.Clamp(currentAction, 0, maxAction);
    }

    // ─── API ────────────────────────────────────────────────────────────────

    /// <summary>ใช้ action 1 point (สำหรับ โจมตี/ป้องกัน/สกิล/Ultimate)</summary>
    public bool UseAction(int amount = 1)
    {
        if (currentAction < amount) return false;

        currentAction = Mathf.Max(0, currentAction - amount);
        OnActionChanged?.Invoke(this);
        return true;
    }

    /// <summary>ตรวจสอบว่ามี action พอใช้หรือไม่</summary>
    public bool CanUseAction(int amount = 1)
    {
        return currentAction >= amount;
    }

    /// <summary>รีเซ็ต action เป็นค่า max (เรียกตอนเริ่ม turn)</summary>
    public void RefillOnTurnStart()
    {
        if (currentAction == maxAction) return;

        currentAction = maxAction;
        OnActionChanged?.Invoke(this);
    }

    /// <summary>เพิ่ม action ตามจำนวนที่ระบุ (clamp ที่ max)</summary>
    public void AddAction(int amount)
    {
        if (amount <= 0) return;

        int newValue = Mathf.Min(currentAction + amount, maxAction);
        if (newValue == currentAction) return;

        currentAction = newValue;
        OnActionChanged?.Invoke(this);
    }

    /// <summary>ตั้งค่า action ตรงๆ</summary>
    public void SetAction(int value)
    {
        int clamped = Mathf.Clamp(value, 0, maxAction);
        if (clamped == currentAction) return;

        currentAction = clamped;
        OnActionChanged?.Invoke(this);
    }
}
