using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #26] 사망 화면.
    /// 원본은 죽으면 바로 화면이 어두워지며 체크포인트에서 부활했습니다.
    /// 이제 사망 순간 화면이 붉게 물들며 "YOU DIED"와 이번 플레이 사망 횟수, 사망 패널티(-300점)를 보여줍니다.
    /// (부활 자체는 원본 시스템이 그대로 처리)
    /// </summary>
    public class DeathScreen : MonoBehaviour
    {
        const float ShowTime = 3f;
        float m_Start = -10f;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.PlayerDied += OnDied;
        }

        void OnDisable()
        {
            if (M != null) M.PlayerDied -= OnDied;
        }

        void OnDied()
        {
            m_Start = Time.unscaledTime;
            M.AddScore(-300, "DEATH");
            M.Sfx.Play(SfxType.Death);
        }

        void OnGUI()
        {
            float age = Time.unscaledTime - m_Start;
            if (age > ShowTime || Time.timeScale <= 0f) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            float a = Mathf.Clamp01(age / 0.4f) * Mathf.Clamp01((ShowTime - age) / 0.5f);

            UpgradeGUI.Fill(new Rect(0f, 0f, w, 1080f), new Color(0.35f, 0f, 0f, 0.45f * a));
            UpgradeGUI.Fill(new Rect(0f, 430f, w, 200f), new Color(0f, 0f, 0f, 0.6f * a));
            float spread = 1f + age * 0.05f;
            UpgradeGUI.Label(new Rect(0f, 450f, w, 110f), "YOU  DIED", Mathf.RoundToInt(92 * spread), new Color(0.9f, 0.1f, 0.1f, a), TextAnchor.MiddleCenter);
            UpgradeGUI.Label(new Rect(0f, 560f, w, 40f), "Deaths: " + M.Deaths + "      Score -300", 24, new Color(1f, 1f, 1f, a * 0.9f), TextAnchor.MiddleCenter, false);
        }
    }
}
