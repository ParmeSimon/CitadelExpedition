using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CitadelExpedition.Core;
using CitadelExpedition.Gameplay;
using CitadelExpedition.Gameplay.Upgrades;

namespace CitadelExpedition.UI
{
    /// Bottom bar: collapsible building cards + detail panel on click.
    public class BuildingHUD : MonoBehaviour
    {
        // ── Palette ──────────────────────────────────────────────────────────
        static readonly Color C_BAR_BG      = new Color(0.04f, 0.06f, 0.14f, 0.96f);
        static readonly Color C_CARD_BG     = new Color(0.08f, 0.11f, 0.22f, 1f);
        static readonly Color C_CARD_SEL    = new Color(0.12f, 0.22f, 0.40f, 1f);
        static readonly Color C_DETAIL_BG   = new Color(0.05f, 0.07f, 0.16f, 0.97f);
        static readonly Color C_HEADER      = new Color(0.10f, 0.15f, 0.28f, 1f);
        static readonly Color C_ROW         = new Color(0.09f, 0.13f, 0.24f, 1f);
        static readonly Color C_BTN_UPGRADE = new Color(1f, 0.25f, 0.85f, 1f);
        static readonly Color C_BTN_DIMMED  = new Color(0.25f, 0.25f, 0.32f, 1f);
        static readonly Color C_BTN_ASSIGN  = new Color(0.2f, 0.85f, 0.4f, 1f);
        static readonly Color C_BTN_REMOVE  = new Color(1f, 0.28f, 0.28f, 1f);
        static readonly Color C_CITIZEN_ON  = new Color(0.3f, 1f, 0.55f);
        static readonly Color C_CITIZEN_OFF = new Color(1f, 0.45f, 0.3f);
        static readonly Color C_BONUS       = new Color(0.3f, 1f, 0.55f);
        static readonly Color C_MALUS       = new Color(1f, 0.45f, 0.3f);
        static readonly Color C_CYAN        = new Color(0.4f, 1f, 1f);
        static readonly Color C_GOLD        = new Color(1f, 0.75f, 0.2f);
        static readonly Color C_PINK        = new Color(1f, 0.3f, 0.85f);

        Font font;
        Canvas canvas;

        // Bar
        RectTransform bar;
        bool barVisible = true;
        Button toggleBtn;
        Text toggleLabel;

        // Cards
        readonly List<BuildingCard> cards = new();
        BuildingCard selectedCard;

        // Detail panel
        GameObject detailPanel;
        RectTransform detailRoot;
        Text detailTitle;
        Text detailCitizenStatus;
        Button detailAssignBtn;
        Button detailRemoveBtn;
        Transform detailStatsContainer;
        UpgradeableBuilding detailBuilding;
        readonly List<StatRow> statRows = new();

        // Citizen counter label (top of detail)
        Text globalCitizenLabel;

        // ── Public entry point ──────────────────────────────────────────────
        public void Build()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var canvasGO = new GameObject("BuildingHUD_Canvas",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 8;
            var scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            BuildBar(canvasGO.transform);
            BuildDetailPanel(canvasGO.transform);

            Refresh();
        }

