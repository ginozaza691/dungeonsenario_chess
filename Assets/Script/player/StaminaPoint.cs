using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// จัดการ Stamina Point ของผู้เล่น (หมากฝ่ายผู้เล่นทั้ง 4 ตัว) พร้อม UI แบบจุด
///
/// - ผู้เล่นแต่ละคนมี stamina point ของตัวเอง สูงสุด 5 point (Design Document)
/// - เมื่อเริ่มเทิร์น player จะได้ +1 point (ทุกเทิร์นเฉพาะเทิร์นของผู้เล่น)
/// - "เดิน 1 ครั้ง ใช้ 1 stamina point" → ถูกหักจาก ChessPieceManager.MovePiece
/// - ฟังก์ชันเพิ่ม/ลด เรียกใช้จากที่ไหนก็ได้ เช่น
///       StaminaPoint.Instance.AddStaminaPoint(0);      // ผู้เล่นคนที่ 1 ได้ +1
///       StaminaPoint.Instance.RemoveStaminaPoint(2, 2); // ผู้เล่นคนที่ 3 ใช้ -2
/// </summary>
public class StaminaPoint : MonoBehaviour
{
    public static StaminaPoint Instance;

    [Header("Settings")]
    [Tooltip("จำนวน stamina point สูงสุดที่ผู้เล่นแต่ละคนถือได้ (Design: 5)")]
    [SerializeField] private int maxStaminaPoint = 5;
    [Tooltip("จำนวน stamina point ที่ได้เมื่อเริ่มเทิร์น (default 1)")]
    [SerializeField] private int staminaPointPerTurn = 1;
    [Tooltip("จำนวนผู้เล่น (default 4)")]
    [SerializeField] private int playerCount = 4;

    [Header("UI")]
    [Tooltip("Background (parent) ของผู้เล่นแต่ละคน index 0-3 — ลูกแต่ละตัวคือ point UI 1 จุด\n\n" +
             "point = 0 → ลูกทั้งหมด SetActive(false)\n" +
             "point = 3 → ลูกตัวที่ 0,1,2 เปิด (ลูกที่ 3 ปิด) เรียงจากลูกคนแรก")]
    [SerializeField] private GameObject[] staminaPointParents;
    [Tooltip("ซ่อน UI ของผู้เล่นที่ไม่มีตัวละครจริง — แสดงเฉพาะ playerIndex ที่มีหมากฝ่ายผู้เล่นอยู่บนกระดาน")]
    [SerializeField] private bool hideUnusedPlayerUI = true;

    /// <summary>จุดเริ่มของ stamina point ตอนเริ่มเกม (ก่อนเทิร์นแรกเริ่ม)</summary>
    [Header("Start")]
    [SerializeField] private int startStaminaPoint = 0;

    private int[] _staminaPoints;

    /// <summary>
    /// เรียกเมื่อ stamina point ของผู้เล่นคนใดเปลี่ยนไป
    /// signature: (playerIndex, ค่าใหม่) — ใช้สำหรับ UI/effect อื่นๆ
    /// </summary>
    public event Action<int, int> OnStaminaPointChanged;

    private void Awake()
    {
        Instance = this;

        // init ใน Awake เพื่อให้พร้อมก่อน Start ของ ChessTurnManager (ที่เรียก OnPlayerTurnStart)
        _staminaPoints = new int[playerCount];
        for (int i = 0; i < _staminaPoints.Length; i++)
            _staminaPoints[i] = Mathf.Clamp(startStaminaPoint, 0, maxStaminaPoint);
    }

    private void Start()
    {
        // safety net: ปิด RaycastTarget ของ UI ทั้งหมดใน staminaPointParents
        // กัน UI (background/point icon) บังคลิกบนกระดาน
        DisableRaycastOnStaminaPointUI();
        UpdateAllUI();
    }

    // ─── API: เพิ่ม / ลด / ตั้งค่า / ดึงค่า ──────────────────────────────────

    /// <summary>เพิ่ม stamina point ให้ผู้เล่น index (+staminaPointPerTurn ปกติ +1)</summary>
    public void AddStaminaPoint(int playerIndex) => ChangeStaminaPoint(playerIndex, staminaPointPerTurn);

