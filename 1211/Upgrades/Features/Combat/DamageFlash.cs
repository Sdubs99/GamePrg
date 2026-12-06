using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #24] 피격 화면 플래시.
    /// 플레이어가 공격받으면 화면 전체가 0.5초 동안 붉게 번쩍였다 사라집니다.
    /// 화면 가장자리는 더 진하게 칠해서 "맞았다"는 느낌을 강조했습니다.
    /// </summary>
    public class DamageFlash : MonoBehaviour
    {
        const float Duration = 0.5f;
        float m_Start = -10f;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.PlayerDamaged += OnDamaged;
        }

        void OnDisable()
        {
            if (M != null) M.PlayerDamaged -= OnDamaged;
        }

        void OnDamaged()
        {
            m_Start = Time.unscaledTime;
        }

        void OnGUI()
        {
            float age = Time.unscaledTime - m_Start;
            if (age > Duration || Time.timeScale <= 0f) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            float a = 1f - age / Duration;
            UpgradeGUI.Fill(new Rect(0f, 0f, w, 1080f), new Color(1f, 0f, 0f, 0.22f * a));

            // 가장자리 진하게 (테두리를 여러 겹으로)
            for (int i = 0; i < 6; i++)
            {
                UpgradeGUI.Border(new Rect(i * 25f, i * 25f, w - i * 50f, 1080f - i * 50f), 25f, new Color(0.8f, 0f, 0f, 0.35f * a * (1f - i / 6f)));
            }
        }
    }
}
