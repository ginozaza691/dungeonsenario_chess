using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Auto-wires to the existing chess UI hierarchy and keeps health bars updated.
/// Player on the left, Enemy on the right.
/// Call Init() after pieces are spawned (ChessSetup does this).
/// </summary>
public class ChessHealthUI : MonoBehaviour
{
    public static ChessHealthUI Instance;

    // runtime caches — filled by Init
    readonly List<TrackedPiece> _players = new List<TrackedPiece>();
    readonly List<TrackedPiece> _enemies = new List<TrackedPiece>();

    // UI refs found by auto-wire
    readonly Image[] _playerIcons = new Image[4];
    readonly Image[] _playerFills = new Image[4];
    readonly GameObject[] _playerPortraitRoots = new GameObject[4];
    readonly GameObject[] _playerBarRoots = new GameObject[4];

    readonly Image[] _enemyIcons = new Image[4];
    readonly Image[] _enemyFills = new Image[4];
    readonly GameObject[] _enemyPortraitRoots = new GameObject[4];
    readonly GameObject[] _enemyBarRoots = new GameObject[4];

    // subhealth (lerp bar behind main bar)
    readonly Image[] _playerSubFills = new Image[4];
    readonly Image[] _enemySubFills = new Image[4];

    [Header("Lerp")]
    [Tooltip("ความเร็ว lerp ของ subhealth bar")]
    public float lerpSpeed = 3f;

    bool _wired;
    bool _initialized;

    struct TrackedPiece
    {
        public HealthManager playerHM;      // player pieces
        public MonsterHealthBar monsterHB;   // enemy pieces
        public TMP_Text hpText;

        public float MaxHP =>
            playerHM != null ? playerHM.maxHealth :
            monsterHB != null ? monsterHB.maxHealth : 0f;

        public float CurrentHP =>
            playerHM != null ? playerHM.healthAmount :
            monsterHB != null ? monsterHB.healthAmount : 0f;

        public bool IsDestroyed =>
            (playerHM == null && monsterHB == null);
    }

    void Awake()
    {
        Instance = this;
        AutoWire();
    }

    // ─── Auto-wire: find existing UI elements by hierarchy name ───

    void AutoWire()
    {
        var t = transform; // ingameUI

        // Player portrait container: "Playerpotail" → children bgpotail, bgpotail (1)..
        WirePortraits(t, "Playerpotail", _playerIcons, _playerPortraitRoots);
        // Player health container: "Playerhealthbar" → children Border (1), Border (2)..
        WireBars(t, "Playerhealthbar", _playerFills, _playerBarRoots, _playerSubFills);
        // Enemy
        WirePortraits(t, "Enemypotail", _enemyIcons, _enemyPortraitRoots);
        WireBars(t, "Enemyhealthbar", _enemyFills, _enemyBarRoots, _enemySubFills);

        _wired = true;
    }

    static void WirePortraits(Transform root, string containerName, Image[] icons, GameObject[] roots)
    {
        var container = root.Find(containerName);
        if (container == null) return;
        for (int i = 0; i < 4 && i < container.childCount; i++)
        {
            var slot = container.GetChild(i);
            roots[i] = slot.gameObject;
            // icon is the first child Image
            if (slot.childCount > 0)
                icons[i] = slot.GetChild(0).GetComponent<Image>();
        }
    }

    static void WireBars(Transform root, string containerName, Image[] fills, GameObject[] roots, Image[] subFills)
    {
        var container = root.Find(containerName);
        if (container == null) return;
        for (int i = 0; i < 4 && i < container.childCount; i++)
        {
            var border = container.GetChild(i);
            roots[i] = border.gameObject;
            // health fill = Border → "health" (Image with fill)
            var health = border.Find("health");
            if (health != null)
            {
                fills[i] = health.GetComponent<Image>();
                // ตั้งเป็น Filled เพื่อให้ fillAmount ทำงาน
                if (fills[i] != null)
                {
                    fills[i].type = Image.Type.Filled;
                    fills[i].fillMethod = Image.FillMethod.Horizontal;
                }
                // subhealth = health → "subhealth"
                var sub = health.Find("subhealth");
                if (sub != null)
                {
                    subFills[i] = sub.GetComponent<Image>();
                    if (subFills[i] != null)
                    {
                        subFills[i].type = Image.Type.Filled;
                        subFills[i].fillMethod = Image.FillMethod.Horizontal;
                    }
                }
            }
        }
    }

