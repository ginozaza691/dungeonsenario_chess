using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// หน้าเลือกตัวละคร (เลย์เอาต์ 4 ส่วน)
///
///   ซ้าย  : แท็บเลือกว่าจะดู Stat หรือ Weapon
///   กลาง  : ตัวละครที่เลือก (ไอคอนใหญ่ + ชื่อ)
///   ขวา   : stat / skill ของตัวที่เลือก + ช่องทีม 1-4
///   ล่าง  : การ์ดตัวละครทั้งหมด เลื่อนแนวนอนได้ กดเลือกได้ ตัวที่ยังไม่ปลดล็อกกดไม่ได้
/// </summary>
public class CharacterSelectUI : MonoBehaviour
{
    [Header("Panel (เปิด/ปิดทั้งหน้า)")]
    [Tooltip("container ของหน้าเลือกตัว (ปิดไว้เป็นค่าเริ่มต้น)")]
    public GameObject panel;
    public Button playButton;
    public Button confirmButton;
    public KeyCode toggleKey = KeyCode.P;

    [Header("Card List (ล่าง)")]
    [Tooltip("Content ของ ScrollRect สำหรับการ์ดตัวละคร")]
    public Transform cardContent;

    [Tooltip("Prefab การ์ด (cha.prefab)")]
    public GameObject cardPrefab;

    [Header("Preview (กลาง)")]
    public Image previewIcon;
    public TMP_Text previewName;

    [Header("Tabs (ซ้าย)")]
    public Button statTab;
    public Button weaponTab;
    public GameObject statGroup;
    public GameObject weaponGroup;

    [Header("Stat / Skill (ขวา)")]
    public TMP_Text statText;
    public Image[] skillIcons = new Image[3];
    public TMP_Text[] skillNames = new TMP_Text[3];

    [Header("Team (ขวา)")]
    public Button[] teamChips = new Button[4];
    public Image[] teamChipIcons = new Image[4];
    public GameObject[] teamChipHighlights = new GameObject[4];

    [Header("สี")]
    public Color activeTabColor = new Color(0.451f, 0.451f, 0.871f, 1f);   // #7373DE
    public Color normalTabColor = new Color(0.914f, 0.863f, 0.733f, 1f);   // #E9DCBB
    public Color activeChipColor = new Color(0.451f, 0.451f, 0.871f, 1f);  // #7373DE
    public Color normalChipColor = new Color(0.914f, 0.863f, 0.733f, 1f);  // #E9DCBB
    public Color activeTabTextColor = new Color(1f, 0.965f, 0.89f, 1f);
    public Color normalTabTextColor = new Color(0.106f, 0.11f, 0.219f, 1f);

    [Header("Card Size")]
    public Vector2 cardSize = new Vector2(170f, 210f);

    [Header("Card Colors")]
    public Color cardColor = new Color(0.914f, 0.863f, 0.733f, 1f);
    public Color cardSelectedColor = new Color(0.451f, 0.451f, 0.871f, 0.9f);
    public Color cardNameColor = new Color(0.106f, 0.11f, 0.219f, 1f);

    private readonly List<CharacterSO> _roster = new List<CharacterSO>();
    private readonly List<cha> _cards = new List<cha>();
    private readonly CharacterSO[] _team = new CharacterSO[4];
    private CharacterSO _selected;
    private int _targetSlot;
    private bool _isOpen;
    private TMP_Text _statTabLabel;
    private TMP_Text _weaponTabLabel;

    private void Awake()
    {
        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(Open);
        }

