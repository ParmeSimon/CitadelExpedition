namespace CitadelExpedition.Gameplay
{
    /// Any building that participates in the citizen assignment system.
    public interface ICitizenBuilding
    {
        string BuildingName { get; }
        UnityEngine.GameObject gameObject { get; }

        int AssignedCitizens { get; }
        void OnCitizenChanged(int newCount);

        // Diminishing-returns curve (balanced):
        //   0  → ×0.60  (−40% malus, building under-staffed)
        //   1  → ×1.00  (baseline)
        //   2  → ×1.25
        //   3  → ×1.45
        //   4  → ×1.60
        //   5  → ×1.72
        // Formula: n=0 → 0.6 ; n≥1 → 1 + 0.72 * log2(n+1)
        float CitizenMultiplier
        {
            get
            {
                int n = AssignedCitizens;
                if (n <= 0) return 0.6f;
                return 1f + 0.72f * UnityEngine.Mathf.Log(n + 1f, 2f);
            }
        }

        // Human-readable bonus string for UI, e.g. "+25%" or "−40%"
        string CitizenBonusLabel
        {
            get
            {
                float pct = (CitizenMultiplier - 1f) * 100f;
                return pct >= 0f ? $"+{pct:F0}%" : $"−{(-pct):F0}%";
            }
        }
    }
}
