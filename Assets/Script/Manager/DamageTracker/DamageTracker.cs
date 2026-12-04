using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonGame
{
    [System.Serializable]
    public class DamageLogEntry
    {
        public float timestamp;
        public string attacker;
        public string target;
        public float damageAmount;
        public bool isPlayerDealt; // true = Player to Monster, false = Monster to Player

        public DamageLogEntry(float timestamp, string attacker, string target, float damageAmount, bool isPlayerDealt)
        {
            this.timestamp = timestamp;
            this.attacker = attacker;
            this.target = target;
            this.damageAmount = damageAmount;
            this.isPlayerDealt = isPlayerDealt;
        }

        public string ToFormattedString()
        {
            string timeStr = timestamp.ToString("F2");
            if (isPlayerDealt)
            {
                return $"<color=#00FF66>[{timeStr}s]</color> <b>{attacker}</b> dealt <color=#FFCC00>{damageAmount:F1}</color> dmg to <i>{target}</i>";
            }
            else
            {
                return $"<color=#FF3366>[{timeStr}s]</color> <b>{target}</b> received <color=#FF3333>{damageAmount:F1}</color> dmg from <i>{attacker}</i>";
            }
        }
    }

    public class DamageTracker : MonoBehaviour
    {
        public static DamageTracker Instance { get; private set; }

        [Header("Totals")]
        [SerializeField] private float totalDamageDealt = 0f;
        [SerializeField] private float totalDamageReceived = 0f;

        [Header("Character Breakdown")]
        private Dictionary<string, float> playerDamageBreakdown = new Dictionary<string, float>();

        [Header("History Settings")]
        [SerializeField] private int maxLogEntries = 50;
        private List<DamageLogEntry> damageHistory = new List<DamageLogEntry>();

        [Header("UI Hotkey")]
        [SerializeField] private KeyCode toggleKey = KeyCode.F4;

        // UI References (dynamically created)
        private GameObject uiCanvasInstance;
        private bool isUiVisible = false;
        
        // UI Components
        private Text totalDealtText;
        private Text totalReceivedText;
        private Transform breakdownContainer;
        private Text logText;
        private ScrollRect logScrollRect;

        // Public properties
        public float TotalDamageDealt => totalDamageDealt;
        public float TotalDamageReceived => totalDamageReceived;
        public List<DamageLogEntry> DamageHistory => damageHistory;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey))
            {
                ToggleUI();
            }

            if (isUiVisible)
            {
                UpdateUIValues();
            }
        }

        public void RecordDamageDealt(string attackerName, string targetName, float amount)
        {
            if (amount <= 0) return;

            totalDamageDealt += amount;

            // Character breakdown
            if (!playerDamageBreakdown.ContainsKey(attackerName))
            {
                playerDamageBreakdown[attackerName] = 0f;
            }
            playerDamageBreakdown[attackerName] += amount;

            // Log history
            AddHistoryEntry(new DamageLogEntry(Time.time, attackerName, targetName, amount, true));
        }

        public void RecordDamageReceived(string attackerName, string targetName, float amount)
        {
            if (amount <= 0) return;

            totalDamageReceived += amount;

            // Log history
            AddHistoryEntry(new DamageLogEntry(Time.time, attackerName, targetName, amount, false));
        }

        private void AddHistoryEntry(DamageLogEntry entry)
        {
            damageHistory.Add(entry);
            if (damageHistory.Count > maxLogEntries)
            {
                damageHistory.RemoveAt(0);
            }

            // Print log in Console
            string typeStr = entry.isPlayerDealt ? "DEALT" : "RECEIVED";
            Debug.Log($"[DamageTracker] {typeStr}: {entry.attacker} -> {entry.target} | {entry.damageAmount:F1} dmg");
        }

        public void ResetTracker()
        {
            totalDamageDealt = 0f;
            totalDamageReceived = 0f;
            playerDamageBreakdown.Clear();
            damageHistory.Clear();
            Debug.Log("[DamageTracker] Reset all combat statistics.");
            
            if (isUiVisible)
            {
                UpdateUIValues();
            }
        }

        public float GetDamageDealtBy(string characterName)
        {
            return playerDamageBreakdown.TryGetValue(characterName, out float val) ? val : 0f;
        }

        public Dictionary<string, float> GetPlayerBreakdown()
        {
            return new Dictionary<string, float>(playerDamageBreakdown);
        }

        private void ToggleUI()
        {
            isUiVisible = !isUiVisible;

            if (isUiVisible)
            {
                if (uiCanvasInstance == null)
                {
                    CreateUI();
                }
                uiCanvasInstance.SetActive(true);
                UpdateUIValues();
            }
            else
            {
                if (uiCanvasInstance != null)
                {
                    uiCanvasInstance.SetActive(false);
                }
            }
        }

        private void CreateUI()
        {
            // Create Canvas GameObject
            uiCanvasInstance = new GameObject("DamageTrackerCanvas");
            DontDestroyOnLoad(uiCanvasInstance);
            Canvas canvas = uiCanvasInstance.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;

            CanvasScaler scaler = uiCanvasInstance.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            uiCanvasInstance.AddComponent<GraphicRaycaster>();

            // Create Main Panel (Glassmorphism look)
            GameObject panel = new GameObject("MainPanel");
            panel.transform.SetParent(uiCanvasInstance.transform, false);
            RectTransform panelRect = panel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.7f, 0.2f);
            panelRect.anchorMax = new Vector2(0.98f, 0.8f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            Image panelImg = panel.AddComponent<Image>();
            panelImg.color = new Color(0.12f, 0.12f, 0.16f, 0.85f); // Beautiful dark glass color

            // Add clean border line using Outline
            Outline outline = panel.AddComponent<Outline>();
            outline.effectColor = new Color(0.2f, 0.6f, 1f, 0.5f);
            outline.effectDistance = new Vector2(2f, 2f);

            // Determine font
            Font defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (defaultFont == null) defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // Title
            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(panel.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 0.9f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.offsetMin = new Vector2(10, 0);
            titleRect.offsetMax = new Vector2(-10, 0);

            Text titleText = titleObj.AddComponent<Text>();
            titleText.text = "COMBAT DAMAGE TRACKER (F4)";
            titleText.font = defaultFont;
            titleText.fontSize = 24;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new Color(0.2f, 0.8f, 1f, 1f); // Neon cyan
            titleText.alignment = TextAnchor.MiddleLeft;

            // Horizontal Line
            GameObject line = new GameObject("SeparatorLine");
            line.transform.SetParent(panel.transform, false);
            RectTransform lineRect = line.AddComponent<RectTransform>();
            lineRect.anchorMin = new Vector2(0f, 0.89f);
            lineRect.anchorMax = new Vector2(1f, 0.90f);
            lineRect.offsetMin = new Vector2(10, 0);
            lineRect.offsetMax = new Vector2(-10, 0);
            Image lineImg = line.AddComponent<Image>();
            lineImg.color = new Color(0.2f, 0.6f, 1f, 0.3f);

            // Stats section
            GameObject statsObj = new GameObject("StatsSummary");
            statsObj.transform.SetParent(panel.transform, false);
            RectTransform statsRect = statsObj.AddComponent<RectTransform>();
            statsRect.anchorMin = new Vector2(0f, 0.7f);
            statsRect.anchorMax = new Vector2(1f, 0.88f);
            statsRect.offsetMin = new Vector2(15, 0);
            statsRect.offsetMax = new Vector2(-15, 0);

            // Total Dealt Text
            GameObject dealtTextObj = new GameObject("DealtText");
            dealtTextObj.transform.SetParent(statsObj.transform, false);
            RectTransform dealtTextRect = dealtTextObj.AddComponent<RectTransform>();
            dealtTextRect.anchorMin = new Vector2(0f, 0.5f);
            dealtTextRect.anchorMax = new Vector2(1f, 1f);
            dealtTextRect.offsetMin = Vector2.zero;
            dealtTextRect.offsetMax = Vector2.zero;
            totalDealtText = dealtTextObj.AddComponent<Text>();
            totalDealtText.font = defaultFont;
            totalDealtText.fontSize = 20;
            totalDealtText.color = new Color(0.3f, 1f, 0.5f, 1f); // Neon green
            totalDealtText.alignment = TextAnchor.MiddleLeft;

            // Total Received Text
            GameObject receivedTextObj = new GameObject("ReceivedText");
            receivedTextObj.transform.SetParent(statsObj.transform, false);
            RectTransform receivedTextRect = receivedTextObj.AddComponent<RectTransform>();
            receivedTextRect.anchorMin = new Vector2(0f, 0f);
            receivedTextRect.anchorMax = new Vector2(1f, 0.5f);
            receivedTextRect.offsetMin = Vector2.zero;
            receivedTextRect.offsetMax = Vector2.zero;
            totalReceivedText = receivedTextObj.AddComponent<Text>();
            totalReceivedText.font = defaultFont;
            totalReceivedText.fontSize = 20;
            totalReceivedText.color = new Color(1f, 0.3f, 0.4f, 1f); // Neon red/pink
            totalReceivedText.alignment = TextAnchor.MiddleLeft;

            // Breakdown Section Title
            GameObject breakdownTitleObj = new GameObject("BreakdownTitle");
            breakdownTitleObj.transform.SetParent(panel.transform, false);
            RectTransform breakdownTitleRect = breakdownTitleObj.AddComponent<RectTransform>();
            breakdownTitleRect.anchorMin = new Vector2(0f, 0.64f);
            breakdownTitleRect.anchorMax = new Vector2(1f, 0.69f);
            breakdownTitleRect.offsetMin = new Vector2(15, 0);
            breakdownTitleRect.offsetMax = new Vector2(-15, 0);
            Text breakdownTitleText = breakdownTitleObj.AddComponent<Text>();
            breakdownTitleText.text = "PARTY BREAKDOWN";
            breakdownTitleText.font = defaultFont;
            breakdownTitleText.fontSize = 16;
            breakdownTitleText.fontStyle = FontStyle.Bold;
            breakdownTitleText.color = Color.white;
            breakdownTitleText.alignment = TextAnchor.MiddleLeft;

            // Breakdown Container (List of bars)
            GameObject breakdownContainerObj = new GameObject("BreakdownContainer");
            breakdownContainerObj.transform.SetParent(panel.transform, false);
            RectTransform breakdownContainerRect = breakdownContainerObj.AddComponent<RectTransform>();
            breakdownContainerRect.anchorMin = new Vector2(0f, 0.35f);
            breakdownContainerRect.anchorMax = new Vector2(1f, 0.63f);
            breakdownContainerRect.offsetMin = new Vector2(15, 0);
            breakdownContainerRect.offsetMax = new Vector2(-15, 0);
            
            // Add a vertical layout group
            VerticalLayoutGroup layout = breakdownContainerObj.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10;
            layout.childControlHeight = false;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            breakdownContainer = breakdownContainerObj.transform;

            // Reset Button
            GameObject resetBtnObj = new GameObject("ResetButton");
            resetBtnObj.transform.SetParent(panel.transform, false);
            RectTransform resetBtnRect = resetBtnObj.AddComponent<RectTransform>();
            resetBtnRect.anchorMin = new Vector2(0.8f, 0.91f);
            resetBtnRect.anchorMax = new Vector2(0.97f, 0.98f);
            resetBtnRect.offsetMin = Vector2.zero;
            resetBtnRect.offsetMax = Vector2.zero;

            Image resetBtnImg = resetBtnObj.AddComponent<Image>();
            resetBtnImg.color = new Color(0.2f, 0.2f, 0.3f, 0.8f);
            
            Button resetBtn = resetBtnObj.AddComponent<Button>();
            resetBtn.onClick.AddListener(ResetTracker);

            GameObject resetTextObj = new GameObject("Text");
            resetTextObj.transform.SetParent(resetBtnObj.transform, false);
            RectTransform resetTextRect = resetTextObj.AddComponent<RectTransform>();
            resetTextRect.anchorMin = Vector2.zero;
            resetTextRect.anchorMax = Vector2.one;
            resetTextRect.offsetMin = Vector2.zero;
            resetTextRect.offsetMax = Vector2.zero;
            Text resetTxt = resetTextObj.AddComponent<Text>();
            resetTxt.text = "RESET";
            resetTxt.font = defaultFont;
            resetTxt.fontSize = 14;
            resetTxt.fontStyle = FontStyle.Bold;
            resetTxt.color = Color.white;
            resetTxt.alignment = TextAnchor.MiddleCenter;

            // Combat Log Title
            GameObject logTitleObj = new GameObject("LogTitle");
            logTitleObj.transform.SetParent(panel.transform, false);
            RectTransform logTitleRect = logTitleObj.AddComponent<RectTransform>();
            logTitleRect.anchorMin = new Vector2(0f, 0.29f);
            logTitleRect.anchorMax = new Vector2(1f, 0.34f);
            logTitleRect.offsetMin = new Vector2(15, 0);
            logTitleRect.offsetMax = new Vector2(-15, 0);
            Text logTitleText = logTitleObj.AddComponent<Text>();
            logTitleText.text = "COMBAT LOG";
            logTitleText.font = defaultFont;
            logTitleText.fontSize = 16;
            logTitleText.fontStyle = FontStyle.Bold;
            logTitleText.color = Color.white;
            logTitleText.alignment = TextAnchor.MiddleLeft;

            // Combat Log ScrollView
            GameObject scrollViewObj = new GameObject("LogScrollView");
            scrollViewObj.transform.SetParent(panel.transform, false);
            RectTransform scrollRectTransform = scrollViewObj.AddComponent<RectTransform>();
            scrollRectTransform.anchorMin = new Vector2(0f, 0.02f);
            scrollRectTransform.anchorMax = new Vector2(1f, 0.28f);
            scrollRectTransform.offsetMin = new Vector2(15, 0);
            scrollRectTransform.offsetMax = new Vector2(-15, 0);

            Image scrollBg = scrollViewObj.AddComponent<Image>();
            scrollBg.color = new Color(0.08f, 0.08f, 0.1f, 0.9f);

            // Content
            GameObject scrollContent = new GameObject("Content");
            scrollContent.transform.SetParent(scrollViewObj.transform, false);
            RectTransform contentRect = scrollContent.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 0f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.offsetMin = new Vector2(5, 5);
            contentRect.offsetMax = new Vector2(-5, -5);

            // Add Text component to display log
            logText = scrollContent.AddComponent<Text>();
            logText.font = defaultFont;
            logText.fontSize = 14;
            logText.color = Color.white;
            logText.alignment = TextAnchor.LowerLeft;
            logText.supportRichText = true;

            // Configure ScrollRect
            logScrollRect = scrollViewObj.AddComponent<ScrollRect>();
            logScrollRect.content = contentRect;
            logScrollRect.horizontal = false;
            logScrollRect.vertical = true;
            logScrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            
            // Add mask
            scrollViewObj.AddComponent<Mask>();
        }

        private void UpdateUIValues()
        {
            if (totalDealtText != null)
            {
                totalDealtText.text = $"Total Damage Dealt: <color=#00FF66><b>{totalDamageDealt:F0}</b></color>";
            }

            if (totalReceivedText != null)
            {
                totalReceivedText.text = $"Total Damage Received: <color=#FF3366><b>{totalDamageReceived:F0}</b></color>";
            }

            // Update log entries
            if (logText != null)
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                // Take the last 12 entries to display in UI
                int start = Mathf.Max(0, damageHistory.Count - 12);
                for (int i = start; i < damageHistory.Count; i++)
                {
                    sb.AppendLine(damageHistory[i].ToFormattedString());
                }
                logText.text = sb.ToString();
            }

            // Update breakdown bars
            UpdateBreakdownUI();
        }

        private void UpdateBreakdownUI()
        {
            if (breakdownContainer == null) return;

            // Clear old bars
            foreach (Transform child in breakdownContainer)
            {
                Destroy(child.gameObject);
            }

            // Create new bars based on dictionary
            float total = Mathf.Max(1f, totalDamageDealt);
            Font defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (defaultFont == null) defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            foreach (var kvp in playerDamageBreakdown)
            {
                string charName = kvp.Key;
                float dmg = kvp.Value;
                float pct = dmg / total;

                // Create bar item container
                GameObject barItem = new GameObject($"Bar_{charName}");
                barItem.transform.SetParent(breakdownContainer, false);
                RectTransform barItemRect = barItem.AddComponent<RectTransform>();
                barItemRect.sizeDelta = new Vector2(0, 45); // Height of each bar item

                // Text: Character Name and Damage Dealt
                GameObject textObj = new GameObject("Label");
                textObj.transform.SetParent(barItem.transform, false);
                RectTransform textRect = textObj.AddComponent<RectTransform>();
                textRect.anchorMin = new Vector2(0f, 0.5f);
                textRect.anchorMax = new Vector2(1f, 1f);
                textRect.offsetMin = Vector2.zero;
                textRect.offsetMax = Vector2.zero;
                Text txt = textObj.AddComponent<Text>();
                txt.font = defaultFont;
                txt.fontSize = 14;
                txt.color = Color.white;
                txt.text = $"{charName}: {dmg:F0} ({pct * 100f:F1}%)";
                txt.alignment = TextAnchor.MiddleLeft;

                // Progress Bar Background
                GameObject barBgObj = new GameObject("BarBg");
                barBgObj.transform.SetParent(barItem.transform, false);
                RectTransform barBgRect = barBgObj.AddComponent<RectTransform>();
                barBgRect.anchorMin = new Vector2(0f, 0f);
                barBgRect.anchorMax = new Vector2(1f, 0.4f);
                barBgRect.offsetMin = Vector2.zero;
                barBgRect.offsetMax = Vector2.zero;
                Image barBgImg = barBgObj.AddComponent<Image>();
                barBgImg.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);

                // Progress Bar Fill
                GameObject barFillObj = new GameObject("BarFill");
                barFillObj.transform.SetParent(barBgObj.transform, false);
                RectTransform barFillRect = barFillObj.AddComponent<RectTransform>();
                barFillRect.anchorMin = new Vector2(0f, 0f);
                barFillRect.anchorMax = new Vector2(pct, 1f);
                barFillRect.offsetMin = Vector2.zero;
                barFillRect.offsetMax = Vector2.zero;
                Image barFillImg = barFillObj.AddComponent<Image>();
                
                // Color theme: cyan neon
                barFillImg.color = new Color(0.2f, 0.8f, 1f, 0.8f); 
            }
        }
    }
}
