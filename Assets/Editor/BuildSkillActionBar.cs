using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// สร้างบาร์สกิล/แอ็กชันใหม่ในซีน chess (แทนปุ่ม action/piece เดิม)
///
/// ปุ่มเรียงซ้าย→ขวา (บาร์ยึดกับขอบล่างจอ + action dot อยู่เหนือบาร์):
///   1. Normal Attack (normalattack)
///   2. Block         (สี่เหลี่ยมสีฟ้า +10% mana)
///   3. Weapon Skill 1 (weaponskillicon + เลข 1)
///   4. Weapon Skill 2 (weaponskillicon + เลข 2)
///   5. Player Skill   (skilandultimate + หลอดชาร์จเทา)
///   6. Ultimate       (ซ่อนจนกว่าจะพร้อมใช้ + aura)
///
/// เรียกผ่านเมนู: Tools/Build Skill Action Bar
/// </summary>
public static class BuildSkillActionBar
{
    private const string WeaponIconPath = "Assets/sprite/UI/weaponskillicon.png";
    private const string SkillUltimateIconPath = "Assets/sprite/UI/skilandultimate.png";
    private const string NormalAttackIconPath = "Assets/sprite/UI/normalattack.png";

    private static readonly Color FrameColor = new Color(0.12f, 0.14f, 0.2f, 0.95f);
    private static readonly Color SelectedColor = new Color(0.2f, 0.65f, 1f, 1f);
    private static readonly Color DisabledColor = new Color(0.45f, 0.45f, 0.45f, 1f);
    private static readonly Color ManaBlue = new Color(0.2f, 0.6f, 1f, 1f);

    [MenuItem("Tools/Build Skill Action Bar")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("[BuildSkillActionBar] ห้ามรันตอน play mode — กด Stop ก่อน");
            return;
        }

        Scene scene = EditorSceneManager.GetActiveScene();

        GameObject actionBar = FindInactive("actionPieceBar");
        GameObject skill = FindInactive("skill");
        SkillUIManager manager = FindSceneComponent<SkillUIManager>();
        PlayerManaBar manaBar = FindSceneComponent<PlayerManaBar>();

        if (actionBar == null || skill == null || manager == null)
        {
            Debug.LogError("[BuildSkillActionBar] หา object ไม่ครบ (actionPieceBar/skill/SkillUIManager)");
            return;
        }

        // 1. ลบปุ่ม/กลุ่มเก่า
        DestroyIfExists(actionBar.transform, "action");
        DestroyIfExists(actionBar.transform, "piece");
        DestroyIfExists(actionBar.transform, "return");
        DestroyIfExists(actionBar.transform, "skillActionBar");
        // dot เดิมยึดกับขอบบน canvas — ย้ายเข้าไปในบาร์ให้เลื่อนไปด้วยกัน
        Transform oldDot = actionBar.transform.Find("ActionDot1");
        Sprite dotSprite = oldDot != null && oldDot.TryGetComponent(out Image oldDotImage) ? oldDotImage.sprite : null;
        DestroyIfExists(actionBar.transform, "ActionDot1");
        DestroyIfExists(actionBar.transform, "ActionDot2");
        DestroyIfExists(skill.transform, "actionGroup");
        DestroyIfExists(skill.transform, "pieceGroup");

        // 2. โหลดไอคอน
        Sprite weaponSprite = LoadSprite(WeaponIconPath, "weaponskillicon_0");
        Sprite skillUltimateSprite = LoadSprite(SkillUltimateIconPath, "skilandultimate_0");
        Sprite normalAttackSprite = LoadSprite(NormalAttackIconPath, "normalattack_0");

        // 3. สร้างบาร์ใหม่
        GameObject bar = CreateBar(actionBar.transform);

        // 3.1 Normal Attack
        GameObject normalButton = CreateButton("normalAttack", bar.transform, FrameColor, 140);
        CreateIcon(normalButton, normalAttackSprite, 112);
        SkillButtonUI normalAttackUI = normalButton.AddComponent<SkillButtonUI>();
        ConfigureSkillButton(normalAttackUI, true, true);

        // 3.2 Block (สี่เหลี่ยมสีฟ้า ได้ mana +10%)
        GameObject blockButton = CreateButton("block", bar.transform, ManaBlue, 140);
        CreateText(blockButton, "BLOCK\n+10%", 26);
        ManaRefillButton manaRefillButton = blockButton.AddComponent<ManaRefillButton>();
        manaRefillButton.background = blockButton.GetComponent<Image>();
        manaRefillButton.normalColor = ManaBlue;
        manaRefillButton.disabledColor = DisabledColor;
        manaRefillButton.refillPercent = 10f;

