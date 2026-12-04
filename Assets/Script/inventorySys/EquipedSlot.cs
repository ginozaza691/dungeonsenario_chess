using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using System;

public class EquipedSlot : MonoBehaviour
{
//[SerializeField] public swordChange swordChange;
[SerializeField] private Image slotImage;
private TMP_Text slotName;

[SerializeField] private Itemtype itemtype;
private Sprite itemSprite;
private string itemName;
private string itemDescription;
[SerializeField]public GameObject selectedPanel;
[SerializeField] public bool thisitemisselected;
[SerializeField] private Sprite enptysprite;
[SerializeField] public bool slotInUse;
public inventoryManager inventoryManager;
public playerSwich playerSwich;

//public EquipmentSolibray equipmentSolibray;
public PlayerStatus player,player1,player2,player3;

private void Start() 
{
  inventoryManager = GameObject.Find("inventory").GetComponent<inventoryManager>();
  //equipmentSolibray = GameObject.Find("inventory").GetComponent<EquipmentSolibray>();
  playerSwich = GameObject.Find("playerSwitcher").GetComponent<playerSwich>();
    player = GameObject.Find("player").GetComponent<PlayerStatus>();
    player1 = GameObject.Find("player1").GetComponent<PlayerStatus>();
    player2 = GameObject.Find("player2").GetComponent<PlayerStatus>();
    player3 = GameObject.Find("player3").GetComponent<PlayerStatus>();
}
public void setZero()
    {
       this.itemSprite = enptysprite;
        slotImage.sprite = this.enptysprite;
    }

public void equipGear(Sprite itemSprite, string itemName, string itemDescription,Itemtype itemtype)
    {
        /*if (slotInUse && thisitemisselected)
        {
            uneqiupedGear();
        }
      this.itemIcon = itemIcon;
      slotImage.sprite = this.itemIcon;
      //slotName.enabled = false;
      this.itemName = itemName;
      this.itemDescription = itemDescription;
      if (itemtype != Itemtype.armor){
        for (int i = 0;i < equipmentSolibray.equipmentSOWeapon.Length;i++)
            {
                
                if(equipmentSolibray.equipmentSOWeapon[i].itemname == this.itemName)
                {equipmentSolibray.equipmentSOWeapon[i].EquipItem();
                    if(playerSwich.playerActive == true)
                {
                    player.weaponplayerEquipment(itemIcon,itemName,itemDescription,itemtype);
                }
                else if(playerSwich.player1Active == true)
                {
                    player1.weaponplayerEquipment(itemIcon,itemName,itemDescription,itemtype);
                }
                else if(playerSwich.player2Active == true)
                {
                    player2.weaponplayerEquipment(itemIcon,itemName,itemDescription,itemtype);
                }
                else if(playerSwich.player3Active == true)
                {
                    player3.weaponplayerEquipment(itemIcon,itemName,itemDescription,itemtype);
                }
                } 
            }
        }
    else
        {
        for (int i = 0;i < equipmentSolibray.equipmentSOArmor.Length;i++)
            {   
             
                if(equipmentSolibray.equipmentSOArmor[i].itemname == this.itemName)
                {
                    equipmentSolibray.equipmentSOArmor[i].EquipItem();
                if(playerSwich.playerActive == true)
                    {
                        player.armorplayerEquipment(itemIcon,itemName,itemDescription,itemtype);
                    }
                else if(playerSwich.player1Active == true)
                    {
                        player1.armorplayerEquipment(itemIcon,itemName,itemDescription,itemtype);
                    }
                else if(playerSwich.player2Active == true)
                    {
                        player2.armorplayerEquipment(itemIcon,itemName,itemDescription,itemtype);
                    }
                else if(playerSwich.player3Active == true)
                    {
                        player3.armorplayerEquipment(itemIcon,itemName,itemDescription,itemtype);
                    }
                } 
                
        } }
      slotInUse = true;  
      swordChange.setGFX(itemIcon);*/
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OnLeftClick();
        }
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            OnRightClick();
        }
    }

    private void OnRightClick()
    {
        uneqiupedGear();
    }

    private void OnLeftClick()
    {
        if(thisitemisselected && slotInUse)
        {
            uneqiupedGear();
        }
        else
        {
          inventoryManager.deSelected();
            selectedPanel.SetActive(true);
            thisitemisselected = true;
        }
    }

    private void uneqiupedGear()
    {
      inventoryManager.deSelected();
      inventoryManager.appItem(itemName,1,itemSprite,itemDescription,Itemtype.Collectible);
 /*       this.itemIcon = enptysprite;
        slotImage.sprite = this.enptysprite;
        slotInUse = false;
        clearEquipedSlot();
        if (itemtype != Itemtype.armor){
        for (int i = 0;i < equipmentSolibray.equipmentSOWeapon.Length;i++)
            {if(equipmentSolibray.equipmentSOWeapon[i].itemname == this.itemName){
                if(playerSwich.playerActive == true && player.weaponslotInUse == true)
                    {
                        player.unequipWeaponPlayerEquipment();
                        equipmentSolibray.equipmentSOWeapon[i].unEquipItem();
                    }
                else if(playerSwich.player1Active == true && player1.weaponslotInUse == true)
                    {
                        player1.unequipWeaponPlayerEquipment();
                        equipmentSolibray.equipmentSOWeapon[i].unEquipItem();
                    }
                else if(playerSwich.player2Active == true && player2.weaponslotInUse == true)
                    {
                        player2.unequipWeaponPlayerEquipment();
                        equipmentSolibray.equipmentSOWeapon[i].unEquipItem();
                    }
                else if(playerSwich.player3Active == true && player3.weaponslotInUse == true)
                    {
                        player3.unequipWeaponPlayerEquipment();
                        equipmentSolibray.equipmentSOWeapon[i].unEquipItem();
                    }
                } 
            }
            }
        else
        {
        for (int i = 0;i < equipmentSolibray.equipmentSOArmor.Length;i++)
            {
                if(equipmentSolibray.equipmentSOArmor[i].itemname == this.itemName)
                {
                if(playerSwich.playerActive == true && player.armorslotInUse == true)
                    {
                        player.unequipArmorPlayerEquipment();
                        equipmentSolibray.equipmentSOArmor[i].unEquipItem();
                    }
                else if(playerSwich.player1Active == true && player1.armorslotInUse == true)
                    {
                        player1.unequipArmorPlayerEquipment();
                        equipmentSolibray.equipmentSOArmor[i].unEquipItem();
                    }
                else if(playerSwich.player2Active == true && player2.armorslotInUse == true)
                    {
                        player2.unequipArmorPlayerEquipment();
                        equipmentSolibray.equipmentSOArmor[i].unEquipItem();
                    }
                else if(playerSwich.player3Active == true && player3.armorslotInUse == true)
                    {
                        player3.unequipArmorPlayerEquipment();
                        equipmentSolibray.equipmentSOArmor[i].unEquipItem();
                    }
                }
                }
        } */
        }
    
    public void clearEquipedSlot()
    {
        slotImage.sprite = enptysprite;
        itemName = "";
        itemSprite = enptysprite;
        itemDescription = "";
        slotInUse = false;
    }
}
