using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// กระเป๋าเก็บของของผู้เล่น (ใช้ร่วมกันทุกฉาก)
///
/// - เก็บเป็น stack ตามค่า itemMax ของแต่ละไอเทม
/// - บันทึกลง PlayerPrefs อัตโนมัติทุกครั้งที่เปลี่ยน
/// - ครั้งแรกที่ยังไม่มีเซฟ จะเติม startingItems ให้
/// </summary>
[DisallowMultipleComponent]
public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance { get; private set; }

    private const string PrefsKey = "Inventory.v1";

    [Serializable]
    public class Stack
    {
        public ItemSO item;
        public int count;

        public Stack(ItemSO item, int count)
        {
            this.item = item;
            this.count = count;
        }
    }

    [Header("ฐานข้อมูลไอเทม")]
    public ItemDatabase database;

    [Header("ช่องเก็บของ")]
    [Tooltip("จำนวนช่องสูงสุด")]
    public int capacity = 20;

    [Header("ไอเทมเริ่มต้น (ใช้เมื่อยังไม่มีเซฟ)")]
    public ItemSO[] startingItems;
    public int[] startingCounts;

    private readonly List<Stack> _stacks = new List<Stack>();
    private bool _dirty;

    /// <summary>เรียกเมื่อของในกระเป๋าเปลี่ยน</summary>
    public event Action OnChanged;

    public IReadOnlyList<Stack> Stacks => _stacks;
    public int UsedSlots => _stacks.Count;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        bool loaded = Load();
        if (!loaded || _stacks.Count == 0) FillStartingItems();
    }

    // ─── Public API ─────────────────────────────────────────────────────────

    /// <summary>เพิ่มไอเทม (คืนค่าจำนวนที่ใส่ไม่ได้)</summary>
    public int Add(ItemSO item, int amount)
    {
        if (item == null || amount <= 0) return amount;

        int maxStack = Mathf.Max(1, item.itemMax);
        int remaining = amount;

        // เติม stack เดิมก่อน
        for (int i = 0; i < _stacks.Count && remaining > 0; i++)
        {
            if (_stacks[i].item != item || _stacks[i].count >= maxStack) continue;

            int space = maxStack - _stacks[i].count;
            int add = Mathf.Min(space, remaining);
            _stacks[i].count += add;
            remaining -= add;
        }

        // เปิดช่องใหม่
        while (remaining > 0 && _stacks.Count < capacity)
        {
            int add = Mathf.Min(maxStack, remaining);
            _stacks.Add(new Stack(item, add));
            remaining -= add;
        }

        if (remaining != amount) NotifyChanged();
        return remaining;
    }

    /// <summary>ลบไอเทมออกตามจำนวน</summary>
    public bool Remove(ItemSO item, int amount)
    {
        if (item == null || amount <= 0) return false;
        if (CountOf(item) < amount) return false;

        for (int i = _stacks.Count - 1; i >= 0 && amount > 0; i--)
        {
            if (_stacks[i].item != item) continue;

            int take = Mathf.Min(_stacks[i].count, amount);
            _stacks[i].count -= take;
            amount -= take;

            if (_stacks[i].count <= 0) _stacks.RemoveAt(i);
        }

        NotifyChanged();
        return true;
    }

    /// <summary>ไอเทมในช่อง index (null ถ้าว่าง)</summary>
    public Stack GetStack(int index)
    {
        return index >= 0 && index < _stacks.Count ? _stacks[index] : null;
    }

    /// <summary>จำนวนไอเทมทั้งหมดที่ถืออยู่</summary>
    public int CountOf(ItemSO item)
    {
        int total = 0;
        for (int i = 0; i < _stacks.Count; i++)
            if (_stacks[i].item == item) total += _stacks[i].count;

        return total;
    }

    /// <summary>ใช้ไอเทมในช่อง index (ของใช้เท่านั้น) — คืน true ถ้าใช้สำเร็จ</summary>
    public bool Use(int index)
    {
        Stack stack = GetStack(index);
        if (stack == null || stack.item == null) return false;
        if (stack.item.category != ItemCategory.Consumable) return false;

        PlayerStatus player = FindFirstObjectByType<PlayerStatus>();
        if (player == null)
        {
            Debug.LogWarning("[Inventory] ยังไม่มีผู้เล่นในฉากนี้ — ใช้ไอเทมไม่ได้");
            return false;
        }

        ApplyBuff(player, stack.item);
        Remove(stack.item, 1);
        return true;
    }

    private static void ApplyBuff(PlayerStatus player, ItemSO item)
    {
        switch (item.buffStat)
        {
            case StatType.Health:
                player.maxHealth += item.buffAmount;
                break;
            case StatType.Damage:
                player.damge += item.buffAmount;
                break;
            case StatType.Defense:
                player.defence += item.buffAmount;
                break;
            case StatType.MoveSpeed:
                player.walkspeed += item.buffAmount;
                break;
        }
    }

    // ─── Save / Load ────────────────────────────────────────────────────────

    /// <summary>เขียนลง PlayerPrefs (ยังไม่ flush ลงดิสก์) — flush ตอนปิด/พักเกม</summary>
    public void Save()
    {
        List<string> parts = new List<string>(_stacks.Count);
        for (int i = 0; i < _stacks.Count; i++)
        {
            if (_stacks[i].item == null) continue;
            parts.Add(_stacks[i].item.itemName + "|" + _stacks[i].count);
        }

        PlayerPrefs.SetString(PrefsKey, string.Join(";", parts));
        _dirty = true;
    }

    /// <summary>บังคับเขียนลงดิสก์ทันที</summary>
    public void Flush()
    {
        if (!_dirty) return;

        _dirty = false;
        PlayerPrefs.Save();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) Flush();
    }

    private void OnApplicationQuit() => Flush();

    private void OnDisable() => Flush();

    private bool Load()
    {
        if (!PlayerPrefs.HasKey(PrefsKey)) return false;

        string raw = PlayerPrefs.GetString(PrefsKey, string.Empty);
        if (string.IsNullOrEmpty(raw)) return false;

        _stacks.Clear();
        string[] parts = raw.Split(';');
        for (int i = 0; i < parts.Length; i++)
        {
            if (string.IsNullOrEmpty(parts[i])) continue;

            string[] pair = parts[i].Split('|');
            if (pair.Length != 2) continue;

            ItemSO item = database != null ? database.FindByName(pair[0]) : null;
            if (item == null) continue; // ไอเทมถูกลบออกจาก database แล้ว

            int.TryParse(pair[1], out int count);
            if (count > 0) _stacks.Add(new Stack(item, count));
        }

        return true;
    }

    private void FillStartingItems()
    {
        if (startingItems == null) return;

        for (int i = 0; i < startingItems.Length; i++)
        {
            int count = startingCounts != null && i < startingCounts.Length ? startingCounts[i] : 1;
            Add(startingItems[i], count);
        }
    }

    private void NotifyChanged()
    {
        Save();
        OnChanged?.Invoke();
    }
}
