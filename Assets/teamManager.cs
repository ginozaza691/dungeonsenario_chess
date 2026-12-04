using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// ทีมของผู้เล่น (สูงสุด 4 ตัว)
///
/// - `selectedCharacterIds` : chaId ของตัวละครในทีม → บันทึกใน PlayerPrefs และใช้ข้ามฉาก
/// - `selectedCharacterIDs` : index ของตัวละครใน `playerspwner.allplayerspawner` ของฉากปัจจุบัน
///   (คำนวณจาก chaId อัตโนมัติ ไม่ต้องตั้งใน Inspector)
///
/// ฉากLevel อ่าน `selectedCharacterIDs` ได้เหมือนเดิม
/// </summary>
[DefaultExecutionOrder(-1000)]
public class TeamManager : MonoBehaviour
{
    public static TeamManager Instance;

    private const string PrefsKey = "TeamChaIds";
    private const int MaxTeam = 4;

    [Tooltip("chaId ของตัวละครในทีม (ใช้ข้ามฉาก)")]
    [SerializeField] private List<string> selectedCharacterIds = new List<string>();

    [Tooltip("index ใน allplayerspawner ของฉากนี้ (คำนวณอัตโนมัติ)")]
    [FormerlySerializedAs("selectedCharacterIDs")]
    [SerializeField] private List<int> resolvedCharacterIDs = new List<int>();

    private bool _resolved;

    /// <summary>index ของตัวละครใน allplayerspawner ของฉากนี้</summary>
    public List<int> selectedCharacterIDs
    {
        get
        {
            EnsureResolved();
            return resolvedCharacterIDs;
        }
    }

    /// <summary>chaId ของตัวละครในทีม (อ่านอย่างเดียว)</summary>
    public List<string> SelectedCharacterIds
    {
        get
        {
            EnsureResolved();
            return selectedCharacterIds;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    /// <summary>ตั้งทีมจากลิสต์ CharacterSO แล้วบันทึก</summary>
    public void SetTeam(IList<CharacterSO> team)
    {
        selectedCharacterIds.Clear();

        if (team != null)
        {
            for (int i = 0; i < team.Count && selectedCharacterIds.Count < MaxTeam; i++)
            {
                if (team[i] == null) continue;
                if (selectedCharacterIds.Contains(team[i].chaId)) continue;
                selectedCharacterIds.Add(team[i].chaId);
            }
        }

        Save();
        _resolved = true;
        ResolveIndexes();
    }

    /// <summary>เพิ่มตัวละครเข้าทีม (ถ้ายังไม่เต็มและยังไม่มีตัวนี้)</summary>
    public void SelectCharacter(int characterIndex)
    {
        EnsureResolved();

        if (selectedCharacterIDs.Count < MaxTeam && !selectedCharacterIDs.Contains(characterIndex))
        {
            selectedCharacterIDs.Add(characterIndex);
            SyncIdsFromIndexes();
            Save();
        }
    }

    public void ClearTeam()
    {
        EnsureResolved();
        selectedCharacterIDs.Clear();
        selectedCharacterIds.Clear();
        Save();
    }

    // ─── Persistence ────────────────────────────────────────────────────────

    private void Save()
    {
        PlayerPrefs.SetString(PrefsKey, string.Join(",", selectedCharacterIds));
        PlayerPrefs.Save();
    }

    private void Load()
    {
        if (!PlayerPrefs.HasKey(PrefsKey)) return;

        string raw = PlayerPrefs.GetString(PrefsKey, string.Empty);
        if (string.IsNullOrEmpty(raw)) return;

        selectedCharacterIds.Clear();
        string[] parts = raw.Split(',');
        for (int i = 0; i < parts.Length; i++)
        {
            if (string.IsNullOrEmpty(parts[i])) continue;
            selectedCharacterIds.Add(parts[i]);
        }
    }

    // ─── Resolve ────────────────────────────────────────────────────────────

    private void EnsureResolved()
    {
        if (_resolved) return;
        _resolved = true;

        // ถ้ายังไม่มี chaId ที่บันทึกไว้ ให้ใช้ค่าที่ตั้งไว้ใน Inspector ของฉากนั้น
        // (เช่น level1 ที่ตั้ง index 0,1,2,3 ไว้) แล้วแปลงกลับเป็น chaId เพื่อให้พาข้ามฉากได้
        if (selectedCharacterIds.Count == 0 && resolvedCharacterIDs.Count > 0)
            SyncIdsFromIndexes();

        Load();
        ResolveIndexes();
    }

    private void ResolveIndexes()
    {
        resolvedCharacterIDs.Clear();

        playerspwner spawner = playerspwner.Instance;
        if (spawner == null || spawner.allplayerspawner == null) return;

        for (int i = 0; i < selectedCharacterIds.Count; i++)
        {
            int index = FindIndex(spawner.allplayerspawner, selectedCharacterIds[i]);
            if (index >= 0) resolvedCharacterIDs.Add(index);
        }
    }

    private void SyncIdsFromIndexes()
    {
        selectedCharacterIds.Clear();

        playerspwner spawner = playerspwner.Instance;
        if (spawner == null || spawner.allplayerspawner == null) return;

        for (int i = 0; i < resolvedCharacterIDs.Count; i++)
        {
            int index = resolvedCharacterIDs[i];
            if (index < 0 || index >= spawner.allplayerspawner.Count) continue;

            CharacterSO character = spawner.allplayerspawner[index];
            if (character != null && !selectedCharacterIds.Contains(character.chaId))
                selectedCharacterIds.Add(character.chaId);
        }
    }

    private static int FindIndex(List<CharacterSO> list, string chaId)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] != null && list[i].chaId == chaId) return i;
        }

        return -1;
    }
}
