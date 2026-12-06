using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #2] 플레이 타이머.
    /// 화면 위쪽 가운데에 현재 스테이지 플레이 시간을 표시합니다.
    /// 일시정지·컷신·사망 중에는 시간이 멈춥니다 (UpgradeManager.StageTime).
    /// </summary>
    public class PlayTimerHUD : MonoBehaviour
    {
        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnGUI()
        {
            if (!M.InGameplay || M.IsBlocked) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            Rect panel = new Rect(w * 0.5f - 110f, 20f, 220f, 64f);
            UpgradeGUI.Panel(panel);
            UpgradeGUI.Label(new Rect(panel.x, panel.y + 4f, panel.width, 20f), "TIME", 16, new Color(1f, 0.85f, 0.4f), TextAnchor.UpperCenter);
            UpgradeGUI.Label(new Rect(panel.x, panel.y + 20f, panel.width, 40f), UpgradeGUI.FormatTime(M.StageTime), 32, Color.white, TextAnchor.UpperCenter);
        }
    }
}
