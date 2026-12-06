using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #13] 달리기 (Left Shift 누르고 이동).
    /// 원본 Ellen의 이동은 애니메이션의 루트 모션(Root Motion: 애니메이션이 캐릭터를 실제로 움직이는 방식)으로 처리됩니다.
    /// 그래서 이동 속도 숫자를 바꾸는 대신 Animator.speed(애니메이션 재생 속도)를 1.45배로 올려
    /// 걷는 동작 자체를 빠르게 만들어 실제 이동 속도가 빨라지도록 했습니다.
    /// 달리는 동안 스태미나(#14)를 초당 22씩 소모합니다.
    /// </summary>
    public class SprintAbility : MonoBehaviour
    {
        public float sprintAnimSpeed = 1.45f;
        public float staminaPerSecond = 22f;

        public bool IsSprinting { get; private set; }

        StaminaSystem m_Stamina;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void Start()
        {
            m_Stamina = GetComponent<StaminaSystem>();
        }

        void Update()
        {
            bool want = false;
            if (M.PlayerCanAct && M.PlayerCC != null)
            {
                bool moving = PlayerInput.Instance != null && PlayerInput.Instance.MoveInput.sqrMagnitude > 0.04f;
                want = Input.GetKey(KeyCode.LeftShift) && moving && M.PlayerCC.isGrounded;
            }

            if (want && m_Stamina != null && m_Stamina.Drain(staminaPerSecond))
            {
                IsSprinting = true;
                if (M.PlayerAnimator != null) M.PlayerAnimator.speed = sprintAnimSpeed;
            }
            else if (IsSprinting)
            {
                IsSprinting = false;
                if (M.PlayerAnimator != null) M.PlayerAnimator.speed = 1f;
            }
        }

        void OnGUI()
        {
            if (!IsSprinting || M.IsBlocked) return;
            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            UpgradeGUI.Label(new Rect(w * 0.5f - 160f, 1080f - 175f, 320f, 30f), ">> SPRINT >>", 20, new Color(0.6f, 0.95f, 1f, 0.9f), TextAnchor.MiddleCenter);
        }
    }
}
