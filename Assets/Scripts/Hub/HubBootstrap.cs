using System;
using UnityEngine;
using UnityEngine.UI;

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
            var panel = MakePanel(parent, "Accueil");

            var v = panel.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(60, 60, 80, 80);
            v.spacing = 50;
            v.childAlignment = TextAnchor.UpperCenter;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.childControlWidth = true;
            v.childControlHeight = true;

            var debrisLabel = MakeText(panel.transform, "◆ 0 DÉBRIS", 56, CYAN, TextAnchor.MiddleCenter, FontStyle.Bold);
            SetPreferredHeight(debrisLabel.gameObject, 120);

            var bestLabel = MakeText(panel.transform, "Meilleur round : —", 32, TEXT_DIM, TextAnchor.MiddleCenter, FontStyle.Normal);
            SetPreferredHeight(bestLabel.gameObject, 70);

            // Spacer
            var spacer = new GameObject("Spacer", typeof(RectTransform));
            spacer.transform.SetParent(panel.transform, false);
            SetPreferredHeight(spacer, 80);

            // PLAY button
            var playBtn = MakeBigButton(panel.transform, "▶  JOUER", PINK,
                () => UnityEngine.SceneManagement.SceneManager.LoadScene("Game"));
            SetPreferredHeight(playBtn.gameObject, 200);

            var hint = MakeText(panel.transform, "Lance une nouvelle expédition", 26, TEXT_DIM, TextAnchor.MiddleCenter, FontStyle.Italic);
            SetPreferredHeight(hint.gameObject, 50);

            return panel;
        }

        GameObject BuildVillePanel(Transform parent)
        {
            var panel = MakePanel(parent, "Ville");

            var v = panel.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(40, 40, 50, 50);
            v.spacing = 24;
            v.childAlignment = TextAnchor.UpperLeft;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.childControlWidth = true;
            v.childControlHeight = true;

            var header = MakeText(panel.transform, "BÂTIMENTS DÉBLOQUÉS", 36, TEXT_TITLE, TextAnchor.MiddleLeft, FontStyle.Bold);
            SetPreferredHeight(header.gameObject, 80);

            MakeVilleEntry(panel.transform, "Centre-Ville", "Cœur de la cité — augmente les HP de départ", "lv 1");
            MakeVilleEntry(panel.transform, "Mirador",      "Tourelle de défense — dégâts auto sur les ennemis", "lv 1");

            var spacer = new GameObject("Spacer", typeof(RectTransform));
            spacer.transform.SetParent(panel.transform, false);
            SetPreferredHeight(spacer, 30);

            var headerLocked = MakeText(panel.transform, "À DÉBLOQUER", 30, TEXT_DIM, TextAnchor.MiddleLeft, FontStyle.Bold);
            SetPreferredHeight(headerLocked.gameObject, 60);

            MakeVilleEntry(panel.transform, "▢  Usine",   "Produit du cash passivement",            "5 ◆");
            MakeVilleEntry(panel.transform, "▢  Mur",     "Ralentit les ennemis",                   "8 ◆");
            MakeVilleEntry(panel.transform, "▢  Cantine", "Augmente la limite de citoyens",         "12 ◆");

            return panel;
        }

        void MakeVilleEntry(Transform parent, string name, string desc, string right)
        {
            var go = new GameObject($"Entry_{name}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = BG_PANEL;
            SetPreferredHeight(go, 140);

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

            var rightText = MakeText(go.transform, right, 30, GOLD, TextAnchor.MiddleRight, FontStyle.Bold);
            var rle = rightText.gameObject.AddComponent<LayoutElement>();
            rle.preferredWidth = 160;
        }

        GameObject BuildMagasinPanel(Transform parent)
        {
            var panel = MakePanel(parent, "Magasin");

            var v = panel.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(40, 40, 50, 50);
            v.spacing = 22;
            v.childAlignment = TextAnchor.UpperLeft;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.childControlWidth = true;
            v.childControlHeight = true;

            var header = MakeText(panel.transform, "PIERRES RARES", 36, TEXT_TITLE, TextAnchor.MiddleLeft, FontStyle.Bold);
            SetPreferredHeight(header.gameObject, 80);

            MakeShopItem(panel.transform, "◇  Cristal Mineur",  "+10% dégâts permanents",  "0.99 €");
            MakeShopItem(panel.transform, "◆  Cristal Majeur",  "+25% dégâts permanents",  "2.99 €");
            MakeShopItem(panel.transform, "✦  Cristal Légendaire", "Débloque tous les bâtiments", "4.99 €");

            var spacer = new GameObject("Spacer", typeof(RectTransform));
            spacer.transform.SetParent(panel.transform, false);
            SetPreferredHeight(spacer, 30);

            var watchAd = MakeBigButton(panel.transform, "📺  Regarder une pub : +1 ◇", new Color(0.3f, 0.7f, 1f),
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
        GameObject MakePanel(Transform parent, string name)
        {
            var go = new GameObject($"Panel_{name}", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return go;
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
