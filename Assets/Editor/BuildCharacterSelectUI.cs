using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// สร้างหน้าเลือกตัวละครใหม่ในซีน headQuater (แทน UI เกมเก่า)
///
/// เลย์เอาต์:
///   ซ้าย 17%  : แท็บ Stat / Weapon
///   กลาง 34%  : preview ตัวละครที่เลือก
///   ขวา 49%   : ช่องทีม + stat + skill
///   ล่าง 27%  : การ์ดตัวละครทั้งหมด (เลื่อนแนวนอน)
///
/// เรียกผ่านเมนู: Tools/Build Character Select UI
/// </summary>
public static class BuildCharacterSelectUI
{
    private const string CardPrefabPath = "Assets/prefab/cha.prefab";

    // โทนสีจากอาร์ต HQ (pixel art): ครีม/แทน + ม่วงคราม + เส้นขอบน้ำเงินเข้ม
    private static readonly Color InkColor = Hex("#1B1C38");      // เส้นขอบ/ตัวอักษรเข้ม
    private static readonly Color CreamColor = Hex("#E9DCBB");    // แผงสว่าง
    private static readonly Color TanColor = Hex("#FAD5A7");      // แผง preview
    private static readonly Color IndigoColor = Hex("#3F51B5");   // แผงข้อมูล
    private static readonly Color PurpleColor = Hex("#7373DE");   // ปุ่ม/แท็บที่เลือก
    private static readonly Color PaperColor = Hex("#FFF6E3");    // ตัวอักษรบนพื้นเข้ม
    private static readonly Color CardPanelColor = Hex("#DECEA4");
    private static readonly Color DisabledColor = Hex("#B0B0B0");

    // ของเกมเก่าที่จะลบออก
    private static readonly string[] LegacyRoots =
    {
        "dialog", "Dialog Prefab", "hqState", "playerSwitcher", "Game Logic Controller", "UI"
    };

    // ของเดิมที่ต้องเก็บไว้ (ฉาก/แมพ + แสง)
    private static readonly string[] KeepRoots =
    {
        "Main Camera", "camerapoint", "EventSystem", "GameSaver", "allPlayer", "teamManager",
        "level", "background", "Global Light 2D"
    };

    [MenuItem("Tools/Build Character Select UI")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("[BuildCharacterSelectUI] ห้ามรันตอน play mode");
            return;
        }

        Scene scene = EditorSceneManager.GetActiveScene();

        // 1. ลบของเก่า
        for (int i = 0; i < LegacyRoots.Length; i++)
            DestroyRoot(LegacyRoots[i]);

        // 2. เปิด object ที่ระบบใหม่ต้องใช้
        for (int i = 0; i < KeepRoots.Length; i++)
            SetRootActive(KeepRoots[i], true);

        // 3. ลบ canvas เก่าถ้ามีค้าง
        DestroyRoot("CharacterSelectCanvas");

        // 4. สร้าง canvas ใหม่
        GameObject canvas = CreateCanvas();

        // container ที่ใช้เปิด/ปิดทั้งหน้า (ปิดไว้เป็นค่าเริ่มต้น)
        GameObject panelRoot = new GameObject("CharacterSelectPanel", typeof(RectTransform));
        panelRoot.layer = 5;
        panelRoot.transform.SetParent(canvas.transform, false);
        RectTransform panelRootRect = panelRoot.GetComponent<RectTransform>();
        panelRootRect.anchorMin = Vector2.zero;
        panelRootRect.anchorMax = Vector2.one;
        panelRootRect.offsetMin = Vector2.zero;
        panelRootRect.offsetMax = Vector2.zero;

        RectTransform left = CreatePanel(panelRoot.transform, "LeftPanel", new Vector2(0f, 0.27f), new Vector2(0.17f, 1f), CreamColor);
        RectTransform center = CreatePanel(panelRoot.transform, "PreviewPanel", new Vector2(0.17f, 0.27f), new Vector2(0.51f, 1f), TanColor);
        RectTransform right = CreatePanel(panelRoot.transform, "InfoPanel", new Vector2(0.51f, 0.27f), new Vector2(1f, 1f), IndigoColor);
        RectTransform bottom = CreatePanel(panelRoot.transform, "CardPanel", new Vector2(0f, 0f), new Vector2(1f, 0.27f), CardPanelColor);

