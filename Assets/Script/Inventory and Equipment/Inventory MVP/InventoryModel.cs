using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SlotType
{
    General, Weapon, Armor
}

[Serializable]
public struct ItemData2
{
    public int itemQty;
    public SlotType slotType; //Only for equipment slot
    public ItemSO itemSO;
}

[Serializable]
public class InventoryModel
{
    public ItemData2[] itemData;
    public event Action<int> OnInventoryChange;

    public InventoryModel(int slotQty)
    {
        itemData = new ItemData2[slotQty];
    }

    public void AddItem(ItemSO itemSO, int itemQty, int slotIndex)
    {
        itemData[slotIndex].itemQty += itemQty;
        itemData[slotIndex].itemSO = itemSO;

        OnInventoryChange?.Invoke(slotIndex);

    }
    public void RemoveItem(int slotIndex, int itemQty)
    {
        itemData[slotIndex].itemQty -= itemQty;

        //if the slot has qty = 0
        if (itemData[slotIndex].itemQty == 0)
        {
            itemData[slotIndex].itemQty = 0;
            itemData[slotIndex].itemSO = null;
        }

        OnInventoryChange?.Invoke(slotIndex);
    }
    public ItemData2 InventorySlotDetail(int slotIndex)
    {
        return itemData[slotIndex];
    }

    public int FindFreeInventorySlot(ItemSO itemSO) //return the inventory slot index
    {
        int freeSlot = -1; //if free slot = -1 means there is no empty inventory slot
        
        for(int i = 0; i < itemData.Length; i++)
        {
            if (itemData[i].itemSO == null)
            {
                freeSlot = i;
                break;
            }

            else if (itemData[i].itemQty < itemSO.itemMax 
                    && itemData[i].itemSO == itemSO)
            {
                freeSlot = i;
                break;
            }
        }

        return freeSlot;
    }
}
