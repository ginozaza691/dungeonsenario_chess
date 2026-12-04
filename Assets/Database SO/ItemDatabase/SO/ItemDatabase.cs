using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ItemDatabase/Item_Database")]
public class ItemDatabase : ScriptableObject
{
    public List<ItemSO> items = new();

    public ItemSO FindByName(string itemName)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != null && items[i].itemName == itemName) return items[i];
        }

        return null;
    }

    public ItemSO GetItemById(ItemId itemId)
    {
        ItemSO itemToReturn = new();

        foreach(var item in items)
        {
            if(item.itemId == itemId)
            {
                itemToReturn = item;
                break;
            }
        }

        return itemToReturn;
    }
}

public enum ItemId //Primary Key 
{
    None
}
