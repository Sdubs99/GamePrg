using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #9] 조작법 도움말. (F1 키로 열기/닫기)
    /// 원본 + 업그레이드로 추가된 모든 키를 한 화면에 정리해서 보여줍니다.
    /// 스테이지가 시작되면 "F1 = 도움말" 안내를 6초 동안 띄워 줍니다.
    /// </summary>
    public class HelpOverlay : MonoBehaviour
    {
        bool m_Open;
        float m_HintUntil;

        static readonly string[,] Keys =
        {
            { "W A S D",        "Move" },
            { "Mouse",          "Camera" },
            { "Space",          "Jump  (press again in air = DOUBLE JUMP)" },
            { "Left Click",     "Attack (after getting the staff)" },
            { "Left Shift",     "SPRINT (uses stamina)" },
            { "Q / Right Click","DASH (invincible, uses stamina)" },
            { "M",              "Minimap on/off" },
            { "F1",             "This help" },
            { "F2",             "Change difficulty" },
            { "[  /  ]",        "Mouse sensitivity -/+" },
            { "F12",            "Screenshot" },
            { "F3",             "God mode (for demo)" },
            { "Esc",            "Pause menu" },
        };

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.StageStarted += OnStageStarted;
        }

        void OnDisable()
        {
            if (M != null) M.StageStarted -= OnStageStarted;
        }

        void OnStageStarted(PlayerController pc)
        {
            m_HintUntil = Time.unscaledTime + 8f;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1) && M.InGameplay)
            {
                m_Open = !m_Open;
                M.Sfx.Play(SfxType.Click);
            }
        }

        void OnGUI()
        {
            if (!M.InGameplay || Time.timeScale <= 0f) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;

            if (!m_Open)
            {
                if (Time.unscaledTime < m_HintUntil && !M.IsBlocked)
                {
                    float a = Mathf.Clamp01((m_HintUntil - Time.unscaledTime) / 1f);
                    UpgradeGUI.Label(new Rect(0f, 1080f - 70f, w, 40f), "Press  F1  for controls", 24, new Color(1f, 1f, 1f, a), TextAnchor.MiddleCenter);
                }
                return;
            }

            int rows = Keys.GetLength(0);
            float h = 110f + rows * 40f;
            Rect panel = new Rect(w * 0.5f - 380f, 540f - h * 0.5f, 760f, h);
            UpgradeGUI.Panel(panel, 0.85f);
            UpgradeGUI.Label(new Rect(panel.x, panel.y + 16f, panel.width, 40f), "CONTROLS", 34, new Color(1f, 0.85f, 0.4f), TextAnchor.UpperCenter);

            for (int i = 0; i < rows; i++)
            {
                float y = panel.y + 74f + i * 40f;
                UpgradeGUI.Label(new Rect(panel.x + 40f, y, 220f, 36f), Keys[i, 0], 22, new Color(0.6f, 0.9f, 1f));
                UpgradeGUI.Label(new Rect(panel.x + 270f, y, 470f, 36f), Keys[i, 1], 22, Color.white, TextAnchor.UpperLeft, false);
            }
            UpgradeGUI.Label(new Rect(panel.x, panel.yMax - 34f, panel.width, 30f), "Press F1 to close", 18, new Color(1f, 1f, 1f, 0.7f), TextAnchor.UpperCenter, false);
        }
    }
}
