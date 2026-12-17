using System;
using UnityEngine;

/// <summary>
/// Mana ของ "หมากฝ่ายผู้เล่น" แต่ละตัว
///
/// - ใช้ mana ทุกครั้งที่ "ใช้สกิล" (ทั้ง 3 สกิล: Normal Attack / Skill 2 / Ultimate)
/// - ต้นทุน mana ของแต่ละสกิลกำหนดเป็นเปอร์เซ็นต์ของ max mana (แยกช่องต่อสกิล)
/// - หมากฝ่ายศัตรูจะไม่ถูกติด Component นี้
/// - UI จะถูกอัปเดตผ่าน PlayerManaBar
///
/// Component นี้จะถูกเพิ่มอัตโนมัติโดย ChessPieceManager ตอนวางหมากฝ่ายผู้เล่น
/// </summary>
[DisallowMultipleComponent]
public class PlayerMana : MonoBehaviour
{
    /// <summary>จำนวนสกิลที่รองรับ (Normal Attack, Skill ตัวละคร, Ultimate, Skill อาวุธ)</summary>
    public const int SkillCount = 4;

    [Header("ค่าตั้งต้น (PlayerManaBar จะ override ให้อีกที)")]
    [Tooltip("ค่า mana สูงสุด")]
    public float maxMana = 100f;

    [Tooltip("เปอร์เซ็นต์ mana ที่ใช้ต่อ Normal Attack (25 = 25%)")]
    [Range(0f, 100f)]
    public float normalAttackCostPercent = 0f;

    [Tooltip("เปอร์เซ็นต์ mana ที่ใช้ต่อ Skill 2 (25 = 25%)")]
    [Range(0f, 100f)]
    public float skill2CostPercent = 10f;

    [Tooltip("เปอร์เซ็นต์ mana ที่ใช้ต่อ Ultimate (25 = 25%)")]
    [Range(0f, 100f)]
    public float ultimateCostPercent = 20f;

    [Tooltip("เมื่อ mana ไม่พอ ห้ามใช้สกิลนั้น")]
    public bool preventSkillWhenInsufficient = true;

    [Tooltip("เริ่มเกมด้วย mana เต็มหรือไม่")]
    public bool startFull = true;

    [Header("Runtime (อ่านอย่างเดียว)")]
    [SerializeField] private float currentMana = 100f;

    // ─── Properties ─────────────────────────────────────────────────────────

    public float CurrentMana => currentMana;

    public float MaxMana => maxMana;

    /// <summary>ค่า mana 0..1 ใช้กับ Image.fillAmount</summary>
    public float Normalized =>
        maxMana > 0f ? Mathf.Clamp01(currentMana / maxMana) : 0f;

    /// <summary>mana หมดแล้วหรือยัง</summary>
    public bool IsExhausted => currentMana <= 0.0001f;

    /// <summary>เรียกทุกครั้งที่ mana เปลี่ยน (ใช้ให้ UI อัปเดตได้)</summary>
    public event Action<PlayerMana> OnManaChanged;

    // ─── Lifecycle ──────────────────────────────────────────────────────────

    private void Awake()
    {
        if (startFull || currentMana <= 0f)
            currentMana = maxMana;

        currentMana = Mathf.Clamp(currentMana, 0f, maxMana);
    }

    // ─── API ────────────────────────────────────────────────────────────────

    /// <summary>เปอร์เซ็นต์ต้นทุน mana ของสกิล index (0=Normal, 1=Skill2, 2=Ultimate)</summary>
    public float GetSkillCostPercent(int skillIndex)
    {
        switch (skillIndex)
        {
            case 0:  return normalAttackCostPercent;
            case 1:  return skill2CostPercent;
            case 2:  return ultimateCostPercent;
            case 3:  return skill2CostPercent; // สกิลอาวุธ = ราคาเดียวกับสกิล
            default: return 0f;
        }
    }

