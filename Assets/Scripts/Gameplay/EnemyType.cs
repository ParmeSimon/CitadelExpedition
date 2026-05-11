using UnityEngine;

namespace CitadelExpedition.Gameplay
{
    /// Archetype d'ennemi : modifie stats de base + visuel + drops.
    [System.Serializable]
    public class EnemyType
    {
        public string Name = "Grunt";
        public Color Color = new Color(1f, 0.5f, 0.1f);
        public float Scale = 1f;

        public float HPMultiplier      = 1f;
        public float SpeedMultiplier   = 1f;
        public float DamageMultiplier  = 1f;
        public float RewardMultiplier  = 1f;

        public int DebrisDrop = 0;

        public int MinRound = 1;     // pas avant ce round
        public float SpawnWeight = 1f; // pondération relative
    }
}