    /// <summary>เพิ่ม stamina point ตามจำนวนที่ระบุ</summary>
    public void AddStaminaPoint(int playerIndex, int amount) => ChangeStaminaPoint(playerIndex, amount);

    /// <summary>ลด stamina point ของผู้เล่น index (-staminaPointPerTurn ปกติ -1)</summary>
    public void RemoveStaminaPoint(int playerIndex) => ChangeStaminaPoint(playerIndex, -staminaPointPerTurn);

    /// <summary>ลด stamina point ตามจำนวนที่ระบุ</summary>
    public void RemoveStaminaPoint(int playerIndex, int amount) => ChangeStaminaPoint(playerIndex, -amount);

    /// <summary>ตั้งค่า stamina point ตรงๆ (clamp 0..max)</summary>
    public void SetStaminaPoint(int playerIndex, int value)
    {
        if (!IsValid(playerIndex)) return;
        _staminaPoints[playerIndex] = Mathf.Clamp(value, 0, maxStaminaPoint);
        UpdatePlayerUI(playerIndex);
        OnStaminaPointChanged?.Invoke(playerIndex, _staminaPoints[playerIndex]);
    }

    /// <summary>ดึง stamina point ปัจจุบันของผู้เล่น (ถ้า index ไม่ถูกต้องคืน 0)</summary>
    public int GetStaminaPoint(int playerIndex)
    {
        return IsValid(playerIndex) ? _staminaPoints[playerIndex] : 0;
    }

    /// <summary>ตรวจว่ามี stamina point พอจ่าย cost หรือไม่</summary>
    public bool CanAfford(int playerIndex, int cost)
    {
        return IsValid(playerIndex) && _staminaPoints[playerIndex] >= cost;
    }

    /// <summary>ตรวจว่ามี stamina point อย่างน้อย 1 หรือไม่</summary>
    public bool HasStaminaPoint(int playerIndex) => CanAfford(playerIndex, 1);

    /// <summary>
    /// ลองใช้ stamina point ตามจำนวนที่ระบุ
    /// คืนค่า true ถ้าหักสำเร็จ (false = ไม่พอ ไม่หัก)
    /// </summary>
    public bool TrySpend(int playerIndex, int amount = 1)
    {
        if (!CanAfford(playerIndex, amount)) return false;
        ChangeStaminaPoint(playerIndex, -amount);
        return true;
    }

    // ─── การให้ stamina point ตอนเริ่มเทิร์น ────────────────────────────────

    /// <summary>
    /// เรียกเมื่อเริ่มเทิร์น player: ผู้เล่นทุกคนได้ +staminaPointPerTurn (clamp ที่ max)
    /// ถูกเรียกอัตโนมัติจาก ChessTurnManager ตอนเริ่มเทิร์นผู้เล่น
    /// </summary>
    public void OnPlayerTurnStart()
    {
        AddStaminaPointToAll();
    }

    /// <summary>ให้ stamina point กับผู้เล่นทุกคน คนละ +staminaPointPerTurn</summary>
    public void AddStaminaPointToAll()
    {
        for (int i = 0; i < _staminaPoints.Length; i++)
            ChangeStaminaPoint(i, staminaPointPerTurn);
    }

    // ─── ภายใน ──────────────────────────────────────────────────────────────

    private bool IsValid(int playerIndex)
        => _staminaPoints != null && playerIndex >= 0 && playerIndex < _staminaPoints.Length;

    private void ChangeStaminaPoint(int playerIndex, int delta)
    {
        if (!IsValid(playerIndex)) return;
        _staminaPoints[playerIndex] = Mathf.Clamp(_staminaPoints[playerIndex] + delta, 0, maxStaminaPoint);
        UpdatePlayerUI(playerIndex);
        OnStaminaPointChanged?.Invoke(playerIndex, _staminaPoints[playerIndex]);
    }

