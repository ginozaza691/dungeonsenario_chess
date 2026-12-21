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

    static Material _grayMaterial;

    /// <summary>แสดงสถานะตายที่ slot: icon เป็นสีเทา + กากบาทสีแดง</summary>
    public void MarkDead(int index)
    {
        if (index < 0 || index >= playerPotail.Length || playerPotail[index] == null) return;
        Image icon = playerPotail[index];

        if (_grayMaterial == null)
        {
            Shader shader = Resources.Load<Shader>("UIGrayscale");
            if (shader != null) _grayMaterial = new Material(shader);
        }
        if (_grayMaterial != null) icon.material = _grayMaterial;
        else icon.color = Color.gray; // กันกรณีโหลด shader ไม่ได้

        if (icon.transform.Find("DeadCross") != null) return;

        // กากบาท = แท่งสีแดง 2 เส้นหมุน ±45° (ไม่ต้องมีไฟล์รูป)
        Rect r = icon.rectTransform.rect;
        float length = Mathf.Sqrt(r.width * r.width + r.height * r.height) * 0.9f;
        float thickness = Mathf.Max(4f, r.height * 0.1f);

        var cross = new GameObject("DeadCross", typeof(RectTransform));
        cross.layer = icon.gameObject.layer;
        cross.transform.SetParent(icon.transform, false);
        foreach (float angle in new[] { 45f, -45f })
        {
            var bar = new GameObject("bar", typeof(RectTransform), typeof(Image));
            bar.layer = icon.gameObject.layer;
            bar.transform.SetParent(cross.transform, false);
            var rt = (RectTransform)bar.transform;
            rt.sizeDelta = new Vector2(length, thickness);
            rt.localRotation = Quaternion.Euler(0f, 0f, angle);
            var img = bar.GetComponent<Image>();
            img.color = new Color(0.85f, 0.1f, 0.1f, 1f);
            img.raycastTarget = false;
        }
    }

    /// <summary>คืน root GO ของ slot (bgpotail)</summary>
    public GameObject GetSlotRoot(int index)
    {
        if (index < 0 || index >= playerPotail.Length || playerPotail[index] == null) return null;
        return playerPotail[index].transform.parent?.gameObject;
    }
}
