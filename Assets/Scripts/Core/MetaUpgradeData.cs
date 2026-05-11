namespace CitadelExpedition.Core
{
    public enum MetaUpgradeId
    {
        CityArmor,        // +HP ville de départ
        MiradorDamage,    // +% dégâts Mirador
        MiradorFireRate,  // +% vitesse de tir Mirador
        MiradorRange,     // +% portée Mirador
        FactoryIncome,    // +% cash/s Usine
        StartCitizens,    // +1 citoyen de départ
    }

    public readonly struct MetaUpgradeDef
    {
        public readonly MetaUpgradeId Id;
        public readonly string Name;
        public readonly string Description; // uses {0} for value per level
        public readonly int    CostBase;    // debris cost at level 0→1
        public readonly float  CostMult;    // exponent multiplier per level
        public readonly int    MaxLevel;

        public MetaUpgradeDef(MetaUpgradeId id, string name, string description,
                              int costBase, float costMult, int maxLevel)
        {
            Id          = id;
            Name        = name;
            Description = description;
            CostBase    = costBase;
            CostMult    = costMult;
            MaxLevel    = maxLevel;
        }

        // Cost to go from currentLevel → currentLevel+1
        public int CostForLevel(int currentLevel)
        {
            // cost = base * mult^level, rounded to nearest int, minimum 1
            float raw = CostBase * UnityEngine.Mathf.Pow(CostMult, currentLevel);
            return UnityEngine.Mathf.Max(1, UnityEngine.Mathf.RoundToInt(raw));
        }
    }

    public static class MetaUpgrades
    {
        public static readonly MetaUpgradeDef[] All = new[]
        {
            // HP Ville: +5 HP/niveau, max 100 niveaux
            new MetaUpgradeDef(MetaUpgradeId.CityArmor,
                "Blindage renforcé",
                "+5 HP ville / niveau",
                costBase: 3, costMult: 1.8f, maxLevel: 100),

            // Dégâts Mirador: +1.5%/niveau, max 100
            new MetaUpgradeDef(MetaUpgradeId.MiradorDamage,
                "Formation militaire",
                "+1.5 % dégâts Mirador / niveau",
                costBase: 5, costMult: 1.8f, maxLevel: 100),

            // Cadence Mirador: +1%/niveau, max 100
            new MetaUpgradeDef(MetaUpgradeId.MiradorFireRate,
                "Cadence soutenue",
                "+1 % cadence Mirador / niveau",
                costBase: 5, costMult: 1.8f, maxLevel: 100),

            // Portée Mirador: +1%/niveau, max 100
            new MetaUpgradeDef(MetaUpgradeId.MiradorRange,
                "Optiques avancées",
                "+1 % portée Mirador / niveau",
                costBase: 4, costMult: 1.8f, maxLevel: 100),

            // Usine cash: +2%/niveau, max 100
            new MetaUpgradeDef(MetaUpgradeId.FactoryIncome,
                "Économie de guerre",
                "+2 % revenus Usine / niveau",
                costBase: 8, costMult: 1.8f, maxLevel: 100),

            // Citoyens de départ: +1/niveau, max 20
            new MetaUpgradeDef(MetaUpgradeId.StartCitizens,
                "Citoyens formés",
                "+1 citoyen de départ / niveau",
                costBase: 10, costMult: 2.2f, maxLevel: 20),
        };
    }
}
