using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class EquipmentArmorSO : ScriptableObject
{

    public string itemname;
    public int damge,defence;
    public skillSO skill1;
    public skillSO skill2;
    public Itemtype itemtype;
public void EquipItem()
    {   
        playerSwich playerSwich = GameObject.Find("playerSwitcher").GetComponent<playerSwich>();
        allplayer allplayer = GameObject.Find("statusManager").GetComponent<allplayer>();
        PlayerStatus player1Stat = GameObject.Find("player").GetComponent<PlayerStatus>();
        PlayerStatus player2Stat = GameObject.Find("player1").GetComponent<PlayerStatus>();
        PlayerStatus player3Stat = GameObject.Find("player2").GetComponent<PlayerStatus>();
        PlayerStatus player4Stat = GameObject.Find("player3").GetComponent<PlayerStatus>();
        if (playerSwich.playerActive == true)
        {
            player1Stat.damge += this.damge;
            player1Stat.defence += this.defence;  
            allplayer.UpdateEquipmentStatus();
        }
        else if (playerSwich.player1Active == true)
        {
            player2Stat.damge += this.damge;
            player2Stat.defence += this.defence;
            allplayer.UpdateEquipmentStatus();  
        }
        else if (playerSwich.player2Active == true)
        {
            player3Stat.damge += this.damge;
            player3Stat.defence += this.defence;
            allplayer.UpdateEquipmentStatus();  
        }
        else if (playerSwich.player3Active == true)
        {
            player4Stat.damge += this.damge;
            player4Stat.defence += this.defence;
            allplayer.UpdateEquipmentStatus();  
        }
    }
public void unEquipItem()
    {
                playerSwich playerSwich = GameObject.Find("playerSwitcher").GetComponent<playerSwich>();
        allplayer allplayer = GameObject.Find("statusManager").GetComponent<allplayer>();
        PlayerStatus player1Stat = GameObject.Find("player").GetComponent<PlayerStatus>();
        PlayerStatus player2Stat = GameObject.Find("player1").GetComponent<PlayerStatus>();
        PlayerStatus player3Stat = GameObject.Find("player2").GetComponent<PlayerStatus>();
        PlayerStatus player4Stat = GameObject.Find("player3").GetComponent<PlayerStatus>();
        if (playerSwich.playerActive == true)
        {
            player1Stat.damge -= this.damge;
            player1Stat.defence -= this.defence;  
            allplayer.UpdateEquipmentStatus();
        }
        else if (playerSwich.player1Active == true)
        {
            player2Stat.damge -= this.damge;
            player2Stat.defence -= this.defence;
            allplayer.UpdateEquipmentStatus();  
        }
        else if (playerSwich.player2Active == true)
        {
            player3Stat.damge -= this.damge;
            player3Stat.defence -= this.defence;
            allplayer.UpdateEquipmentStatus();  
        }
        else if (playerSwich.player3Active == true)
        {
            player4Stat.damge -= this.damge;
            player4Stat.defence -= this.defence;
            allplayer.UpdateEquipmentStatus();  
        }
    }
}

