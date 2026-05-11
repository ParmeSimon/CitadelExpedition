using System;
using UnityEngine;
using CitadelExpedition.Core;

namespace CitadelExpedition.Gameplay.Upgrades
{
    /// One upgradeable stat (e.g. Mirador.Damage, City.MaxHP).
    /// Value formula : BaseValue * (ValueMultiplier ^ (Level-1)) + ValueLinearAdd * (Level - 1)
    /// Cost formula  : BaseCost  * (CostMultiplier  ^ (Level-1))
    public class UpgradeStat
    {
        public string DisplayName;
        public int Level = 1;

        public float BaseValue;
        public float ValueMultiplier = 1f;
        public float ValueLinearAdd  = 0f;

        public int BaseCost;
        public float CostMultiplier = 1.5f;

        public string DisplayFormat = "F0";

        public event Action LevelChanged;

        public float ValueAt(int level)
            => BaseValue * Mathf.Pow(ValueMultiplier, level - 1) + ValueLinearAdd * (level - 1);

        public float Value     => ValueAt(Level);
        public float NextValue => ValueAt(Level + 1);
        public int   NextCost  => Mathf.RoundToInt(BaseCost * Mathf.Pow(CostMultiplier, Level - 1));

        public string FormatValue(float v) => v.ToString(DisplayFormat);

        public bool CanAfford
        {
            get
            {
                var gm = GameManager.Instance;
                return gm != null && gm.Cash >= NextCost;
            }
        }

        public bool TryUpgrade()
        {
            var gm = GameManager.Instance;
            if (gm == null) return false;
            if (!gm.SpendCash(NextCost)) return false;
            Level++;
            LevelChanged?.Invoke();
            return true;
        }
    }
}
