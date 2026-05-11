using UnityEngine;
using UnityEngine.UI;

namespace CitadelExpedition.UI
{
    public class DamageNumber : MonoBehaviour
    {
        const float Lifetime  = 0.7f;
        const float RiseSpeed = 2.2f;

        Camera cam;
        Text text;
        float age;
        Color baseColor;

        public static void Spawn(Vector3 worldPos, int amount)
        {
            var go = new GameObject("DamageNumber", typeof(RectTransform), typeof(Canvas));
            go.transform.position = worldPos + Vector3.up * 0.8f + new Vector3(Random.Range(-0.2f, 0.2f), 0, Random.Range(-0.2f, 0.2f));
            go.transform.localScale = Vector3.one * 0.02f;

            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 5;

            var textGO = new GameObject("Text", typeof(RectTransform));
            textGO.transform.SetParent(go.transform, false);
            var rt = (RectTransform)textGO.transform;
            rt.sizeDelta = new Vector2(200f, 60f);

            var text = textGO.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = amount.ToString();
            text.fontSize = 36;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(1f, 0.95f, 0.4f);
            text.fontStyle = FontStyle.Bold;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            var dn = go.AddComponent<DamageNumber>();
            dn.text = text;
            dn.baseColor = text.color;
        }

        void Awake()
        {
            cam = Camera.main;
        }

        void Update()
        {
            age += Time.deltaTime;
            transform.position += Vector3.up * RiseSpeed * Time.deltaTime;

            if (cam != null)
                transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position);

            float t = age / Lifetime;
            var c = baseColor;
            c.a = Mathf.Clamp01(1f - t);
            text.color = c;

            if (age >= Lifetime) Destroy(gameObject);
        }
    }
}
