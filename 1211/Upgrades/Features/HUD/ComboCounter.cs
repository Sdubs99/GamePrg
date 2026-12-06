using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #5] 콤보 카운터.
    /// 2.5초 안에 적을 계속 때리면 콤보가 쌓이고, 화면 오른쪽에 "5 HITS" 처럼 크게 표시됩니다.
    /// 콤보가 높을수록 공격 점수가 올라가고(ScoreSystem), 피격당하면 콤보가 끊깁니다.
    /// </summary>
    public class ComboCounter : MonoBehaviour
    {
        const float ComboWindow = 2.5f;

        public int Count { get; private set; }
        public int BestThisStage { get; private set; }
        float m_LastHit = -10f;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.EnemyHit += OnEnemyHit;
            M.PlayerDamaged += ResetCombo;
            M.StageStarted += OnStageStarted;
        }

        void OnDisable()
        {
            if (M == null) return;
            M.EnemyHit -= OnEnemyHit;
            M.PlayerDamaged -= ResetCombo;
            M.StageStarted -= OnStageStarted;
        }

        void OnStageStarted(PlayerController pc)
        {
            Count = 0;
            BestThisStage = 0;
        }

        void OnEnemyHit(Damageable d, int damage)
        {
            if (Time.time - m_LastHit > ComboWindow) Count = 0;
            Count++;
            m_LastHit = Time.time;
            if (Count > BestThisStage) BestThisStage = Count;
            if (Count == 10) M.Toast("10 HIT COMBO!", new Color(1f, 0.6f, 0.2f));
        }

        void ResetCombo()
        {
            if (Count >= 3) M.Toast("COMBO BROKEN", new Color(0.8f, 0.8f, 0.8f));
            Count = 0;
        }

        void Update()
        {
            if (Count > 0 && Time.time - m_LastHit > ComboWindow) Count = 0;
        }

        void OnGUI()
        {
            if (!M.InGameplay || M.IsBlocked || Count < 2) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            float remain = 1f - (Time.time - m_LastHit) / ComboWindow;
            float pop = Mathf.Clamp01(1f - (Time.time - m_LastHit) / 0.2f);
            int size = 54 + Mathf.RoundToInt(pop * 18f);
            Color c = Color.Lerp(new Color(1f, 0.85f, 0.3f), new Color(1f, 0.3f, 0.2f), Mathf.Clamp01(Count / 15f));

            Rect r = new Rect(w - 360f, 380f, 330f, 80f);
            UpgradeGUI.Label(r, Count.ToString(), size, c, TextAnchor.MiddleRight);
            UpgradeGUI.Label(new Rect(r.x, r.yMax - 6f, r.width, 30f), "HITS COMBO", 22, Color.white, TextAnchor.UpperRight);
            UpgradeGUI.Bar(new Rect(r.xMax - 180f, r.yMax + 26f, 180f, 10f), remain, c, new Color(0f, 0f, 0f, 0.5f));
        }
    }
}
