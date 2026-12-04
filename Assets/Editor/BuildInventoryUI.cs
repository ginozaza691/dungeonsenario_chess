using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// สร้างหน้าช่องเก็บของ + ปุ่มเปิดบนหน้าจอ ในซีน headQuater (ใต้ CharacterSelectCanvas)
/// เรียกผ่านเมนู: Tools/Build Inventory UI
/// (ต้องรัน Tools/Build Character Select UI ก่อน เพราะตัวนั้นจะสร้าง canvas ใหม่)
/// </summary>
public static class BuildInventoryUI
{
    private const string DatabasePath = "Assets/Database SO/ItemDatabase/Database/ItemDatabase.asset";
    private const string ApplePath = "Assets/Database SO/ItemDatabase/SO/Items/Apple.asset";
    private const string OrangePath = "Assets/Database SO/ItemDatabase/SO/Items/Orange.asset";
    private const string SwordPath = "Assets/Database SO/ItemDatabase/SO/Weapons/Sword.asset";

    private static readonly Color Ink = Hex("#1B1C38");
    private static readonly Color Cream = Hex("#E9DCBB");
    private static readonly Color Tan = Hex("#FAD5A7");
    private static readonly Color Indigo = Hex("#3F51B5");
    private static readonly Color Paper = Hex("#FFF6E3");
    private static readonly Color Purple = Hex("#7373DE");
    private static readonly Color SlotColor = Hex("#D9C9A3");

    private const int Columns = 5;
    private const int Rows = 4;
    private const float SlotSize = 108f;
    private const float SlotSpacing = 10f;

    [MenuItem("Tools/Build Inventory UI")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("[BuildInventoryUI] ห้ามรันตอน play mode");
            return;
        }

        GameObject canvasGo = FindRoot("CharacterSelectCanvas");
        if (canvasGo == null)
        {
            canvasGo = FindInactive("CharacterSelectCanvas");
        }

        if (canvasGo == null)
        {
            Debug.LogError("[BuildInventoryUI] ไม่พบ CharacterSelectCanvas — รัน Tools/Build Character Select UI ก่อน");
            return;
        }

        // ลบของเดิม (idempotent)
        DestroyChild(canvasGo.transform, "InventoryButton");
        DestroyChild(canvasGo.transform, "InventoryPanel");
        DestroyRoot("InventorySystem");

        InventoryPanelUI oldUI = canvasGo.GetComponent<InventoryPanelUI>();
        if (oldUI != null) Object.DestroyImmediate(oldUI);

        // ── system ─────────────────────────────────────────────────────────
        GameObject systemGo = new GameObject("InventorySystem", typeof(InventorySystem));
        InventorySystem system = systemGo.GetComponent<InventorySystem>();
        system.database = AssetDatabase.LoadAssetAtPath<ItemDatabase>(DatabasePath);
        system.capacity = Columns * Rows;
        system.startingItems = new ItemSO[]
        {
            AssetDatabase.LoadAssetAtPath<ItemSO>(ApplePath),
            AssetDatabase.LoadAssetAtPath<ItemSO>(OrangePath),
            AssetDatabase.LoadAssetAtPath<ItemSO>(SwordPath)
        };
        system.startingCounts = new[] { 5, 3, 1 };

        // ── open button ────────────────────────────────────────────────────
        GameObject openButton = CreateButton(canvasGo.transform, "InventoryButton", "ของ", 34f);
        RectTransform openRect = openButton.GetComponent<RectTransform>();
        openRect.anchorMin = new Vector2(1f, 1f);
        openRect.anchorMax = new Vector2(1f, 1f);
        openRect.pivot = new Vector2(1f, 1f);
        openRect.anchoredPosition = new Vector2(-40f, -40f);
        openRect.sizeDelta = new Vector2(130f, 130f);
        AddHint(openButton.transform, "B");

