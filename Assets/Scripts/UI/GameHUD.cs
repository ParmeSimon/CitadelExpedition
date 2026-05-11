using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using CitadelExpedition.Core;

namespace CitadelExpedition.UI
{
    public class GameHUD : MonoBehaviour
    {
        Text hpText;
        Text cashText;
        Text debrisText;
        Text roundText;
        Text countdownText;
        Text gameOverText;
        Text waveBannerText;
        GameObject returnToHubButton;
        Coroutine bannerFadeRoutine;

        // dev toolbar
        readonly float[] speeds = { 1f, 2f, 3f, 5f };
        int speedIndex = 0;
        Text speedLabel;

        public Transform CanvasRoot { get; private set; }

        public void Build()
        {
            var canvasGO = new GameObject("HUD_Canvas");
            canvasGO.transform.SetParent(transform, false);
            CanvasRoot = canvasGO.transform;
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGO.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
            canvasGO.AddComponent<GraphicRaycaster>();

            hpText       = CreateText(canvasGO.transform, "HP",       new Vector2(0.5f, 1f), new Vector2(0, -40),  TextAnchor.UpperCenter,  32, new Color(0.4f, 1f, 1f));
            cashText     = CreateText(canvasGO.transform, "Cash",     new Vector2(0f, 1f),   new Vector2(40, -40), TextAnchor.UpperLeft,    28, new Color(1f, 0.7f, 0.2f));
            debrisText   = CreateText(canvasGO.transform, "Debris",   new Vector2(0f, 1f),   new Vector2(40, -78), TextAnchor.UpperLeft,    22, new Color(0.6f, 0.8f, 1f));
            roundText    = CreateText(canvasGO.transform, "Round",    new Vector2(1f, 1f),   new Vector2(-40, -40), TextAnchor.UpperRight,  28, new Color(1f, 0.3f, 0.8f));
            countdownText = CreateText(canvasGO.transform, "Countdown", new Vector2(1f, 1f), new Vector2(-40, -78), TextAnchor.UpperRight,  20, new Color(0.6f, 0.7f, 0.85f));
            countdownText.text = "";
            waveBannerText = CreateText(canvasGO.transform, "WaveBanner", new Vector2(0.5f, 0.65f), Vector2.zero,  TextAnchor.MiddleCenter, 64, new Color(0.4f, 1f, 1f));
            waveBannerText.fontStyle = FontStyle.Bold;
            waveBannerText.text = "";
            gameOverText = CreateText(canvasGO.transform, "GameOver", new Vector2(0.5f, 0.5f), Vector2.zero,       TextAnchor.MiddleCenter, 80, new Color(1f, 0.2f, 0.4f));
            gameOverText.text = "";
            debrisText.text = "";

            returnToHubButton = CreateReturnToHubButton(canvasGO.transform);
            returnToHubButton.SetActive(false);

            CreateDevToolbar(canvasGO.transform);
        }

        Text CreateText(Transform parent, string name, Vector2 anchor, Vector2 offset, TextAnchor align, int size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = offset;
            rt.sizeDelta = new Vector2(900, 120);
            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = size;
            t.alignment = align;
            t.color = color;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.text = name;
            return t;
        }

        void OnEnable()
        {
            GameEvents.CashChanged += OnCash;
            GameEvents.DebrisChanged += OnDebris;
            GameEvents.CityHPChanged += OnHP;
            GameEvents.RoundChanged += OnRound;
            GameEvents.GameOver += OnGameOver;
            GameEvents.WaveMessage += OnWaveMessage;
            GameEvents.WaveCountdown += OnCountdown;
        }

        void OnDisable()
        {
            GameEvents.CashChanged -= OnCash;
            GameEvents.DebrisChanged -= OnDebris;
            GameEvents.CityHPChanged -= OnHP;
            GameEvents.RoundChanged -= OnRound;
            GameEvents.GameOver -= OnGameOver;
            GameEvents.WaveMessage -= OnWaveMessage;
            GameEvents.WaveCountdown -= OnCountdown;
        }