        // ── Bottom bar ──────────────────────────────────────────────────────
        void BuildBar(Transform root)
        {
            // Toggle button (arrow tab above bar)
            var tabGO = new GameObject("ToggleTab", typeof(RectTransform), typeof(Image), typeof(Button));
            tabGO.transform.SetParent(root, false);
            var tabRt = (RectTransform)tabGO.transform;
            tabRt.anchorMin = new Vector2(0.5f, 0f);
            tabRt.anchorMax = new Vector2(0.5f, 0f);
            tabRt.pivot = new Vector2(0.5f, 0f);
            tabRt.anchoredPosition = new Vector2(0f, 130f);
            tabRt.sizeDelta = new Vector2(120f, 36f);
            tabGO.GetComponent<Image>().color = C_HEADER;
            toggleBtn = tabGO.GetComponent<Button>();
            toggleBtn.targetGraphic = tabGO.GetComponent<Image>();
            toggleLabel = MakeText(tabGO.transform, "▼ Bâtiments", 18, C_CYAN, TextAnchor.MiddleCenter);
            toggleBtn.onClick.AddListener(ToggleBar);

            // Bar background
            var barGO = new GameObject("Bar", typeof(RectTransform), typeof(Image));
            barGO.transform.SetParent(root, false);
            bar = (RectTransform)barGO.transform;
            bar.anchorMin = new Vector2(0f, 0f);
            bar.anchorMax = new Vector2(1f, 0f);
            bar.pivot = new Vector2(0.5f, 0f);
            bar.anchoredPosition = Vector2.zero;
            bar.sizeDelta = new Vector2(0f, 130f);
            barGO.GetComponent<Image>().color = C_BAR_BG;

            // Citizen global counter inside bar (left side)
            globalCitizenLabel = MakeText(barGO.transform, "👥 Libre: 1", 20, new Color(0.6f, 0.8f, 1f), TextAnchor.MiddleLeft);
            var glRt = (RectTransform)globalCitizenLabel.transform;
            glRt.anchorMin = new Vector2(0f, 0.5f);
            glRt.anchorMax = new Vector2(0f, 0.5f);
            glRt.pivot = new Vector2(0f, 0.5f);
            glRt.anchoredPosition = new Vector2(16f, 0f);
            glRt.sizeDelta = new Vector2(200f, 50f);

            // Cards scroll area
            var scrollGO = new GameObject("Scroll", typeof(RectTransform));
            scrollGO.transform.SetParent(barGO.transform, false);
            var scrollRt = (RectTransform)scrollGO.transform;
            scrollRt.anchorMin = new Vector2(0f, 0f);
            scrollRt.anchorMax = new Vector2(1f, 1f);
            scrollRt.offsetMin = new Vector2(220f, 8f);
            scrollRt.offsetMax = new Vector2(-12f, -8f);

            // Content container (horizontal)
            var contentGO = new GameObject("Content", typeof(RectTransform));
            contentGO.transform.SetParent(scrollGO.transform, false);
            var contentRt = (RectTransform)contentGO.transform;
            contentRt.anchorMin = new Vector2(0f, 0f);
            contentRt.anchorMax = new Vector2(0f, 1f);
            contentRt.pivot = new Vector2(0f, 0.5f);
            contentRt.anchoredPosition = Vector2.zero;
            var hlg = contentGO.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            contentGO.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Populate cards from registry
            foreach (var b in BuildingRegistry.All)
                CreateCard(b, contentGO.transform);
        }

        void CreateCard(UpgradeableBuilding building, Transform parent)
        {
            var card = new BuildingCard(building, parent, font,
                C_CARD_BG, C_CARD_SEL, C_CYAN, C_GOLD, C_CITIZEN_ON, C_CITIZEN_OFF,
                () => OnCardClicked(building));
            cards.Add(card);
        }

        void ToggleBar()
        {
            barVisible = !barVisible;
            bar.gameObject.SetActive(barVisible);
            toggleLabel.text = barVisible ? "▼ Bâtiments" : "▲ Bâtiments";
            var tabRt = (RectTransform)toggleBtn.transform;
            tabRt.anchoredPosition = new Vector2(0f, barVisible ? 130f : 0f);
            if (!barVisible) CloseDetail();
        }

        // ── Detail panel ────────────────────────────────────────────────────
        void BuildDetailPanel(Transform root)
        {
            detailPanel = new GameObject("DetailPanel", typeof(RectTransform), typeof(Image));
            detailPanel.transform.SetParent(root, false);
            var rt = (RectTransform)detailPanel.transform;
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0f, 0f);
            rt.anchoredPosition = new Vector2(20f, 140f);
            rt.sizeDelta = new Vector2(460f, 0f);
            detailPanel.GetComponent<Image>().color = C_DETAIL_BG;

            var vlg = detailPanel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(0, 0, 0, 0);
            vlg.spacing = 4f;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            detailPanel.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            detailRoot = rt;

