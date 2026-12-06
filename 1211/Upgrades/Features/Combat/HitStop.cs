using System.Collections;
using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #22] 히트스톱(처치 순간 슬로모션).
    /// 적을 처치하는 순간 Time.timeScale(게임 시간 배속)을 0.15초 동안 0.15로 낮춰
    /// "탁!" 하고 멈추는 듯한 타격감을 줍니다. 보스 처치 때는 더 길게(0.6초) 멈춥니다.
    /// 일시정지 메뉴(timeScale = 0)와 충돌하지 않도록, 내가 바꾼 값일 때만 되돌립니다.
    /// </summary>
    public class HitStop : MonoBehaviour
    {
        public float slowScale = 0.15f;

        Coroutine m_Routine;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.EnemyKilled += OnKilled;
        }

        void OnDisable()
        {
            if (M != null) M.EnemyKilled -= OnKilled;
            if (Time.timeScale > 0f && Time.timeScale < 1f && Mathf.Approximately(Time.timeScale, slowScale))
                Time.timeScale = 1f;
        }

        void OnKilled(Damageable d)
        {
            if (Time.timeScale < 0.99f) return; // 이미 느려져 있거나 일시정지 중이면 무시
            EnemyTracker.Target t = M.Tracker.Find(d);
            float duration = (t != null && t.isBoss) ? 0.6f : 0.15f;
            if (m_Routine != null) StopCoroutine(m_Routine);
            m_Routine = StartCoroutine(Stop(duration));
        }

        IEnumerator Stop(float duration)
        {
            Time.timeScale = slowScale;
            yield return new WaitForSecondsRealtime(duration);
            if (Mathf.Approximately(Time.timeScale, slowScale))
                Time.timeScale = 1f;
            m_Routine = null;
        }
    }
}
