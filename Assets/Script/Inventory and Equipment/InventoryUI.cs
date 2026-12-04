using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private List<InventorySlot> inventorySlot = new();
    [SerializeField] private List<TMP_Text> quantityText;
    [SerializeField] private List<Image> itemSprite;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemDescText;
    public static InventoryUI Instance { get; set;}

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
    }

    public void RefreshInventoryUI()
    {
        for(int i = 0; i < inventorySlot.Count; i++)
        {
            //Refresh the quanity and sprite of item
            quantityText[i].text = inventorySlot[i].itemData.itemQuantity.ToString();
            itemSprite[i].sprite = inventorySlot[i].itemData.itemSprite;
        }
    }

    public void ShowSelectItemDetails(int slotId)
    {
        for(int i = 0; i < inventorySlot.Count;i++)
        {
            if (inventorySlot[i].itemData.slotId == slotId)
            {
                //Show selected item name and item description
                itemNameText.text = inventorySlot[i].itemData.itemName;
                itemDescText.text = inventorySlot[i].itemData.itemDescription;
            }
        }
    }
}