            // Header row (title + close button)
            var header = MakeRow(detailPanel.transform, C_HEADER, 44f);
            var hHlg = header.AddComponent<HorizontalLayoutGroup>();
            hHlg.padding = new RectOffset(12, 8, 0, 0);
            hHlg.spacing = 8f;
            hHlg.childForceExpandWidth = true;
            hHlg.childForceExpandHeight = true;
            hHlg.childControlWidth = true;
            hHlg.childControlHeight = true;

            detailTitle = MakeText(header.transform, "Bâtiment", 22, C_CYAN, TextAnchor.MiddleLeft);
            AddLE(detailTitle.gameObject, flexW: 1f);

            var closeBtn = MakeButton(header.transform, "✕", 30, C_BTN_DIMMED, 44f, 44f);
            closeBtn.onClick.AddListener(CloseDetail);

            // Citizen status row
            var citizenRow = MakeRow(detailPanel.transform, C_ROW, 52f);
            var cHlg = citizenRow.AddComponent<HorizontalLayoutGroup>();
            cHlg.padding = new RectOffset(12, 12, 6, 6);
            cHlg.spacing = 10f;
            cHlg.childForceExpandWidth = false;
            cHlg.childForceExpandHeight = true;
            cHlg.childControlWidth = true;
            cHlg.childControlHeight = true;

            detailCitizenStatus = MakeText(citizenRow.transform, "", 18, C_CITIZEN_OFF, TextAnchor.MiddleLeft);
            AddLE(detailCitizenStatus.gameObject, flexW: 1f);

            detailRemoveBtn = MakeButton(citizenRow.transform, "− Retirer", 16, C_BTN_REMOVE, 120f, 38f);
            detailRemoveBtn.onClick.AddListener(OnRemoveCitizen);

            detailAssignBtn = MakeButton(citizenRow.transform, "+ Assigner", 16, C_BTN_ASSIGN, 120f, 38f);
            detailAssignBtn.onClick.AddListener(OnAssignCitizen);

            // Stats container
            var statsGO = new GameObject("Stats", typeof(RectTransform));
            statsGO.transform.SetParent(detailPanel.transform, false);
            detailStatsContainer = statsGO.transform;
            var sVlg = statsGO.AddComponent<VerticalLayoutGroup>();
            sVlg.padding = new RectOffset(0, 0, 0, 0);
            sVlg.spacing = 3f;
            sVlg.childForceExpandWidth = true;
            sVlg.childForceExpandHeight = false;
            sVlg.childControlWidth = true;
            sVlg.childControlHeight = true;
            statsGO.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            detailPanel.SetActive(false);
        }

        void OnCardClicked(UpgradeableBuilding building)
        {
            if (detailBuilding == building && detailPanel.activeSelf)
            {
                CloseDetail();
                return;
            }
            OpenDetail(building);
        }

        void OpenDetail(UpgradeableBuilding building)
        {
            detailBuilding = building;
            detailPanel.SetActive(true);

            // Deselect all cards, select current
            foreach (var c in cards) c.SetSelected(c.Building == building);

            RebuildStatRows();
            RefreshDetail();
        }

        void CloseDetail()
        {
            detailPanel.SetActive(false);
            detailBuilding = null;
            foreach (var c in cards) c.SetSelected(false);
        }

        void RebuildStatRows()
        {
            foreach (var r in statRows) r.Destroy();
            statRows.Clear();
            if (detailBuilding == null) return;

            // Capture the building so the lambda stays valid after detailBuilding changes
            var captured = detailBuilding;
            System.Func<float> getMultiplier = () =>
            {
                if (CitizenManager.Instance == null) return 1f;
                int n = CitizenManager.Instance.GetAssigned(captured.gameObject);
                if (n <= 0) return 0.6f;
                return 1f + 0.72f * Mathf.Log(n + 1f, 2f);
            };

            foreach (var stat in detailBuilding.Stats)
            {
                var row = new StatRow(stat, getMultiplier, detailStatsContainer, font,
                    C_ROW, C_CYAN, C_GOLD, C_PINK, C_BTN_UPGRADE, C_BTN_DIMMED);
                statRows.Add(row);
            }
        }

