using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CitadelExpedition.Core;
using CitadelExpedition.Gameplay.Upgrades;

namespace CitadelExpedition.UI
{
    public class UpgradePanel : MonoBehaviour
    {
        static readonly Color BG_PANEL    = new Color(0.04f, 0.06f, 0.13f, 0.95f);
        static readonly Color BG_ENTRY    = new Color(0.07f, 0.10f, 0.20f, 1f);
        static readonly Color BG_ROW      = new Color(0.10f, 0.14f, 0.26f, 1f);
        static readonly Color BG_HEADER   = new Color(0.12f, 0.18f, 0.30f, 1f);
        static readonly Color BG_BTN_OK   = new Color(1f,  0.25f, 0.85f, 1f);
        static readonly Color BG_BTN_NOPE = new Color(0.25f, 0.25f, 0.30f, 1f);
        static readonly Color TEXT_TITLE  = new Color(0.4f, 1f, 1f);
        static readonly Color TEXT_NAME   = new Color(0.9f, 0.92f, 1f);

        Font font;
        RectTransform root;
        RectTransform body;
        Text headerLabel;
        bool panelOpen = true;

        readonly Dictionary<UpgradeableBuilding, BuildingEntry> entries = new();

        public void Build(Transform _unused = null)
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // Self-contained Canvas — no dependency on external parenting
            var canvasGO = new GameObject("UpgradePanel_Canvas",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10; // above HUD_Canvas (default 0)
            var scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var go = new GameObject("Root", typeof(RectTransform));
            go.transform.SetParent(canvasGO.transform, false);
            root = (RectTransform)go.transform;
            root.anchorMin = new Vector2(0f, 1f);
            root.anchorMax = new Vector2(0f, 1f);
            root.pivot     = new Vector2(0f, 1f);
            root.anchoredPosition = new Vector2(40f, -110f);
            root.sizeDelta = new Vector2(440f, 0f);

            AddBackground(go, BG_PANEL);
            AddVerticalLayout(go, padding: 10, spacing: 6);
            AddContentSizeFitter(go);

            BuildHeader(go.transform);

            var bodyGO = new GameObject("Body", typeof(RectTransform));
            bodyGO.transform.SetParent(go.transform, false);
            body = (RectTransform)bodyGO.transform;
            AddVerticalLayout(bodyGO, padding: 0, spacing: 6);
            AddContentSizeFitter(bodyGO);

            Debug.Log($"[UpgradePanel] Built self-contained canvas. Buildings registered: {BuildingRegistry.All.Count}");

            Rebuild();
        }

        void OnEnable()
        {
            BuildingRegistry.Changed += Rebuild;
            GameEvents.CashChanged += OnCash;
        }

        void OnDisable()
        {
            BuildingRegistry.Changed -= Rebuild;
            GameEvents.CashChanged -= OnCash;
        }

        void OnCash(int _)
        {
            foreach (var kv in entries) kv.Value.RefreshAffordability();
        }

        void BuildHeader(Transform parent)
        {
            var btn = MakeButton(parent, out var img, out var label,
                                 height: 44, bgColor: BG_HEADER, font: this.font);
            label.text = "▼  BUILDINGS";
            label.color = TEXT_TITLE;
            label.fontSize = 22;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleLeft;
            var lrt = label.rectTransform;
            lrt.offsetMin = new Vector2(14, 0);
            lrt.offsetMax = new Vector2(-14, 0);
            headerLabel = label;
            btn.onClick.AddListener(TogglePanel);
        }

        void TogglePanel()
        {
            if (body == null) return;
            panelOpen = !panelOpen;
            body.gameObject.SetActive(panelOpen);
            headerLabel.text = (panelOpen ? "▼" : "▶") + "  BUILDINGS";
        }

        void Rebuild()
        {
            if (body == null) return; // not yet built

            foreach (var kv in entries)
                if (kv.Value != null && kv.Value.Root != null) Destroy(kv.Value.Root);
            entries.Clear();

            foreach (var b in BuildingRegistry.All)
            {
                if (b == null) continue;
                var entry = new BuildingEntry(b, body, font);
                entries[b] = entry;
            }
        }

        // ---------- BuildingEntry ----------
        class BuildingEntry
        {
            public GameObject Root;
            readonly UpgradeableBuilding building;
            readonly Text headerText;
            readonly GameObject body;
            readonly List<UpgradeRow> rows = new();
            bool expanded = true;

            public BuildingEntry(UpgradeableBuilding b, Transform parent, Font font)
            {
                this.building = b;

                Root = new GameObject($"Entry_{b.BuildingName}", typeof(RectTransform));
                Root.transform.SetParent(parent, false);
                AddBackground(Root, BG_ENTRY);
                AddVerticalLayout(Root, padding: 0, spacing: 2);
                AddContentSizeFitter(Root);

                var btn = MakeButton(Root.transform, out var _, out var label,
                                     height: 40, bgColor: BG_HEADER, font: font);
                headerText = label;
                label.alignment = TextAnchor.MiddleLeft;
                label.fontSize = 18;
                label.color = TEXT_NAME;
                label.supportRichText = true;
                var lrt = label.rectTransform;
                lrt.offsetMin = new Vector2(12, 0);
                lrt.offsetMax = new Vector2(-12, 0);
                btn.onClick.AddListener(ToggleExpanded);

                body = new GameObject("Stats", typeof(RectTransform));
                body.transform.SetParent(Root.transform, false);
                AddVerticalLayout(body, padding: 6, spacing: 4);
                AddContentSizeFitter(body);

                foreach (var stat in building.Stats)
                {
                    var row = new UpgradeRow(stat, body.transform, font);
                    rows.Add(row);
                    stat.LevelChanged += RefreshHeader;
                    stat.LevelChanged += row.Refresh;
                }

                body.SetActive(expanded);
                RefreshHeader();
            }