        // 3.3 Weapon Skill 1, 2
        WeaponSkillButton weaponSkillButton = CreateWeaponSkillButton("weaponSkill", bar.transform, weaponSprite, 1);
        WeaponSkillButton weaponSkill2Button = CreateWeaponSkillButton("weaponSkill2", bar.transform, weaponSprite, 2);

        // 3.4 Player Skill (มีหลอดชาร์จ Ultimate)
        GameObject playerSkillObj = CreateButton("playerSkill", bar.transform, FrameColor, 140);
        Image playerSkillIcon = CreateIcon(playerSkillObj, skillUltimateSprite, 112);
        CreateChargeBar(playerSkillObj, "ChargeBG", new Color(0.1f, 0.1f, 0.12f, 0.85f), false);
        Image chargeFill = CreateChargeBar(playerSkillObj, "ChargeFill", new Color(0.62f, 0.62f, 0.62f, 1f), true);
        SkillButtonUI playerSkillUI = playerSkillObj.AddComponent<SkillButtonUI>();
        ConfigureSkillButton(playerSkillUI, false, false);
        PlayerSkillButton playerSkillButton = playerSkillObj.AddComponent<PlayerSkillButton>();
        playerSkillButton.skillButton = playerSkillUI;
        playerSkillButton.iconImage = playerSkillIcon;
        playerSkillButton.chargeFill = chargeFill;
        playerSkillButton.disabledColor = DisabledColor;

        // 3.5 Ultimate (ซ่อนจนกว่าจะพร้อมใช้)
        GameObject ultimateObj = CreateButton("ultimate", bar.transform, FrameColor, 140);
        Image ultimateIcon = CreateIcon(ultimateObj, skillUltimateSprite, 112);
        UIGlowOutline glow = ultimateIcon.gameObject.AddComponent<UIGlowOutline>();
        glow.Configure(new Color(1f, 0.85f, 0.3f, 1f), 4f, 3, 0.15f);
        SkillButtonUI ultimateUI = ultimateObj.AddComponent<SkillButtonUI>();
        ConfigureSkillButton(ultimateUI, false, false);
        UltimateButton ultimateButton = ultimateObj.AddComponent<UltimateButton>();
        ultimateButton.skillButton = ultimateUI;
        ultimateButton.iconImage = ultimateIcon;
        ultimateButton.glow = glow;
        ultimateObj.SetActive(false);

        // 3.6 Action dots เหนือบาร์ (ไม่เข้า layout ของปุ่ม)
        Image[] dots = CreateActionDots(bar.transform, dotSprite, 2);
        ActionPoint actionPoint = FindSceneComponent<ActionPoint>();
        if (actionPoint != null)
        {
            actionPoint.dots = dots;
            EditorUtility.SetDirty(actionPoint);
        }

        // 4. ผูกกับ SkillUIManager
        manager.skillBarRoot = bar;
        manager.weaponSkillButton = weaponSkillButton;
        manager.weaponSkill2Button = weaponSkill2Button;
        manager.manaRefillButton = manaRefillButton;
        manager.normalAttackButton = normalAttackUI;
        manager.playerSkillButton = playerSkillButton;
        manager.ultimateButton = ultimateButton;
        manager.autoOpenOnSelection = true;

        // 5. Mana regen 10% ต่อเทิร์น
        if (manaBar != null)
        {
            manaBar.regenOnPlayerTurn = true;
            manaBar.regenPercentPerTurn = 10f;
            EditorUtility.SetDirty(manaBar);
        }

        // 6. เก็บงาน
        bar.SetActive(true);
        actionBar.SetActive(true);

