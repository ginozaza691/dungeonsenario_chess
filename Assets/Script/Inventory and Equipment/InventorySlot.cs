using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemData
{
    public int slotId;
    public string itemName;
    public int itemQuantity;
    public int itemMaxCapacity;
    public string itemDescription;
    public Sprite itemSprite;
    public Itemtype itemType;
    public ItemDatabaseSO itemDatabase;
}

public class InventorySlot : MonoBehaviour
{
    public ItemData itemData = new();

    private void Awake()
    {
        GenerateSlotId();
    }

    public bool IsFull()
    {
        bool isSlotFree = false;
        Debug.Log($"Slot Id : {itemData.slotId} is {itemData.itemQuantity}");
        if (itemData.itemQuantity != 0)
        {
            isSlotFree = true;
        }
        return isSlotFree;
    }

    private void GenerateSlotId()
    {
        itemData.slotId = GetInstanceID();
    }
}
