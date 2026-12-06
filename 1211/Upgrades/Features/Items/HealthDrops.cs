using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #18] 회복 아이템 드롭.
    /// 적을 처치하면 일정 확률로 그 자리에 회복 구슬(HeartPickup)이 떨어집니다.
    /// 확률은 난이도에 따라 다릅니다 (쉬움 60% / 보통 40% / 어려움 25%). 보스는 항상 떨어뜨립니다.
    /// </summary>
    public class HealthDrops : MonoBehaviour
    {
        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.EnemyKilled += OnEnemyKilled;
        }

        void OnDisable()
        {
            if (M != null) M.EnemyKilled -= OnEnemyKilled;
        }

        float Chance
        {
            get
            {
                switch (M.CurrentDifficulty)
                {
                    case Difficulty.Easy: return 0.6f;
                    case Difficulty.Hard: return 0.25f;
                    default: return 0.4f;
                }
            }
        }

        void OnEnemyKilled(Damageable d)
        {
            EnemyTracker.Target t = M.Tracker.Find(d);
            bool boss = t != null && t.isBoss;
            if (boss || Random.value < Chance)
                HeartPickup.Spawn(d.transform.position + Vector3.up * 1f);
        }
    }
}
