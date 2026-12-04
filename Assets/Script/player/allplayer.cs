using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class allplayer : MonoBehaviour
{
public playerSwich playerSwich;
[SerializeField] public HealthManager hm;
[SerializeField] public PlayerStatus player1;
[SerializeField] public PlayerStatus player2;
[SerializeField] public PlayerStatus player3;
[SerializeField] public PlayerStatus player4;
public TMP_Text HealthText;
public TMP_Text DamgeText;
public TMP_Text DefenceText;
[SerializeField] private TMP_Text preHealthText,preDamgeText,preDefenceText;
[SerializeField] private Image preImage;

private void Start() {
/*
    player1 = GameObject.Find("player").GetComponent<PlayerStatus>();
    player2 = GameObject.Find("player1").GetComponent<PlayerStatus>();
    player3 = GameObject.Find("player2").GetComponent<PlayerStatus>();
    player4 = GameObject.Find("player3").GetComponent<PlayerStatus>();


    UpdateEquipmentStatus();*/
}

    public void UpdateEquipmentStatus()
    {
        if(playerSwich.playerActive == true)
        {
            HealthText.text = player1.maxHealth.ToString();
            DamgeText.text = player1.damge.ToString();
            DefenceText.text = player1.defence.ToString();
        }
        else if(playerSwich.player1Active == true)
        {
            HealthText.text = player2.maxHealth.ToString();
            DamgeText.text = player2.damge.ToString();
            DefenceText.text = player2.defence.ToString();
        }
        else if(playerSwich.player2Active == true)
        {
            HealthText.text = player3.maxHealth.ToString();
            DamgeText.text = player3.damge.ToString();
            DefenceText.text = player3.defence.ToString();
        }
        else if(playerSwich.player3Active == true)
        {
            HealthText.text = player4.maxHealth.ToString();
            DamgeText.text = player4.damge.ToString();
            DefenceText.text = player4.defence.ToString();
        }
    }
    /*public void PreEquipmentStats(int health,int damge,int defence,Sprite sprite)
    {
preHealthText.text == health.ToString();        
    }*/
}
