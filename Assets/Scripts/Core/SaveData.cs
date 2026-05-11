using UnityEngine;

namespace CitadelExpedition.Core
{
    public static class SaveData
    {
        const string KEY_DEBRIS    = "TotalDebris";
        const string KEY_BESTROUND = "BestRound";

        public static int TotalDebris
        {
            get => PlayerPrefs.GetInt(KEY_DEBRIS, 0);
            set { PlayerPrefs.SetInt(KEY_DEBRIS, value); PlayerPrefs.Save(); }
        }

        public static int BestRound
        {
            get => PlayerPrefs.GetInt(KEY_BESTROUND, 0);
            set { PlayerPrefs.SetInt(KEY_BESTROUND, value); PlayerPrefs.Save(); }
        }

        public static void RecordRunEnd(int debrisEarned, int roundReached)
        {
            TotalDebris += debrisEarned;
            if (roundReached > BestRound) BestRound = roundReached;
        }
    }
}