        void RefreshDetail()
        {
            if (detailBuilding == null || !detailPanel.activeSelf) return;

            detailTitle.text = detailBuilding.BuildingName;

            int assigned = 0;
            if (CitizenManager.Instance != null)
                assigned = CitizenManager.Instance.GetAssigned(detailBuilding.gameObject);

            // Build bonus label using the same formula as ICitizenBuilding
            float mult = assigned <= 0 ? 0.6f : 1f + 0.72f * Mathf.Log(assigned + 1f, 2f);
            float pct  = (mult - 1f) * 100f;
            string bonusStr = pct >= 0f
                ? $"<color=#{ColorHex(C_BONUS)}>+{pct:F0}% efficacité</color>"
                : $"<color=#{ColorHex(C_MALUS)}>{pct:F0}% efficacité</color>";

            // Preview next citizen bonus (if any free)
            string nextStr = "";
            if (CitizenManager.Instance != null && CitizenManager.Instance.Unassigned > 0)
            {
                float nextMult = 1f + 0.72f * Mathf.Log(assigned + 2f, 2f);
                float nextPct  = (nextMult - 1f) * 100f;
                nextStr = $"  <color=#{ColorHex(new Color(0.7f,0.7f,0.8f))}>(+1 → +{nextPct:F0}%)</color>";
            }

            detailCitizenStatus.supportRichText = true;
            detailCitizenStatus.text = $"👤 ×{assigned}  |  {bonusStr}{nextStr}";
            detailCitizenStatus.color = Color.white;

            bool canAssign = CitizenManager.Instance != null && CitizenManager.Instance.Unassigned > 0;
            bool canRemove = assigned > 0;
            detailAssignBtn.interactable = canAssign;
            detailAssignBtn.GetComponent<Image>().color = canAssign ? C_BTN_ASSIGN : C_BTN_DIMMED;
            detailRemoveBtn.interactable = canRemove;
            detailRemoveBtn.GetComponent<Image>().color = canRemove ? C_BTN_REMOVE : C_BTN_DIMMED;

            foreach (var r in statRows) r.Refresh();
        }

        void OnAssignCitizen()
        {
            if (detailBuilding == null || CitizenManager.Instance == null) return;
            CitizenManager.Instance.Assign(detailBuilding.gameObject);
        }

        void OnRemoveCitizen()
        {
            if (detailBuilding == null || CitizenManager.Instance == null) return;
            CitizenManager.Instance.Unassign(detailBuilding.gameObject);
        }

        // ── Lifecycle ────────────────────────────────────────────────────────
        void Start()
        {
            // Buildings register in their OnEnable which fires after all Awake() calls.
            // By Start() they are all in the registry, so force a first build.
            Rebuild();
        }

        void OnEnable()
        {
            BuildingRegistry.Changed += Rebuild;
            GameEvents.CashChanged += OnCash;
            CitizenManager.AssignmentChanged += OnAssignment;
        }

        void OnDisable()
        {
            BuildingRegistry.Changed -= Rebuild;
            GameEvents.CashChanged -= OnCash;
            CitizenManager.AssignmentChanged -= OnAssignment;
        }

        void OnCash(int _) { foreach (var r in statRows) r.RefreshAffordability(); }

        void OnAssignment(int _)
        {
            Refresh();
            RefreshDetail();
        }

        void Rebuild()
        {
            // Clear and recreate cards (simple approach — buildings rarely change mid-run)
            foreach (var c in cards) c.Destroy();
            cards.Clear();

            if (bar == null) return;
            var content = bar.Find("Scroll/Content");
            if (content == null) return;

            foreach (var b in BuildingRegistry.All)
                CreateCard(b, content);

            Refresh();
        }

        void Refresh()
        {
            if (CitizenManager.Instance != null && globalCitizenLabel != null)
                globalCitizenLabel.text = $"👥 Libre: {CitizenManager.Instance.Unassigned}";

            foreach (var c in cards) c.Refresh();
        }

