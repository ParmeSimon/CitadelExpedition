using UnityEngine;

namespace CitadelExpedition.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private int startingCash   = 0;
        [SerializeField] private int startingDebris = 999; // dev default

        public int Cash { get; private set; }
        public int Debris { get; private set; }
        public int Round { get; private set; } = 1;
        public bool IsGameOver { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Cash   = startingCash;
            Debris = startingDebris;
        }

        void OnEnable() => GameEvents.GameOver += HandleGameOver;
        void OnDisable() => GameEvents.GameOver -= HandleGameOver;

        void Start()
        {
            GameEvents.RaiseCashChanged(Cash);
            GameEvents.RaiseDebrisChanged(Debris);
            GameEvents.RaiseRoundChanged(Round);
        }

        public void AddCash(int amount)
        {
            if (amount <= 0) return;
            Cash += amount;
            GameEvents.RaiseCashChanged(Cash);
        }

        public bool SpendCash(int amount)
        {
            if (amount <= 0 || Cash < amount) return false;
            Cash -= amount;
            GameEvents.RaiseCashChanged(Cash);
            return true;
        }

        public void AddDebris(int amount)
        {
            if (amount <= 0) return;
            Debris += amount;
            GameEvents.RaiseDebrisChanged(Debris);
        }

        public bool SpendDebris(int amount)
        {
            if (amount <= 0 || Debris < amount) return false;
            Debris -= amount;
            GameEvents.RaiseDebrisChanged(Debris);
            return true;
        }

        public void AdvanceRound()
        {
            Round++;
            GameEvents.RaiseRoundChanged(Round);
        }

        void HandleGameOver()
        {
            IsGameOver = true;
            SaveData.RecordRunEnd(debrisEarned: Debris, roundReached: Round);
        }
    }
}
