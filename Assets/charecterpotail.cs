using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ติดอยู่บน Playerpotail/Enemypotail
/// ChessSetup เรียก SetIcon() หลัง spawn เพื่อใส่รูปตัวละคร
/// </summary>
public class charecterpotail : MonoBehaviour
{
    [SerializeField] Image[] playerPotail;

    /// <summary>ใส่ icon ที่ index</summary>
    public void SetIcon(int index, Sprite icon)
    {
        if (index < 0 || index >= playerPotail.Length) return;
        if (playerPotail[index] == null || icon == null) return;
        playerPotail[index].sprite = icon;
        playerPotail[index].enabled = true;
    }

    /// <summary>ซ่อน slot ที่ไม่ได้ใช้</summary>
    public void HideSlot(int index)
    {
        if (index < 0 || index >= playerPotail.Length) return;
        var parent = playerPotail[index]?.transform.parent;
        if (parent != null) parent.gameObject.SetActive(false);
    }

    public int SlotCount => playerPotail != null ? playerPotail.Length : 0;

    /// <summary>คืน root GO ของ slot (bgpotail)</summary>
    public GameObject GetSlotRoot(int index)
    {
        if (index < 0 || index >= playerPotail.Length || playerPotail[index] == null) return null;
        return playerPotail[index].transform.parent?.gameObject;
    }
}
