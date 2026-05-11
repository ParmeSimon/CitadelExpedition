using System.Collections;
using UnityEngine;
using CitadelExpedition.Core;

namespace CitadelExpedition.Gameplay
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawning")]
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private float spawnRadius = 18f;
        [SerializeField] private float timeBetweenSpawns = 0.35f;
        readonly System.Collections.Generic.List<EnemyType> enemyTypes = new();
        public void AddEnemyType(EnemyType t) => enemyTypes.Add(t);

        [Header("Wave pacing")]
        [SerializeField] private float intialDelay = 2f;
        [SerializeField] private float clearedBannerDuration = 1.5f;
        [SerializeField] private int countdownSeconds = 3;

        [Header("Wave count (linear with cap)")]
        [SerializeField] private int baseEnemyCount = 5;
        [SerializeField] private int enemyCountPerRound = 2;
        [SerializeField] private int maxEnemyCount = 60;

        [Header("HP (geometric growth)")]
        [SerializeField] private int baseEnemyHP = 10;
        [SerializeField] private float hpGrowthPerRound = 0.18f;

        [Header("Damage to city (geometric growth)")]
        [SerializeField] private int baseEnemyDamage = 5;
        [SerializeField] private float damageGrowthPerRound = 0.12f;

        [Header("Speed (linear with cap)")]
        [SerializeField] private float baseEnemySpeed = 1.8f;
        [SerializeField] private float speedPerRound = 0.08f;
        [SerializeField] private float maxEnemySpeed = 4.5f;

        [Header("Cash reward (scales with HP)")]
        [SerializeField] private int baseReward = 2;
        [SerializeField] private float rewardPerHp = 0.15f;

        [Header("Debug")]
        [SerializeField] private bool logWaveStats = true;

        bool gameOver;

        public void SetEnemyPrefab(GameObject prefab) => enemyPrefab = prefab;

        void OnEnable() => GameEvents.GameOver += OnGameOver;
        void OnDisable() => GameEvents.GameOver -= OnGameOver;
        void OnGameOver() => gameOver = true;

        void Start() => StartCoroutine(RunRounds());

        IEnumerator RunRounds()
        {
            yield return new WaitForSeconds(intialDelay);

            // First wave starts directly
            GameEvents.RaiseWaveMessage($"WAVE 1", 1.2f);
            yield return new WaitForSeconds(1.2f);

            while (!gameOver)
            {
                int round = GameManager.Instance != null ? GameManager.Instance.Round : 1;
                yield return StartCoroutine(SpawnRound(round));

                // Wait until field is clear (all enemies dead or reached city)
                while (!gameOver && Enemy.All.Count > 0)
                    yield return null;

                if (gameOver) yield break;

                GameEvents.RaiseWaveMessage("WAVE CLEARED", clearedBannerDuration);
                yield return new WaitForSeconds(clearedBannerDuration);

                if (GameManager.Instance != null) GameManager.Instance.AdvanceRound();
                int nextRound = GameManager.Instance != null ? GameManager.Instance.Round : round + 1;

                for (int i = countdownSeconds; i > 0; i--)
                {
                    if (gameOver) yield break;
                    GameEvents.RaiseWaveCountdown(i);
                    yield return new WaitForSeconds(1f);
                }
                GameEvents.RaiseWaveCountdown(0); // clear

                GameEvents.RaiseWaveMessage($"WAVE {nextRound}", 1.2f);
            }
        }

        public struct WaveStats
        {
            public int count;
            public int hp;
            public int damage;
            public float speed;
            public int reward;
        }

        public WaveStats ComputeWave(int round)
        {
            int r = Mathf.Max(1, round);
            var s = new WaveStats();
            s.count   = Mathf.Min(maxEnemyCount, baseEnemyCount + (r - 1) * enemyCountPerRound);
            s.hp      = Mathf.RoundToInt(baseEnemyHP * Mathf.Pow(1f + hpGrowthPerRound, r - 1));
            s.damage  = Mathf.RoundToInt(baseEnemyDamage * Mathf.Pow(1f + damageGrowthPerRound, r - 1));
            s.speed   = Mathf.Min(maxEnemySpeed, baseEnemySpeed + (r - 1) * speedPerRound);
            s.reward  = baseReward + Mathf.RoundToInt(s.hp * rewardPerHp);
            return s;
        }

        IEnumerator SpawnRound(int round)
        {
            var stats = ComputeWave(round);
            if (logWaveStats)
                Debug.Log($"[Wave {round}] count={stats.count}  hp={stats.hp}  dmg={stats.damage}  spd={stats.speed:F2}  reward={stats.reward}");

            for (int i = 0; i < stats.count; i++)
            {
                if (gameOver) yield break;
                SpawnOne(stats.hp, stats.speed, stats.damage, stats.reward);
                yield return new WaitForSeconds(timeBetweenSpawns);
            }
        }

        void SpawnOne(int hp, float speed, int damage, int reward)
        {
            if (enemyPrefab == null) return;
            float angle = Random.Range(0f, Mathf.PI * 2f);
            Vector3 pos = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * spawnRadius;
            var go = Instantiate(enemyPrefab, pos, Quaternion.identity);
            go.SetActive(true);
            var e = go.GetComponent<Enemy>();
            if (e == null) return;

            int currentRound = GameManager.Instance != null ? GameManager.Instance.Round : 1;
            var type = PickType(currentRound);
            e.Configure(type, hp, speed, damage, reward);
        }

        EnemyType PickType(int round)
        {
            if (enemyTypes.Count == 0) return defaultType;
            float total = 0f;
            for (int i = 0; i < enemyTypes.Count; i++)
                if (round >= enemyTypes[i].MinRound) total += enemyTypes[i].SpawnWeight;
            if (total <= 0f) return defaultType;

            float r = Random.value * total;
            for (int i = 0; i < enemyTypes.Count; i++)
            {
                var t = enemyTypes[i];
                if (round < t.MinRound) continue;
                r -= t.SpawnWeight;
                if (r <= 0f) return t;
            }
            return enemyTypes[0];
        }

        static readonly EnemyType defaultType = new EnemyType();
    }
}
