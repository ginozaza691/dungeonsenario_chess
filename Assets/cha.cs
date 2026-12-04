using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ช่องตัวละคร 1 ช่องในหน้าเลือกตัว (prefab ชื่อ `cha`)
/// แสดงไอคอน + ชื่อ และแจ้งเตือนเมื่อถูกกดเลือก
/// </summary>
public class cha : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] public CharacterSO characterSO;
    [SerializeField] TMP_Text Name;
    [SerializeField] Image Icon;
    [Tooltip("ไฮไลต์ตอนถูกเลือก (ชื่อ object `selected`)")]
    [SerializeField] Image image;

    [Header("Runtime")]
    [Tooltip("ลำดับในรายชื่อตัวละคร")]
    public int index = -1;

    [Tooltip("true = ยังไม่ปลดล็อก กดเลือกไม่ได้")]
    public bool isLocked;

    [Tooltip("สีไอคอนตอนปลดล็อกแล้ว")]
    public Color iconColor = Color.white;

    [Tooltip("สีไอคอนตอนยังไม่ปลดล็อก")]
    public Color lockedIconColor = new Color(0.25f, 0.25f, 0.25f, 1f);

    public System.Action<cha> OnSelected;

    private void Start()
    {
        Refresh();
    }

    /// <summary>ผูกข้อมูลตัวละคร + อัปเดต UI ทันที</summary>
    public void SetCharacter(CharacterSO data, int newIndex)
    {
        characterSO = data;
        index = newIndex;
        Refresh();
    }

    public void SetLocked(bool value)
    {
        isLocked = value;
        Refresh();
    }

    public void SetSelected(bool value)
    {
        if (image != null) image.enabled = value;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isLocked || characterSO == null) return;
        OnSelected?.Invoke(this);
    }

    private void Refresh()
    {
        if (characterSO == null) return;

        if (Name != null) Name.text = characterSO.chaName;
        if (Icon != null)
        {
            Icon.sprite = characterSO.chaIcon;
            Icon.color = isLocked ? lockedIconColor : iconColor;
        }
    }
}
