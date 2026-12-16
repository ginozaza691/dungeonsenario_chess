using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// จุดสีแดง 2 จุดบน Skill Action Bar
/// ทุกครั้งที่ใช้ action (skill/ultimate/normalAttack/manaRefill+10%) จะลด 1 จุด
/// หมดจุด = ใช้ action ไม่ได้อีก จนกว่าจะเทิร์นถัดไป
/// </summary>
public class ActionPoint : MonoBehaviour
{
    public static ActionPoint Instance;

    [Header("Settings")]
    [Tooltip("จำนวน action point สูงสุดต่อตัวต่อเทิร์น")]
    public int maxPoints = 2;

    [Header("UI")]
    [Tooltip("Image จุดแดงแต่ละจุด (ลาก 2 จุดมาใส่)")]
    public Image[] dots;

    [Header("Colors")]
    public Color activeColor = new Color(0.9f, 0.15f, 0.15f, 1f);
    public Color emptyColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);

    // per-piece tracking — ใช้ playerIndex เป็น key
    int[] _points = new int[4];

    void Awake() => Instance = this;

    // ─── API ───

    /// <summary>เรียกตอนเริ่มเทิร์น player → รีเซ็ตจุดทุกตัว</summary>
    public void OnPlayerTurnStart()
    {
        for (int i = 0; i < _points.Length; i++)
            _points[i] = maxPoints;
    }

    /// <summary>ใช้ 1 จุด → return true ถ้ายังมีจุดเหลือ</summary>
    public bool UsePoint(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= _points.Length) return false;
        if (_points[playerIndex] <= 0) return false;
        _points[playerIndex]--;
        return true;
    }

    /// <summary>เช็คว่ายังมีจุดเหลือไหม</summary>
    public bool HasPoints(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= _points.Length) return false;
        return _points[playerIndex] > 0;
    }

    public int GetPoints(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= _points.Length) return 0;
        return _points[playerIndex];
    }

    /// <summary>อัปเดต UI จุดตาม piece ที่เลือกอยู่</summary>
    public void RefreshDots(int playerIndex)
    {
        int pts = GetPoints(playerIndex);
        for (int i = 0; i < dots.Length; i++)
        {
            if (dots[i] == null) continue;
            dots[i].color = i < pts ? activeColor : emptyColor;
        }
    }

    /// <summary>ซ่อนจุดทั้งหมด</summary>
    public void HideDots()
    {
        for (int i = 0; i < dots.Length; i++)
            if (dots[i] != null) dots[i].gameObject.SetActive(false);
    }

    /// <summary>แสดงจุด</summary>
    public void ShowDots()
    {
        for (int i = 0; i < dots.Length; i++)
            if (dots[i] != null) dots[i].gameObject.SetActive(true);
    }
}
