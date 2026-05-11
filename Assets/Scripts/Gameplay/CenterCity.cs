using System.Collections.Generic;
using UnityEngine;
using CitadelExpedition.Core;
using CitadelExpedition.Gameplay.Upgrades;

namespace CitadelExpedition.Gameplay
{
    public class CenterCity : UpgradeableBuilding, ICitizenBuilding
    {
        public override string BuildingName => "Centre-Ville";

        readonly UpgradeStat hpStat = new UpgradeStat {
            DisplayName = "Max HP",
            BaseValue = 100f, ValueMultiplier = 1.28f,
            BaseCost = 12, CostMultiplier = 1.4f,
            DisplayFormat = "F0"
        };

        UpgradeStat[] stats;
        public override IReadOnlyList<UpgradeStat> Stats => stats;

        public static CenterCity Instance { get; private set; }
        public int CurrentHP { get; private set; }

        // --- ICitizenBuilding ---
        public int AssignedCitizens { get; private set; }
        public void OnCitizenChanged(int newCount)
        {
            AssignedCitizens = newCount;
            // Refresh HP display since effective max changes
            GameEvents.RaiseCityHPChanged(CurrentHP, EffectiveMaxHP);
        }
        float Multiplier => ((ICitizenBuilding)this).CitizenMultiplier;

        int BaseMaxHP      => Mathf.RoundToInt(hpStat.Value);
        public int EffectiveMaxHP => Mathf.RoundToInt(BaseMaxHP * Multiplier);

        // Keep MaxHP as alias for EffectiveMaxHP so HUD still works
        public int MaxHP => EffectiveMaxHP;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            stats = new[] { hpStat };
            // Apply meta bonus: flat HP added on top of base value
            hpStat.BaseValue += MetaProgression.BonusCityHP;
            CurrentHP = EffectiveMaxHP;
            hpStat.LevelChanged += OnMaxHpUpgraded;
        }

        void OnDestroy()
        {
            if (hpStat != null) hpStat.LevelChanged -= OnMaxHpUpgraded;
            if (Instance == this) Instance = null;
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

        void OnAssignmentChanged(int _)
        {
            if (CitizenManager.Instance == null) return;
            int n = CitizenManager.Instance.GetAssigned(gameObject);
            OnCitizenChanged(n);
        }

        void Start()
        {
            GameEvents.RaiseCityHPChanged(CurrentHP, EffectiveMaxHP);
        }

        void OnMaxHpUpgraded()
        {
            CurrentHP = EffectiveMaxHP;
            GameEvents.RaiseCityHPChanged(CurrentHP, EffectiveMaxHP);
        }

        public void TakeDamage(int amount)
        {
            if (CurrentHP <= 0) return;
            CurrentHP = Mathf.Max(0, CurrentHP - amount);
            GameEvents.RaiseCityHPChanged(CurrentHP, EffectiveMaxHP);
            if (CurrentHP == 0) GameEvents.RaiseGameOver();
        }
    }
}
