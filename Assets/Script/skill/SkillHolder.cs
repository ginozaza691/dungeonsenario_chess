using UnityEngine;

/// <summary>
/// สกิลของตัวละคร: โจมตีปกติ + Ultimate เป็นของตัวละคร
/// ส่วน Skill 1, 2 มาจากอาวุธที่สวมใส่ (ไม่สวมอาวุธ = ไม่มีสกิลอาวุธ)
/// </summary>
public class SkillHolder : MonoBehaviour
{
    [Tooltip("อาวุธที่สวมใส่")]
    public WeaponSO weapon;

    public SkillDatabaseSO normalAttack;
    public SkillDatabaseSO ultimate;

    // shortcut: ไม่มีอาวุธใช้ SO ของ normalAttack เป็น Skill 1 ไปก่อน, เอาออกเมื่อทุกตัวมีอาวุธของตัวเอง
    public SkillDatabaseSO Skill1 => weapon != null ? weapon.skill1 : normalAttack;
    public SkillDatabaseSO Skill2 => weapon != null ? weapon.skill2 : null;

    /// <summary>ตัวละครนี้ถนัดอาวุธประเภทนี้หรือไม่ (CharacterSO.weaponType)</summary>
    public bool CanEquip(WeaponSO w)
    {
        if (w == null) return false;
        var status = GetComponent<PlayerStatus_chess>();
        return status != null && status.characterData != null &&
               status.characterData.weaponType == w.itemType;
    }

    /// <summary>สวมอาวุธ — คืน false ถ้าไม่ถนัด</summary>
    public bool Equip(WeaponSO w)
    {
        if (!CanEquip(w)) return false;
        weapon = w;
        return true;
    }

    public void Unequip() => weapon = null;
}
