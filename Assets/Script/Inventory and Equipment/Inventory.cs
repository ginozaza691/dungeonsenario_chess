using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<InventorySlot> inventorySlot = new List<InventorySlot>();
    public static Inventory Instance { get; set; }

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
    }

    public int CheckFreeSlot()
    {
        int freeSlot = -1;

        foreach(InventorySlot slot in inventorySlot)
        {
            if(slot.IsFull() == false)
            {
                freeSlot = slot.itemData.slotId;
                break;
            }
        }
        return freeSlot;
    }

    public void AddItemIntoInventory(ItemDatabaseSO itemDatabase, int itemQuantity, int slotId)
    {
        InventorySlot slotToAdd = FindInventorySlotFromId(slotId);

        slotToAdd.itemData.itemName = itemDatabase.itemName;
        slotToAdd.itemData.itemQuantity += itemQuantity; //increase quantity
        slotToAdd.itemData.itemMaxCapacity = itemDatabase.itemMaxCapacity;
        slotToAdd.itemData.itemDescription = itemDatabase.itemDescription;
        slotToAdd.itemData.itemSprite = itemDatabase.itemSprite;
        slotToAdd.itemData.itemType = itemDatabase.itemType;
    }

    public void RemoveItemFromInventory(int slotId, int quantity)
    {
        InventorySlot slotToRemove = FindInventorySlotFromId(slotId);

        slotToRemove.itemData.itemQuantity -= quantity; //decrese quantity

        if(slotToRemove.itemData.itemQuantity == 0)// if the item has quantity = 0 reset the slotId   
        {
            slotToRemove.itemData.itemName = null;
            slotToRemove.itemData.itemQuantity = 0; //increase quantity
            slotToRemove.itemData.itemMaxCapacity = 0;
            slotToRemove.itemData.itemDescription = null;
            slotToRemove.itemData.itemSprite = null;
            slotToRemove.itemData.itemType = Itemtype.none;
            slotToRemove.itemData.itemDatabase = null;
        }
    }

    private InventorySlot FindInventorySlotFromId(int slotId)
    {
        int returnIndex = 0;

        for(int i = 0; i < inventorySlot.Count; i++)
        {
            if (inventorySlot[i].itemData.slotId == slotId)
            {
                returnIndex = i;
                break;
            }
        }

        return inventorySlot[returnIndex];
        
    }

    public bool CanPlayerUseItem(InventorySlot slot)
    {
        bool canPlayerUse = false;

        //1. if Select weapon in inventory
        if (slot.itemData.itemType == Itemtype.magic
            || slot.itemData.itemType == Itemtype.spear
            || slot.itemData.itemType == Itemtype.sword
            && Equipment.Instance.CheckFreeSlot(1) == true)
        {
            canPlayerUse = true;
        }

        //2. if Select armor in inventoty
        else if (slot.itemData.itemType == Itemtype.armor
                && Equipment.Instance.CheckFreeSlot(2) == true)                  
        {
            canPlayerUse = true;
        }

        //3. if select usable item


        return canPlayerUse;

    }
}
