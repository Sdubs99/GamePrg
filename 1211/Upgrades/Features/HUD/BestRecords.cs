using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #11] 최고 기록 저장.
    /// PlayerPrefs(게임을 꺼도 남는 저장소)에 다음 기록을 저장합니다.
    ///  - 스테이지별 최단 클리어 시간 (Upg_BestTime_스테이지이름)
    ///  - 최고 점수 (Upg_BestScore)
    ///  - 누적 처치 수 / 누적 사망 수 / 누적 코인 / 플레이 횟수
    /// 플레이 중 최고 점수를 넘기면 "NEW HIGH SCORE!" 알림이 한 번 뜹니다.
    /// </summary>
    public class BestRecords : MonoBehaviour
    {
        public bool LastClearWasRecord { get; private set; }

        int m_BestScoreAtStart;
        bool m_AnnouncedHighScore;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        public static string BestTimeKey(string stage) { return "Upg_BestTime_" + stage; }

        void OnEnable()
        {
            M.StageCleared += OnStageCleared;
            M.StageStarted += OnStageStarted;
        }

        void OnDisable()
        {
            if (M == null) return;
            M.StageCleared -= OnStageCleared;
            M.StageStarted -= OnStageStarted;
        }

        void OnStageStarted(Gamekit3D.PlayerController pc)
        {
            m_BestScoreAtStart = PlayerPrefs.GetInt("Upg_BestScore", 0);
            m_AnnouncedHighScore = M.Score > m_BestScoreAtStart;
        }

        void OnStageCleared(StageResult r)
        {
            string key = BestTimeKey(r.stageName);
            float best = PlayerPrefs.GetFloat(key, 0f);
            LastClearWasRecord = best <= 0f || r.time < best;
            if (LastClearWasRecord)
                PlayerPrefs.SetFloat(key, r.time);

            M.SaveAll();
        }

        void Update()
        {
            if (!M.InGameplay) return;

            if (!m_AnnouncedHighScore && m_BestScoreAtStart > 0 && M.Score > m_BestScoreAtStart)
            {
                m_AnnouncedHighScore = true;
                PlayerPrefs.SetInt("Upg_BestScore", M.Score);
                M.Toast("NEW HIGH SCORE!", new Color(1f, 0.5f, 0.3f));
                M.Sfx.Play(SfxType.Streak);
            }

            if (m_AnnouncedHighScore && M.Score > PlayerPrefs.GetInt("Upg_BestScore", 0))
                PlayerPrefs.SetInt("Upg_BestScore", M.Score);
        }
    }
}