            void ToggleExpanded()
            {
                expanded = !expanded;
                body.SetActive(expanded);
                RefreshHeader();
                foreach (var r in rows) r.Refresh();
            }

            public void RefreshHeader()
            {
                string arrow = expanded ? "▼" : "▶";
                headerText.text = $"{arrow}  {building.BuildingName}        <color=#FFCB4D>lv {building.TotalLevel}</color>";
            }

            public void RefreshAffordability()
            {
                foreach (var r in rows) r.RefreshAffordability();
            }
        }

        // ---------- UpgradeRow ----------
        class UpgradeRow
        {
            readonly UpgradeStat stat;
            readonly Text valueText;
            readonly Text costText;
            readonly Button button;
            readonly Image buttonBg;

            public UpgradeRow(UpgradeStat stat, Transform parent, Font font)
            {
                this.stat = stat;

                var row = new GameObject($"Row_{stat.DisplayName}", typeof(RectTransform));
                row.transform.SetParent(parent, false);
                AddBackground(row, BG_ROW);
                var h = row.AddComponent<HorizontalLayoutGroup>();
                h.padding = new RectOffset(10, 6, 6, 6);
                h.spacing = 8;
                h.childAlignment = TextAnchor.MiddleLeft;
                h.childForceExpandWidth = false;
                h.childForceExpandHeight = false;
                h.childControlWidth = true;
                h.childControlHeight = true;
                var le = row.AddComponent<LayoutElement>();
                le.minHeight = 36;
                le.preferredHeight = 36;

                MakeText(row.transform, $"{stat.DisplayName}", 16, TEXT_NAME, TextAnchor.MiddleLeft, font, prefWidth: 110);
                valueText = MakeText(row.transform, "", 16, new Color(0.4f, 1f, 1f), TextAnchor.MiddleLeft, font, prefWidth: 150);
                costText  = MakeText(row.transform, "", 16, new Color(1f, 0.7f, 0.2f), TextAnchor.MiddleRight, font, prefWidth: 70);

                button = MakeButton(row.transform, out buttonBg, out var bLabel, height: 30, bgColor: BG_BTN_OK, font: font);
                bLabel.text = "▲";
                bLabel.fontSize = 18;
                bLabel.fontStyle = FontStyle.Bold;
                bLabel.color = Color.white;
                var bLE = button.gameObject.AddComponent<LayoutElement>();
                bLE.preferredWidth = 50;
                bLE.preferredHeight = 30;
                button.onClick.AddListener(() => stat.TryUpgrade());

                Refresh();
            }

            public void Refresh()
            {
                valueText.supportRichText = true;
                string cur = stat.FormatValue(stat.Value);
                string nxt = stat.FormatValue(stat.NextValue);
                valueText.text = $"<color=#66FFFF>{cur}</color> → <color=#FFB3FF>{nxt}</color>";
                costText.text = $"${stat.NextCost}";
                RefreshAffordability();
            }

            public void RefreshAffordability()
            {
                bool ok = stat.CanAfford;
                button.interactable = ok;
                buttonBg.color = ok ? BG_BTN_OK : BG_BTN_NOPE;
            }
        }

        // ---------- UI helpers ----------
        static Image AddBackground(GameObject go, Color color)
        {
            var img = go.GetComponent<Image>() ?? go.AddComponent<Image>();
            img.color = color;
            return img;
        }

        static VerticalLayoutGroup AddVerticalLayout(GameObject go, int padding, int spacing)
        {
            var v = go.GetComponent<VerticalLayoutGroup>() ?? go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(padding, padding, padding, padding);
            v.spacing = spacing;
            v.childAlignment = TextAnchor.UpperLeft;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.childControlWidth = true;
            v.childControlHeight = true;
            return v;
        }

        static ContentSizeFitter AddContentSizeFitter(GameObject go)
        {
            var f = go.GetComponent<ContentSizeFitter>() ?? go.AddComponent<ContentSizeFitter>();
            f.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return f;
        }

        static Button MakeButton(Transform parent, out Image bgImage, out Text label, float height, Color bgColor, Font font)
        {
            var go = new GameObject("Button", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            bgImage = go.AddComponent<Image>();
            bgImage.color = bgColor;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = bgImage;

            var labelGO = new GameObject("Label", typeof(RectTransform));
            labelGO.transform.SetParent(go.transform, false);
            var lrt = (RectTransform)labelGO.transform;
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            label = labelGO.AddComponent<Text>();
            label.font = font;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.fontSize = 16;

            var le = go.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;
            return btn;
        }

        static Text MakeText(Transform parent, string text, int size, Color color, TextAnchor align, Font font,
                             float prefWidth = -1f)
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
            if (prefWidth > 0)
            {
                var le = go.AddComponent<LayoutElement>();
                le.preferredWidth = prefWidth;
                le.flexibleWidth = 0;
            }
            return t;
        }
    }
}
