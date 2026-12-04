using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MonsterHealthBar : MonoBehaviour
{
    public float healthAmount;
    public float maxHealth;
    public MonsterStatus monsterStatus;
    

    void Start()
    {
        monsterStatus = GetComponent<MonsterStatus>();


        if (monsterStatus != null)
        {
            maxHealth = monsterStatus.healthMonster;
            healthAmount = maxHealth;
        }
    }

    void Update()
    {
        DeathCheck();
        maxHealth = monsterStatus.healthMonster;
    }

    public void takingDamage(float damage)
    {
        if(!monsterStatus.immune)
        {
            healthAmount -= damage;
           // healthBar.fillAmount = healthAmount / maxHealth;
           // monsterStatus.animatorMonster.SetTrigger("takingDamge");
        }
        
        if (monsterStatus.isBoss)
        {
          //  if(!fightStarting){fightStarting = GameObject.Find("fightSceneUI").GetComponent<UIopen>();}
           // fightStarting.updateBossHealthBar(healthAmount,maxHealth,monsterStatus.monsterSO.monsterName,monsterStatus.monsterIcon);
        }
    }

    public void DeathCheck()
    {
        if(healthAmount <= 0 && !monsterStatus.immune)
        {
            Destroy(gameObject); 
        }
    }
}
