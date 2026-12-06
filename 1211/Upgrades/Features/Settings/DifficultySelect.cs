using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #28] 난이도 선택 (F2 키, 타이틀 화면과 게임 중 모두 가능).
    ///  - EASY  : 공격력 2배, 5초 후 자동 회복, 회복 아이템 60%, 점수 x0.8
    ///  - NORMAL: 공격력 1, 8초 후 자동 회복, 회복 아이템 40%, 점수 x1
    ///  - HARD  : 공격력 1, 자동 회복 없음, 회복 아이템 25%, 피격 후 무적시간 절반, 점수 x1.5
    /// 선택한 난이도는 저장되어 다음 실행 때도 유지됩니다.
    /// 공격력은 원본 MeleeWeapon.damage, 무적시간은 Damageable.invulnerabiltyTime 값을 바꿔서 적용합니다.
    /// </summary>
    public class DifficultySelect : MonoBehaviour
    {
        float m_OriginalInvulnTime = -1f;
        Damageable m_InvulnOwner;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.StageStarted += OnStageStarted;
            M.DifficultyChanged += OnDifficultyChanged;
        }

        void OnDisable()
        {
            if (M == null) return;
            M.StageStarted -= OnStageStarted;
            M.DifficultyChanged -= OnDifficultyChanged;
        }

        void OnStageStarted(PlayerController pc)
        {
            Apply();
        }

        void OnDifficultyChanged(Difficulty d)
        {
            Apply();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F2) && Time.timeScale > 0f)
            {
                Difficulty next = (Difficulty)(((int)M.CurrentDifficulty + 1) % 3);
                M.SetDifficulty(next);
                M.Sfx.Play(SfxType.Click);
                M.Toast("DIFFICULTY: " + next.ToString().ToUpper(), ColorFor(next));
            }
        }

        public static Color ColorFor(Difficulty d)
        {
            switch (d)
            {
                case Difficulty.Easy: return new Color(0.4f, 1f, 0.5f);
                case Difficulty.Hard: return new Color(1f, 0.35f, 0.3f);
                default: return new Color(1f, 0.85f, 0.4f);
            }
        }

        void Apply()
        {
            if (!M.InGameplay) return;

            // 공격력
            if (M.Player.meleeWeapon != null)
                M.Player.meleeWeapon.damage = M.CurrentDifficulty == Difficulty.Easy ? 2 : 1;

            // 피격 후 무적시간
            Damageable hp = M.PlayerHealth;
            if (hp != null)
            {
                if (m_InvulnOwner != hp)
                {
                    m_InvulnOwner = hp;
                    m_OriginalInvulnTime = hp.invulnerabiltyTime;
                }
                hp.invulnerabiltyTime = M.CurrentDifficulty == Difficulty.Hard ? m_OriginalInvulnTime * 0.5f : m_OriginalInvulnTime;
            }
        }

        void OnGUI()
        {
            if (!M.InGameplay || M.IsBlocked) return;
            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            UpgradeGUI.Label(new Rect(w - 300f, 206f, 280f, 26f), M.CurrentDifficulty.ToString().ToUpper() + "  [F2]", 18,
                ColorFor(M.CurrentDifficulty), TextAnchor.MiddleRight);
        }
    }
}
