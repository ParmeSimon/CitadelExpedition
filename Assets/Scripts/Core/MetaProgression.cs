using UnityEngine;

namespace CitadelExpedition.Core
{
    /// Persistent meta-progression: stores upgrade levels in PlayerPrefs,
    /// exposes bonus values for use at run start.
    public static class MetaProgression
    {
        const string KEY_PREFIX = "Meta_";

        // ---- Read / Write ----

        public static int GetLevel(MetaUpgradeId id)
            => PlayerPrefs.GetInt(KEY_PREFIX + id, 0);

        static void SetLevel(MetaUpgradeId id, int level)
        {
            PlayerPrefs.SetInt(KEY_PREFIX + id, level);
            PlayerPrefs.Save();
        }

        // ---- Purchase ----

        /// Returns false if max level reached or not enough debris.
        public static bool TryBuy(MetaUpgradeId id)
        {
            var def = GetDef(id);
            int level = GetLevel(id);
            if (level >= def.MaxLevel) return false;

            int cost = def.CostForLevel(level);
            if (SaveData.TotalDebris < cost) return false;

            SaveData.TotalDebris -= cost;
            SetLevel(id, level + 1);
            return true;
        }

        // ---- Bonus accessors (called at run start) ----

        /// Extra HP added to CenterCity base HP.
        public static int BonusCityHP
            => GetLevel(MetaUpgradeId.CityArmor) * 5;

        /// Flat multiplier applied to Mirador damage (e.g. 0.30 = +30%).
        public static float BonusMiradorDamage
            => GetLevel(MetaUpgradeId.MiradorDamage) * 0.015f;

        /// Flat multiplier applied to Mirador fire rate.
        public static float BonusMiradorFireRate
            => GetLevel(MetaUpgradeId.MiradorFireRate) * 0.01f;

        /// Flat multiplier applied to Mirador range.
        public static float BonusMiradorRange
            => GetLevel(MetaUpgradeId.MiradorRange) * 0.01f;

        /// Flat multiplier applied to Factory income.
        public static float BonusFactoryIncome
            => GetLevel(MetaUpgradeId.FactoryIncome) * 0.02f;

        /// Extra citizens available at run start.
        public static int BonusStartCitizens
            => GetLevel(MetaUpgradeId.StartCitizens);

        // ---- Helpers ----

        public static MetaUpgradeDef GetDef(MetaUpgradeId id)
        {
            foreach (var d in MetaUpgrades.All)
                if (d.Id == id) return d;
            return MetaUpgrades.All[0]; // fallback
        }

        /// Cost to buy the next level of an upgrade (int.MaxValue if maxed).
        public static int NextCost(MetaUpgradeId id)
        {
            var def = GetDef(id);
            int level = GetLevel(id);
            if (level >= def.MaxLevel) return int.MaxValue;
            return def.CostForLevel(level);
        }

        public static bool IsMaxed(MetaUpgradeId id)
            => GetLevel(id) >= GetDef(id).MaxLevel;
    }
}