        EditorUtility.SetDirty(manager);
        EditorUtility.SetDirty(actionBar);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("[BuildSkillActionBar] done");
        sb.AppendLine("weaponSprite=" + SpriteName(weaponSprite));
        sb.AppendLine("skillUltimateSprite=" + SpriteName(skillUltimateSprite));
        sb.AppendLine("normalAttackSprite=" + SpriteName(normalAttackSprite));
        Debug.Log(sb.ToString());
        System.IO.File.WriteAllText(
            System.IO.Path.Combine(Application.dataPath, "../build_skill_action_bar.txt"), sb.ToString());
    }

    // ── builders ────────────────────────────────────────────────────────────

    private static GameObject CreateBar(Transform parent)
    {
        GameObject go = new GameObject("skillActionBar", typeof(RectTransform),
                                       typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        // ยึดกับขอบล่างกลางจอ — ไม่หลุดจอเมื่อสัดส่วนจอเปลี่ยน
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 10f);
        rt.sizeDelta = new Vector2(820f, 160f);

        HorizontalLayoutGroup layout = go.GetComponent<HorizontalLayoutGroup>();
        layout.spacing = 20f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter = go.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        return go;
    }

    private static GameObject CreateButton(string name, Transform parent, Color color, float size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(size, size);

        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = true;

        return go;
    }

    private static Image CreateIcon(GameObject parent, Sprite sprite, float size)
    {
        GameObject go = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent.transform, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(size, size);

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;

        return image;
    }

    private static Image CreateChargeBar(GameObject parent, string name, Color color, bool filled)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent.transform, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 8f);
        rt.sizeDelta = new Vector2(118f, 14f);

        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        if (filled)
        {
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;
            image.fillOrigin = (int)Image.OriginHorizontal.Left;
            image.fillAmount = 0f;
        }

        return image;
    }

    private static Text CreateText(GameObject parent, string text, float fontSize)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.layer = 5;
        go.transform.SetParent(parent.transform, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Text label = go.GetComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.text = text;
        label.fontSize = (int)fontSize;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;
        return label;
    }

    private static WeaponSkillButton CreateWeaponSkillButton(string name, Transform bar, Sprite sprite, int slot)
    {
        GameObject go = CreateButton(name, bar, FrameColor, 140);
        Image icon = CreateIcon(go, sprite, 112);

        // เลขช่องที่มุมขวาล่าง (สกิลอาวุธยังไม่มีไอคอนแยก)
        Text label = CreateText(go, slot.ToString(), 28);
        RectTransform lrt = label.rectTransform;
        lrt.anchorMin = lrt.anchorMax = new Vector2(1f, 0f);
        lrt.pivot = new Vector2(1f, 0f);
        lrt.anchoredPosition = new Vector2(-6f, 2f);
        lrt.sizeDelta = new Vector2(30f, 34f);
        label.alignment = TextAnchor.LowerRight;

        SkillButtonUI ui = go.AddComponent<SkillButtonUI>();
        ConfigureSkillButton(ui, false, false);
        WeaponSkillButton button = go.AddComponent<WeaponSkillButton>();
        button.weaponSkillSlot = slot;
        button.skillButton = ui;
        button.iconImage = icon;
        button.icon = sprite;
        button.normalColor = Color.white;
        button.disabledColor = DisabledColor;
        return button;
    }

    private static Image[] CreateActionDots(Transform bar, Sprite sprite, int count)
    {
        GameObject row = new GameObject("ActionDots", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        row.layer = 5;
        row.transform.SetParent(bar, false);
        row.GetComponent<LayoutElement>().ignoreLayout = true;

        RectTransform rt = row.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 10f);
        rt.sizeDelta = new Vector2(count * 20f + (count - 1) * 12f, 20f);

        HorizontalLayoutGroup layout = row.GetComponent<HorizontalLayoutGroup>();
        layout.spacing = 12f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        Image[] dots = new Image[count];
        for (int i = 0; i < count; i++)
        {
            GameObject dot = CreateButton("ActionDot" + (i + 1), row.transform, new Color(0.9f, 0.15f, 0.15f, 1f), 20);
            dots[i] = dot.GetComponent<Image>();
            dots[i].sprite = sprite;
            dots[i].raycastTarget = false;
        }
        return dots;
    }

    private static void ConfigureSkillButton(SkillButtonUI button, bool useAttackStyle, bool handlePointerClick)
    {
        button.handlePointerClick = handlePointerClick;
        button.useAttackStyle = useAttackStyle;
        button.unselectedColor = FrameColor;
        button.selectedColor = SelectedColor;
        button.disabledColor = DisabledColor;
    }

    // ── helpers ─────────────────────────────────────────────────────────────

    private static Sprite LoadSprite(string path, string preferredName)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
        Sprite first = null;

        foreach (Object asset in assets)
        {
            Sprite sprite = asset as Sprite;
            if (sprite == null) continue;
            if (first == null) first = sprite;
            if (sprite.name == preferredName) return sprite;
        }

        return first;
    }

    private static string SpriteName(Sprite sprite)
    {
        return sprite != null ? sprite.name : "null";
    }

    private static T FindSceneComponent<T>() where T : Component
    {
        T[] all = Resources.FindObjectsOfTypeAll<T>();
        foreach (T component in all)
        {
            if (component == null) continue;
            if (!component.gameObject.scene.IsValid()) continue;
            return component;
        }
        return null;
    }

    private static void DestroyIfExists(Transform parent, string name)
    {
        Transform child = parent.Find(name);
        if (child != null) Object.DestroyImmediate(child.gameObject);
    }

    private static GameObject FindInactive(string name)
    {
        Transform[] all = Resources.FindObjectsOfTypeAll<Transform>();
        foreach (Transform t in all)
        {
            if (t == null || t.name != name) continue;
            if (!t.gameObject.scene.IsValid()) continue;
            return t.gameObject;
        }
        return null;
    }
}
