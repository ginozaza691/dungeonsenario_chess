using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Equipment : MonoBehaviour
{
    [SerializeField] private List<EquipmentSlot> equipmentSlot = new();
    public static Equipment Instance { get; set; }

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
    }

    public bool CheckFreeSlot(int slotId)
    {
        bool isSlotFree = false;
        foreach(EquipmentSlot slot in equipmentSlot)
        {
            if(slot.IsFull() == false)
            {
                isSlotFree = true;
            }
        }
        return isSlotFree;
    }

    public void AddItemIntoEquipment(ItemDatabaseSO itemDatabase, int slotId, int itemQuantity = 1)
    {
        //Slot id 
        //Weapon = 1
        //Armor = 2

        //if Add weapon into equipment
        if (slotId == 1)
        {
            WeaponDatabaseSO weaponDatabase = itemDatabase as WeaponDatabaseSO;

            //Add Data Into slot
            equipmentSlot[1].itemData.itemName = weaponDatabase.itemName;
            equipmentSlot[1].itemData.itemQuantity = itemQuantity;
            equipmentSlot[1].itemData.itemDescription = weaponDatabase.itemDescription;
            equipmentSlot[1].itemData.itemSprite = weaponDatabase.itemSprite;
            equipmentSlot[1].itemData.itemType = weaponDatabase.itemType;
            equipmentSlot[1].itemData.weaponDamage = weaponDatabase.weaponDamage;
        }

        //if Add armor into equipment
        else if(slotId == 2)
        {
            ArmorDatabaseSO armorDatabase = itemDatabase as ArmorDatabaseSO;
            equipmentSlot[2].itemData.itemName = armorDatabase.itemName;
            equipmentSlot[2].itemData.itemQuantity = itemQuantity;
            equipmentSlot[2].itemData.itemDescription = armorDatabase.itemDescription;
            equipmentSlot[2].itemData.itemSprite = armorDatabase.itemSprite;
            equipmentSlot[2].itemData.itemType = armorDatabase.itemType;
            equipmentSlot[2].itemData.armorDefense = armorDatabase.armorDefense;
        }
    }

    public void RemoveItemFromEquipment(int slotId)
    {
        equipmentSlot[slotId].itemData.itemName = null;
        equipmentSlot[slotId].itemData.itemQuantity = 0;
        equipmentSlot[slotId].itemData.itemDescription = null;
        equipmentSlot[slotId].itemData.itemSprite = null;
        equipmentSlot[slotId].itemData.itemType = Itemtype.none;
        equipmentSlot[slotId].itemData.itemType = Itemtype.none;
        equipmentSlot[slotId].itemData.weaponDamage = 0;
        equipmentSlot[slotId].itemData.armorDefense = 0;
    }

    public bool CanPlayerUnequipItem(EquipmentSlot slot)
    {
        bool canPlayerUnequip = false;

        // if player select weapon
        if (slot.itemData.itemType == Itemtype.magic
            || slot.itemData.itemType == Itemtype.spear
            || slot.itemData.itemType == Itemtype.sword)
        {
            canPlayerUnequip = true;
        }

        //if player select armor
        else if (slot.itemData.itemType == Itemtype.armor)
        {
            canPlayerUnequip = true;
        }

        return canPlayerUnequip;
    }
}
