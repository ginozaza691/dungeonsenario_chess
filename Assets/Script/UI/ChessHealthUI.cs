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
    readonly Image[] _playerSubFills = new Image[4];
    readonly GameObject[] _playerPortraitRoots = new GameObject[4];
    readonly RectTransform[] _playerBarRTs = new RectTransform[4];

    readonly Image[] _enemyIcons = new Image[4];
    readonly Image[] _enemyFills = new Image[4];
    readonly Image[] _enemySubFills = new Image[4];
    readonly GameObject[] _enemyPortraitRoots = new GameObject[4];
    readonly RectTransform[] _enemyBarRTs = new RectTransform[4];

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

        // Wire portraits
        WirePortraits(t, "Playerpotail", _playerIcons, _playerPortraitRoots);
        WirePortraits(t, "Enemypotail", _enemyIcons, _enemyPortraitRoots);

        // ย้าย Border จาก Playerhealthbar/Enemyhealthbar ไปใต้ portrait slots
        ReparentBars(t, "Playerhealthbar", _playerPortraitRoots, _playerFills, _playerSubFills, _playerBarRTs);
        ReparentBars(t, "Enemyhealthbar", _enemyPortraitRoots, _enemyFills, _enemySubFills, _enemyBarRTs);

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
            if (slot.childCount > 0)
                icons[i] = slot.GetChild(0).GetComponent<Image>();
        }
    }

    /// <summary>ย้าย Border จาก healthbar container ไปใต้ portrait slot แล้ว wire fill/sub Images</summary>
    static void ReparentBars(Transform root, string barContainerName,
        GameObject[] portraitRoots, Image[] fills, Image[] subs, RectTransform[] barRTs)
    {
        var container = root.Find(barContainerName);
        if (container == null) return;

        // เก็บ children ก่อน reparent (เพราะ reparent เปลี่ยน childCount)
        var borders = new Transform[container.childCount];
        for (int i = 0; i < borders.Length; i++)
            borders[i] = container.GetChild(i);

        for (int i = 0; i < Mathf.Min(borders.Length, 4); i++)
        {
            var border = borders[i];
            if (portraitRoots[i] == null) continue;

            // ย้ายไปเป็นลูกของ portrait slot
            border.SetParent(portraitRoots[i].transform, false);

            // ตั้ง layout ignore + ตำแหน่งใต้ portrait
            var le = border.gameObject.GetComponent<LayoutElement>();
            if (le == null) le = border.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;

            var rt = border.GetComponent<RectTransform>();
            barRTs[i] = rt;
            rt.localScale = Vector3.one;
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.anchoredPosition = new Vector2(0, -4f);
            rt.sizeDelta = new Vector2(0, 10f);

            // wire fill/sub
            var health = border.Find("health");
            if (health != null)
            {
                fills[i] = health.GetComponent<Image>();
                if (fills[i] != null)
                {
                    fills[i].type = Image.Type.Filled;
                    fills[i].fillMethod = Image.FillMethod.Horizontal;
                    // ตั้งขนาดให้ stretch ตาม parent
                    var hrt = health.GetComponent<RectTransform>();
                    hrt.localScale = Vector3.one;
                    hrt.anchorMin = Vector2.zero;
                    hrt.anchorMax = Vector2.one;
                    hrt.offsetMin = Vector2.zero;
                    hrt.offsetMax = Vector2.zero;
                }

                var sub = health.Find("subhealth");
                if (sub != null)
                {
                    subs[i] = sub.GetComponent<Image>();
                    if (subs[i] != null)
                    {
                        subs[i].type = Image.Type.Filled;
                        subs[i].fillMethod = Image.FillMethod.Horizontal;
                    }
                }
            }
        }

        // ซ่อน container เดิม (ไม่มี children แล้ว)
        container.gameObject.SetActive(false);
    }

    // ─── Init (called by ChessSetup after spawn) ───

    public void Init(Transform playerGroup, Transform enemyGroup)
    {
        if (!_wired) AutoWire();
        _players.Clear();
        _enemies.Clear();


        // --- players (left) ---
        InitSide(playerGroup, _playerPortraitRoots, _playerIcons,
                 _playerFills, _playerSubFills, _players, true);

        // --- enemies (right) ---
        InitSide(enemyGroup, _enemyPortraitRoots, _enemyIcons,
                 _enemyFills, _enemySubFills, _enemies, false);

        _initialized = true;
    }

    void InitSide(Transform group, GameObject[] roots, Image[] icons,
                  Image[] fills, Image[] subs,
                  List<TrackedPiece> list, bool isPlayer)
    {
        int idx = 0;
        if (group != null)
        {
            foreach (Transform child in group)
            {
                if (idx >= 4) break;

                // ดึง health source
                HealthManager hm = isPlayer ? child.GetComponent<HealthManager>() : null;
                MonsterHealthBar mhb = !isPlayer ? child.GetComponent<MonsterHealthBar>() : null;
                if (hm == null && mhb == null) continue;

                // icon
                if (icons[idx] != null)
                {
                    Sprite icon = null;
                    if (isPlayer)
                    {
                        var ps = child.GetComponent<PlayerStatus_chess>();
                        if (ps != null) icon = ps.Icon;
                    }
                    else
                    {
                        var ms = child.GetComponent<MonsterStatus>();
                        if (ms != null) icon = ms.monsterIcon;
                        if (icon == null) { var so = child.GetComponent<MonsterStatus>()?.monsterSO; if (so != null) icon = so.monsterIcon; }
                    }
                    if (icon != null) { icons[idx].sprite = icon; icons[idx].enabled = true; }
                }

                // fills/subs ถูก wire แล้วใน ReparentBars

                // HP text
                TMP_Text hpLabel = roots[idx] != null
                    ? CreateLabel(roots[idx], "0/0", LabelType.HP) : null;

                list.Add(new TrackedPiece
                {
                    playerHM = hm,
                    monsterHB = mhb,
                    hpText = hpLabel
                });

                Show(roots, idx, true);
                idx++;
            }
        }
        for (int i = idx; i < 4; i++)
            Show(roots, i, false);

        // init sub-health fills to 1
        for (int i = 0; i < 4; i++)
            if (subs[i] != null) subs[i].fillAmount = 1f;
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
