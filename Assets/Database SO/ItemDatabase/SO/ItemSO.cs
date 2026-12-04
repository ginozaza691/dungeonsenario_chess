using UnityEngine;

/// <summary>ข้อมูลไอเทม 1 ชนิด (ใช้ในหน้าช่องเก็บของ)</summary>
[CreateAssetMenu(menuName = "ItemSO/ItemDataSO")]
public class ItemSO : ScriptableObject
{
    [Header("ข้อมูลพื้นฐาน")]
    public ItemId itemId;
    public string itemName;
    public int itemMax = 10;
    [TextArea] public string itemDesc;
    public Sprite itemSprite;
    public Itemtype itemType;
    public SlotType slotType;

    [Header("การใช้งาน")]
    [Tooltip("ประเภทการใช้งาน")]
    public ItemCategory category = ItemCategory.Normal;

    [Tooltip("stat ที่เพิ่มเมื่อใช้ (ของใช้)")]
    public StatType buffStat = StatType.None;

    [Tooltip("จำนวนที่เพิ่ม")]
    public float buffAmount;
}

/// <summary>ประเภทการใช้งานไอเทม</summary>
public enum ItemCategory
{
    Normal,      // ของปกติ
    Consumable,  // ของใช้
    Equipment    // อุปกรณ์ (อาวุธ/เกราะ)
}

/// <summary>stat ที่ของใช้เพิ่มให้ผู้เล่น</summary>
public enum StatType
{
    None,
    Health,
    Damage,
    Defense,
    MoveSpeed
}
