using System.Collections.Generic;
using UnityEngine;
using CitadelExpedition.Gameplay.Upgrades;

namespace CitadelExpedition.Gameplay
{
    public class CenterCity : UpgradeableBuilding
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
        public int MaxHP => Mathf.RoundToInt(hpStat.Value);

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            stats = new[] { hpStat };
            CurrentHP = MaxHP;
            hpStat.LevelChanged += OnMaxHpUpgraded;
        }

        void OnDestroy()
        {
            if (hpStat != null) hpStat.LevelChanged -= OnMaxHpUpgraded;
            if (Instance == this) Instance = null;
        }

        void Start()
        {
            Core.GameEvents.RaiseCityHPChanged(CurrentHP, MaxHP);
        }

        void OnMaxHpUpgraded()
        {
            // Upgrade gives a full heal up to the new max — feels good in playtest.
            CurrentHP = MaxHP;
            Core.GameEvents.RaiseCityHPChanged(CurrentHP, MaxHP);
        }

        public void TakeDamage(int amount)
        {
            if (CurrentHP <= 0) return;
            CurrentHP = Mathf.Max(0, CurrentHP - amount);
            Core.GameEvents.RaiseCityHPChanged(CurrentHP, MaxHP);
            if (CurrentHP == 0)
            {
                Core.GameEvents.RaiseGameOver();
            }
        }
    }
}
