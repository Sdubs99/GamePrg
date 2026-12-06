using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #12] 타이틀 화면 기록판.
    /// 시작 화면(플레이어가 없는 씬)의 오른쪽 아래에 "UPGRADED EDITION" 표시와 함께
    /// 저장된 최고 점수, 스테이지 최단 기록, 누적 처치·사망·코인, 플레이 횟수, 현재 난이도를 보여줍니다.
    /// </summary>
    public class TitleRecordBoard : MonoBehaviour
    {
        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnGUI()
        {
            if (M.InGameplay || Time.timeScale <= 0f) return;

            UpgradeGUI.Begin();
            Rect panel = new Rect(UpgradeGUI.Width - 450f, 1080f - 380f, 420f, 350f);
            UpgradeGUI.Panel(panel, 0.65f);

            float pulse = 0.75f + 0.25f * Mathf.Sin(Time.unscaledTime * 2.5f);
            UpgradeGUI.Label(new Rect(panel.x + 20f, panel.y + 14f, 380f, 40f), "UPGRADED EDITION", 30, new Color(1f, 0.85f, 0.35f, pulse));
            UpgradeGUI.Label(new Rect(panel.x + 20f, panel.y + 50f, 380f, 24f), "30 new features  -  press F1 in game", 17, new Color(1f, 1f, 1f, 0.8f), TextAnchor.UpperLeft, false);

            float best1 = PlayerPrefs.GetFloat(BestRecords.BestTimeKey("Level1"), 0f);
            float best2 = PlayerPrefs.GetFloat(BestRecords.BestTimeKey("Level2"), 0f);

            string[,] rows =
            {
                { "BEST SCORE",    PlayerPrefs.GetInt("Upg_BestScore", 0).ToString("N0") },
                { "LEVEL 1 BEST",  best1 > 0f ? UpgradeGUI.FormatTime(best1) : "--:--.-" },
                { "LEVEL 2 BEST",  best2 > 0f ? UpgradeGUI.FormatTime(best2) : "--:--.-" },
                { "TOTAL KILLS",   PlayerPrefs.GetInt("Upg_LifetimeKills", 0).ToString() },
                { "TOTAL COINS",   PlayerPrefs.GetInt("Upg_LifetimeCoins", 0).ToString() },
                { "TOTAL DEATHS",  PlayerPrefs.GetInt("Upg_LifetimeDeaths", 0).ToString() },
                { "PLAYS",         PlayerPrefs.GetInt("Upg_PlayCount", 0).ToString() },
                { "DIFFICULTY (F2)", M.CurrentDifficulty.ToString().ToUpper() },
            };

            for (int i = 0; i < rows.GetLength(0); i++)
            {
                float y = panel.y + 90f + i * 31f;
                UpgradeGUI.Label(new Rect(panel.x + 20f, y, 220f, 30f), rows[i, 0], 18, new Color(0.7f, 0.9f, 1f));
                UpgradeGUI.Label(new Rect(panel.x, y, panel.width - 20f, 30f), rows[i, 1], 20, Color.white, TextAnchor.UpperRight);
            }
        }
    }
}
