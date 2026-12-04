using UnityEngine;

public class SkillHolder : MonoBehaviour
{
    [Tooltip("สกิลอาวุธจาก item ที่สวมใส่ (เว้นว่างได้)")]
    public SkillDatabaseSO weaponSkill;

    public SkillDatabaseSO normalAttack;
    public SkillDatabaseSO skill2;
    public SkillDatabaseSO ultimate;
}
