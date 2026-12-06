using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #16] 대시 (Q 또는 마우스 오른쪽 버튼).
    /// 누르는 순간 입력한 방향(입력이 없으면 바라보는 방향)으로 0.2초 동안 빠르게 돌진합니다.
    /// 대시 중에는 무적이라 적의 공격을 피할 수 있습니다.
    /// 스태미나(#14) 30을 쓰고, 1초의 재사용 대기시간(쿨다운)이 있습니다.
    /// CharacterController.Move()로 직접 이동시키므로 벽은 통과하지 않습니다.
    /// </summary>
    public class DashAbility : MonoBehaviour
    {
        public float dashSpeed = 22f;
        public float dashTime = 0.2f;
        public float cooldown = 1f;
        public float staminaCost = 30f;

        float m_DashEnd = -10f;
        float m_LastDash = -10f;
        Vector3 m_Dir;
        StaminaSystem m_Stamina;

        public bool IsDashing { get { return Time.time < m_DashEnd; } }

        public float CooldownRemaining01
        {
            get { return Mathf.Clamp01(1f - (Time.time - m_LastDash) / cooldown); }
        }

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void Start()
        {
            m_Stamina = GetComponent<StaminaSystem>();
        }

        void Update()
        {
            if (!M.InGameplay) return;

            bool pressed = Input.GetKeyDown(KeyCode.Q) || Input.GetMouseButtonDown(1);
            if (pressed && M.PlayerCanAct && !IsDashing && Time.time - m_LastDash >= cooldown)
            {
                if (m_Stamina == null || m_Stamina.TryUse(staminaCost))
                    StartDash();
                else
                    M.Toast("NOT ENOUGH STAMINA", new Color(1f, 0.6f, 0.4f));
            }

            if (IsDashing && M.PlayerCC != null && M.PlayerCC.enabled)
            {
                // 대시 동안 계속 무적 유지
                if (M.PlayerHealth != null) M.PlayerHealth.isInvulnerable = true;

                float k = 1f - (m_DashEnd - Time.time) / dashTime;   // 0→1
                float speed = dashSpeed * (1f - k * 0.6f);           // 점점 감속
                M.PlayerCC.Move(m_Dir * speed * Time.deltaTime);
            }
        }

        void StartDash()
        {
            // 카메라 기준 입력 방향 계산
            Vector3 dir = M.Player.transform.forward;
            Camera cam = UpgradeManager.ViewCamera;
            Vector2 input = PlayerInput.Instance != null ? PlayerInput.Instance.MoveInput : Vector2.zero;
            if (cam != null && input.sqrMagnitude > 0.04f)
            {
                Vector3 f = cam.transform.forward; f.y = 0f; f.Normalize();
                Vector3 r = cam.transform.right; r.y = 0f; r.Normalize();
                dir = (f * input.y + r * input.x).normalized;
            }
            dir.y = 0f;
            m_Dir = dir.normalized;

            M.Player.transform.rotation = Quaternion.LookRotation(m_Dir);
            m_DashEnd = Time.time + dashTime;
            m_LastDash = Time.time;
            M.Sfx.Play(SfxType.Dash);
        }

        // 대시 중 화면 가장자리에 하얀 속도선 느낌
        void OnGUI()
        {
            if (!IsDashing || M.IsBlocked) return;
            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            float a = Mathf.Clamp01((m_DashEnd - Time.time) / dashTime) * 0.35f;
            for (int i = 0; i < 14; i++)
            {
                float y = (i * 137f + Time.time * 4000f) % 1080f;
                float len = 120f + (i % 3) * 80f;
                UpgradeGUI.Fill(new Rect(0f, y, len, 3f), new Color(1f, 1f, 1f, a));
                UpgradeGUI.Fill(new Rect(w - len, (y + 540f) % 1080f, len, 3f), new Color(1f, 1f, 1f, a));
            }
        }
    }
}
