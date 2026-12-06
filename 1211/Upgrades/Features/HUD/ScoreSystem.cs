using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #4] 점수 시스템.
    /// 적 공격(10점 + 콤보 보너스), 적 처치(100점, 보스 1000점), 상자 파괴(20점),
    /// 코인(50점), 스테이지 클리어(1000점 + 빠를수록 시간 보너스)로 점수를 얻습니다.
    /// 난이도에 따라 배율이 붙습니다 (쉬움 x0.8 / 보통 x1 / 어려움 x1.5).
    /// 화면 오른쪽 위에 표시되며, 숫자가 부드럽게 올라가는 애니메이션이 있습니다.
    /// </summary>
    public class ScoreSystem : MonoBehaviour
    {
        float m_DisplayScore;
        int m_LastGain;
        float m_LastGainTime = -10f;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.EnemyHit += OnEnemyHit;
            M.EnemyKilled += OnEnemyKilled;
            M.ObjectDestroyed += OnObjectDestroyed;
            M.ScoreAdded += OnScoreAdded;
        }

        void OnDisable()
        {
            if (M == null) return;
            M.EnemyHit -= OnEnemyHit;
            M.EnemyKilled -= OnEnemyKilled;
            M.ObjectDestroyed -= OnObjectDestroyed;
            M.ScoreAdded -= OnScoreAdded;
        }

        void OnEnemyHit(Damageable d, int damage)
        {
            ComboCounter combo = GetComponent<ComboCounter>();
            int comboCount = combo != null ? combo.Count : 0;
            M.AddScore(10 + comboCount * 5, "HIT");
        }

        void OnEnemyKilled(Damageable d)
        {
            EnemyTracker.Target t = M.Tracker.Find(d);
            bool boss = t != null && t.isBoss;
            M.AddScore(boss ? 1000 : 100, boss ? "BOSS" : "KILL");
        }

        void OnObjectDestroyed(Damageable d)
        {
            M.AddScore(20, "BREAK");
        }

        void OnScoreAdded(int pts, string reason)
        {
            m_LastGain = pts;
            m_LastGainTime = Time.unscaledTime;
        }

        void Update()
        {
            // 표시용 점수가 실제 점수를 따라 올라가는 연출
            m_DisplayScore = Mathf.MoveTowards(m_DisplayScore, M.Score, Mathf.Max(50f, Mathf.Abs(M.Score - m_DisplayScore) * 6f) * Time.unscaledDeltaTime);
        }

        void OnGUI()
        {
            if (!M.InGameplay || M.IsBlocked) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            Rect panel = new Rect(w - 300f, 20f, 280f, 64f);
            UpgradeGUI.Panel(panel);
            UpgradeGUI.Label(new Rect(panel.x + 14f, panel.y + 4f, 200f, 20f), "SCORE", 16, new Color(1f, 0.85f, 0.4f));
            UpgradeGUI.Label(new Rect(panel.x, panel.y + 18f, panel.width - 14f, 44f),
                Mathf.RoundToInt(m_DisplayScore).ToString("N0"), 32, Color.white, TextAnchor.UpperRight);

            float age = Time.unscaledTime - m_LastGainTime;
            if (age < 1f && m_LastGain > 0)
            {
                Color c = new Color(0.5f, 1f, 0.5f, 1f - age);
                UpgradeGUI.Label(new Rect(panel.x - 160f, panel.y + 18f - age * 20f, 150f, 30f), "+" + m_LastGain, 24, c, TextAnchor.UpperRight);
            }
        }
    }
}
