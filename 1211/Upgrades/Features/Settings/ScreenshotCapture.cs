using System;
using System.IO;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #30] 스크린샷 (F12 키).
    /// 현재 게임 화면을 PNG 파일로 저장합니다.
    ///  - 에디터에서 실행: 프로젝트 폴더 안의 "Screenshots" 폴더
    ///  - 빌드(exe)로 실행: exe 파일 옆의 "Screenshots" 폴더
    /// 찍는 순간 화면이 하얗게 번쩍이고 "SCREENSHOT SAVED" 알림이 뜹니다.
    /// </summary>
    public class ScreenshotCapture : MonoBehaviour
    {
        float m_FlashTime = -10f;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        public static string Folder
        {
            get
            {
                // Application.dataPath = 에디터에선 Assets 폴더, 빌드에선 게임이름_Data 폴더 → 한 단계 위로
                string root = Directory.GetParent(Application.dataPath).FullName;
                return Path.Combine(root, "Screenshots");
            }
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F12))
                Capture();
        }

        void Capture()
        {
            try
            {
                Directory.CreateDirectory(Folder);
                string file = "Screenshot_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
                string path = Path.Combine(Folder, file);
                ScreenCapture.CaptureScreenshot(path);
                m_FlashTime = Time.unscaledTime;
                M.Sfx.Play(SfxType.Click, 1.5f);
                M.Toast("SCREENSHOT SAVED: " + file, new Color(0.7f, 0.9f, 1f));
                Debug.Log("[Upgrades] Screenshot saved to " + path);
            }
            catch (Exception e)
            {
                M.Toast("SCREENSHOT FAILED", new Color(1f, 0.4f, 0.4f));
                Debug.LogWarning("[Upgrades] Screenshot failed: " + e.Message);
            }
        }

        void OnGUI()
        {
            // 스크린샷이 찍힌 "다음" 프레임부터 번쩍임 (번쩍임이 사진에 찍히지 않도록)
            float age = Time.unscaledTime - m_FlashTime;
            if (age < 0.05f || age > 0.35f) return;
            UpgradeGUI.Begin();
            UpgradeGUI.Fill(new Rect(0f, 0f, UpgradeGUI.Width, 1080f), new Color(1f, 1f, 1f, 0.6f * (1f - age / 0.35f)));
        }
    }
}
