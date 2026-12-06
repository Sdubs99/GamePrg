using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [보너스] 시연용 무적 치트 (F3 키).
    /// 발표 시연 중 죽지 않고 기능을 보여주기 위한 테스트 기능입니다. (점수 30개에는 포함하지 않음)
    /// 켜져 있는 동안 매 프레임 Damageable.isInvulnerable = true 로 유지합니다.
    /// </summary>
    public class GodModeCheat : MonoBehaviour
    {
        public bool Enabled { get; private set; }

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F3) && M.InGameplay && Time.timeScale > 0f)
            {
                Enabled = !Enabled;
                M.Sfx.Play(SfxType.Click);
                M.Toast(Enabled ? "GOD MODE ON" : "GOD MODE OFF", new Color(0.9f, 0.6f, 1f));
                if (!Enabled && M.PlayerHealth != null) M.PlayerHealth.isInvulnerable = false;
            }

            if (Enabled && M.InGameplay && M.PlayerHealth != null && M.PlayerHealth.currentHitPoints > 0)
                M.PlayerHealth.isInvulnerable = true;
        }

        void OnGUI()
        {
            if (!Enabled || !M.InGameplay || M.IsBlocked) return;
            UpgradeGUI.Begin();
            UpgradeGUI.Label(new Rect(30f, 1080f - 50f, 300f, 30f), "GOD MODE [F3]", 18, new Color(0.9f, 0.6f, 1f));
        }
    }
}
