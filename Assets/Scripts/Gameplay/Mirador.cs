using System.Collections.Generic;
using UnityEngine;
using CitadelExpedition.Core;
using CitadelExpedition.Gameplay.Upgrades;

namespace CitadelExpedition.Gameplay
{
    public class Mirador : UpgradeableBuilding, ICitizenBuilding
    {
        public override string BuildingName => "Mirador";

        // --- Upgrade stats ---
        readonly UpgradeStat damageStat = new UpgradeStat {
            DisplayName = "Damage",
            BaseValue = 4f, ValueMultiplier = 1.22f,
            BaseCost = 5, CostMultiplier = 1.32f,
            DisplayFormat = "F0"
        };
        readonly UpgradeStat rangeStat = new UpgradeStat {
            DisplayName = "Range",
            BaseValue = 8f, ValueLinearAdd = 0.5f,
            BaseCost = 6, CostMultiplier = 1.28f,
            DisplayFormat = "F1"
        };
        readonly UpgradeStat fireRateStat = new UpgradeStat {
            DisplayName = "Fire Rate",
            BaseValue = 2f, ValueMultiplier = 1.13f,
            BaseCost = 7, CostMultiplier = 1.35f,
            DisplayFormat = "F2"
        };

        UpgradeStat[] stats;
        public override IReadOnlyList<UpgradeStat> Stats => stats;

        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform muzzle;

        float cooldown;

        // --- ICitizenBuilding ---
        public int AssignedCitizens { get; private set; }
        public void OnCitizenChanged(int newCount) => AssignedCitizens = newCount;
        float Multiplier => ((ICitizenBuilding)this).CitizenMultiplier;

        float EffectiveDamage   => damageStat.Value   * Multiplier;
        float EffectiveRange    => rangeStat.Value     * Multiplier;
        float EffectiveFireRate => fireRateStat.Value  * Multiplier;

        public void SetProjectilePrefab(GameObject prefab) => projectilePrefab = prefab;
        public void SetMuzzle(Transform t) => muzzle = t;

        void Awake()
        {
            // Apply meta bonuses by scaling base values before any run logic runs
            damageStat.BaseValue   *= 1f + MetaProgression.BonusMiradorDamage;
            fireRateStat.BaseValue *= 1f + MetaProgression.BonusMiradorFireRate;
            rangeStat.BaseValue    *= 1f + MetaProgression.BonusMiradorRange;
            stats = new[] { damageStat, rangeStat, fireRateStat };
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            CitizenManager.AssignmentChanged += OnAssignmentChanged;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            CitizenManager.AssignmentChanged -= OnAssignmentChanged;
        }

        void OnAssignmentChanged(int changedId)
        {
            if (CitizenManager.Instance == null) return;
            int n = CitizenManager.Instance.GetAssigned(gameObject);
            OnCitizenChanged(n);
        }

        void Update()
        {
            cooldown -= Time.deltaTime;
            Enemy target = FindNearestEnemyInRange();
            if (target == null) return;

            Vector3 lookDir = target.transform.position - transform.position;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(lookDir);

            if (cooldown <= 0f)
            {
                Fire(target);
                cooldown = 1f / Mathf.Max(0.01f, EffectiveFireRate);
            }
        }

        Enemy FindNearestEnemyInRange()
        {
            float range = EffectiveRange;
            Enemy nearest = null;
            float bestSqr = range * range;
            for (int i = 0; i < Enemy.All.Count; i++)
            {
                var e = Enemy.All[i];
                if (e == null) continue;
                float sqr = (e.transform.position - transform.position).sqrMagnitude;
                if (sqr <= bestSqr) { bestSqr = sqr; nearest = e; }
            }
            return nearest;
        }

        void Fire(Enemy target)
        {
            if (projectilePrefab == null) return;
            Vector3 spawnPos = muzzle != null ? muzzle.position : transform.position + Vector3.up;
            var go = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            go.SetActive(true);
            var proj = go.GetComponent<Projectile>();
            if (proj != null) proj.Launch(target, Mathf.RoundToInt(EffectiveDamage));
        }

        void OnDrawGizmosSelected()
        {
            float r = rangeStat != null ? EffectiveRange : 8f;
            Gizmos.color = new Color(1f, 0.3f, 0.8f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, r);
        }
    }
}
