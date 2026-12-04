using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// สร้างบาร์สกิล/แอ็กชันใหม่ในซีน chess (แทนปุ่ม action/piece เดิม)
///
/// ปุ่มเรียงซ้าย→ขวา:
///   1. Weapon Skill  (weaponskillicon)
///   2. Mana Refill   (สี่เหลี่ยมสีฟ้า +10%)
///   3. Normal Attack (normalattack)
///   4. Skill/Ultimate (skilandultimate + หลอดชาร์จเทา)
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
        DestroyIfExists(skill.transform, "actionGroup");
        DestroyIfExists(skill.transform, "pieceGroup");

        // 2. โหลดไอคอน
        Sprite weaponSprite = LoadSprite(WeaponIconPath, "weaponskillicon_0");
        Sprite skillUltimateSprite = LoadSprite(SkillUltimateIconPath, "skilandultimate_0");
        Sprite normalAttackSprite = LoadSprite(NormalAttackIconPath, "normalattack_0");

        // 3. สร้างบาร์ใหม่
        GameObject bar = CreateBar(actionBar.transform);

        // 3.1 Weapon Skill
        GameObject weaponButton = CreateButton("weaponSkill", bar.transform, FrameColor, 140);
        Image weaponIcon = CreateIcon(weaponButton, weaponSprite, 112);
        SkillButtonUI weaponSkillUI = weaponButton.AddComponent<SkillButtonUI>();
        ConfigureSkillButton(weaponSkillUI, false, false);
        WeaponSkillButton weaponSkillButton = weaponButton.AddComponent<WeaponSkillButton>();
        weaponSkillButton.skillButton = weaponSkillUI;
        weaponSkillButton.iconImage = weaponIcon;
        weaponSkillButton.icon = weaponSprite;
        weaponSkillButton.normalColor = Color.white;
        weaponSkillButton.disabledColor = DisabledColor;

        // 3.2 Mana Refill (สี่เหลี่ยมสีฟ้า)
        GameObject manaButton = CreateButton("manaRefill", bar.transform, ManaBlue, 140);
        CreateText(manaButton, "+10%", 30);
        ManaRefillButton manaRefillButton = manaButton.AddComponent<ManaRefillButton>();
        manaRefillButton.background = manaButton.GetComponent<Image>();
        manaRefillButton.normalColor = ManaBlue;
        manaRefillButton.disabledColor = DisabledColor;
        manaRefillButton.refillPercent = 10f;

        // 3.3 Normal Attack
        GameObject normalButton = CreateButton("normalAttack", bar.transform, FrameColor, 140);
        CreateIcon(normalButton, normalAttackSprite, 112);
        SkillButtonUI normalAttackUI = normalButton.AddComponent<SkillButtonUI>();
        ConfigureSkillButton(normalAttackUI, true, true);

        // 3.4 Skill + Ultimate (มีหลอดชาร์จ + aura)
        GameObject skillUltimateButtonObj = CreateButton("skillUltimate", bar.transform, FrameColor, 140);
        Image skillIcon = CreateIcon(skillUltimateButtonObj, skillUltimateSprite, 112);
        Image chargeBg = CreateChargeBar(skillUltimateButtonObj, "ChargeBG", new Color(0.1f, 0.1f, 0.12f, 0.85f), false);
        Image chargeFill = CreateChargeBar(skillUltimateButtonObj, "ChargeFill", new Color(0.62f, 0.62f, 0.62f, 1f), true);

        UIGlowOutline glow = skillIcon.gameObject.AddComponent<UIGlowOutline>();
        glow.Configure(new Color(1f, 0.85f, 0.3f, 1f), 4f, 3, 0.15f);
        glow.enabled = false;

        SkillButtonUI skillUltimateUI = skillUltimateButtonObj.AddComponent<SkillButtonUI>();
        ConfigureSkillButton(skillUltimateUI, false, false);

        SkillUltimateButton skillUltimateButton = skillUltimateButtonObj.AddComponent<SkillUltimateButton>();
        skillUltimateButton.skillButton = skillUltimateUI;
        skillUltimateButton.iconImage = skillIcon;
        skillUltimateButton.chargeFill = chargeFill;
        skillUltimateButton.glow = glow;

        // 4. ผูกกับ SkillUIManager
        manager.skillBarRoot = bar;
        manager.weaponSkillButton = weaponSkillButton;
        manager.manaRefillButton = manaRefillButton;
        manager.normalAttackButton = normalAttackUI;
        manager.skillUltimateButton = skillUltimateButton;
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
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, -450f);
        rt.sizeDelta = new Vector2(660f, 160f);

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

    private static void CreateText(GameObject parent, string text, float fontSize)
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