        // ── UI helpers ───────────────────────────────────────────────────────
        static string ColorHex(Color c) =>
            ColorUtility.ToHtmlStringRGB(c);

        Text MakeText(Transform parent, string text, int size, Color color, TextAnchor align)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.alignment = align;
            t.color = color;
            t.text = text;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.supportRichText = true;
            return t;
        }

        static Button MakeButton(Transform parent, string label, int fontSize, Color bgColor, float w, float h)
        {
            var go = new GameObject("Btn", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = bgColor;
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            AddLE(go, prefW: w, prefH: h);

            var lGO = new GameObject("L", typeof(RectTransform));
            lGO.transform.SetParent(go.transform, false);
            var lRt = (RectTransform)lGO.transform;
            lRt.anchorMin = Vector2.zero; lRt.anchorMax = Vector2.one;
            lRt.offsetMin = Vector2.zero; lRt.offsetMax = Vector2.zero;
            var t = lGO.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.fontStyle = FontStyle.Bold;
            t.text = label;
            return btn;
        }

        static GameObject MakeRow(Transform parent, Color bg, float height)
        {
            var go = new GameObject("Row", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = bg;
            AddLE(go, prefH: height);
            return go;
        }

        static void AddLE(GameObject go, float prefW = -1f, float prefH = -1f, float flexW = -1f)
        {
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            if (prefW >= 0) le.preferredWidth = prefW;
            if (prefH >= 0) le.preferredHeight = prefH;
            if (flexW >= 0) le.flexibleWidth = flexW;
        }

        // ── BuildingCard ─────────────────────────────────────────────────────
        class BuildingCard
        {
            public UpgradeableBuilding Building { get; }
            readonly GameObject root;
            readonly Image bg;
            readonly Text nameText;
            readonly Text citizenText;
            readonly Color normalBg, selectedBg;
            readonly Color citizenOn, citizenOff;

            public BuildingCard(UpgradeableBuilding b, Transform parent, Font font,
                Color normalBg, Color selectedBg, Color nameColor, Color levelColor,
                Color citizenOn, Color citizenOff,
                System.Action onClick)
            {
                Building = b;
                this.normalBg   = normalBg;
                this.selectedBg = selectedBg;
                this.citizenOn  = citizenOn;
                this.citizenOff = citizenOff;

                root = new GameObject($"Card_{b.BuildingName}", typeof(RectTransform), typeof(Image), typeof(Button));
                root.transform.SetParent(parent, false);
                bg = root.GetComponent<Image>();
                bg.color = normalBg;
                var btn = root.GetComponent<Button>();
                btn.targetGraphic = bg;
                btn.onClick.AddListener(() => onClick());
                AddLE(root, prefW: 140f);

                var vlg = root.AddComponent<VerticalLayoutGroup>();
                vlg.padding = new RectOffset(8, 8, 8, 8);
                vlg.spacing = 4f;
                vlg.childForceExpandWidth = true;
                vlg.childForceExpandHeight = false;
                vlg.childControlWidth = true;
                vlg.childControlHeight = true;
                root.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

                nameText = MakeCardText(root.transform, b.BuildingName, 18, nameColor, font);
                var lvlText = MakeCardText(root.transform,
                    $"<color=#{ColorUtility.ToHtmlStringRGB(levelColor)}>lv {b.TotalLevel}</color>",
                    15, Color.white, font);
                lvlText.supportRichText = true;
                citizenText = MakeCardText(root.transform, "Aucun citoyen", 14, citizenOff, font);

                Refresh();
            }

            public void SetSelected(bool sel) => bg.color = sel ? selectedBg : normalBg;

            public void Refresh()
            {
                if (CitizenManager.Instance == null) return;
                int n = CitizenManager.Instance.GetAssigned(Building.gameObject);
                bool has = n > 0;
                citizenText.text   = has ? $"👤 ×{n}" : "Aucun citoyen";
                citizenText.color  = has ? citizenOn : citizenOff;
            }

            public void Destroy() { if (root) Object.Destroy(root); }

            static Text MakeCardText(Transform parent, string text, int size, Color color, Font font)
            {
                var go = new GameObject("T", typeof(RectTransform));
                go.transform.SetParent(parent, false);
                var t = go.AddComponent<Text>();
                t.font = font;
                t.fontSize = size;
                t.alignment = TextAnchor.UpperLeft;
                t.color = color;
                t.text = text;
                t.horizontalOverflow = HorizontalWrapMode.Wrap;
                t.verticalOverflow   = VerticalWrapMode.Overflow;
                AddLE(go, prefH: size + 4f);
                return t;
            }
        }

        // ── StatRow ──────────────────────────────────────────────────────────
        class StatRow
        {
            readonly UpgradeStat stat;
            readonly System.Func<float> getMultiplier;
            readonly Text valueText;
            readonly Button upgradeBtn;
            readonly Image upgradeBtnBg;
            readonly Color ok, dimmed;
            readonly GameObject root;

            public StatRow(UpgradeStat stat, System.Func<float> getMultiplier, Transform parent, Font font,
                Color rowBg, Color cyan, Color gold, Color pink, Color ok, Color dimmed)
            {
                this.stat          = stat;
                this.getMultiplier = getMultiplier;
                this.ok            = ok;
                this.dimmed        = dimmed;

                root = new GameObject($"Stat_{stat.DisplayName}", typeof(RectTransform), typeof(Image));
                root.transform.SetParent(parent, false);
                root.GetComponent<Image>().color = rowBg;
                AddLE(root, prefH: 38f);

                var hlg = root.AddComponent<HorizontalLayoutGroup>();
                hlg.padding = new RectOffset(12, 8, 4, 4);
                hlg.spacing = 6f;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = true;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;

                MakeT(root.transform, stat.DisplayName, 16, new Color(0.85f, 0.9f, 1f), font, 110f);
                valueText = MakeT(root.transform, "", 14, cyan, font, 220f);
                valueText.supportRichText = true;

                upgradeBtn = MakeButton(root.transform, "▲", 18, ok, 42f, 30f);
                upgradeBtnBg = upgradeBtn.GetComponent<Image>();
                upgradeBtn.onClick.AddListener(() => stat.TryUpgrade());
                AddLE(upgradeBtn.gameObject, prefW: 42f, prefH: 30f);

                stat.LevelChanged += Refresh;
                Refresh();
            }

            public void Refresh()
            {
                float m    = getMultiplier();
                float eff  = stat.Value    * m;
                float nxt  = stat.NextValue * m;
                // Show: effective current → effective next  (base×mult)  $cost
                valueText.text =
                    $"<color=#66FFFF>{stat.FormatValue(eff)}</color>" +
                    $" → <color=#FFB3FF>{stat.FormatValue(nxt)}</color>" +
                    $"  <color=#FFD050>${stat.NextCost}</color>";
                RefreshAffordability();
            }

            public void RefreshAffordability()
            {
                bool canAfford = stat.CanAfford;
                upgradeBtn.interactable = canAfford;
                upgradeBtnBg.color = canAfford ? ok : dimmed;
            }

            public void Destroy()
            {
                stat.LevelChanged -= Refresh;
                if (root) Object.Destroy(root);
            }

            static Text MakeT(Transform parent, string text, int size, Color color, Font font, float prefWidth)
            {
                var go = new GameObject("T", typeof(RectTransform));
                go.transform.SetParent(parent, false);
                var t = go.AddComponent<Text>();
                t.font = font;
                t.fontSize = size;
                t.alignment = TextAnchor.MiddleLeft;
                t.color = color;
                t.text = text;
                t.horizontalOverflow = HorizontalWrapMode.Overflow;
                t.verticalOverflow   = VerticalWrapMode.Overflow;
                t.supportRichText = true;
                AddLE(go, prefW: prefWidth);
                return t;
            }
        }
    }
}
