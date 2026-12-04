using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    public bool immune;
    public bool death;
    public float healthAmount;
    public float maxHealth;
    [SerializeField] HealthPotionManager HealthPotionManager_;

    [SerializeField] PlayerStatus_chess playerStatus_;
    private void Start() {
        HealthPotionManager_ = HealthPotionManager.Instance;

        maxHealth = playerStatus_.MaxHp;
        healthAmount = maxHealth;
    }
    void Update()
    {
        if(healthAmount  <= 0)
        {

            death = true;
            this.gameObject.SetActive(false); 
        }
    }
    public void takingDamage(float damage)
    {if(!immune){
        healthAmount -= damage;

        
        // Record damage received by player in DamageTracker
        string playerName = (playerStatus_ != null) ? playerStatus_.name : gameObject.name;
        DungeonGame.DamageTracker.Instance?.RecordDamageReceived("Monster", playerName, damage);
    }}
}