    /// <summary>จำนวน mana ที่ใช้ของสกิล index</summary>
    public float GetSkillCost(int skillIndex)
        => maxMana * Mathf.Clamp01(GetSkillCostPercent(skillIndex) / 100f);

    /// <summary>mana พอใช้สกิล index หรือไม่</summary>
    public bool CanUseSkill(int skillIndex)
    {
        if (skillIndex < 0 || skillIndex >= SkillCount) return true; // ไม่รู้จักสกิล → ไม่บล็อก
        if (!preventSkillWhenInsufficient) return true;
        return currentMana >= GetSkillCost(skillIndex);
    }

    /// <summary>
    /// หัก mana สำหรับการใช้สกิล index
    /// คืนค่า true ถ้าหักสำเร็จ (false = mana ไม่พอ ไม่หัก)
    /// </summary>
    public bool ConsumeForSkill(int skillIndex)
    {
        if (skillIndex < 0 || skillIndex >= SkillCount) return true;

        float cost = GetSkillCost(skillIndex);
        if (currentMana < cost) return false;

        currentMana = Mathf.Max(0f, currentMana - cost);
        OnManaChanged?.Invoke(this);
        return true;
    }

    /// <summary>หัก mana ตามจำนวนที่ระบุ</summary>
    public void UseMana(float amount)
    {
        if (amount <= 0f) return;

        currentMana = Mathf.Clamp(currentMana - amount, 0f, maxMana);
        OnManaChanged?.Invoke(this);
    }

    /// <summary>เติม mana จนเต็ม</summary>
    public void Refill()
    {
        SetMana(maxMana);
    }

    /// <summary>เติม mana ตามเปอร์เซ็นต์ของ max (10 = 10%)</summary>
    public void RegenPercent(float percent)
    {
        if (percent <= 0f) return;

        float amount = maxMana * Mathf.Clamp01(percent / 100f);
        SetMana(currentMana + amount);
    }

    /// <summary>ตั้งค่า mana ตรงๆ (clamp 0..max)</summary>
    public void SetMana(float value)
    {
        currentMana = Mathf.Clamp(value, 0f, maxMana);
        OnManaChanged?.Invoke(this);
    }

    /// <summary>ตั้งค่า max / ต้นทุนต่อสกิล (เรียกโดย PlayerManaBar)</summary>
    public void Configure(float newMax,
                          float newNormalCost, float newSkill2Cost, float newUltimateCost,
                          bool preventWhenInsufficient)
    {
        newMax = Mathf.Max(1f, newMax);
        newNormalCost = Mathf.Clamp(newNormalCost, 0f, 100f);
        newSkill2Cost = Mathf.Clamp(newSkill2Cost, 0f, 100f);
        newUltimateCost = Mathf.Clamp(newUltimateCost, 0f, 100f);

        // ไม่มีอะไรเปลี่ยน → ไม่ต้องทำซ้ำ (กัน event ยิงทุกเฟรม)
        if (Mathf.Approximately(maxMana, newMax) &&
            Mathf.Approximately(normalAttackCostPercent, newNormalCost) &&
            Mathf.Approximately(skill2CostPercent, newSkill2Cost) &&
            Mathf.Approximately(ultimateCostPercent, newUltimateCost) &&
            preventSkillWhenInsufficient == preventWhenInsufficient)
            return;

        bool maxChanged = !Mathf.Approximately(maxMana, newMax);

        maxMana = newMax;
        normalAttackCostPercent = newNormalCost;
        skill2CostPercent = newSkill2Cost;
        ultimateCostPercent = newUltimateCost;
        preventSkillWhenInsufficient = preventWhenInsufficient;

        // ถ้าเพิ่งเปลี่ยน max ให้เติมเต็มถ้า startFull
        if (maxChanged && startFull)
            currentMana = maxMana;
        else
            currentMana = Mathf.Clamp(currentMana, 0f, maxMana);

        OnManaChanged?.Invoke(this);
    }
}
