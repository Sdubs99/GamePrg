using System.Reflection;
using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// 원본 PlayerController 안의 protected 변수(m_VerticalSpeed, m_IsGrounded)에 접근하는 도구.
    /// 리플렉션(Reflection): 코드 실행 중에 클래스 내부 변수를 이름으로 찾아 읽고 쓰는 C# 기능.
    /// 원본 PlayerController.cs 파일을 고치지 않고 더블 점프(#15)를 넣기 위해 사용합니다.
    /// </summary>
    public static class PlayerReflection
    {
        const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        static readonly FieldInfo s_VerticalSpeed = typeof(PlayerController).GetField("m_VerticalSpeed", Flags);
        static readonly FieldInfo s_IsGrounded = typeof(PlayerController).GetField("m_IsGrounded", Flags);

        public static bool Available
        {
            get { return s_VerticalSpeed != null && s_IsGrounded != null; }
        }

        public static bool IsGrounded(PlayerController pc)
        {
            if (s_IsGrounded == null) return true;
            return (bool)s_IsGrounded.GetValue(pc);
        }

        public static void SetVerticalSpeed(PlayerController pc, float speed)
        {
            if (s_VerticalSpeed != null) s_VerticalSpeed.SetValue(pc, speed);
        }

        public static float GetVerticalSpeed(PlayerController pc)
        {
            if (s_VerticalSpeed == null) return 0f;
            return (float)s_VerticalSpeed.GetValue(pc);
        }
    }
}
