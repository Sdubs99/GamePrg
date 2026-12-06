using UnityEngine;

namespace Gamekit3D
{
    /// <summary>
    /// 원본 Damageable(체력 시스템)에 "회복" 기능을 덧붙이는 파일.
    /// 원본 Damageable은 partial class(여러 파일로 나눠 쓸 수 있는 클래스)라서
    /// 원본 코드를 건드리지 않고도 이렇게 함수를 추가할 수 있습니다.
    /// (원본에는 "전부 회복(ResetDamage)"만 있고 "1칸 회복"은 없었음)
    /// </summary>
    public partial class Damageable
    {
        /// <summary>체력을 amount만큼 회복. 죽었거나 이미 가득 차 있으면 false</summary>
        public bool UpgradeHeal(int amount)
        {
            if (currentHitPoints <= 0 || currentHitPoints >= maxHitPoints)
                return false;

            currentHitPoints = Mathf.Min(maxHitPoints, currentHitPoints + amount);
            return true;
        }
    }
}
