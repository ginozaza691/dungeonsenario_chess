using Microsoft.Win32.SafeHandles;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class skilluse : MonoBehaviour
{
    public Quaternion defaultq; 
    public PlayerMovement playerMove;
    public playerAttack playerAttack;
    public Transform piwpiwShootingPoint;
    [Header("Skill")]
    public skillEffect skillSo;
    public float skillRange;
    public float skillCoolDown;
    private float lastSkillTime;
    public float Yoffset;
    public float Xoffset;
    [Header("Ultimate")]
    public skillEffect ultimate;
    public float ultimateRange;
    public float ultimateCoolDown;
    public float lastUltimateTime;
    public float YoffsetUltimate;
    public float XoffsetUltimate;
public void useskill()
{
    if (skillSo == null || !CanUseSkill()) return;

UltimateManager.Instance.UseUltimate(Convert.ToInt32(skillCoolDown));
    float direction = playerMove.IsFacingRight ? 1f : -1f;

    
    Vector3 spawnPos = new Vector3(
        piwpiwShootingPoint.position.x + (Xoffset * direction),
        piwpiwShootingPoint.position.y + Yoffset,
        piwpiwShootingPoint.position.z
    );

    GameObject skill = Instantiate(playerAttack.Skill.skillObj, spawnPos, defaultq);

   skillEffect effect = skill.GetComponent<skillEffect>();
    if (effect != null)
    {
        effect.SetDirection(direction);
        effect.SanderName = playerAttack.playerStatus.Name;
    }
    Vector3 skillScale = skill.transform.localScale;
    skillScale.x = Mathf.Abs(skillScale.x) * direction;
    skill.transform.localScale = skillScale;

    lastSkillTime = Time.time;
}

public void useUltimate()
{
    if (ultimate == null || !CanUseultimate()) return;
UltimateManager.Instance.UseUltimate(Convert.ToInt32(ultimateCoolDown));
    float direction = playerMove.IsFacingRight ? 1f : -1f;

    Vector3 spawnPos = new Vector3(
        piwpiwShootingPoint.position.x + (XoffsetUltimate * direction),
        piwpiwShootingPoint.position.y + YoffsetUltimate,
        piwpiwShootingPoint.position.z
    );
    GameObject ult = Instantiate(playerAttack.Ultimate.skillObj, spawnPos, defaultq);
    skillEffect effect = ult.GetComponent<skillEffect>();
if (effect != null)
    {
        effect.SetDirection(direction);
        effect.SanderName = playerAttack.playerStatus.Name;
    }
    Vector3 ultScale = ult.transform.localScale;
    ultScale.x = Mathf.Abs(ultScale.x) * direction;
    ult.transform.localScale = ultScale;

    lastUltimateTime = Time.time;
}
public bool CanUseultimate()
    {
        if(/*Time.time >= lastUltimateTime + ultimateCoolDown && ultimate.name != "none" 
        && */UltimateManager.Instance.TryUseUltimate(Convert.ToInt32(ultimateCoolDown)))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool CanUseSkill()
{
    if(/*Time.time >= lastSkillTime + skillCoolDown&& skillSo.name != "none" 
    && */UltimateManager.Instance.TryUseUltimate(Convert.ToInt32(skillCoolDown)))
        {
            return true;
        }
        else
        {
            return false;
        };
}
    
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(piwpiwShootingPoint.position,skillRange);
    }
public void skillset(SkillDatabaseSO skillSo)
    {
        this.skillSo = skillSo.GetComponent<skillEffect>();
    }
public float GetSkillCooldownRemaining()
{
    float remaining = (lastSkillTime + skillCoolDown) - Time.time;
    return Mathf.Max(0, remaining);
}
public float GetUltimateCooldownRemaining()
{
    float remaining = (lastUltimateTime + ultimateCoolDown) - Time.time;
    return Mathf.Max(0, remaining);
}
public float GetSkillCooldownPercent()
{
    if (skillCoolDown <= 0) return 0;
    return GetSkillCooldownRemaining() / skillCoolDown;
}

public float GetUltimateCooldownPercent()
{
    if (ultimateCoolDown <= 0) return 0;
    return GetUltimateCooldownRemaining() / ultimateCoolDown;
}
public void setnewSkill()
    {
        skillSo = playerAttack.Skill.skillObj.GetComponent<skillEffect>();
        Yoffset = skillSo.Yoffset;
        Xoffset = skillSo.Xoffset;
        skillRange = skillSo.skillRange;
        skillCoolDown = skillSo.cooldown;
        lastSkillTime = -skillCoolDown;
 

        ultimate = playerAttack.Ultimate.skillObj.GetComponent<skillEffect>();
        YoffsetUltimate = ultimate.Yoffset;
        XoffsetUltimate = ultimate.Xoffset;
        ultimateRange = ultimate.skillRange;
        ultimateCoolDown = ultimate.cooldown;
        lastUltimateTime = -ultimateCoolDown;
    }
}