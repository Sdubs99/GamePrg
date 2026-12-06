using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #21] 연속 처치 알림.
    /// 4초 안에 적을 연달아 처치하면 "DOUBLE KILL", "TRIPLE KILL", "MULTI KILL"을
    /// 화면 가운데에 크게 띄우고 보너스 점수(200/400/800점)를 줍니다.
    /// </summary>
    public class KillStreak : MonoBehaviour
    {
        const float Window = 4f;

        int m_Streak;
        float m_LastKill = -10f;
        string m_Banner;
        float m_BannerTime = -10f;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.EnemyKilled += OnKilled;
        }

        void OnDisable()
        {
            if (M != null) M.EnemyKilled -= OnKilled;
        }

        void OnKilled(Damageable d)
        {
            m_Streak = (Time.time - m_LastKill <= Window) ? m_Streak + 1 : 1;
            m_LastKill = Time.time;

            string text = null;
            int bonus = 0;
            if (m_Streak == 2) { text = "DOUBLE KILL"; bonus = 200; }
            else if (m_Streak == 3) { text = "TRIPLE KILL"; bonus = 400; }
            else if (m_Streak >= 4) { text = "MULTI KILL x" + m_Streak; bonus = 800; }

            if (text != null)
            {
                m_Banner = text;
                m_BannerTime = Time.unscaledTime;
                M.AddScore(bonus, text);
                M.Sfx.Play(SfxType.Streak);
            }
        }

        void OnGUI()
        {
            float age = Time.unscaledTime - m_BannerTime;
            if (age > 1.6f || !M.InGameplay || M.IsBlocked) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            float scale = age < 0.12f ? Mathf.Lerp(2f, 1f, age / 0.12f) : 1f;
            float alpha = Mathf.Clamp01((1.6f - age) / 0.4f);
            int size = Mathf.RoundToInt(64 * scale);
            UpgradeGUI.Label(new Rect(0f, 300f, w, 100f), m_Banner, size, new Color(1f, 0.45f, 0.2f, alpha), TextAnchor.MiddleCenter);
        }
    }
}
