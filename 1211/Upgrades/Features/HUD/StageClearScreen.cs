using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #10] 스테이지 클리어 결과 화면.
    /// 한 스테이지를 끝내고 다음 스테이지(예: Level1 → Level2)로 넘어가면
    /// 클리어 시간·처치 수·코인·점수를 정리한 결과 화면을 7초 동안 보여주고 축하 효과음을 재생합니다.
    /// 최고 기록을 깨면 "NEW RECORD!"가 표시됩니다 (#11 BestRecords와 연동).
    /// </summary>
    public class StageClearScreen : MonoBehaviour
    {
        const float ShowTime = 7f;

        StageResult m_Result;
        float m_ShowStart = -100f;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.StageCleared += OnStageCleared;
        }

        void OnDisable()
        {
            if (M != null) M.StageCleared -= OnStageCleared;
        }

        void OnStageCleared(StageResult result)
        {
            m_Result = result;
            m_ShowStart = Time.unscaledTime;
            M.Sfx.Play(SfxType.Clear);
        }

        void OnGUI()
        {
            float age = Time.unscaledTime - m_ShowStart;
            if (age > ShowTime || Time.timeScale <= 0f) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            float alpha = Mathf.Clamp01(age / 0.3f) * Mathf.Clamp01((ShowTime - age) / 0.6f);
            float slide = (1f - Mathf.Clamp01(age / 0.35f)) * 60f;

            Rect panel = new Rect(w * 0.5f - 300f, 260f + slide, 600f, 400f);
            UpgradeGUI.Fill(panel, new Color(0.04f, 0.06f, 0.09f, 0.85f * alpha));
            UpgradeGUI.Border(panel, 3f, new Color(1f, 0.82f, 0.35f, alpha));

            Color gold = new Color(1f, 0.85f, 0.35f, alpha);
            Color white = new Color(1f, 1f, 1f, alpha);
            UpgradeGUI.Label(new Rect(panel.x, panel.y + 24f, panel.width, 60f), "STAGE CLEAR!", 52, gold, TextAnchor.UpperCenter);
            UpgradeGUI.Label(new Rect(panel.x, panel.y + 86f, panel.width, 30f), m_Result.stageName, 22, white, TextAnchor.UpperCenter, false);

            string[] labels = { "CLEAR TIME", "ENEMIES DEFEATED", "COINS", "TOTAL SCORE" };
            string[] values =
            {
                UpgradeGUI.FormatTime(m_Result.time),
                m_Result.kills.ToString(),
                m_Result.coins.ToString(),
                m_Result.score.ToString("N0")
            };
            for (int i = 0; i < labels.Length; i++)
            {
                // 항목이 하나씩 순서대로 나타나는 연출
                float rowAlpha = alpha * Mathf.Clamp01((age - 0.4f - i * 0.25f) / 0.2f);
                float y = panel.y + 140f + i * 52f;
                UpgradeGUI.Label(new Rect(panel.x + 50f, y, 300f, 40f), labels[i], 24, new Color(0.7f, 0.9f, 1f, rowAlpha));
                UpgradeGUI.Label(new Rect(panel.x, y, panel.width - 50f, 40f), values[i], 30, new Color(1f, 1f, 1f, rowAlpha), TextAnchor.UpperRight);
            }

            BestRecords rec = GetComponent<BestRecords>();
            bool newRecord = rec != null && rec.LastClearWasRecord;
            if (newRecord && age > 1.5f)
            {
                float blink = 0.6f + 0.4f * Mathf.Sin(Time.unscaledTime * 8f);
                UpgradeGUI.Label(new Rect(panel.x, panel.yMax - 50f, panel.width, 40f), "NEW RECORD!", 32, new Color(1f, 0.4f, 0.3f, alpha * blink), TextAnchor.UpperCenter);
            }
        }
    }
}