        AddPixelBorder(left.GetComponent<Image>(), 4f);
        AddPixelBorder(center.GetComponent<Image>(), 4f);
        AddPixelBorder(right.GetComponent<Image>(), 4f);
        AddPixelBorder(bottom.GetComponent<Image>(), 4f);

        // 5. ซ้าย: แท็บ
        Button statTab = CreateTabButton(left, "TabStat", "Stat", 0.72f, 0.94f, PurpleColor, InkColor);
        Button weaponTab = CreateTabButton(left, "TabWeapon", "Weapon", 0.46f, 0.68f, CreamColor, InkColor);

        // 6. กลาง: preview
        Image previewIcon = CreateImage(center, "PreviewIcon", new Vector2(0.5f, 0.54f), new Vector2(520f, 520f), Color.white);
        TMP_Text previewName = CreateText(center, "PreviewName", "", 62f, InkColor, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.1f), new Vector2(700f, 90f));

        // 7. ขวา: ช่องทีม + stat + skill
        TMP_Text teamLabel = CreateText(right, "TeamLabel", "ทีม", 30f, PaperColor, TextAlignmentOptions.Left,
            new Vector2(0.5f, 0.95f), new Vector2(820f, 44f));

        Button[] chips = new Button[4];
        Image[] chipIcons = new Image[4];
        GameObject[] chipHighlights = new GameObject[4];
        for (int i = 0; i < 4; i++)
        {
            float x = 0.09f + i * 0.13f;
            chips[i] = CreateButton(right, "Team" + (i + 1), (i + 1).ToString(), 0f, 0f, CreamColor, InkColor,
                new Vector2(x, 0.84f), new Vector2(96f, 96f));

            chipIcons[i] = CreateImage(chips[i].transform, "Icon", new Vector2(0.5f, 0.5f), new Vector2(76f, 76f), Color.white);
            chipHighlights[i] = CreateHighlight(chips[i].transform, PurpleColor);
        }

        GameObject statGroup = CreateGroup(right, "StatGroup");
        TMP_Text statText = CreateText(statGroup.transform, "StatText", "", 40f, PaperColor, TextAlignmentOptions.TopLeft,
            new Vector2(0.5f, 0.55f), new Vector2(820f, 320f));

        TMP_Text skillLabel = CreateText(statGroup.transform, "SkillLabel", "Skill", 32f, PaperColor, TextAlignmentOptions.Left,
            new Vector2(0.5f, 0.3f), new Vector2(800f, 44f));

        Image[] skillIcons = new Image[3];
        TMP_Text[] skillNames = new TMP_Text[3];
        for (int i = 0; i < 3; i++)
        {
            float x = 0.16f + i * 0.2f;
            skillIcons[i] = CreateImage(statGroup.transform, "SkillIcon" + (i + 1),
                new Vector2(x, 0.2f), new Vector2(120f, 120f), Color.white);

            skillNames[i] = CreateText(statGroup.transform, "SkillName" + (i + 1), "-", 24f, PaperColor,
                TextAlignmentOptions.Center, new Vector2(x, 0.07f), new Vector2(260f, 40f));
        }

        GameObject weaponGroup = CreateGroup(right, "WeaponGroup");
        CreateText(weaponGroup.transform, "WeaponPlaceholder", "ยังไม่มีระบบอาวุธ", 44f, PaperColor,
            TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(900f, 120f));
        weaponGroup.SetActive(false);

        // 8. ล่าง: การ์ด + scroll
        Transform cardContent = CreateCardScroll(bottom);

        // 8.1 ปุ่ม Play (กลางจอด้านบน) + ปุ่มยืนยันทีม
        Button playButton = CreateTabButton(canvas.transform, "PlayButton", "Play", 0f, 0f, PurpleColor, PaperColor);
        RectTransform playRect = playButton.GetComponent<RectTransform>();
        playRect.anchorMin = playRect.anchorMax = new Vector2(0.5f, 1f);
        playRect.pivot = new Vector2(0.5f, 1f);
        playRect.anchoredPosition = new Vector2(0f, -28f);
        playRect.sizeDelta = new Vector2(220f, 96f);
        AddKeyHint(playButton.transform, "P");

        Button confirmButton = CreateTabButton(right, "ConfirmButton", "ยืนยัน", 0f, 0f, PurpleColor, PaperColor);
        RectTransform confirmRect = confirmButton.GetComponent<RectTransform>();
        confirmRect.anchorMin = confirmRect.anchorMax = new Vector2(0.5f, 0f);
        confirmRect.pivot = new Vector2(0.5f, 0f);
        confirmRect.anchoredPosition = new Vector2(0f, 28f);
        confirmRect.sizeDelta = new Vector2(340f, 84f);

        // 9. ประกอบสคริปต์
        CharacterSelectUI ui = canvas.AddComponent<CharacterSelectUI>();
        ui.cardContent = cardContent;
        ui.cardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CardPrefabPath);
        ui.previewIcon = previewIcon;
        ui.previewName = previewName;
        ui.statTab = statTab;
        ui.weaponTab = weaponTab;
        ui.statGroup = statGroup;
        ui.weaponGroup = weaponGroup;
        ui.statText = statText;
        ui.skillIcons = skillIcons;
        ui.skillNames = skillNames;
        ui.teamChips = chips;
        ui.teamChipIcons = chipIcons;
        ui.teamChipHighlights = chipHighlights;
        ui.panel = panelRoot;
        ui.playButton = playButton;
        ui.confirmButton = confirmButton;
        ui.activeTabColor = PurpleColor;
        ui.normalTabColor = CreamColor;
        ui.activeChipColor = PurpleColor;
        ui.normalChipColor = CreamColor;

        panelRoot.SetActive(false);

        EditorUtility.SetDirty(ui);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[BuildCharacterSelectUI] done (cardPrefab=" + (ui.cardPrefab != null) + ")");
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color color);
        return color;
    }

    /// <summary>ขอบดำแบบ pixel (Outline 2 ชั้นให้ครบ 4 ด้าน)</summary>
    private static void AddKeyHint(Transform parent, string hint)
    {
        GameObject badge = new GameObject("KeyHint", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        badge.layer = 5;
        badge.transform.SetParent(parent, false);

        RectTransform rt = badge.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(-6f, 6f);
        rt.sizeDelta = new Vector2(38f, 38f);

        Image image = badge.GetComponent<Image>();
        image.color = CreamColor;
        image.raycastTarget = false;
        AddPixelBorder(image, 2f);

        CreateText(badge.transform, "Label", hint, 24f, InkColor, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), Vector2.zero, true);
    }

    private static void AddPixelBorder(Graphic graphic, float size)
    {
        if (graphic == null) return;

        Outline right = graphic.gameObject.AddComponent<Outline>();
        right.effectColor = InkColor;
        right.effectDistance = new Vector2(size, -size);
        right.useGraphicAlpha = false;

        Outline left = graphic.gameObject.AddComponent<Outline>();
        left.effectColor = InkColor;
        left.effectDistance = new Vector2(-size, size);
        left.useGraphicAlpha = false;
    }

    // ── builders ────────────────────────────────────────────────────────────

    private static GameObject CreateCanvas()
    {
        GameObject go = new GameObject("CharacterSelectCanvas",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.layer = 5;

        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        return go;
    }

    private static RectTransform CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        return rt;
    }

    private static GameObject CreateGroup(Transform parent, string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        return go;
    }

    private static Button CreateButton(Transform parent, string name, string label,
        float anchorMinY, float anchorMaxY, Color color, Color textColor)
    {
        return CreateButton(parent, name, label, anchorMinY, anchorMaxY, color, textColor,
            new Vector2(0.5f, (anchorMinY + anchorMaxY) * 0.5f), new Vector2(280f, 120f));
    }

    /// <summary>ปุ่มแท็บที่ขยายเต็มความกว้าง panel ระหว่าง anchor Y ที่กำหนด</summary>
    private static Button CreateTabButton(Transform parent, string name, string label,
        float anchorMinY, float anchorMaxY, Color color, Color textColor)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, anchorMinY);
        rt.anchorMax = new Vector2(1f, anchorMaxY);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(24f, 0f);
        rt.offsetMax = new Vector2(-24f, 0f);

        Image image = go.GetComponent<Image>();
        image.color = color;

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;

        CreateText(go.transform, "Label", label, 40f, textColor, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), true);

        AddPixelBorder(image, 3f);
        return button;
    }

    private static Button CreateButton(Transform parent, string name, string label,
        float anchorMinY, float anchorMaxY, Color color, Color textColor, Vector2 anchor, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, anchorMinY);
        rt.anchorMax = new Vector2(0.5f, anchorMaxY);
        rt.pivot = new Vector2(0.5f, 0.5f);

        if (anchorMinY >= anchorMaxY)
        {
            // ปุ่มขนาดคงที่ (ช่องทีม)
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = size;
        }
        else
        {
            rt.offsetMin = new Vector2(24f, 0f);
            rt.offsetMax = new Vector2(-24f, 0f);
        }

        Image image = go.GetComponent<Image>();
        image.color = color;

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;

        CreateText(go.transform, "Label", label, 34f, textColor, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), true);

        return button;
    }

    private static Image CreateImage(Transform parent, string name, Vector2 anchor, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = size;

        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        image.preserveAspect = true;
        return image;
    }

    private static GameObject CreateHighlight(Transform parent, Color color)
    {
        GameObject go = new GameObject("Selected", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(-6f, -6f);
        rt.offsetMax = new Vector2(6f, 6f);
        rt.SetAsFirstSibling();

        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        go.SetActive(false);
        return go;
    }

    private static TMP_Text CreateText(Transform parent, string name, string content, float fontSize, Color color,
        TextAlignmentOptions alignment, Vector2 anchor, Vector2 size, bool stretch = false)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();

        if (stretch)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
        else
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = size;
        }

        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.NoWrap;

        return text;
    }

    private static Transform CreateCardScroll(RectTransform bottom)
    {
        GameObject scrollGo = new GameObject("CardScroll", typeof(RectTransform), typeof(ScrollRect));
        scrollGo.layer = 5;
        scrollGo.transform.SetParent(bottom, false);

        RectTransform scrollRt = scrollGo.GetComponent<RectTransform>();
        scrollRt.anchorMin = new Vector2(0.02f, 0.08f);
        scrollRt.anchorMax = new Vector2(0.98f, 0.92f);
        scrollRt.offsetMin = Vector2.zero;
        scrollRt.offsetMax = Vector2.zero;

        GameObject viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Mask));
        viewportGo.layer = 5;
        viewportGo.transform.SetParent(scrollGo.transform, false);

        RectTransform viewportRt = viewportGo.GetComponent<RectTransform>();
        viewportRt.anchorMin = Vector2.zero;
        viewportRt.anchorMax = Vector2.one;
        viewportRt.offsetMin = Vector2.zero;
        viewportRt.offsetMax = Vector2.zero;

        Image viewportImage = viewportGo.GetComponent<Image>();
        viewportImage.color = new Color(1f, 1f, 1f, 0.05f);
        viewportImage.raycastTarget = true;

        Mask mask = viewportGo.GetComponent<Mask>();
        mask.showMaskGraphic = false;

        GameObject contentGo = new GameObject("Content", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
        contentGo.layer = 5;
        contentGo.transform.SetParent(viewportGo.transform, false);

        RectTransform contentRt = contentGo.GetComponent<RectTransform>();
        contentRt.anchorMin = new Vector2(0f, 0f);
        contentRt.anchorMax = new Vector2(0f, 1f);
        contentRt.pivot = new Vector2(0f, 0.5f);
        contentRt.anchoredPosition = Vector2.zero;
        contentRt.sizeDelta = new Vector2(0f, 0f);

        HorizontalLayoutGroup layout = contentGo.GetComponent<HorizontalLayoutGroup>();
        layout.spacing = 24f;
        layout.padding = new RectOffset(24, 24, 12, 12);
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter = contentGo.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

        ScrollRect scroll = scrollGo.GetComponent<ScrollRect>();
        scroll.viewport = viewportRt;
        scroll.content = contentRt;
        scroll.horizontal = true;
        scroll.vertical = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;

        return contentGo.transform;
    }

    // ── scene helpers ───────────────────────────────────────────────────────

    private static void DestroyRoot(string name)
    {
        GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            if (roots[i] != null && roots[i].name == name)
            {
                Object.DestroyImmediate(roots[i]);
                return;
            }
        }
    }

    private static void SetRootActive(string name, bool active)
    {
        GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            if (roots[i] != null && roots[i].name == name)
            {
                roots[i].SetActive(active);
                return;
            }
        }
    }
}