        // ── panel ──────────────────────────────────────────────────────────
        GameObject panel = CreateImageObject(canvasGo.transform, "InventoryPanel", Color.black);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        Stretch(panelRect);
        panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);

        GameObject window = CreateImageObject(panel.transform, "Window", Tan);
        RectTransform windowRect = window.GetComponent<RectTransform>();
        windowRect.anchorMin = windowRect.anchorMax = new Vector2(0.5f, 0.5f);
        windowRect.pivot = new Vector2(0.5f, 0.5f);
        windowRect.sizeDelta = new Vector2(1140f, 660f);
        AddBorder(window.GetComponent<Image>(), 4f);

        CreateText(window.transform, "Title", "ช่องเก็บของ", 42f, Ink, TextAlignmentOptions.Left,
            new Vector2(0.5f, 0.5f), new Vector2(600f, 60f), new Vector2(-250f, 280f));

        GameObject close = CreateButton(window.transform, "Close", "X", 30f);
        RectTransform closeRect = close.GetComponent<RectTransform>();
        closeRect.anchorMin = closeRect.anchorMax = new Vector2(0.5f, 0.5f);
        closeRect.anchoredPosition = new Vector2(510f, 280f);
        closeRect.sizeDelta = new Vector2(60f, 60f);

        // ── slots ──────────────────────────────────────────────────────────
        InventorySlotUI[] slotViews = new InventorySlotUI[Columns * Rows];

        float gridWidth = Columns * SlotSize + (Columns - 1) * SlotSpacing;
        float gridCenterX = -250f; // คอลัมน์ซ้ายของหน้าต่าง
        float startX = gridCenterX - gridWidth * 0.5f + SlotSize * 0.5f;
        float startY = 180f - SlotSize * 0.5f;

        for (int i = 0; i < slotViews.Length; i++)
        {
            int col = i % Columns;
            int row = i / Columns;

            GameObject slot = CreateButton(window.transform, "Slot" + i, string.Empty, 0f, SlotColor);
            RectTransform slotRect = slot.GetComponent<RectTransform>();
            slotRect.anchorMin = slotRect.anchorMax = new Vector2(0.5f, 0.5f);
            slotRect.anchoredPosition = new Vector2(
                startX + col * (SlotSize + SlotSpacing),
                startY - row * (SlotSize + SlotSpacing));
            slotRect.sizeDelta = new Vector2(SlotSize, SlotSize);
            AddBorder(slot.GetComponent<Image>(), 3f);

            Image icon = CreateImage(slot.transform, "Icon", new Vector2(0.5f, 0.5f), new Vector2(88f, 88f));
            TMP_Text count = CreateText(slot.transform, "Count", string.Empty, 26f, Ink,
                TextAlignmentOptions.BottomRight, new Vector2(1f, 0f), new Vector2(64f, 30f), new Vector2(-6f, 6f));
            count.rectTransform.pivot = new Vector2(1f, 0f);
            count.rectTransform.anchoredPosition = new Vector2(-6f, 6f);

            InventorySlotUI view = slot.AddComponent<InventorySlotUI>();
            view.icon = icon;
            view.countText = count;
            view.button = slot.GetComponent<Button>();
            view.emptyColor = SlotColor;
            view.itemColor = Paper;
            view.selectedColor = Purple;

            slotViews[i] = view;
        }

        // ── detail ─────────────────────────────────────────────────────────
        GameObject detail = CreateImageObject(window.transform, "Detail", Indigo);
        RectTransform detailRect = detail.GetComponent<RectTransform>();
        detailRect.anchorMin = detailRect.anchorMax = new Vector2(0.5f, 0.5f);
        detailRect.anchoredPosition = new Vector2(350f, -40f);
        detailRect.sizeDelta = new Vector2(400f, 520f);
        AddBorder(detail.GetComponent<Image>(), 3f);

        Image detailIcon = CreateImage(detail.transform, "Icon", new Vector2(0.5f, 1f), new Vector2(120f, 120f));
        detailIcon.rectTransform.anchoredPosition = new Vector2(0f, -80f);

        TMP_Text detailName = CreateText(detail.transform, "Name", "เลือกไอเทม", 34f, Paper,
            TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(360f, 50f), new Vector2(0f, -160f));

        TMP_Text detailCategory = CreateText(detail.transform, "Category", string.Empty, 24f, Cream,
            TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(360f, 34f), new Vector2(0f, -196f));

        TMP_Text detailCount = CreateText(detail.transform, "Count", string.Empty, 24f, Paper,
            TextAlignmentOptions.Center, new Vector2(0.5f, 1f), new Vector2(360f, 34f), new Vector2(0f, -232f));

        TMP_Text detailStats = CreateText(detail.transform, "Stats", string.Empty, 28f, Cream,
            TextAlignmentOptions.TopLeft, new Vector2(0.5f, 1f), new Vector2(340f, 120f), new Vector2(0f, -320f));

        TMP_Text detailDesc = CreateText(detail.transform, "Description", string.Empty, 24f, Paper,
            TextAlignmentOptions.TopLeft, new Vector2(0.5f, 0f), new Vector2(340f, 130f), new Vector2(0f, 130f));
        detailDesc.textWrappingMode = TextWrappingModes.Normal;

        GameObject useButton = CreateButton(detail.transform, "Use", "ใช้ไอเทม", 28f);
        RectTransform useRect = useButton.GetComponent<RectTransform>();
        useRect.anchorMin = useRect.anchorMax = new Vector2(0.5f, 0f);
        useRect.anchoredPosition = new Vector2(0f, 50f);
        useRect.sizeDelta = new Vector2(300f, 64f);
        useButton.SetActive(false);

        // ── tooltip ────────────────────────────────────────────────────────
        GameObject tooltip = CreateImageObject(panel.transform, "Tooltip", Cream);
        RectTransform tooltipRect = tooltip.GetComponent<RectTransform>();
        tooltipRect.anchorMin = tooltipRect.anchorMax = new Vector2(0.5f, 0.5f);
        tooltipRect.pivot = new Vector2(0f, 1f);
        tooltipRect.sizeDelta = new Vector2(300f, 130f);
        AddBorder(tooltip.GetComponent<Image>(), 3f);

        Image tipIcon = CreateImage(tooltip.transform, "Icon", new Vector2(0f, 1f), new Vector2(64f, 64f));
        tipIcon.rectTransform.anchoredPosition = new Vector2(48f, -52f);

        TMP_Text tipName = CreateText(tooltip.transform, "Name", string.Empty, 26f, Ink,
            TextAlignmentOptions.Left, new Vector2(0f, 1f), new Vector2(200f, 34f), new Vector2(160f, -28f));
        TMP_Text tipMeta = CreateText(tooltip.transform, "Meta", string.Empty, 22f, Ink,
            TextAlignmentOptions.Left, new Vector2(0f, 1f), new Vector2(200f, 30f), new Vector2(160f, -66f));
        tooltip.SetActive(false);

        // ── component ──────────────────────────────────────────────────────
        InventoryPanelUI ui = canvasGo.AddComponent<InventoryPanelUI>();
        ui.panel = panel;
        ui.openButton = openButton.GetComponent<Button>();
        ui.closeButton = close.GetComponent<Button>();
        ui.slots = slotViews;
        ui.tooltip = tooltip;
        ui.tooltipIcon = tipIcon;
        ui.tooltipName = tipName;
        ui.tooltipMeta = tipMeta;
        ui.detailIcon = detailIcon;
        ui.detailName = detailName;
        ui.detailCategory = detailCategory;
        ui.detailCount = detailCount;
        ui.detailDescription = detailDesc;
        ui.detailStats = detailStats;
        ui.useButton = useButton.GetComponent<Button>();
        ui.useButtonLabel = useButton.GetComponentInChildren<TMP_Text>(true);

        panel.SetActive(false);

        EditorUtility.SetDirty(system);
        EditorUtility.SetDirty(ui);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());

        Debug.Log("[BuildInventoryUI] done (database=" + (system.database != null) + ")");
    }

    // ── object builders ─────────────────────────────────────────────────────

    private static GameObject CreateImageObject(Transform parent, string name, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        return go;
    }

    private static GameObject CreateButton(Transform parent, string name, string label, float fontSize, Color? color = null)
    {
        GameObject go = CreateImageObject(parent, name, color ?? Cream);
        go.AddComponent<Button>().targetGraphic = go.GetComponent<Image>();

        if (!string.IsNullOrEmpty(label))
        {
            CreateText(go.transform, "Label", label, fontSize, Ink, TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, true);
        }

        AddBorder(go.GetComponent<Image>(), 3f);
        return go;
    }

    private static Image CreateImage(Transform parent, string name, Vector2 anchor, Vector2 size)
    {
        GameObject go = CreateImageObject(parent, name, Color.white);
        go.GetComponent<Image>().raycastTarget = false;
        go.GetComponent<Image>().preserveAspect = true;

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;

        return go.GetComponent<Image>();
    }

    private static TMP_Text CreateText(Transform parent, string name, string content, float fontSize, Color color,
        TextAlignmentOptions alignment, Vector2 anchor, Vector2 size, Vector2 position = default, bool stretch = false)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.layer = 5;
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();

        if (stretch)
        {
            Stretch(rt);
        }
        else
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = position;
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

    private static void AddHint(Transform parent, string hint)
    {
        GameObject badge = CreateImageObject(parent, "KeyHint", Purple);
        RectTransform rt = badge.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(-6f, 6f);
        rt.sizeDelta = new Vector2(38f, 38f);
        AddBorder(badge.GetComponent<Image>(), 2f);

        CreateText(badge.transform, "Label", hint, 24f, Paper, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, true);
    }

    // ── helpers ─────────────────────────────────────────────────────────────

    private static void AddBorder(Graphic graphic, float size)
    {
        if (graphic == null) return;

        Outline a = graphic.gameObject.AddComponent<Outline>();
        a.effectColor = Ink;
        a.effectDistance = new Vector2(size, -size);
        a.useGraphicAlpha = false;

        Outline b = graphic.gameObject.AddComponent<Outline>();
        b.effectColor = Ink;
        b.effectDistance = new Vector2(-size, size);
        b.useGraphicAlpha = false;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color color);
        return color;
    }

    private static void DestroyChild(Transform parent, string name)
    {
        Transform child = parent.Find(name);
        if (child != null) Object.DestroyImmediate(child.gameObject);
    }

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

    private static GameObject FindRoot(string name)
    {
        GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            if (roots[i] != null && roots[i].name == name) return roots[i];
        }

        return null;
    }

    private static GameObject FindInactive(string name)
    {
        foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (t == null || t.name != name || !t.gameObject.scene.IsValid()) continue;
            return t.gameObject;
        }

        return null;
    }
}
