using UnityEngine;

/// <summary>ไอเทมประเภทอาวุธ (มี stat ดาเมจ + Skill 1, 2) — ประเภทอาวุธใช้ itemType (sword/magic/...)</summary>
[CreateAssetMenu(menuName = "ItemSO/WeaponDataSO")]
public class WeaponSO : ItemSO
{
    public float damage;

    [Header("Weapon Skills")]
    [Tooltip("Skill 1 ของอาวุธ")]
    public SkillDatabaseSO skill1;

    [Tooltip("Skill 2 ของอาวุธ")]
    public SkillDatabaseSO skill2;
}