        if (confirmButton != null)
        {
            confirmButton.onClick.RemoveAllListeners();
            confirmButton.onClick.AddListener(Confirm);
        }
    }

    private void Start()
    {
        LoadRoster();
        LoadTeam();
        BuildCards();
        BindTabs();

        _targetSlot = NextEmptySlot();
        if (_targetSlot < 0) _targetSlot = 0;

        if (_roster.Count > 0) ShowCharacter(_roster[0]);
        RefreshTeamChips();
        ShowTab(true);

        Close();
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey)) Toggle();
        else if (_isOpen && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    // ─── Open / Close ───────────────────────────────────────────────────────

    public void Open()
    {
        if (panel == null) return;

        LoadTeam();
        RefreshTeamChips();
        RefreshCardSelection();

        panel.SetActive(true);
        _isOpen = true;
        if (playButton != null) playButton.gameObject.SetActive(false);
    }

    public void Close()
    {
        if (panel != null) panel.SetActive(false);

        _isOpen = false;
        if (playButton != null) playButton.gameObject.SetActive(true);
    }

    public void Toggle()
    {
        if (_isOpen) Close();
        else Open();
    }

    /// <summary>ยืนยันทีมแล้วไปเลือกด่าน (ระบบเลือกด่านยังไม่มี)</summary>
    public void Confirm()
    {
        SaveTeam();
        Close();

        Debug.Log("[CharacterSelect] ยืนยันทีมแล้ว — ยังไม่มีระบบเลือกด่าน");
    }

    // ─── Data ───────────────────────────────────────────────────────────────

    private void LoadRoster()
    {
        _roster.Clear();

        playerspwner owner = playerspwner.Instance;
        if (owner == null || owner.allplayerspawner == null) return;

        for (int i = 0; i < owner.allplayerspawner.Count; i++)
            if (owner.allplayerspawner[i] != null) _roster.Add(owner.allplayerspawner[i]);
    }

    private void LoadTeam()
    {
        for (int i = 0; i < _team.Length; i++) _team[i] = null;

        TeamManager manager = TeamManager.Instance;
        if (manager == null) return;

        List<string> ids = manager.SelectedCharacterIds;
        for (int i = 0; i < ids.Count && i < _team.Length; i++)
        {
            for (int r = 0; r < _roster.Count; r++)
            {
                if (_roster[r].chaId != ids[i]) continue;
                _team[i] = _roster[r];
                break;
            }
        }
    }

    private void BuildCards()
    {
        if (cardContent == null || cardPrefab == null) return;

        for (int i = 0; i < _roster.Count; i++)
        {
            CharacterSO data = _roster[i];

            GameObject instance = Instantiate(cardPrefab, cardContent);
            cha card = instance.GetComponent<cha>();
            if (card == null)
            {
                Destroy(instance);
                continue;
            }

            card.SetCharacter(data, i);
            card.SetLocked(!IsUnlocked(data));
            card.SetSelected(false);

            ApplyCardLayout(instance);

            CharacterSO captured = data;
            card.OnSelected += _ => ShowCharacter(captured);
            _cards.Add(card);
        }
    }

    /// <summary>ตั้งขนาดการ์ด + จัดชื่อ/ไฮไลต์ให้อยู่ในกรอบการ์ด</summary>
    private void ApplyCardLayout(GameObject instance)
    {
        RectTransform rt = instance.GetComponent<RectTransform>();
        if (rt != null) rt.sizeDelta = cardSize;

        Image frame = instance.GetComponent<Image>();
        if (frame != null) frame.color = cardColor;

        RectTransform icon = instance.transform.Find("Panel") as RectTransform;
        if (icon != null)
        {
            icon.offsetMin = new Vector2(0f, 52f);
            icon.offsetMax = Vector2.zero;
        }

        RectTransform name = instance.transform.Find("chaName") as RectTransform;
        if (name != null)
        {
            name.anchorMin = new Vector2(0f, 0f);
            name.anchorMax = new Vector2(1f, 0f);
            name.pivot = new Vector2(0.5f, 0f);
            name.anchoredPosition = new Vector2(0f, 8f);
            name.sizeDelta = new Vector2(0f, 44f);
        }

        Transform selectedTransform = instance.transform.Find("selected");
        if (selectedTransform != null)
        {
            RectTransform selected = selectedTransform as RectTransform;
            selected.offsetMin = new Vector2(4f, 4f);
            selected.offsetMax = new Vector2(-4f, -4f);

            Image highlight = selectedTransform.GetComponent<Image>();
            if (highlight != null) highlight.color = cardSelectedColor;
        }

        TMP_Text nameLabel = instance.GetComponentInChildren<TMP_Text>(true);
        if (nameLabel != null) nameLabel.color = cardNameColor;
    }

    private void BindTabs()
    {
        if (statTab != null)
        {
            statTab.onClick.RemoveAllListeners();
            statTab.onClick.AddListener(() => ShowTab(true));
        }

        if (weaponTab != null)
        {
            weaponTab.onClick.RemoveAllListeners();
            weaponTab.onClick.AddListener(() => ShowTab(false));
        }

        _statTabLabel = statTab != null ? statTab.GetComponentInChildren<TMP_Text>(true) : null;
        _weaponTabLabel = weaponTab != null ? weaponTab.GetComponentInChildren<TMP_Text>(true) : null;

        if (teamChips == null) return;
        for (int i = 0; i < teamChips.Length; i++)
        {
            if (teamChips[i] == null) continue;

            int slot = i;
            teamChips[i].onClick.RemoveAllListeners();
            teamChips[i].onClick.AddListener(() => SetTargetSlot(slot));
        }
    }

    // ─── Selection ──────────────────────────────────────────────────────────

    /// <summary>แสดงตัวละครที่เลือก แล้วใส่ลงช่องทีมที่เลือกอยู่</summary>
    public void ShowCharacter(CharacterSO data)
    {
        if (data == null) return;

        bool same = _selected == data;
        _selected = data;

        if (previewIcon != null)
        {
            previewIcon.sprite = data.chaIcon;
            previewIcon.enabled = data.chaIcon != null;
        }

        if (previewName != null) previewName.text = data.chaName;

        RefreshStats(data, same);
        RefreshSkills(data, same);
        RefreshCardSelection(same);
        AssignToSlot(data);
    }

    public void SetTargetSlot(int slot)
    {
        _targetSlot = Mathf.Clamp(slot, 0, _team.Length - 1);
        RefreshTeamChips();
    }

    public void ShowTab(bool showStat)
    {
        if (statGroup != null) statGroup.SetActive(showStat);
        if (weaponGroup != null) weaponGroup.SetActive(!showStat);

        ApplyTab(statTab, showStat);
        ApplyTab(weaponTab, !showStat);
    }

    private void ApplyTab(Button tab, bool active)
    {
        if (tab == null) return;

        SetButtonColor(tab, active ? activeTabColor : normalTabColor);

        TMP_Text label = tab == statTab ? _statTabLabel : (tab == weaponTab ? _weaponTabLabel : null);
        if (label != null) label.color = active ? activeTabTextColor : normalTabTextColor;
    }

    // ─── Team ───────────────────────────────────────────────────────────────

    private void AssignToSlot(CharacterSO data)
    {
        int existing = IndexInTeam(data);
        if (existing == _targetSlot) return;

        if (existing >= 0)
        {
            CharacterSO displaced = _team[_targetSlot];
            _team[_targetSlot] = data;
            _team[existing] = displaced;
        }
        else
        {
            _team[_targetSlot] = data;
        }

        int next = NextEmptySlot();
        if (next >= 0) _targetSlot = next;

        SaveTeam();
        RefreshTeamChips();
    }

    private void SaveTeam()
    {
        if (TeamManager.Instance == null) return;
        TeamManager.Instance.SetTeam(_team);
    }

    private int NextEmptySlot()
    {
        for (int i = 0; i < _team.Length; i++)
            if (_team[i] == null) return i;
        return -1;
    }

    private int IndexInTeam(CharacterSO data)
    {
        for (int i = 0; i < _team.Length; i++)
            if (_team[i] == data) return i;
        return -1;
    }

    private void RefreshTeamChips()
    {
        if (teamChips == null) return;

        for (int i = 0; i < teamChips.Length; i++)
        {
            bool active = i == _targetSlot;

            if (teamChips[i] != null) SetButtonColor(teamChips[i], active ? activeChipColor : normalChipColor);

            if (teamChipIcons != null && i < teamChipIcons.Length && teamChipIcons[i] != null)
            {
                CharacterSO data = i < _team.Length ? _team[i] : null;
                teamChipIcons[i].sprite = data != null ? data.chaIcon : null;
                teamChipIcons[i].enabled = data != null;

                // ซ่อนเลข 1-4 เมื่อมีไอคอนแล้ว
                Transform label = teamChipIcons[i].transform.parent.Find("Label");
                if (label != null) label.gameObject.SetActive(data == null);
            }

            if (teamChipHighlights != null && i < teamChipHighlights.Length && teamChipHighlights[i] != null)
                teamChipHighlights[i].SetActive(active);
        }
    }

    // ─── Detail ─────────────────────────────────────────────────────────────

    private void RefreshStats(CharacterSO data, bool unchanged = false)
    {
        if (statText == null || unchanged) return;

        statText.text =
            "HP   " + data.chaBaseHp + "\n" +
            "DMG  " + data.chaBaseDmg + "\n" +
            "DEF  " + data.chaBaseDfs + "\n" +
            "Melee " + data.meleeSpeed + "\n" +
            "Walk  " + data.walkSpeed + "\n" +
            "Turn  " + data.turnPointPlayer;
    }

    private void RefreshSkills(CharacterSO data, bool unchanged = false)
    {
        if (unchanged) return;

        SkillHolder holder = data.chaModel != null ? data.chaModel.GetComponent<SkillHolder>() : null;

        SkillDatabaseSO[] skills =
        {
            holder != null ? holder.normalAttack : null,
            holder != null ? holder.skill2 : null,
            holder != null ? holder.ultimate : null
        };

        for (int i = 0; i < skills.Length; i++)
        {
            if (skillIcons != null && i < skillIcons.Length && skillIcons[i] != null)
            {
                Sprite icon = skills[i] != null ? skills[i].skillIcon : null;
                skillIcons[i].sprite = icon;
                skillIcons[i].enabled = icon != null;
            }

            if (skillNames != null && i < skillNames.Length && skillNames[i] != null)
                skillNames[i].text = skills[i] != null ? skills[i].skillName : "-";
        }
    }

    private void RefreshCardSelection(bool unchanged = false)
    {
        if (unchanged) return;

        for (int i = 0; i < _cards.Count; i++)
        {
            if (_cards[i] == null) continue;
            _cards[i].SetSelected(_cards[i].characterSO == _selected);
        }
    }

    private static void SetButtonColor(Button button, Color color)
    {
        if (button != null && button.targetGraphic != null) button.targetGraphic.color = color;
    }

    private static bool IsUnlocked(CharacterSO data)
    {
        GameSaveManager save = GameSaveManager.instance;
        if (save == null) return true;

        switch (data.chaId)
        {
            case "Cha_Bishop": return save.isBishopUnlocked;
            case "Cha_Knight": return save.isKnightUnlocked;
            default: return true;
        }
    }
}

