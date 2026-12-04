using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// หน้าช่องเก็บของ (HQ)
///
/// - เปิด/ปิดด้วยปุ่มบนหน้าจอ หรือปุ่มลัด B
/// - ช่องแสดงแค่ไอคอน (+จำนวน), hover = tooltip สรุป, คลิก = รายละเอียดทั้งหมด
/// - ของใช้กดใช้ได้ (เติม stat ให้ผู้เล่น), อุปกรณ์โชว์ stat
/// </summary>
public class InventoryPanelUI : MonoBehaviour
{
    [Header("Panel")]
    public GameObject panel;
    public Button openButton;
    public Button closeButton;

    [Header("Slots")]
    public InventorySlotUI[] slots;

    [Header("Tooltip")]
    public GameObject tooltip;
    public Image tooltipIcon;
    public TMP_Text tooltipName;
    public TMP_Text tooltipMeta;   // ประเภท + จำนวน

    [Header("Detail")]
    public Image detailIcon;
    public TMP_Text detailName;
    public TMP_Text detailCategory;
    public TMP_Text detailDescription;
    public TMP_Text detailCount;
    public TMP_Text detailStats;
    public Button useButton;
    public TMP_Text useButtonLabel;

    [Header("Keys")]
    public KeyCode toggleKey = KeyCode.B;

    private InventorySystem _inventory;
    private int _selected = -1;
    private bool _isOpen;
    private RectTransform _tooltipRect;
    private RectTransform _tooltipParent;

    public bool IsOpen => _isOpen;

    private void Awake()
    {
        // ผูกช่องทุกช่องกับ index + ตัวจัดการ (จำเป็นสำหรับ hover/คลิก)
        if (slots != null)
        {
            for (int i = 0; i < slots.Length; i++)
                if (slots[i] != null) slots[i].Bind(i, this);
        }

        if (openButton != null)
        {
            openButton.onClick.RemoveAllListeners();
            openButton.onClick.AddListener(Toggle);
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(Close);
        }

        if (useButton != null)
        {
            useButton.onClick.RemoveAllListeners();
            useButton.onClick.AddListener(UseSelected);
        }

        if (panel != null) panel.SetActive(false);
        if (tooltip != null)
        {
            _tooltipRect = tooltip.transform as RectTransform;
            _tooltipParent = _tooltipRect != null ? _tooltipRect.parent as RectTransform : null;
            tooltip.SetActive(false);
        }
    }

    private void OnEnable()
    {
        _inventory = InventorySystem.Instance;
        if (_inventory != null) _inventory.OnChanged += Refresh;
    }

    private void OnDisable()
    {
        if (_inventory != null) _inventory.OnChanged -= Refresh;
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            Toggle();
            return;
        }

        if (!_isOpen) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
            return;
        }

        FollowMouse();
    }

    // ─── Open / Close ───────────────────────────────────────────────────────

    public void Toggle()
    {
        if (_isOpen) Close();
        else Open();
    }

    public void Open()
    {
        if (panel == null) return;

        _inventory = InventorySystem.Instance;
        if (_inventory != null && !_isOpen)
        {
            _inventory.OnChanged -= Refresh;
            _inventory.OnChanged += Refresh;
        }

        panel.SetActive(true);
        _isOpen = true;

        SelectSlot(-1); // refreshes slots + detail once
    }

    public void Close()
    {
        if (panel == null) return;

        panel.SetActive(false);
        _isOpen = false;
        HideTooltip();
    }

    // ─── Slots / Tooltip / Detail ───────────────────────────────────────────

    public void SelectSlot(int index)
    {
        _selected = index;
        RefreshSlots();
        RefreshDetail();
    }

    public void ShowTooltip(ItemSO item, int count)
    {
        if (tooltip == null || item == null) return;

        if (tooltipIcon != null)
        {
            tooltipIcon.sprite = item.itemSprite;
            tooltipIcon.enabled = item.itemSprite != null;
        }

        if (tooltipName != null) tooltipName.text = item.itemName;
        if (tooltipMeta != null) tooltipMeta.text = CategoryName(item.category) + "   x" + count;

        tooltip.SetActive(true);
        FollowMouse();
    }

    public void HideTooltip()
    {
        if (tooltip != null) tooltip.SetActive(false);
    }

    private void FollowMouse()
    {
        if (_tooltipRect == null || _tooltipParent == null || !tooltip.activeSelf) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _tooltipParent, Input.mousePosition, null, out Vector2 local);

        _tooltipRect.anchoredPosition = local + new Vector2(18f, -18f);
    }

    // ─── Refresh ────────────────────────────────────────────────────────────

    private void Refresh()
    {
        RefreshSlots();
        RefreshDetail();
    }

    private void RefreshSlots()
    {
        if (_inventory == null) _inventory = InventorySystem.Instance;
        if (slots == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) continue;

            InventorySystem.Stack stack = _inventory != null ? _inventory.GetStack(i) : null;
            slots[i].Refresh(stack, i == _selected);
        }
    }

    private void RefreshDetail()
    {
        InventorySystem.Stack stack = _inventory != null ? _inventory.GetStack(_selected) : null;
        ItemSO item = stack != null ? stack.item : null;

        SetActive(detailIcon != null ? detailIcon.gameObject : null, item != null);

        if (detailIcon != null) detailIcon.sprite = item != null ? item.itemSprite : null;
        if (detailName != null) detailName.text = item != null ? item.itemName : "เลือกไอเทม";
        if (detailCategory != null) detailCategory.text = item != null ? CategoryName(item.category) : string.Empty;
        if (detailDescription != null) detailDescription.text = item != null ? item.itemDesc : string.Empty;
        if (detailCount != null)
            detailCount.text = item != null ? "จำนวน " + stack.count + " / " + item.itemMax : string.Empty;
        if (detailStats != null) detailStats.text = item != null ? StatsText(item) : string.Empty;

        bool usable = item != null && item.category == ItemCategory.Consumable;
        if (useButton != null) useButton.gameObject.SetActive(usable);
        if (useButtonLabel != null) useButtonLabel.text = "ใช้ไอเทม";
    }

    private void UseSelected()
    {
        if (_inventory == null) return;
        if (_inventory.Use(_selected)) RefreshDetail();
    }

    // ─── Helpers ────────────────────────────────────────────────────────────

    private static string StatsText(ItemSO item)
    {
        StringBuilder sb = new StringBuilder();

        if (item is WeaponSO weapon) sb.AppendLine("Damage  +" + weapon.damage);
        if (item is ArmorSO armor) sb.AppendLine("Defense  +" + armor.defense);

        if (item.category == ItemCategory.Consumable && item.buffStat != StatType.None)
            sb.AppendLine(StatName(item.buffStat) + "  +" + item.buffAmount);

        return sb.ToString().TrimEnd();
    }

    private static string CategoryName(ItemCategory category)
    {
        switch (category)
        {
            case ItemCategory.Consumable: return "ของใช้";
            case ItemCategory.Equipment: return "อุปกรณ์";
            default: return "ของปกติ";
        }
    }

    private static string StatName(StatType stat)
    {
        switch (stat)
        {
            case StatType.Health: return "Health";
            case StatType.Damage: return "Damage";
            case StatType.Defense: return "Defense";
            case StatType.MoveSpeed: return "MoveSpeed";
            default: return "Stat";
        }
    }

    private static void SetActive(GameObject go, bool value)
    {
        if (go != null && go.activeSelf != value) go.SetActive(value);
    }
}
