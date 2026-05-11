using System;
using System.Collections.Generic;
using UnityEngine;

namespace CitadelExpedition.Gameplay.Upgrades
{
    public abstract class UpgradeableBuilding : MonoBehaviour
    {
        public abstract string BuildingName { get; }
        public abstract IReadOnlyList<UpgradeStat> Stats { get; }

        public int TotalLevel
        {
            get
            {
                int sum = 1;
                var stats = Stats;
                for (int i = 0; i < stats.Count; i++) sum += stats[i].Level - 1;
                return sum;
            }
        }

        protected virtual void OnEnable()  => BuildingRegistry.Register(this);
        protected virtual void OnDisable() => BuildingRegistry.Unregister(this);
    }

    public static class BuildingRegistry
    {
        static readonly List<UpgradeableBuilding> all = new();
        public static IReadOnlyList<UpgradeableBuilding> All => all;
        public static event Action Changed;

        public static void Register(UpgradeableBuilding b)
        {
            if (b == null || all.Contains(b)) return;
            all.Add(b);
            Changed?.Invoke();
        }

        public static void Unregister(UpgradeableBuilding b)
        {
            if (b == null) return;
            if (all.Remove(b)) Changed?.Invoke();
        }

        public static void Reset()
        {
            all.Clear();
            Changed = null;
        }
    }
}