    // ─── Init (called by ChessSetup after spawn) ───

    public void Init(Transform playerGroup, Transform enemyGroup)
    {
        if (!_wired) AutoWire();
        _players.Clear();
        _enemies.Clear();


        // --- players (left) ---
        int pi = 0;
        if (playerGroup != null)
        {
            foreach (Transform child in playerGroup)
            {
                if (pi >= 4) break;
                var hm = child.GetComponent<HealthManager>();
                if (hm == null) continue;

                var status = child.GetComponent<PlayerStatus_chess>();
                // icon
                if (status != null && _playerIcons[pi] != null)
                {
                    _playerIcons[pi].sprite = status.Icon;
                    _playerIcons[pi].enabled = true;
                }

                // name label under portrait
                TMP_Text nameLabel = null;
                if (status != null && _playerPortraitRoots[pi] != null)
                    nameLabel = CreateLabel(_playerPortraitRoots[pi], status.CharaName, LabelType.Name);

                // stat label under health bar
                if (status != null && _playerBarRoots[pi] != null)
                    CreateLabel(_playerBarRoots[pi],
                        $"ATK {status.BaseDamage:0}  DEF {status.BaseDefense:0}", LabelType.Stat);

                // HP text on the bar
                TMP_Text hpLabel = null;
                if (_playerBarRoots[pi] != null)
                    hpLabel = CreateLabel(_playerBarRoots[pi],
                        $"{hm.healthAmount:0}/{hm.maxHealth:0}", LabelType.HP);

                _players.Add(new TrackedPiece
                {
                    playerHM = hm,
                    hpText = hpLabel
                });

                Show(_playerPortraitRoots, pi, true);
                Show(_playerBarRoots, pi, true);
                pi++;
            }
        }
        for (int i = pi; i < 4; i++)
        {
            Show(_playerPortraitRoots, i, false);
            Show(_playerBarRoots, i, false);
        }

        // --- enemies (right) ---
        int ei = 0;
        if (enemyGroup != null)
        {
            foreach (Transform child in enemyGroup)
            {
                if (ei >= 4) break;
                var mhb = child.GetComponent<MonsterHealthBar>();
                if (mhb == null) continue;

                var ms = child.GetComponent<MonsterStatus>();
                // icon — MonsterStatus.Start may not have run yet, read SO directly
                if (ms != null && _enemyIcons[ei] != null)
                {
                    Sprite icon = ms.monsterIcon;
                    if (icon == null && ms.monsterSO != null) icon = ms.monsterSO.monsterIcon;
                    if (icon != null)
                    {
                        _enemyIcons[ei].sprite = icon;
                        _enemyIcons[ei].enabled = true;
                    }
                }

                // name
                if (ms != null && _enemyPortraitRoots[ei] != null)
                {
                    string eName = ms.monsterName;
                    if (string.IsNullOrEmpty(eName) && ms.monsterSO != null)
                        eName = ms.monsterSO.monsterName;
                    CreateLabel(_enemyPortraitRoots[ei], eName, LabelType.Name);
                }

                // stat
                if (ms != null && _enemyBarRoots[ei] != null)
                {
                    float atk = ms.damgeMonster > 0 ? ms.damgeMonster
                        : (ms.monsterSO != null ? ms.monsterSO.damgeMonster : 0);
                    float def = ms.defenseMonster > 0 ? ms.defenseMonster
                        : (ms.monsterSO != null ? ms.monsterSO.defenseMonster : 0);
                    CreateLabel(_enemyBarRoots[ei],
                        $"ATK {atk:0}  DEF {def:0}", LabelType.Stat);
                }

                // HP text
                TMP_Text hpLabel = null;
                if (_enemyBarRoots[ei] != null)
                    hpLabel = CreateLabel(_enemyBarRoots[ei],
                        $"{mhb.healthAmount:0}/{mhb.maxHealth:0}", LabelType.HP);

                _enemies.Add(new TrackedPiece
                {
                    monsterHB = mhb,
                    hpText = hpLabel
                });

                Show(_enemyPortraitRoots, ei, true);
                Show(_enemyBarRoots, ei, true);
                ei++;
            }
        }
        for (int i = ei; i < 4; i++)
        {
            Show(_enemyPortraitRoots, i, false);
            Show(_enemyBarRoots, i, false);
        }

        // init all sub-health fills to 1
        for (int i = 0; i < 4; i++)
        {
            if (_playerSubFills[i] != null) _playerSubFills[i].fillAmount = 1f;
            if (_enemySubFills[i] != null) _enemySubFills[i].fillAmount = 1f;
        }

        _initialized = true;

    }

