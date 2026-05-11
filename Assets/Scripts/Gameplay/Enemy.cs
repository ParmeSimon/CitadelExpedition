using System.Collections.Generic;
using UnityEngine;

namespace CitadelExpedition.Gameplay
{
    public class Enemy : MonoBehaviour
    {
        public static readonly List<Enemy> All = new();

        [SerializeField] private float moveSpeed = 1.5f;
        [SerializeField] private int maxHP = 10;
        [SerializeField] private int damageToCity = 5;
        [SerializeField] private int cashReward = 3;
        [SerializeField] private int debrisReward = 0;
        [SerializeField] private float cityReachRadius = 1.2f;

        Vector3 baseScale;
        Renderer rend;

        public int CurrentHP { get; private set; }

        void Awake()
        {
            CurrentHP = maxHP;
            baseScale = transform.localScale;
            rend = GetComponent<Renderer>();
        }

        public void Configure(EnemyType type, int baseHP, float baseSpeed, int baseDamage, int baseReward)
        {
            maxHP        = Mathf.Max(1, Mathf.RoundToInt(baseHP * type.HPMultiplier));
            moveSpeed    = baseSpeed * type.SpeedMultiplier;
            damageToCity = Mathf.Max(1, Mathf.RoundToInt(baseDamage * type.DamageMultiplier));
            cashReward   = Mathf.Max(1, Mathf.RoundToInt(baseReward * type.RewardMultiplier));
            debrisReward = type.DebrisDrop;
            CurrentHP    = maxHP;

            if (baseScale == Vector3.zero) baseScale = transform.localScale;
            transform.localScale = baseScale * type.Scale;

            if (rend == null) rend = GetComponent<Renderer>();
            if (rend != null)
            {
                var shader = rend.sharedMaterial != null ? rend.sharedMaterial.shader : Shader.Find("Universal Render Pipeline/Lit");
                var mat = new Material(shader);
                if (mat.HasProperty("_BaseColor"))     mat.SetColor("_BaseColor", type.Color);
                if (mat.HasProperty("_Color"))         mat.SetColor("_Color", type.Color);
                mat.EnableKeyword("_EMISSION");
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", type.Color * 1.6f);
                rend.sharedMaterial = mat;
            }
        }

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        void Update()
        {
            Vector3 toCenter = Vector3.zero - transform.position;
            toCenter.y = 0f;
            float dist = toCenter.magnitude;
            if (dist <= cityReachRadius)
            {
                if (CenterCity.Instance != null)
                    CenterCity.Instance.TakeDamage(damageToCity);
                Destroy(gameObject);
                return;
            }
            transform.position += toCenter.normalized * moveSpeed * Time.deltaTime;
        }

        public void TakeDamage(int amount)
        {
            if (CurrentHP <= 0) return;
            CurrentHP -= amount;
            UI.DamageNumber.Spawn(transform.position, amount);
            if (CurrentHP <= 0)
            {
                if (Core.GameManager.Instance != null)
                {
                    Core.GameManager.Instance.AddCash(cashReward);
                    if (debrisReward > 0)
                        Core.GameManager.Instance.AddDebris(debrisReward);
                }
                Core.GameEvents.RaiseEnemyKilled();
                Destroy(gameObject);
            }
        }
    }
}
