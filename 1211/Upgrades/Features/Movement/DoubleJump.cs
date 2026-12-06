using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #15] 더블 점프 (공중에서 Space 한 번 더).
    /// 원본은 땅에 있을 때만 점프할 수 있었습니다.
    /// 공중에서 점프 키를 다시 누르면 PlayerController의 수직 속도(m_VerticalSpeed)를
    /// 점프 속도로 다시 설정해서 한 번 더 뛰어오릅니다. 착지하면 다시 사용할 수 있습니다.
    /// 사용할 때 발밑에 파란 링 이펙트가 퍼집니다.
    /// </summary>
    public class DoubleJump : MonoBehaviour
    {
        public int extraJumps = 1;
        public float jumpMultiplier = 0.95f;

        int m_Used;
        float m_AirTime;
        Vector3 m_RingPos;
        float m_RingTime = -10f;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void Update()
        {
            if (!M.InGameplay || !PlayerReflection.Available) return;

            bool grounded = PlayerReflection.IsGrounded(M.Player);
            if (grounded)
            {
                m_Used = 0;
                m_AirTime = 0f;
                return;
            }

            m_AirTime += Time.deltaTime;

            // 점프 직후 같은 입력이 두 번 처리되지 않도록 0.12초 이후부터 허용
            if (M.PlayerCanAct && m_AirTime > 0.12f && m_Used < extraJumps && Input.GetButtonDown("Jump"))
            {
                m_Used++;
                PlayerReflection.SetVerticalSpeed(M.Player, M.Player.jumpSpeed * jumpMultiplier);
                m_RingPos = M.Player.transform.position;
                m_RingTime = Time.time;
                M.Sfx.Play(SfxType.DoubleJump);
            }
        }

        // 발밑 링 이펙트 (화면에 원 모양 점들을 그림)
        void OnGUI()
        {
            float age = Time.time - m_RingTime;
            if (age > 0.4f || !M.InGameplay || M.IsBlocked) return;

            Camera cam = UpgradeManager.ViewCamera;
            UpgradeGUI.Begin();
            float radius = 0.4f + age * 3f;
            Color c = new Color(0.5f, 0.9f, 1f, 1f - age / 0.4f);
            for (int i = 0; i < 24; i++)
            {
                float a = i / 24f * Mathf.PI * 2f;
                Vector3 p = m_RingPos + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius;
                Vector2 g;
                if (UpgradeGUI.WorldToGUI(cam, p, out g))
                    UpgradeGUI.Fill(new Rect(g.x - 3f, g.y - 3f, 6f, 6f), c);
            }
        }
    }
}
