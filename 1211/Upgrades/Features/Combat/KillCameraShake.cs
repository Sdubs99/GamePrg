using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #23] 처치·파괴 시 카메라 흔들림.
    /// 원본에는 "플레이어가 맞을 때"만 카메라가 흔들렸습니다.
    /// 원본의 CameraShake.Shake() 함수를 재사용해서 적 처치(강하게), 상자 파괴(약하게) 때도 흔들리게 했습니다.
    /// </summary>
    public class KillCameraShake : MonoBehaviour
    {
        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.EnemyKilled += OnKilled;
            M.ObjectDestroyed += OnDestroyed;
        }

        void OnDisable()
        {
            if (M == null) return;
            M.EnemyKilled -= OnKilled;
            M.ObjectDestroyed -= OnDestroyed;
        }

        void OnKilled(Damageable d)
        {
            EnemyTracker.Target t = M.Tracker.Find(d);
            bool boss = t != null && t.isBoss;
            CameraShake.Shake(boss ? 0.25f : 0.1f, boss ? 0.8f : 0.3f);
            M.Sfx.Play(SfxType.Kill);
        }

        void OnDestroyed(Damageable d)
        {
            CameraShake.Shake(0.04f, 0.15f);
        }
    }
}
