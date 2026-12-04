using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ช่องเก็บของ 1 ช่อง — แสดงแค่ไอคอน (+จำนวน) และแจ้ง InventoryUI ตอน hover/คลิก
/// </summary>
public class InventorySlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("References")]
    public Image icon;
    public TMP_Text countText;
    public Button button;

    [Header("สี")]
    public Color emptyColor = new Color(0.85f, 0.8f, 0.68f, 1f);
    public Color itemColor = new Color(1f, 1f, 1f, 1f);
    public Color selectedColor = new Color(0.451f, 0.451f, 0.871f, 1f);

    private int _index;
    private InventoryPanelUI _owner;
    private ItemSO _item;
    private bool _hovered;

    public ItemSO Item => _item;

    public int Count
    {
        get
        {
            InventorySystem system = InventorySystem.Instance;
            if (system == null) return 0;

            InventorySystem.Stack stack = system.GetStack(_index);
            return stack != null ? stack.count : 0;
        }
    }

    public void Bind(int index, InventoryPanelUI owner)
    {
        _index = index;
        _owner = owner;

        if (button == null) button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }
    }

    /// <summary>อัปเดตไอคอน/จำนวน</summary>
    public void Refresh(InventorySystem.Stack stack, bool selected)
    {
        _item = stack != null ? stack.item : null;

        if (icon != null)
        {
            icon.sprite = _item != null ? _item.itemSprite : null;
            icon.enabled = _item != null && _item.itemSprite != null;
        }

        if (countText != null)
        {
            countText.gameObject.SetActive(_item != null);
            countText.text = _item != null ? stack.count.ToString() : string.Empty;
        }

        if (button != null && button.targetGraphic != null)
            button.targetGraphic.color = selected ? selectedColor : (_item != null ? itemColor : emptyColor);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_item == null || _owner == null) return;

        _hovered = true;
        _owner.ShowTooltip(_item, Count);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _hovered = false;
        _owner?.HideTooltip();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _owner?.SelectSlot(_index);
    }

    private void OnClick()
    {
        _owner?.SelectSlot(_index);
    }

    private void OnDisable()
    {
        if (_hovered)
        {
            _hovered = false;
            _owner?.HideTooltip();
        }
    }
}
