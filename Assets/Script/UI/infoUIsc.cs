using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class infoUIsc : MonoBehaviour

{
[SerializeField] playerAttack playerAttack_;
[SerializeField] playerSwich playerSwich_;
[Header("Skill")]
[SerializeField] SkillDatabaseSO skillDatabaseSO;
[SerializeField] SkillDatabaseSO ultimateSO;
[Header("UI")]
[SerializeField] Image SkillIcon1;//armorskill
[SerializeField] Image SkillIcon2;//ultimate
[SerializeField] Image SkillFrame1;
[SerializeField] Image SkillFrame2;
[SerializeField] Image cooldownSKill;
[SerializeField] Image cooldownultimate;

[Header("Charecter Swich")]
[SerializeField] public Transform CurrentLeader;
void Start()
{
    playerSwich_ = GameObject.Find("playerSwitcher").GetComponent<playerSwich>();
}
void Update(){
    if (playerSwich_ == null
        || playerSwich_.partyMembers == null
        || playerSwich_.leaderIndex < 0
        || playerSwich_.leaderIndex >= playerSwich_.partyMembers.Count) return;

    var leader = playerSwich_.partyMembers[playerSwich_.leaderIndex];
    if (leader == null) return;

    playerAttack_ = leader.GetComponent<playerAttack>();
    if (playerAttack_ == null) return;

    skillDatabaseSO = playerAttack_.Skill;
    ultimateSO = playerAttack_.Ultimate;
    if (skillDatabaseSO == null || ultimateSO == null) return;
    float coolDownskill_ = playerAttack_.GetSkillCooldownRemaining();
    float cooldownultimate_ = playerAttack_.GetUltimateCooldownRemaining();
    SkillIcon1.sprite = skillDatabaseSO.skillIcon;
    SkillIcon2.sprite = ultimateSO.skillIcon;
        if (playerAttack_.CanUseSkill())
        {
            SkillFrame1.color = new Color32(0, 190, 20,140);
        }
        else
        {
            SkillFrame1.color = new Color32(255,0,0,140);
        }
        if (playerAttack_.canuseUltimate())
        {
            SkillFrame2.color = new Color32(0,190,20,140);
        }
        else
        {
            SkillFrame2.color = new Color32(255,0,0,140);
        }
        // if(coolDownskill_ > 0 )
        // {
        //    // cooldownText.text = cooldownTime.ToString("F1");
        //    cooldownSKill.fillAmount = playerAttack_.GetSkillCooldownPercent();
        // }
        // else
        // {
        //     cooldownSKill.fillAmount = 0f;
        // }
        // if(cooldownultimate_ > 0)
        // {
        //     cooldownultimate.fillAmount = playerAttack_.GetUltimateCooldownPercent();
        // }
        // else
        // {
        //     cooldownultimate.fillAmount = 0f;
        // }
}
}
