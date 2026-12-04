using System;
using UnityEngine;

/// <summary>
/// ค่าชาร์จ Ultimate ของหมากฝ่ายผู้เล่นแต่ละตัว
///
/// - ใช้ Skill ประจำตัว (index 1) 1 ครั้ง → ชาร์จเพิ่ม 25%
/// - เมื่อชาร์จเต็ม 100% → ใช้ Ultimate ได้
/// - ใช้ Ultimate แล้วชาร์จรีเซ็ตเป็น 0
///
/// Component นี้ถูกเพิ่มอัตโนมัติโดย ChessPieceManager ตอนวางหมากฝ่ายผู้เล่น
/// </summary>
[DisallowMultipleComponent]
public class UltimateCharge : MonoBehaviour
{
    [Header("Charge")]
    [Tooltip("ค่าชาร์จสูงสุด")]
    public float maxCharge = 100f;

    [Tooltip("ชาร์จที่ได้ต่อการใช้ Skill 1 ครั้ง")]
    public float chargePerSkillUse = 25f;

    [Tooltip("เริ่มเกมด้วยชาร์จเต็มหรือไม่")]
    public bool startFull = false;

    [Header("Runtime (อ่านอย่างเดียว)")]
    [SerializeField] private float currentCharge = 0f;

    // ─── Properties ─────────────────────────────────────────────────────────

    public float CurrentCharge => currentCharge;
    public float MaxCharge => maxCharge;
    public float Normalized => maxCharge > 0f ? Mathf.Clamp01(currentCharge / maxCharge) : 0f;
    public bool IsFull => currentCharge >= maxCharge - 0.0001f;

    /// <summary>เรียกทุกครั้งที่ค่าชาร์จเปลี่ยน</summary>
    public event Action<UltimateCharge> OnChargeChanged;

    // ─── Lifecycle ──────────────────────────────────────────────────────────

    private void Awake()
    {
        currentCharge = startFull ? maxCharge : Mathf.Clamp(currentCharge, 0f, maxCharge);
    }

    // ─── API ────────────────────────────────────────────────────────────────

    /// <summary>เพิ่มชาร์จตามจำนวนที่ระบุ</summary>
    public void AddCharge(float amount)
    {
        if (amount <= 0f) return;
        SetCharge(currentCharge + amount);
    }

    /// <summary>เพิ่มชาร์จจากการใช้ Skill 1 ครั้ง</summary>
    public void AddSkillCharge() => AddCharge(chargePerSkillUse);

    /// <summary>ใช้ Ultimate → รีเซ็ตชาร์จ</summary>
    public void ConsumeUltimate() => SetCharge(0f);

    /// <summary>รีเซ็ตชาร์จเป็น 0</summary>
    public void ResetCharge() => SetCharge(0f);

    /// <summary>ตั้งค่าชาร์จตรงๆ (clamp 0..max)</summary>
    public void SetCharge(float value)
    {
        float clamped = Mathf.Clamp(value, 0f, maxCharge);
        if (Mathf.Approximately(clamped, currentCharge)) return;

        currentCharge = clamped;
        OnChargeChanged?.Invoke(this);
    }
}