    private void UpdatePlayerUI(int playerIndex)
    {
        if (staminaPointParents == null || playerIndex >= staminaPointParents.Length) return;
        GameObject parent = staminaPointParents[playerIndex];
        if (parent == null) return;

        // เปิด point UI (ลูก) ตามจำนวน point ที่มี — point = 0 → ปิดหมด
        int point = _staminaPoints[playerIndex];
        int childCount = parent.transform.childCount;
        for (int c = 0; c < childCount; c++)
        {
            parent.transform.GetChild(c).gameObject.SetActive(c < point);
        }
    }

    private void UpdateAllUI()
    {
        if (staminaPointParents == null) return;

        // เปิด/ปิด UI ตามจำนวนผู้เล่นที่มีหมากอยู่จริงก่อน (ผู้เล่นที่ไม่มีตัวละครจะถูกซ่อน)
        RefreshVisibility();
        DisableRaycastOnStaminaPointUI(); // เผื่อเพิ่ม parent ใหม่ตอน runtime

        for (int i = 0; i < staminaPointParents.Length && i < _staminaPoints.Length; i++)
            UpdatePlayerUI(i);
    }

    /// <summary>
    /// เปิด/ปิด UI ของ stamina point เฉพาะผู้เล่นที่มีตัวละคร (หมากฝ่ายผู้เล่น) อยู่จริง
    /// playerIndex ที่ไม่มีหมากจะถูกซ่อน UI ทั้งชุด
    /// เรียกซ้ำได้หลัง spawn / ลบหมาก เพื่อให้ UI ตรงกับจำนวนตัวละครปัจจุบัน
    /// </summary>
    public void RefreshVisibility()
    {
        if (staminaPointParents == null) return;

        HashSet<int> activePlayers = GetActivePlayerIndices();

        for (int i = 0; i < staminaPointParents.Length; i++)
        {
            if (staminaPointParents[i] == null) continue;

            bool shouldShow = !hideUnusedPlayerUI
                              || (i < _staminaPoints.Length && activePlayers.Contains(i));

            if (staminaPointParents[i].activeSelf != shouldShow)
                staminaPointParents[i].SetActive(shouldShow);
        }
    }

    /// <summary>หา playerIndex ทั้งหมดที่มีหมากฝ่ายผู้เล่นอยู่บนกระดาน</summary>
    private HashSet<int> GetActivePlayerIndices()
    {
        HashSet<int> indices = new HashSet<int>();

        ChessPieceManager manager = FindFirstObjectByType<ChessPieceManager>();
        if (manager != null)
        {
            foreach (ChessPiece piece in manager.GetAllPieces())
            {
                if (piece != null && piece.isPlayerPiece && piece.playerIndex >= 0)
                    indices.Add(piece.playerIndex);
            }
        }

        return indices;
    }

    /// <summary>
    /// ปิด RaycastTarget ของ Image ทั้งหมดใน staminaPointParents (พื้นหลัง + point icon)
    /// เพื่อไม่ให้ UI ของ stamina point บังการคลิกบนกระดานหมาก (EventSystem.IsPointerOverGameObject)
    /// </summary>
    private void DisableRaycastOnStaminaPointUI()
    {
        if (staminaPointParents == null) return;
        for (int i = 0; i < staminaPointParents.Length; i++)
        {
            if (staminaPointParents[i] == null) continue;

            Image bg = staminaPointParents[i].GetComponent<Image>();
            if (bg != null) bg.raycastTarget = false;

            Image[] imgs = staminaPointParents[i].GetComponentsInChildren<Image>(true);
            for (int c = 0; c < imgs.Length; c++)
                imgs[c].raycastTarget = false;
        }
    }

    // ─── Static shortcut (เรียกได้จากทุกที่ ไม่ต้อง cast Instance) ───────────

    public static void AddPoint(int playerIndex)                     => Instance?.AddStaminaPoint(playerIndex);
    public static void RemovePoint(int playerIndex, int amount = 1)  => Instance?.RemoveStaminaPoint(playerIndex, amount);
    public static int  GetPoint(int playerIndex)                     => Instance != null ? Instance.GetStaminaPoint(playerIndex) : 0;
    public static bool Spend(int playerIndex, int amount = 1)        => Instance != null && Instance.TrySpend(playerIndex, amount);
}
