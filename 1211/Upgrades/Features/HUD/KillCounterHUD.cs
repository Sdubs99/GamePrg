using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #3] 적 처치 수 카운터.
    /// 오른쪽 위 패널에 이번 스테이지 처치 수와 전체 처치 수를 표시하고,
    /// 적을 처치하는 순간 숫자가 잠깐 커졌다 돌아오는 연출을 넣었습니다.
    /// </summary>
    public class KillCounterHUD : MonoBehaviour
    {
        float m_PopTime = -10f;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.EnemyKilled += OnKilled;
        }

        void OnDisable()
        {
            if (M != null) M.EnemyKilled -= OnKilled;
        }

        void OnKilled(Gamekit3D.Damageable d)
        {
            m_PopTime = Time.unscaledTime;
        }

        void OnGUI()
        {
            if (!M.InGameplay || M.IsBlocked) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            Rect panel = new Rect(w - 300f, 92f, 280f, 50f);
            UpgradeGUI.Panel(panel);

            float pop = Mathf.Clamp01(1f - (Time.unscaledTime - m_PopTime) / 0.3f);
            int size = 26 + Mathf.RoundToInt(pop * 12f);
            Color c = Color.Lerp(Color.white, new Color(1f, 0.4f, 0.3f), pop);

            UpgradeGUI.Label(new Rect(panel.x + 14f, panel.y, 120f, panel.height), "KILLS", 18, new Color(1f, 0.85f, 0.4f), TextAnchor.MiddleLeft);
            UpgradeGUI.Label(new Rect(panel.x, panel.y, panel.width - 14f, panel.height),
                M.StageKills + "  (" + M.TotalKills + ")", size, c, TextAnchor.MiddleRight);
        }
    }
}
