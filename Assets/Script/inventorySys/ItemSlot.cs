using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IPointerClickHandler
{
    public String itemName;
    public int quatity;
    public Sprite itemSprite;
    public bool itemFull;
    public string itemDescription1;
    public Itemtype itetype = new Itemtype();

    public Image itemDescriptionImage;
    public TMP_Text itemDescriptionName;
    public TMP_Text itemDescription;
    [SerializeField] private int  maxNumberOfItem;
    [SerializeField] private TMP_Text quatityText;
    [SerializeField] private Image itemImage;
    [TextArea]
    [SerializeField] private string itemDescription2;
    [SerializeField] Sprite emptysprite;
    [SerializeField] EquipedSlot weapon,armor;
        public PlayerStatus playerStatus;
    public PlayerStatus playerStatus1;
    public PlayerStatus playerStatus2;
    public PlayerStatus playerStatus3;


    public GameObject selectedPanel;
    public bool thisitemselected;
    public inventoryManager inventorymanager;

private void Start() {
        inventorymanager = GameObject.Find("inventory").GetComponent<inventoryManager>();
                playerStatus = GameObject.Find("player").GetComponent<PlayerStatus>();
    playerStatus1 = GameObject.Find("player1").GetComponent<PlayerStatus>();
    playerStatus2 = GameObject.Find("player2").GetComponent<PlayerStatus>();
    playerStatus3 = GameObject.Find("player3").GetComponent<PlayerStatus>();

}
public int appItem(string itemName, int itemQuatity,Sprite spriteItem,string itemDescription1,Itemtype itemtype)
    {
        this.itemDescription1 = itemDescription1;
        //check if slot is full
        if (itemFull)
            return itemQuatity;

this.itetype = itemtype;
        //update Name
        this.itemName = itemName;
        //update quatity
        
        //update image
        this.itemSprite = spriteItem;
        itemImage.enabled = true;
        itemImage.sprite = this.itemSprite;
        this.quatity += itemQuatity;
        if (this.quatity >= maxNumberOfItem)
        {
            quatityText.text = maxNumberOfItem.ToString();
            quatityText.enabled = true;
            itemFull = true;

            //return left over
            int extraItems = this.quatity - maxNumberOfItem;
            this.quatity = maxNumberOfItem;
            return extraItems;
        }
        //update quatitytext
        quatityText.text = this.quatity.ToString();
        quatityText.enabled = true;

        return 0;    
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            onLeftclick();
        }
           if(eventData.button == PointerEventData.InputButton.Right)
        {
            onrightclick();
        }
    }

    private void onrightclick()
    {
        
    }

    private void onLeftclick()
    {
        if (this.thisitemselected == true && itetype != Itemtype.usable)
        {
            equipGear();

        }
        else
            {
            inventorymanager.deSelected();
            selectedPanel.SetActive(true);
            thisitemselected = true;
            itemDescriptionName.text = itemName;
            itemDescription.text = itemDescription1;
            itemDescriptionImage.sprite = itemSprite;
            if(itemDescriptionImage.sprite == null)
            {
                itemDescriptionImage.sprite = emptysprite;
            }
        }
    }
    private void equipGear()
    {
        if(itetype == Itemtype.sword)
        {
            weapon.equipGear(itemSprite,itemName,itemDescription1,itetype);
        }
        if(itetype == Itemtype.armor)
        {
            armor.equipGear(itemSprite,itemName,itemDescription1,itetype);
        }
        emptyslot();
    }
    public void emptyslot()
    {
        quatityText.enabled = false;
        itemImage.sprite = emptysprite;
        itemDescriptionName.text = "";
        itemDescription.text = "";
        itemDescriptionImage.sprite = emptysprite;
        itemFull = false;
        itemName = "";
        quatity = 0;
        itemSprite = emptysprite;
        itetype = Itemtype.none;
        itemDescription1 = "";
        itemFull = false;

    }
}
