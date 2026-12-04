using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ไฮไลต์ UI ทั้งหมดของผู้เล่นที่ถูกเลือกบนกระดาน
/// (พอร์ตเทรต + หลอดเลือด + หลอด mana + จุด stamina)
///
/// โครงสร้าง UI ที่รองรับ (index ผู้เล่น 0-3 = ลำดับลูกของแต่ละกลุ่ม):
///   Playerpotail     > bgpotail (0), bgpotail (1), bgpotail (2), bgpotail (3)
///   Playerhealthbar  > Border (1), Border (2), Border (3), Border (4)
///   PlayerManaBar    > ManaBorder (1), ManaBorder (2), ManaBorder (3), ManaBorder (4)
///   AllStaminaPlayer > stamina1 > staminaDot1..4, stamina2, stamina3, stamina4
///
/// - ไฮไลต์เฉพาะ "กรอบ/พื้นหลัง" เพื่อไม่ให้ทับสีของหลอดเลือด/mana ที่เป็นข้อมูลจริง
/// - ส่วน stamina ใช้ "ขอบเรืองแสง" (UIGlowOutline) รอบจุด แทนการเปลี่ยนสีจุด
///   เพื่อคงสีจริงของ stamina point ไว้
/// - Singleton: ถ้าไม่มีในฉากจะสร้างให้อัตโนมัติเมื่อถูกเรียกใช้ครั้งแรก
/// </summary>
[DisallowMultipleComponent]
public class PlayerUIHighlight : MonoBehaviour
{
    private const int PlayerCount = 4;

    private static PlayerUIHighlight _instance;

