using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WeaponAndArmorData : ItemData
{
    public float weaponDamage;
    public float armorDefense;
}

public class EquipmentSlot : MonoBehaviour
{
    public WeaponAndArmorData itemData = new();

    public bool IsFull()
    {
        bool isSlotFree = false;

        if(itemData.itemQuantity != 0)
        {
            isSlotFree = true;
        }

        return isSlotFree;
    }
}
