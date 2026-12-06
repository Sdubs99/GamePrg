using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #14] 스태미나 시스템.
    /// 달리기(#13)와 대시(#16)에 쓰이는 기력 게이지입니다.
    /// 사용하지 않으면 0.8초 뒤부터 다시 차오르고, 화면 아래 가운데에 게이지가 표시됩니다.
    /// 게이지가 바닥나면 잠시 빨간색으로 깜빡이며 다 찰 때까지 다시 쓸 수 없습니다(과열).
    /// </summary>
    public class StaminaSystem : MonoBehaviour
    {
        public float max = 100f;
        public float regenPerSecond = 28f;
        public float regenDelay = 0.8f;

        public float Current { get; private set; }
        public bool Exhausted { get; private set; }

        float m_LastUse = -10f;
        float m_ShowUntil;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            Current = max;
            M.StageStarted += OnStageStarted;
        }

        void OnDisable()
        {
            if (M != null) M.StageStarted -= OnStageStarted;
        }

        void OnStageStarted(PlayerController pc)
        {
            Current = max;
            Exhausted = false;
        }

        /// <summary>amount만큼 사용 시도. 부족하면 false</summary>
        public bool TryUse(float amount)
        {
            if (Exhausted || Current < amount) return false;
            Use(amount);
            return true;
        }

        /// <summary>달리기처럼 매 프레임 조금씩 사용</summary>
        public bool Drain(float amountPerSecond)
        {
            if (Exhausted || Current <= 0f) return false;
            Use(amountPerSecond * Time.deltaTime);
            return true;
        }

        void Use(float amount)
        {
            Current = Mathf.Max(0f, Current - amount);
            m_LastUse = Time.time;
            m_ShowUntil = Time.time + 2f;
            if (Current <= 0f)
            {
                Exhausted = true;
                M.Toast("OUT OF STAMINA", new Color(1f, 0.5f, 0.4f));
            }
        }

        void Update()
        {
            if (Time.time - m_LastUse > regenDelay && Current < max)
            {
                Current = Mathf.Min(max, Current + regenPerSecond * Time.deltaTime);
                m_ShowUntil = Time.time + 1f;
            }
            if (Exhausted && Current >= max) Exhausted = false;
        }

        void OnGUI()
        {
            if (!M.InGameplay || M.IsBlocked) return;
            if (Time.time > m_ShowUntil && Current >= max) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            Rect r = new Rect(w * 0.5f - 160f, 1080f - 120f, 320f, 18f);

            Color fill = new Color(0.35f, 0.9f, 1f);
            if (Exhausted)
                fill = Color.Lerp(new Color(1f, 0.25f, 0.2f), new Color(0.6f, 0.1f, 0.1f), Mathf.PingPong(Time.time * 4f, 1f));
            else if (Current < 25f)
                fill = new Color(1f, 0.75f, 0.2f);

            UpgradeGUI.Bar(r, Current / max, fill, new Color(0f, 0f, 0f, 0.55f));
            UpgradeGUI.Label(new Rect(r.x, r.y - 24f, r.width, 22f), Exhausted ? "STAMINA - RECOVERING" : "STAMINA", 16, new Color(1f, 1f, 1f, 0.85f), TextAnchor.MiddleCenter);

            DashAbility dash = GetComponent<DashAbility>();
            if (dash != null && dash.CooldownRemaining01 > 0f)
            {
                Rect d = new Rect(r.x, r.yMax + 6f, r.width, 6f);
                UpgradeGUI.Bar(d, 1f - dash.CooldownRemaining01, new Color(1f, 1f, 1f, 0.8f), new Color(0f, 0f, 0f, 0.4f));
            }
        }
    }
}
