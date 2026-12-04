using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class inventoryManager : MonoBehaviour
{
    public GameObject inventoryCanvas;
    public bool onInventory;
    public ItemSlot[] itemSlot;
    public itemSo[] itemSo;
    public EquipedSlot[] equipedSlot;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("inventory") && !onInventory)
        {
            Time.timeScale = 0;
            inventoryCanvas.SetActive(true);
            onInventory = true;
        }
        else if (Input.GetButtonDown("inventory") && onInventory)
        {
            Time.timeScale = 1;
            inventoryCanvas.SetActive(false);
            onInventory = false;
        }
    }
    public bool UseItem(string itemName)
    {
        for (int i = 0;i < itemSo.Length;i++)
        {
            if (itemSo[i].itemName == itemName)
            {
                Debug.Log("alradyuseit");
                bool usable = itemSo[i].UseItem();
                return usable;
            }
        }return false;
    }
    public int appItem(string itemName, int itemQuatity, Sprite spriteItem,string itemDescription,Itemtype itemtype)
    {
        for (int i = 0; i < itemSlot.Length; i++)
        {
            // เลือกช่องที่ว่าง หรือเป็นช่องเดียวกัน และยังไม่เต็ม
            if (!itemSlot[i].itemFull && (itemSlot[i].itemName == itemName || itemSlot[i].quatity == 0))
            {
                int leftOver = itemSlot[i].appItem(itemName, itemQuatity, spriteItem,itemDescription,itemtype);

                // ถ้ายังเหลือก็หาช่องอื่นต่อ
                if (leftOver > 0)
                    return appItem(itemName, leftOver, spriteItem,itemDescription,itemtype);
 
                return 0;
            }
        }

        // ถ้ามาไม่พอ ก็คืนจำนวนที่ใส่ไม่ได้
        return itemQuatity;
    }   
 public void deSelected()
    {
        for (int i = 0;i < itemSlot.Length; i++)
        {
            itemSlot[i].selectedPanel.SetActive(false);
            itemSlot[i].thisitemselected = false;
        }
        for(int i = 0; i < equipedSlot.Length; i++)
        {
            equipedSlot[i].selectedPanel.SetActive(false);
            equipedSlot[i].thisitemisselected = false;
        }
    }
}
    public enum Itemtype
    {
        usable,
        Collectible,
        sword,
        armor,
        hammer,
        magic,
        spear,
        none,
        
    }
