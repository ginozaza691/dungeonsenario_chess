using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using Unity.VisualScripting;
using UnityEngine;

public class MonsterAttack : MonoBehaviour
{
    [SerializeField]public MonsterStatus MonsterStatus_;
    
    public SkillDatabaseSO Skill;
    public SkillDatabaseSO Ultimate;
    CurrentState currentState;
    float timeUntilMelee;
    [SerializeField] public Animator attkanimator;
     public float meleeSpeed;
    public float monsterbasedamage;
    public Collider2D swordCollider2D;
    public Monsterskilluse skilluse;
    private float ultimatelastSkillTime;
    private isGrounded IsGrounded;
    public float totalDmg;
    private void Awake() {
    }
    private void Start() {
        
        MonsterStatus_ = GetComponent<MonsterStatus>();
        IsGrounded = GetComponent<isGrounded>();
        currentState = GetComponent<CurrentState>();
    }
    void Update()
    {
    meleeSpeed = MonsterStatus_.meleeSpeed;
    monsterbasedamage = MonsterStatus_.damgeMonster;
       if (timeUntilMelee > 0f)
        timeUntilMelee -= Time.deltaTime;
    }
    void OnTriggerEnter2D(Collider2D swordCollider2D)
    {
        if(swordCollider2D.tag == "Player")
        {
        if(swordCollider2D.TryGetComponent(out HealthManager healthManager)){
            healthManager.takingDamage(monsterbasedamage);
        }
        if(swordCollider2D.TryGetComponent(out playerAutoplay playerAutoplay))
            {
                playerAutoplay.TakeStun(0.1f,0f,swordCollider2D.transform.position);
            }
        }
    }
    public void attack(Animator ani,float meleeSpeed)
    {
        if (timeUntilMelee <= 0f)
        {
            ani.SetTrigger("attack");
            
            timeUntilMelee = meleeSpeed;
        }

    }
    public void skill(Animator ani,buffType buffType)
    {
        ani.SetTrigger("skill");
    }
    public void ultimate(Animator ani,buffType buffType)
    {

    ani.SetTrigger("ultimate");
    ultimatelastSkillTime = Time.time;
    }
    public bool canuseUltimate()
    {
        return skilluse.CanUseultimate();
    }
    public bool CanUseSkill()
    {
        return skilluse.CanUseSkill();
    }
    public float GetSkillCooldownPercent()
{
    
    return skilluse.GetSkillCooldownPercent();
}
public float GetUltimateCooldownPercent()
{
    return skilluse.GetUltimateCooldownPercent();
}
public float GetSkillCooldownRemaining()
{
    return skilluse.GetSkillCooldownRemaining();
}
public float GetUltimateCooldownRemaining()
{
    return skilluse.GetUltimateCooldownRemaining();

}}
