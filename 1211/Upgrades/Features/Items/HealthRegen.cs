using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #17] 자동 체력 회복.
    /// 일정 시간 동안 공격받지 않으면 5초마다 하트 1칸씩 자동으로 회복됩니다.
    /// 회복 시작까지 걸리는 시간은 난이도(#28)에 따라 다릅니다 (쉬움 5초 / 보통 8초 / 어려움 회복 없음).
    /// 원본 Damageable에는 1칸 회복 기능이 없어서 DamageableHealExtension.cs로 추가했습니다.
    /// </summary>
    public class HealthRegen : MonoBehaviour
    {
        public float tickInterval = 5f;

        float m_LastTick;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        public float DelayForDifficulty
        {
            get
            {
                switch (M.CurrentDifficulty)
                {
                    case Difficulty.Easy: return 5f;
                    case Difficulty.Hard: return -1f; // 회복 없음
                    default: return 8f;
                }
            }
        }

        void Update()
        {
            if (!M.PlayerCanAct) return;

            float delay = DelayForDifficulty;
            if (delay < 0f) return;

            var hp = M.PlayerHealth;
            if (hp.currentHitPoints >= hp.maxHitPoints) { m_LastTick = Time.time; return; }

            if (Time.time - M.LastPlayerDamageTime < delay) { m_LastTick = Time.time; return; }

            if (Time.time - m_LastTick >= tickInterval)
            {
                m_LastTick = Time.time;
                if (M.HealPlayer(1))
                {
                    M.Sfx.Play(SfxType.Heal, 0.7f);
                    M.Toast("+1 HP  (REGEN)", new Color(0.4f, 1f, 0.5f));
                }
            }
        }
    }
}
