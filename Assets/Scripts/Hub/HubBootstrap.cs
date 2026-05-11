using System;
using UnityEngine;
using UnityEngine.UI;
using CitadelExpedition.Core;

namespace CitadelExpedition.Hub
{
    /// Drop on an empty GameObject in a fresh scene. Builds a portrait mobile hub
    /// with 3 tabs (Accueil / Ville / Magasin). No gameplay launch yet — pure shell.
    [DefaultExecutionOrder(-1000)]
    public class HubBootstrap : MonoBehaviour
    {
        static readonly Color BG          = new Color(0.02f, 0.03f, 0.08f);
        static readonly Color BG_PANEL    = new Color(0.05f, 0.08f, 0.16f);
        static readonly Color BG_TABBAR   = new Color(0.04f, 0.06f, 0.12f);
        static readonly Color BG_TAB_OFF  = new Color(0.08f, 0.11f, 0.20f);
        static readonly Color BG_TAB_ON   = new Color(0.18f, 0.10f, 0.30f);
        static readonly Color TEXT_TITLE  = new Color(0.4f, 1f, 1f);
        static readonly Color TEXT_NAME   = new Color(0.9f, 0.92f, 1f);
        static readonly Color TEXT_DIM    = new Color(0.5f, 0.58f, 0.7f);
        static readonly Color TEXT_TAB_ON = new Color(1f, 0.6f, 1f);
        static readonly Color TEXT_TAB_OFF= new Color(0.55f, 0.62f, 0.78f);
        static readonly Color PINK        = new Color(1f, 0.25f, 0.85f);
        static readonly Color GOLD        = new Color(1f, 0.7f, 0.2f);
        static readonly Color CYAN        = new Color(0.4f, 1f, 1f);

        enum Tab { Accueil, Ville, Magasin }

        Font font;
        Text titleText;
        GameObject accueilPanel;
        GameObject villePanel;
        GameObject magasinPanel;
        Button[] tabButtons;
        Tab currentTab = Tab.Accueil;

        void Awake()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            BuildEventSystem();
            var canvasRoot = BuildCanvas();
            BuildBackground(canvasRoot);
            var topBar      = BuildTopBar(canvasRoot);
            var contentArea = BuildContentArea(canvasRoot);
            BuildTabBar(canvasRoot);

            accueilPanel = BuildAccueilPanel(contentArea);
            villePanel   = BuildVillePanel(contentArea);
            magasinPanel = BuildMagasinPanel(contentArea);

            SwitchTab(Tab.Accueil);
        }

