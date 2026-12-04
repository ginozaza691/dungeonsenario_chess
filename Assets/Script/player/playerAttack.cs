using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using Unity.VisualScripting;
using UnityEngine;

public class playerAttack : MonoBehaviour
{
    [SerializeField]public PlayerStatus playerStatus;
    
    public SkillDatabaseSO Skill;
    public SkillDatabaseSO Ultimate;
    public bulletSO bullet;
    public Transform piwpiwpoint;
    CurrentState currentState;
    float timeUntilMelee;
    [SerializeField] public Animator attkanimator;
     public float meleeSpeed;
    public float playerbasedamage;
    public Collider2D swordCollider2D;
    public skilluse skilluse;
    public float ultimatedmg;
    private float ultimatelastSkillTime;
    public float ultimateCoolDown;
    private isGrounded IsGrounded;
    public float totalDmg;
    private void Awake() {
    }
    private void Start() {
        
        playerStatus = GetComponent<PlayerStatus>();
        IsGrounded = GetComponent<isGrounded>();
        currentState = GetComponent<CurrentState>();
        skilluse.setnewSkill();
    }
    void Update()
    {
    meleeSpeed = playerStatus.meleeSpeed;
        if (bullet)
        {
            playerbasedamage = bullet.damage;
        }
    else
    {
        playerbasedamage = playerStatus.damge;
    }
       if (timeUntilMelee > 0f)
        timeUntilMelee -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.J) && currentState.botPlayerState == BotPlayerState.playingcharecter)
        {
        attack(this.attkanimator,this.meleeSpeed);
        }
        if (Input.GetKeyDown(KeyCode.K) && currentState.botPlayerState == BotPlayerState.playingcharecter)
        {
            if(skilluse.CanUseSkill()){
            skill(this.attkanimator,buffType.normalAttack);
            skilluse.useskill();
        }}
        if (Input.GetKeyDown(KeyCode.L) && currentState.botPlayerState == BotPlayerState.playingcharecter)
        {
            if(skilluse.CanUseultimate()){
            ultimate(attkanimator,0,buffType.atkBuff);
            skilluse.useUltimate();}
        }
    }
    void OnTriggerEnter2D(Collider2D swordCollider2D)
    {
        if (swordCollider2D.TryGetComponent(out MonsterHealthBar monsterHealth))
        {
            monsterHealth.takingDamage(playerbasedamage);
            Sstatic.Instance.TotalDmg(playerbasedamage,playerStatus.Name);
        }
    }
   public void attack(Animator ani, float meleeSpeed)
    {
        if (timeUntilMelee <= 0f)
        {
            // 🌟 หาค่าทิศทางที่เป็นแค่ 1 (ขวา) หรือ -1 (ซ้าย) อย่างเดียว
            float facingDirection = Mathf.Sign(this.transform.localScale.x);

            if (!IsGrounded.IsGrounded)
            {
                if (bullet)
                {
                    ani.SetTrigger("jumpatk");
                    fire(facingDirection); // ส่งทิศทางที่แก้แล้วไป
                }
                else
                {
                    ani.SetTrigger("jumpatk");
                }
            }
            else
            {
                if (bullet)
                {
                    ani.SetTrigger("attack"); 
                    fire(facingDirection); // ส่งทิศทางที่แก้แล้วไป
                }
                else
                {
                    ani.SetTrigger("attack"); 
                }
            }
            
            timeUntilMelee = meleeSpeed;
        }
    
    }
    public void skill(Animator ani,buffType buffType)
    {
        ani.SetTrigger("skill");
    }
    public void ultimate(Animator ani,float dmg,buffType buffType)
    {

    ani.SetTrigger("ultimate");
    ultimatelastSkillTime = Time.time;
    }
    public void fire(float directionX) 
    {
        GameObject bulleto = Instantiate(bullet.bullet, piwpiwpoint.position, Quaternion.identity);
        
        Vector3 bulletScale = bulleto.transform.localScale;
        bulletScale.x = Mathf.Abs(bulletScale.x) * directionX; 
        bulleto.transform.localScale = bulletScale;

        PlayerBulletScript bulletScript_ = bulleto.GetComponent<PlayerBulletScript>();
        if (bulletScript_)
        {
            bulletScript_.SanderName = playerStatus.Name;
            bulletScript_.dmg = playerbasedamage;
            bulletScript_.speed = bullet.speed;
            bulletScript_.timeleft = bullet.howlong;
            

            bulletScript_.StartGoing(directionX);
        }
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

}
public void setnewSkill()
    {
        skilluse.setnewSkill();
    }
}
public enum buffType
{
    atkBuff,
    defBuff,
    reduceCooldown,
    walkSpeed,
    numberOfUses,
    normalAttack
}