        void OnCash(int cash) { if (cashText) cashText.text = $"$ {cash}"; }
        void OnDebris(int d) { if (debrisText) debrisText.text = d > 0 ? $"◆ {d} debris" : ""; }
        void OnHP(int hp, int max) { if (hpText) hpText.text = $"CITY  {hp} / {max}"; }
        void OnRound(int round) { if (roundText) roundText.text = $"ROUND  {round}"; }
        void OnGameOver()
        {
            Time.timeScale = 1f;
            speedIndex = 0;
            if (speedLabel) speedLabel.text = "⏩ ×1";
            if (gameOverText) gameOverText.text = "GAME OVER";
            if (returnToHubButton) returnToHubButton.SetActive(true);
        }

        GameObject CreateReturnToHubButton(Transform parent)
        {
            var go = new GameObject("ReturnToHubButton", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot     = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, -140f);
            rt.sizeDelta = new Vector2(460f, 110f);

            var img = go.GetComponent<Image>();
            img.color = new Color(1f, 0.25f, 0.85f);
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => UnityEngine.SceneManagement.SceneManager.LoadScene("Hub"));

            var labelGO = new GameObject("Label", typeof(RectTransform));
            labelGO.transform.SetParent(go.transform, false);
            var lrt = (RectTransform)labelGO.transform;
            lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;
            var t = labelGO.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = 38;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.fontStyle = FontStyle.Bold;
            t.text = "RETOUR AU HUB";
            return go;
        }
        void OnCountdown(int s) { if (countdownText) countdownText.text = s > 0 ? $"next in {s}s" : ""; }

        void CreateDevToolbar(Transform parent)
        {
            // Speed button — top right, below round/countdown
            var speedGO = MakeDevButton(parent, "⏩ ×1", new Color(0.15f, 0.35f, 0.6f),
                anchorX: 1f, anchorY: 1f, x: -20f, y: -116f, w: 110f, h: 34f);
            speedLabel = speedGO.GetComponentInChildren<Text>();
            speedGO.GetComponent<Button>().onClick.AddListener(() =>
            {
                speedIndex = (speedIndex + 1) % speeds.Length;
                Time.timeScale = speeds[speedIndex];
                speedLabel.text = $"⏩ x{speeds[speedIndex]:G}";
            });

            // Quit button — just below speed button
            var quitGO = MakeDevButton(parent, "✕ Quitter", new Color(0.5f, 0.12f, 0.12f),
                anchorX: 1f, anchorY: 1f, x: -20f, y: -158f, w: 110f, h: 34f);
            quitGO.GetComponent<Button>().onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                UnityEngine.SceneManagement.SceneManager.LoadScene("Hub");
            });
        }

        // Crée un bouton avec position absolue dans le canvas (ancre coin + offset)
        static GameObject MakeDevButton(Transform parent, string label, Color bg,
            float anchorX, float anchorY, float x, float y, float w, float h)
        {
            var go = new GameObject("DevBtn_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(anchorX, anchorY);
            rt.anchorMax = new Vector2(anchorX, anchorY);
            rt.pivot     = new Vector2(anchorX, anchorY);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);

            var img = go.GetComponent<Image>();
            img.color = bg;
            go.GetComponent<Button>().targetGraphic = img;

            var lGO = new GameObject("L", typeof(RectTransform));
            lGO.transform.SetParent(go.transform, false);
            var lRt = (RectTransform)lGO.transform;
            lRt.anchorMin = Vector2.zero; lRt.anchorMax = Vector2.one;
            lRt.offsetMin = Vector2.zero; lRt.offsetMax = Vector2.zero;
            var t = lGO.AddComponent<Text>();
            t.font      = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize  = 16;
            t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleCenter;
            t.color     = Color.white;
            t.text      = label;
            return go;
        }

        void OnWaveMessage(string msg, float duration)
        {
            if (waveBannerText == null) return;
            if (bannerFadeRoutine != null) StopCoroutine(bannerFadeRoutine);
            bannerFadeRoutine = StartCoroutine(ShowBanner(msg, duration));
        }

        IEnumerator ShowBanner(string msg, float duration)
        {
            waveBannerText.text = msg;
            var c = waveBannerText.color; c.a = 1f; waveBannerText.color = c;

            float hold = Mathf.Max(0.05f, duration * 0.65f);
            yield return new WaitForSeconds(hold);

            float fade = Mathf.Max(0.05f, duration - hold);
            float t = 0f;
            while (t < fade)
            {
                t += Time.deltaTime;
                c.a = 1f - (t / fade);
                waveBannerText.color = c;
                yield return null;
            }
            waveBannerText.text = "";
            c.a = 1f;
            waveBannerText.color = c;
        }
    }
}
