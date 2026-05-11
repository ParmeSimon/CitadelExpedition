using System;

namespace CitadelExpedition.Core
{
    public static class GameEvents
    {
        public static event Action<int> CashChanged;
        public static event Action<int, int> CityHPChanged;
        public static event Action<int> RoundChanged;
        public static event Action EnemyKilled;
        public static event Action GameOver;
        public static event Action<string, float> WaveMessage;
        public static event Action<int> WaveCountdown; // seconds remaining, 0 = clear
        public static event Action<int> DebrisChanged;

        public static void RaiseCashChanged(int cash) => CashChanged?.Invoke(cash);
        public static void RaiseCityHPChanged(int hp, int max) => CityHPChanged?.Invoke(hp, max);
        public static void RaiseRoundChanged(int round) => RoundChanged?.Invoke(round);
        public static void RaiseEnemyKilled() => EnemyKilled?.Invoke();
        public static void RaiseGameOver() => GameOver?.Invoke();
        public static void RaiseWaveMessage(string msg, float duration) => WaveMessage?.Invoke(msg, duration);
        public static void RaiseWaveCountdown(int seconds) => WaveCountdown?.Invoke(seconds);
        public static void RaiseDebrisChanged(int debris) => DebrisChanged?.Invoke(debris);

        public static void ResetAll()
        {
            CashChanged = null;
            CityHPChanged = null;
            RoundChanged = null;
            EnemyKilled = null;
            GameOver = null;
            WaveMessage = null;
            WaveCountdown = null;
            DebrisChanged = null;
        }
    }
}
