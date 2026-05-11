using System;
using System.Collections.Generic;
using UnityEngine;

namespace CitadelExpedition.Core
{
    public class CitizenManager : MonoBehaviour
    {
        public static CitizenManager Instance { get; private set; }

        public int TotalCitizens { get; private set; }

        // building instance ID → citizen count assigned
        readonly Dictionary<int, int> buildingAssignments = new();

        public static event Action<int> AssignmentChanged; // building instance ID

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            // Base 1 citizen + meta bonus
            TotalCitizens = 1 + MetaProgression.BonusStartCitizens;
        }

        public int GetAssigned(GameObject building) =>
            building != null && buildingAssignments.TryGetValue(building.GetInstanceID(), out int n) ? n : 0;

        public int Unassigned
        {
            get
            {
                int used = 0;
                foreach (var v in buildingAssignments.Values) used += v;
                return TotalCitizens - used;
            }
        }

        /// Assign one citizen to building. Returns true on success.
        public bool Assign(GameObject building)
        {
            if (building == null || Unassigned <= 0) return false;
            int id = building.GetInstanceID();
            buildingAssignments.TryGetValue(id, out int cur);
            buildingAssignments[id] = cur + 1;
            AssignmentChanged?.Invoke(id);
            return true;
        }

        /// Remove one citizen from building. Returns true on success.
        public bool Unassign(GameObject building)
        {
            if (building == null) return false;
            int id = building.GetInstanceID();
            if (!buildingAssignments.TryGetValue(id, out int cur) || cur <= 0) return false;
            if (cur == 1) buildingAssignments.Remove(id);
            else buildingAssignments[id] = cur - 1;
            AssignmentChanged?.Invoke(id);
            return true;
        }

        public void AddCitizen()
        {
            TotalCitizens++;
            AssignmentChanged?.Invoke(-1);
        }

        public static void ResetAll()
        {
            if (Instance == null) return;
            Instance.buildingAssignments.Clear();
            AssignmentChanged?.Invoke(-1);
        }
    }
}
