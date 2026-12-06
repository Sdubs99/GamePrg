using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #25] 저체력 경고.
    /// 체력이 1칸만 남으면 화면 테두리가 심장 박동처럼 붉게 깜빡이고,
    /// "쿵-쿵" 심장 박동 효과음이 반복되며, 화면 아래에 "LOW HEALTH" 경고가 뜹니다.
    /// </summary>
    public class LowHealthWarning : MonoBehaviour
    {
        public float beatInterval = 1.0f;
        float m_NextBeat;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        bool IsLow
        {
            get
            {
                if (!M.InGameplay || M.PlayerHealth == null) return false;
                int hp = M.PlayerHealth.currentHitPoints;
                return hp == 1 && M.PlayerHealth.maxHitPoints > 1;
            }
        }

        void Update()
        {
            if (!IsLow || M.IsBlocked) return;
            if (Time.unscaledTime >= m_NextBeat)
            {
                m_NextBeat = Time.unscaledTime + beatInterval;
                M.Sfx.Play(SfxType.Heartbeat, 1.2f);
            }
        }

        void OnGUI()
        {
            if (!IsLow || M.IsBlocked) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            // 박동 곡선: 빠르게 커졌다 천천히 줄어듦
            float phase = Mathf.Repeat(Time.unscaledTime, beatInterval) / beatInterval;
            float beat = Mathf.Exp(-phase * 6f);
            for (int i = 0; i < 5; i++)
            {
                float inset = i * 18f;
                UpgradeGUI.Border(new Rect(inset, inset, w - inset * 2f, 1080f - inset * 2f), 18f,
                    new Color(0.7f, 0f, 0f, (0.15f + 0.3f * beat) * (1f - i / 5f)));
            }
            UpgradeGUI.Label(new Rect(0f, 1080f - 220f, w, 40f), "! LOW HEALTH !", 26, new Color(1f, 0.3f, 0.3f, 0.5f + 0.5f * beat), TextAnchor.MiddleCenter);
        }
    }
}
