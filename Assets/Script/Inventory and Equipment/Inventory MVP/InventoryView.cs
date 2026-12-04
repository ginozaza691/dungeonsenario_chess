using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryView : MonoBehaviour, IPointerClickHandler
{
    public int SlotIndex { get; set; } //Auto Assign

    [Header("UI")]
    [SerializeField] private TMP_Text itemNameText;//Manual Assign
    [SerializeField] private TMP_Text itemQtyText;//Auto Assign
    [SerializeField] private Image itemIcon; //Auto Assign
    [SerializeField] private TMP_Text itemDescText;// Manual Assign
    [SerializeField] private Image itemDescSprite; // Manual Assign

    public event Action<int> OnViewDetail;
    public event Action<int> OnUseItem;

    public void SetupView( int slotIndex)
    {
        SlotIndex = slotIndex;
    }

    public void UpdateUI(ItemData2 itemData) //Update only Qty and item icon
    {
        itemQtyText.text = itemData.itemQty.ToString();

        if (itemData.itemSO == null) itemIcon.sprite = null;
        else itemIcon.sprite = itemData.itemSO.itemSprite;
        
    }
    public void UpdateUIWhenSelect(ItemData2 itemData) //Update only item name, and item description
    {
        itemNameText.text = itemData.itemSO.itemName;
        itemDescText.text = itemData.itemSO.itemDesc;
        itemDescSprite.sprite = itemData.itemSO.itemSprite;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Click 1 times at the slot = view item detail
        if(eventData.clickCount == 1)
        {
            OnViewDetail?.Invoke(SlotIndex);
        }

        //Click 2 times at the slot = use item
        if(eventData.clickCount >= 2)
        {
            OnUseItem?.Invoke(SlotIndex);
        }
    }
}