        // ---------- Infrastructure ----------
        void BuildEventSystem()
        {
            if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<UnityEngine.EventSystems.EventSystem>();
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        Transform BuildCanvas()
        {
            var go = new GameObject("HubCanvas",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920); // portrait mobile
            scaler.matchWidthOrHeight = 0.5f;
            return go.transform;
        }

        void BuildBackground(Transform parent)
        {
            var go = new GameObject("Background", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = BG;
        }

        Transform BuildTopBar(Transform parent)
        {
            var go = new GameObject("TopBar", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0, 180);
            go.GetComponent<Image>().color = BG_PANEL;

            titleText = MakeText(go.transform, "ACCUEIL", 64, TEXT_TITLE, TextAnchor.MiddleCenter, FontStyle.Bold);
            var trt = titleText.rectTransform;
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(20, 0); trt.offsetMax = new Vector2(-20, 0);
            return go.transform;
        }

        Transform BuildContentArea(Transform parent)
        {
            var go = new GameObject("ContentArea", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(0, 240); // above tab bar
            rt.offsetMax = new Vector2(0, -180); // below top bar
            return go.transform;
        }

        void BuildTabBar(Transform parent)
        {
            var bar = new GameObject("TabBar", typeof(RectTransform), typeof(Image));
            bar.transform.SetParent(parent, false);
            var rt = (RectTransform)bar.transform;
            rt.anchorMin = new Vector2(0, 0); rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0, 220);
            bar.GetComponent<Image>().color = BG_TABBAR;

            var h = bar.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(0, 0, 0, 0);
            h.spacing = 2;
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = true;
            h.childControlWidth = true;
            h.childControlHeight = true;

            tabButtons = new Button[3];
            tabButtons[0] = MakeTabButton(bar.transform, "ACCUEIL", "◆",   () => SwitchTab(Tab.Accueil));
            tabButtons[1] = MakeTabButton(bar.transform, "VILLE",   "▦",   () => SwitchTab(Tab.Ville));
            tabButtons[2] = MakeTabButton(bar.transform, "MAGASIN", "◈",   () => SwitchTab(Tab.Magasin));
        }

        Button MakeTabButton(Transform parent, string label, string icon, Action onClick)
        {
            var go = new GameObject($"Tab_{label}", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = BG_TAB_OFF;
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick());

            var v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(0, 0, 20, 16);
            v.spacing = 4;
            v.childAlignment = TextAnchor.MiddleCenter;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.childControlWidth = true;
            v.childControlHeight = true;

            MakeText(go.transform, icon,  64, TEXT_TAB_OFF, TextAnchor.MiddleCenter, FontStyle.Bold);
            MakeText(go.transform, label, 26, TEXT_TAB_OFF, TextAnchor.MiddleCenter, FontStyle.Bold);

            return btn;
        }

        void SwitchTab(Tab t)
        {
            currentTab = t;
            accueilPanel.SetActive(t == Tab.Accueil);
            villePanel  .SetActive(t == Tab.Ville);
            magasinPanel.SetActive(t == Tab.Magasin);

            titleText.text = t == Tab.Accueil ? "ACCUEIL" : t == Tab.Ville ? "VILLE" : "MAGASIN";

            for (int i = 0; i < tabButtons.Length; i++)
            {
                bool on = (int)t == i;
                var img = tabButtons[i].GetComponent<Image>();
                img.color = on ? BG_TAB_ON : BG_TAB_OFF;
                var texts = tabButtons[i].GetComponentsInChildren<Text>();
                foreach (var tx in texts) tx.color = on ? TEXT_TAB_ON : TEXT_TAB_OFF;
            }
        }

        // ---------- Panels ----------
        GameObject BuildAccueilPanel(Transform parent)
        {
            var (panel, content) = MakeScrollablePanel(parent, "Accueil",
                padding: new RectOffset(60, 60, 80, 80), spacing: 50, align: TextAnchor.UpperCenter);

            int savedDebris = SaveData.TotalDebris;
            int bestRound   = SaveData.BestRound;

            var debrisLabel = MakeText(content.transform,
                $"◆ {savedDebris} DÉBRIS", 56, CYAN, TextAnchor.MiddleCenter, FontStyle.Bold);
            SetPreferredHeight(debrisLabel.gameObject, 120);

            string bestStr = bestRound > 0 ? $"Meilleur round : {bestRound}" : "Meilleur round : —";
            var bestLabel = MakeText(content.transform, bestStr, 32, TEXT_DIM, TextAnchor.MiddleCenter, FontStyle.Normal);
            SetPreferredHeight(bestLabel.gameObject, 70);

            var spacer = new GameObject("Spacer", typeof(RectTransform));
            spacer.transform.SetParent(content.transform, false);
            SetPreferredHeight(spacer, 80);

            var playBtn = MakeBigButton(content.transform, "▶  JOUER", PINK,
                () => UnityEngine.SceneManagement.SceneManager.LoadScene("Game"));
            SetPreferredHeight(playBtn.gameObject, 200);

            var hint = MakeText(content.transform, "Lance une nouvelle expédition", 26, TEXT_DIM, TextAnchor.MiddleCenter, FontStyle.Italic);
            SetPreferredHeight(hint.gameObject, 50);

            return panel;
        }

        // Kept for reference — building unlock list stays in Ville panel header
        static readonly (string name, string desc, string level)[] UnlockedBuildings =
        {
            ("Centre-Ville", "Cœur de la cité — augmente les HP de départ", "lv 1"),
            ("Mirador",      "Tourelle de défense — dégâts auto sur les ennemis", "lv 1"),
        };

        static readonly (string name, string desc, string cost)[] LockedBuildings =
        {
            ("▢  Usine",   "Produit du cash passivement",    "5 ◆"),
            ("▢  Mur",     "Ralentit les ennemis",           "8 ◆"),
            ("▢  Cantine", "Augmente la limite de citoyens", "12 ◆"),
        };

        // Per-upgrade UI refs for live refresh after purchase
        Text   villeDebrisLabel;
        Text[] upgradeLevel   = new Text[6];
        Text[] upgradeCost    = new Text[6];
        Button[] upgradeBtns  = new Button[6];

        GameObject BuildVillePanel(Transform parent)
        {
            var (panel, content) = MakeScrollablePanel(parent, "Ville",
                padding: new RectOffset(40, 40, 50, 50), spacing: 24, align: TextAnchor.UpperLeft);

            // --- Debris disponibles ---
            villeDebrisLabel = MakeText(content.transform,
                $"◆ {SaveData.TotalDebris} débris disponibles", 30, CYAN, TextAnchor.MiddleCenter, FontStyle.Bold);
            SetPreferredHeight(villeDebrisLabel.gameObject, 60);

            // --- Améliorations permanentes ---
            var h1 = MakeText(content.transform, "AMÉLIORATIONS PERMANENTES", 34, TEXT_TITLE, TextAnchor.MiddleLeft, FontStyle.Bold);
            SetPreferredHeight(h1.gameObject, 70);

            for (int i = 0; i < MetaUpgrades.All.Length; i++)
                MakeUpgradeEntry(content.transform, MetaUpgrades.All[i], i);

            // --- Bâtiments ---
            var sp1 = new GameObject("Spacer", typeof(RectTransform));
            sp1.transform.SetParent(content.transform, false);
            SetPreferredHeight(sp1, 20);

            var h2 = MakeText(content.transform, "BÂTIMENTS DÉBLOQUÉS", 34, TEXT_TITLE, TextAnchor.MiddleLeft, FontStyle.Bold);
            SetPreferredHeight(h2.gameObject, 70);

            foreach (var b in UnlockedBuildings)
                MakeVilleEntry(content.transform, b.name, b.desc, b.level, GOLD);

            var sp2 = new GameObject("Spacer2", typeof(RectTransform));
            sp2.transform.SetParent(content.transform, false);
            SetPreferredHeight(sp2, 16);

            var h3 = MakeText(content.transform, "À DÉBLOQUER", 28, TEXT_DIM, TextAnchor.MiddleLeft, FontStyle.Bold);
            SetPreferredHeight(h3.gameObject, 56);

            foreach (var b in LockedBuildings)
                MakeVilleEntry(content.transform, b.name, b.desc, b.cost, new Color(0.7f, 0.5f, 0.2f));

            return panel;
        }

        void MakeUpgradeEntry(Transform parent, MetaUpgradeDef def, int index)
        {
            var go = new GameObject($"Upgrade_{def.Id}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = BG_PANEL;
            SetPreferredHeight(go, 150);

            var h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(24, 20, 12, 12);
            h.spacing = 12;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = true;
            h.childControlWidth = true;
            h.childControlHeight = true;

            // Left column: name + description
            var col = new GameObject("Col", typeof(RectTransform));
            col.transform.SetParent(go.transform, false);
            var cv = col.AddComponent<VerticalLayoutGroup>();
            cv.spacing = 2; cv.childAlignment = TextAnchor.MiddleLeft;
            cv.childForceExpandWidth = true; cv.childForceExpandHeight = false;
            cv.childControlWidth = true;    cv.childControlHeight = true;
            col.AddComponent<LayoutElement>().flexibleWidth = 1;

            var nameText = MakeText(col.transform, def.Name, 30, TEXT_NAME, TextAnchor.MiddleLeft, FontStyle.Bold);
            SetPreferredHeight(nameText.gameObject, 40);
            var descText = MakeText(col.transform, def.Description, 20, TEXT_DIM, TextAnchor.MiddleLeft, FontStyle.Normal);
            SetPreferredHeight(descText.gameObject, 30);

            // Level badge
            int level = MetaProgression.GetLevel(def.Id);
            var lvText = MakeText(go.transform, LevelLabel(def, level), 24, GOLD, TextAnchor.MiddleCenter, FontStyle.Bold);
            lvText.gameObject.AddComponent<LayoutElement>().preferredWidth = 110;
            upgradeLevel[index] = lvText;

            // Buy button
            bool maxed = MetaProgression.IsMaxed(def.Id);
            int  cost  = MetaProgression.NextCost(def.Id);
            bool canAfford = !maxed && SaveData.TotalDebris >= cost;

            var btnGO = new GameObject("BuyBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGO.transform.SetParent(go.transform, false);
            var btnImg = btnGO.GetComponent<Image>();
            btnImg.color = maxed ? new Color(0.2f, 0.2f, 0.2f) : canAfford ? PINK : new Color(0.4f, 0.2f, 0.2f);
            var btn = btnGO.GetComponent<Button>();
            btn.targetGraphic = btnImg;
            btn.interactable = !maxed;

            var btnLE = btnGO.AddComponent<LayoutElement>();
            btnLE.preferredWidth = 180;

            var costLbl = MakeText(btnGO.transform, CostLabel(def, level), 22, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            var clrt = costLbl.rectTransform;
            clrt.anchorMin = Vector2.zero; clrt.anchorMax = Vector2.one;
            clrt.offsetMin = Vector2.zero; clrt.offsetMax = Vector2.zero;
            upgradeCost[index] = costLbl;
            upgradeBtns[index] = btn;

            int captured = index;
            btn.onClick.AddListener(() => OnBuyUpgrade(def.Id, captured));
        }

        void OnBuyUpgrade(MetaUpgradeId id, int index)
        {
            if (!MetaProgression.TryBuy(id)) return;

            // Refresh this entry
            var def   = MetaProgression.GetDef(id);
            int level = MetaProgression.GetLevel(id);
            bool maxed = MetaProgression.IsMaxed(id);
            int  cost  = MetaProgression.NextCost(id);
            bool canAfford = !maxed && SaveData.TotalDebris >= cost;

            upgradeLevel[index].text = LevelLabel(def, level);
            upgradeCost[index].text  = CostLabel(def, level);

            var btnImg = upgradeBtns[index].GetComponent<Image>();
            btnImg.color = maxed ? new Color(0.2f, 0.2f, 0.2f) : canAfford ? PINK : new Color(0.4f, 0.2f, 0.2f);
            upgradeBtns[index].interactable = !maxed;

            // Refresh all button affordability (debris changed)
            RefreshUpgradeAffordability();

            // Refresh debris counter
            if (villeDebrisLabel)
                villeDebrisLabel.text = $"◆ {SaveData.TotalDebris} débris disponibles";
        }

        void RefreshUpgradeAffordability()
        {
            int debris = SaveData.TotalDebris;
            for (int i = 0; i < MetaUpgrades.All.Length; i++)
            {
                var def = MetaUpgrades.All[i];
                bool maxed = MetaProgression.IsMaxed(def.Id);
                int  cost  = MetaProgression.NextCost(def.Id);
                bool canAfford = !maxed && debris >= cost;
                var btnImg = upgradeBtns[i].GetComponent<Image>();
                btnImg.color = maxed ? new Color(0.2f, 0.2f, 0.2f) : canAfford ? PINK : new Color(0.4f, 0.2f, 0.2f);
            }
        }

        static string LevelLabel(MetaUpgradeDef def, int level)
            => level >= def.MaxLevel ? "MAX" : $"lv {level}";

        static string CostLabel(MetaUpgradeDef def, int level)
            => level >= def.MaxLevel ? "—" : $"{def.CostForLevel(level)} ◆";

        void MakeVilleEntry(Transform parent, string name, string desc, string right, Color rightColor)
        {
            var go = new GameObject($"Entry_{name}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = BG_PANEL;
            SetPreferredHeight(go, 130);

            var h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(28, 28, 14, 14);
            h.spacing = 16;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = true;
            h.childControlWidth = true;
            h.childControlHeight = true;

            var col = new GameObject("Col", typeof(RectTransform));
            col.transform.SetParent(go.transform, false);
            var cv = col.AddComponent<VerticalLayoutGroup>();
            cv.spacing = 4; cv.childAlignment = TextAnchor.MiddleLeft;
            cv.childForceExpandWidth = true; cv.childForceExpandHeight = false;
            cv.childControlWidth = true;     cv.childControlHeight = true;
            col.AddComponent<LayoutElement>().flexibleWidth = 1;

            var n = MakeText(col.transform, name, 30, TEXT_NAME, TextAnchor.MiddleLeft, FontStyle.Bold);
            SetPreferredHeight(n.gameObject, 42);
            var d = MakeText(col.transform, desc, 20, TEXT_DIM,  TextAnchor.MiddleLeft, FontStyle.Normal);
            SetPreferredHeight(d.gameObject, 32);

            var rightText = MakeText(go.transform, right, 28, rightColor, TextAnchor.MiddleRight, FontStyle.Bold);
            rightText.gameObject.AddComponent<LayoutElement>().preferredWidth = 160;
        }

        GameObject BuildMagasinPanel(Transform parent)
        {
            var (panel, content) = MakeScrollablePanel(parent, "Magasin",
                padding: new RectOffset(40, 40, 50, 50), spacing: 22, align: TextAnchor.UpperLeft);

            var header = MakeText(content.transform, "PIERRES RARES", 36, TEXT_TITLE, TextAnchor.MiddleLeft, FontStyle.Bold);
            SetPreferredHeight(header.gameObject, 80);

            MakeShopItem(content.transform, "◇  Cristal Mineur",  "+10% dégâts permanents",  "0.99 €");
            MakeShopItem(content.transform, "◆  Cristal Majeur",  "+25% dégâts permanents",  "2.99 €");
            MakeShopItem(content.transform, "✦  Cristal Légendaire", "Débloque tous les bâtiments", "4.99 €");

            var spacer = new GameObject("Spacer", typeof(RectTransform));
            spacer.transform.SetParent(content.transform, false);
            SetPreferredHeight(spacer, 30);

            var watchAd = MakeBigButton(content.transform, "📺  Regarder une pub : +1 ◇", new Color(0.3f, 0.7f, 1f),
                () => Debug.Log("[Hub] Ad placeholder"));
            SetPreferredHeight(watchAd.gameObject, 130);

            return panel;
        }

        void MakeShopItem(Transform parent, string name, string desc, string price)
        {
            var go = new GameObject($"Item_{name}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = BG_PANEL;
            SetPreferredHeight(go, 150);

            var h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(28, 28, 14, 14);
            h.spacing = 16;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = true;
            h.childControlWidth = true;
            h.childControlHeight = true;

            var col = new GameObject("Col", typeof(RectTransform));
            col.transform.SetParent(go.transform, false);
            var cv = col.AddComponent<VerticalLayoutGroup>();
            cv.spacing = 4;
            cv.childAlignment = TextAnchor.MiddleLeft;
            cv.childForceExpandWidth = true;
            cv.childForceExpandHeight = false;
            cv.childControlWidth = true;
            cv.childControlHeight = true;
            var cle = col.AddComponent<LayoutElement>();
            cle.flexibleWidth = 1;

            var n = MakeText(col.transform, name, 32, TEXT_NAME, TextAnchor.MiddleLeft, FontStyle.Bold);
            SetPreferredHeight(n.gameObject, 45);
            var d = MakeText(col.transform, desc, 22, TEXT_DIM,  TextAnchor.MiddleLeft, FontStyle.Normal);
            SetPreferredHeight(d.gameObject, 35);

            var priceBtn = MakeBigButton(go.transform, price, PINK, () => Debug.Log($"[Hub] Buy {name}"));
            var ble = priceBtn.gameObject.AddComponent<LayoutElement>();
            ble.preferredWidth = 220;
        }

        // ---------- UI helpers ----------
        (GameObject panel, GameObject content) MakeScrollablePanel(Transform parent, string name,
            RectOffset padding, int spacing, TextAnchor align)
        {
            var panel = new GameObject($"Scroll_{name}",
                typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            panel.transform.SetParent(parent, false);
            var rt = (RectTransform)panel.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

            var bgImg = panel.GetComponent<Image>();
            bgImg.color = new Color(0f, 0f, 0f, 0f); // transparent
            bgImg.raycastTarget = true; // needed for scroll drag to register

            var scroll = panel.GetComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.elasticity = 0.12f;
            scroll.inertia = true;
            scroll.decelerationRate = 0.135f;
            scroll.scrollSensitivity = 30f;

            var viewport = new GameObject("Viewport",
                typeof(RectTransform), typeof(Image), typeof(Mask));
            viewport.transform.SetParent(panel.transform, false);
            var vrt = (RectTransform)viewport.transform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = Vector2.zero; vrt.offsetMax = Vector2.zero;
            viewport.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.004f); // near-transparent, required for Mask
            var mask = viewport.GetComponent<Mask>();
            mask.showMaskGraphic = false;

            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(viewport.transform, false);
            var crt = (RectTransform)content.transform;
            crt.anchorMin = new Vector2(0f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot     = new Vector2(0.5f, 1f);
            crt.anchoredPosition = Vector2.zero;
            crt.sizeDelta = new Vector2(0f, 0f);

            var v = content.AddComponent<VerticalLayoutGroup>();
            v.padding = padding;
            v.spacing = spacing;
            v.childAlignment = align;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.childControlWidth = true;
            v.childControlHeight = true;

            var csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = vrt;
            scroll.content = crt;

            return (panel, content);
        }

        Text MakeText(Transform parent, string text, int size, Color color, TextAnchor align, FontStyle style)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.alignment = align;
            t.fontStyle = style;
            t.color = color;
            t.text = text;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.supportRichText = true;
            return t;
        }

        Button MakeBigButton(Transform parent, string label, Color color, Action onClick)
        {
            var go = new GameObject("BigButton", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = color;
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick());

            var labelGO = new GameObject("Label", typeof(RectTransform));
            labelGO.transform.SetParent(go.transform, false);
            var lrt = (RectTransform)labelGO.transform;
            lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;
            var t = labelGO.AddComponent<Text>();
            t.font = font;
            t.fontSize = 40;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.fontStyle = FontStyle.Bold;
            t.text = label;
            return btn;
        }

        static void SetPreferredHeight(GameObject go, float height)
        {
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;
        }
    }
}