    // ─── Update health bars every frame ───

    void Update()
    {
        if (!_initialized) return;

        UpdateSide(_players, _playerFills, _playerSubFills);
        UpdateSide(_enemies, _enemyFills, _enemySubFills);
    }

    void UpdateSide(List<TrackedPiece> list, Image[] fills, Image[] subs)
    {
        for (int i = 0; i < list.Count; i++)
        {
            var p = list[i];
            if (p.IsDestroyed) continue;
            float max = p.MaxHP;
            float cur = p.CurrentHP;
            float fill = max > 0 ? cur / max : 0f;

            if (i < fills.Length && fills[i] != null)
                fills[i].fillAmount = fill;

            // subhealth lerp — ค่อยๆ ลดตาม main bar
            if (i < subs.Length && subs[i] != null)
            {
                if (subs[i].fillAmount > fill)
                    subs[i].fillAmount = Mathf.Lerp(subs[i].fillAmount, fill, Time.deltaTime * lerpSpeed);
                else
                    subs[i].fillAmount = fill; // เลือดเพิ่ม (เช่น heal) → snap ทันที
            }

            if (p.hpText != null)
                p.hpText.text = $"{cur:0}/{max:0}";
        }
    }

    // ─── Helpers ───

    static void Show(GameObject[] arr, int i, bool on)
    {
        if (arr != null && i < arr.Length && arr[i] != null)
            arr[i].SetActive(on);
    }

    enum LabelType { Name, Stat, HP }

    static TMP_Text CreateLabel(GameObject root, string text, LabelType type)
    {
        if (root == null || string.IsNullOrEmpty(text)) return null;

        string goName = type switch
        {
            LabelType.Name => "NameLabel",
            LabelType.Stat => "StatLabel",
            _ => "HPLabel"
        };

        // avoid duplicates on re-init
        var existing = root.transform.Find(goName);
        if (existing != null)
        {
            var existTmp = existing.GetComponent<TMP_Text>();
            if (existTmp != null) { existTmp.text = text; return existTmp; }
        }

        var go = new GameObject(goName, typeof(RectTransform));
        go.transform.SetParent(root.transform, false);
        go.layer = root.layer;

        var rt = go.GetComponent<RectTransform>();
        switch (type)
        {
            case LabelType.Name:
                rt.anchorMin = new Vector2(0, 0);
                rt.anchorMax = new Vector2(1, 0);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.anchoredPosition = new Vector2(0, -2f);
                rt.sizeDelta = new Vector2(0, 16f);
                break;
            case LabelType.Stat:
                rt.anchorMin = new Vector2(0, 0);
                rt.anchorMax = new Vector2(1, 0);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.anchoredPosition = new Vector2(0, -18f);
                rt.sizeDelta = new Vector2(0, 12f);
                break;
            case LabelType.HP:
                // centered on the bar
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                break;
        }

        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = type == LabelType.Name ? 11f : type == LabelType.Stat ? 9f : 10f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = type == LabelType.HP ? Color.white : new Color(1f, 1f, 1f, 0.9f);
        tmp.enableWordWrapping = false;
        tmp.overflowMode = TextOverflowModes.Ellipsis;
        if (type == LabelType.HP)
        {
            tmp.outlineWidth = 0.2f;
            tmp.outlineColor = Color.black;
        }

        return tmp;
    }
}
