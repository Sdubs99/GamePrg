using System.Collections.Generic;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #1] 알림 메시지(토스트) 시스템.
    /// 화면 위쪽 가운데에 "NEW RECORD!", "DIFFICULTY: HARD" 같은 짧은 메시지를 순서대로 띄웁니다.
    /// 다른 업그레이드들이 UpgradeManager.Toast("...")로 호출해서 사용합니다.
    /// </summary>
    public class ToastDisplay : MonoBehaviour
    {
        class Msg
        {
            public string text;
            public Color color;
            public float startTime;
        }

        const float Duration = 2.2f;
        const int MaxVisible = 4;

        readonly List<Msg> m_Messages = new List<Msg>();

        public void Show(string text, Color color)
        {
            m_Messages.Add(new Msg { text = text, color = color, startTime = Time.unscaledTime });
            if (m_Messages.Count > MaxVisible) m_Messages.RemoveAt(0);
        }

        void Update()
        {
            for (int i = m_Messages.Count - 1; i >= 0; i--)
                if (Time.unscaledTime - m_Messages[i].startTime > Duration) m_Messages.RemoveAt(i);
        }

        void OnGUI()
        {
            if (m_Messages.Count == 0) return;
            if (Time.timeScale <= 0f) return; // 일시정지 메뉴와 겹치지 않게

            UpgradeGUI.Begin();
            GUI.depth = -10;
            float w = UpgradeGUI.Width;
            for (int i = 0; i < m_Messages.Count; i++)
            {
                Msg m = m_Messages[i];
                float age = Time.unscaledTime - m.startTime;
                float alpha = Mathf.Clamp01((Duration - age) / 0.4f) * Mathf.Clamp01(age / 0.12f);
                float slide = (1f - Mathf.Clamp01(age / 0.15f)) * 20f;
                Rect r = new Rect(w * 0.5f - 400f, 150f + i * 46f - slide, 800f, 44f);
                Color c = m.color;
                c.a = alpha;
                UpgradeGUI.Fill(new Rect(w * 0.5f - 220f, r.y + 4f, 440f, 36f), new Color(0f, 0f, 0f, 0.35f * alpha));
                UpgradeGUI.Label(r, m.text, 28, c, TextAnchor.MiddleCenter);
            }
        }
    }
}