    /// <summary>Instance แบบ singleton (สร้างอัตโนมัติถ้าไม่มีในฉาก)</summary>
    public static PlayerUIHighlight Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<PlayerUIHighlight>();
                if (_instance == null)
                    _instance = new GameObject("PlayerUIHighlight").AddComponent<PlayerUIHighlight>();
            }
            return _instance;
        }
    }

    [Header("กลุ่ม UI ต่อผู้เล่น (เว้นว่าง = หาอัตโนมัติ)")]
    [Tooltip("Playerpotail")]
    public Transform portraitGroup;
    [Tooltip("Playerhealthbar")]
    public Transform healthGroup;
    [Tooltip("PlayerManaBar")]
    public Transform manaGroup;
    [Tooltip("AllStaminaPlayer (ลูกคือ stamina1..4)")]
    public Transform staminaGroup;

    [Header("เปิด/ปิดการไฮไลต์แต่ละส่วน")]
    public bool highlightPortrait = true;
    public bool highlightHealth = true;
    public bool highlightMana = true;
    public bool highlightStamina = true;

    [Header("สีไฮไลต์")]
    [Tooltip("สีที่ใช้ไฮไลต์ UI ของผู้เล่นที่ถูกเลือก")]
    public Color highlightColor = new Color(1f, 0.85f, 0.25f, 1f);

    [Header("ไฮไลต์ Stamina (ขอบเรืองแสง)")]
    [Tooltip("ความหนาของแสงเรืองรอบจุด stamina (พิกเซล UI)")]
    public float staminaGlowThickness = 3f;
    [Tooltip("จำนวนชั้นของแสง ยิ่งมากยิ่งเนียน")]
    [Range(1, 8)] public int staminaGlowRings = 3;
    [Tooltip("ความโปร่งใสของชั้นแสงนอกสุด")]
    [Range(0f, 1f)] public float staminaGlowOuterAlpha = 0.15f;

    // รายการ Image + สีเดิม แยกตาม player index (พอร์ตเทรต/เลือด/mana)
    private readonly List<Image>[] _targets = new List<Image>[PlayerCount];
    private readonly List<Color>[] _original = new List<Color>[PlayerCount];

    // ขอบเรืองแสงของจุด stamina แยกตาม player index
    private readonly List<UIGlowOutline>[] _glowTargets = new List<UIGlowOutline>[PlayerCount];

    private bool _cached;
    private int _highlighted = -1;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this);
            return;
        }
        _instance = this;
    }

    // ─── Public API ─────────────────────────────────────────────────────────

    /// <summary>
    /// ไฮไลต์ UI ทั้งหมดของผู้เล่น index ที่ถูกเลือก (index &lt; 0 = เคลียร์ไฮไลต์)
    /// </summary>
    public void SetHighlight(int playerIndex)
    {
        EnsureCache();
        if (_highlighted == playerIndex) return;

        _highlighted = playerIndex;
        Apply();
    }

    /// <summary>เคลียร์ไฮไลต์ทั้งหมด (คืนสีเดิม)</summary>
    public void ClearHighlight() => SetHighlight(-1);

    /// <summary>ผู้เล่น index ที่กำลังถูกไฮไลต์อยู่ (-1 = ไม่มี)</summary>
    public int HighlightedIndex => _highlighted;

    // ─── ภายใน ──────────────────────────────────────────────────────────────

    private void Apply()
    {
        for (int i = 0; i < PlayerCount; i++)
        {
            bool highlight = i == _highlighted;

            // ส่วนที่ไฮไลต์ด้วยการเปลี่ยนสี (พอร์ตเทรต/เลือด/mana)
            List<Image> imgs = _targets[i];
            List<Color> cols = _original[i];
            if (imgs != null)
            {
                for (int t = 0; t < imgs.Count; t++)
                {
                    Image img = imgs[t];
                    if (img == null) continue;

                    Color orig = cols[t];
                    img.color = highlight
                        ? new Color(highlightColor.r, highlightColor.g, highlightColor.b, orig.a)
                        : orig;
                }
            }

            // stamina: เปิด/ปิดขอบเรืองแสง (คงสีจุดเดิมไว้)
            List<UIGlowOutline> glows = _glowTargets[i];
            if (glows == null) continue;

            for (int g = 0; g < glows.Count; g++)
            {
                UIGlowOutline glow = glows[g];
                if (glow == null) continue;

                if (highlight)
                {
                    glow.Configure(highlightColor, staminaGlowThickness,
                                   staminaGlowRings, staminaGlowOuterAlpha);
                    glow.enabled = true;
                }
                else
                {
                    glow.enabled = false;
                }
            }
        }
    }

    /// <summary>ค้นหากลุ่ม UI + เก็บ Image เป้าหมายและสีเดิมไว้ล่วงหน้า</summary>
    private void EnsureCache()
    {
        if (_cached) return;
        ResolveGroups();

        for (int i = 0; i < PlayerCount; i++)
        {
            List<Image> imgs = new List<Image>();
            List<Color> cols = new List<Color>();

            AddRootTarget(GetChild(portraitGroup, i), highlightPortrait, imgs, cols);
            AddRootTarget(GetChild(healthGroup, i), highlightHealth, imgs, cols);
            AddRootTarget(GetChild(manaGroup, i), highlightMana, imgs, cols);

            // stamina ใช้ขอบเรืองแสงแทนการเปลี่ยนสี (ไม่แตะสีของจุด)
            _glowTargets[i] = BuildGlowTargets(GetChild(staminaGroup, i));

            _targets[i] = imgs;
            _original[i] = cols;
        }

        _cached = true;
    }

    private void ResolveGroups()
    {
        if (portraitGroup == null) portraitGroup = FindGroup("Playerpotail");
        if (healthGroup == null) healthGroup = FindGroup("Playerhealthbar");
        if (manaGroup == null) manaGroup = FindGroup("PlayerManaBar");
        if (staminaGroup == null)
        {
            staminaGroup = FindGroup("AllStaminaPlayer");
            if (staminaGroup == null) staminaGroup = FindGroup("StaminaPoint");
        }
    }

    private static Transform FindGroup(string name)
    {
        GameObject go = GameObject.Find(name);
        return go != null ? go.transform : null;
    }

    private static Transform GetChild(Transform parent, int index)
    {
        if (parent == null || index < 0 || index >= parent.childCount) return null;
        return parent.GetChild(index);
    }

    /// <summary>เพิ่ม Image ของกรอบ (root) เป็นเป้าหมายไฮไลต์แบบเปลี่ยนสี</summary>
    private static void AddRootTarget(Transform root, bool enabled,
                                      List<Image> imgs, List<Color> cols)
    {
        if (!enabled || root == null) return;
        Collect(root.GetComponent<Image>(), imgs, cols);
    }

    /// <summary>
    /// รวบรวม/สร้าง UIGlowOutline บนจุด stamina ที่มองเห็นได้ ของผู้เล่น index นั้น
    /// ใช้ขอบเรืองแสงแทนการเปลี่ยนสี จึงไม่แก้สีของ Image
    /// </summary>
    private List<UIGlowOutline> BuildGlowTargets(Transform root)
    {
        List<UIGlowOutline> glows = new List<UIGlowOutline>();
        if (!highlightStamina || root == null) return glows;

        foreach (Image img in root.GetComponentsInChildren<Image>(true))
        {
            if (img == null || img.color.a <= 0.01f) continue;

            UIGlowOutline glow = img.GetComponent<UIGlowOutline>();
            if (glow == null) glow = img.gameObject.AddComponent<UIGlowOutline>();

            glow.Configure(highlightColor, staminaGlowThickness,
                           staminaGlowRings, staminaGlowOuterAlpha);
            glow.enabled = false;
            glows.Add(glow);
        }

        return glows;
    }

    /// <summary>เก็บ Image ที่มองเห็นได้ (alpha &gt; 0) พร้อมสีเดิม</summary>
    private static void Collect(Image img, List<Image> imgs, List<Color> cols)
    {
        if (img == null || img.color.a <= 0.01f) return;
        imgs.Add(img);
        cols.Add(img.color);
    }
}
