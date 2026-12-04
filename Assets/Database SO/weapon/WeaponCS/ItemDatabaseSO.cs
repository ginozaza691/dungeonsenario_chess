using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[CreateAssetMenu]
[Serializable]
public class ItemDatabaseSO : ScriptableObject
{
    public string itemName;
    public int itemMaxCapacity;
    public string itemDescription;
    public Sprite itemSprite;
    public Itemtype itemType;
}

[CreateAssetMenu]
public class ArmorDatabaseSO : ItemDatabaseSO
{
    public float armorDefense;
}

[CreateAssetMenu]
public class WeaponDatabaseSO : ItemDatabaseSO
{
    public float weaponDamage;
}




