using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// 화면에 글자·막대·패널을 그리는 공용 도구.
    /// 유니티의 IMGUI(OnGUI)를 사용하므로 씬에 Canvas를 따로 만들 필요가 없습니다.
    /// 모든 좌표는 "세로 1080 기준"으로 계산되어 해상도가 달라도 같은 비율로 보입니다.
    /// </summary>
    public static class UpgradeGUI
    {
        public const float RefHeight = 1080f;

        static GUIStyle s_Label;

        /// <summary>현재 화면 배율 (1080p = 1.0)</summary>
        public static float Scale { get { return Mathf.Max(0.01f, Screen.height / RefHeight); } }

        /// <summary>1080 기준 가상 화면 너비</summary>
        public static float Width { get { return Screen.width / Scale; } }

        public static float Height { get { return RefHeight; } }

        /// <summary>OnGUI 시작 시 호출: 해상도에 맞게 확대/축소 행렬을 설정</summary>
        public static void Begin()
        {
            float s = Scale;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, s, 1f));
            GUI.color = Color.white;
        }

        static GUIStyle LabelStyle
        {
            get
            {
                if (s_Label == null)
                {
                    s_Label = new GUIStyle(GUI.skin.label);
                    s_Label.wordWrap = false;
                    s_Label.richText = false;
                    s_Label.clipping = TextClipping.Overflow;
                }
                return s_Label;
            }
        }

        /// <summary>그림자가 있는 글자를 그림 (배경이 밝아도 잘 보이도록)</summary>
        public static void Label(Rect r, string text, int size, Color color, TextAnchor anchor = TextAnchor.UpperLeft, bool bold = true)
        {
            GUIStyle st = LabelStyle;
            st.fontSize = size;
            st.alignment = anchor;
            st.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;

            Color old = GUI.color;
            GUI.color = Color.white;

            float off = Mathf.Max(1f, size / 14f);
            st.normal.textColor = new Color(0f, 0f, 0f, color.a * 0.85f);
            GUI.Label(new Rect(r.x + off, r.y + off, r.width, r.height), text, st);

            st.normal.textColor = color;
            GUI.Label(r, text, st);

            GUI.color = old;
        }

        /// <summary>단색 사각형</summary>
        public static void Fill(Rect r, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }

        /// <summary>반투명 패널 배경</summary>
        public static void Panel(Rect r, float alpha = 0.55f)
        {
            Fill(r, new Color(0.05f, 0.07f, 0.1f, alpha));
            Fill(new Rect(r.x, r.y, r.width, 2f), new Color(1f, 0.82f, 0.35f, alpha + 0.2f));
        }

        /// <summary>게이지 막대 (0~1)</summary>
        public static void Bar(Rect r, float value01, Color fill, Color back)
        {
            Fill(r, back);
            Fill(new Rect(r.x + 2, r.y + 2, (r.width - 4) * Mathf.Clamp01(value01), r.height - 4), fill);
        }

        /// <summary>사각형 테두리</summary>
        public static void Border(Rect r, float thickness, Color color)
        {
            Fill(new Rect(r.x, r.y, r.width, thickness), color);
            Fill(new Rect(r.x, r.yMax - thickness, r.width, thickness), color);
            Fill(new Rect(r.x, r.y, thickness, r.height), color);
            Fill(new Rect(r.xMax - thickness, r.y, thickness, r.height), color);
        }

        /// <summary>월드 좌표 → GUI 좌표. 카메라 뒤에 있으면 false</summary>
        public static bool WorldToGUI(Camera cam, Vector3 world, out Vector2 gui)
        {
            gui = Vector2.zero;
            if (cam == null) return false;
            Vector3 sp = cam.WorldToScreenPoint(world);
            if (sp.z < 0.1f) return false;
            float s = Scale;
            gui = new Vector2(sp.x / s, (Screen.height - sp.y) / s);
            return true;
        }

        /// <summary>초 → "mm:ss.f" 형식</summary>
        public static string FormatTime(float seconds)
        {
            if (seconds < 0f) seconds = 0f;
            int m = (int)(seconds / 60f);
            float s = seconds - m * 60f;
            return string.Format("{0:00}:{1:00.0}", m, s);
        }
    }
}
