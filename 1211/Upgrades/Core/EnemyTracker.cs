using System.Collections.Generic;
using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// 씬 안의 모든 Damageable(체력이 있는 것: 적, 부서지는 상자 등)을 찾아서
    /// "맞았다 / 죽었다"를 UpgradeManager에 알려주는 스크립트.
    /// 원본 Damageable의 UnityEvent(OnReceiveDamage, OnDeath)에 리스너를 붙이는 방식이라
    /// 원본 적 코드를 수정하지 않아도 됩니다.
    /// </summary>
    public class EnemyTracker : MonoBehaviour
    {
        public class Target
        {
            public Damageable damageable;
            public bool isEnemy;     // 적이면 true, 상자 같은 물체면 false
            public bool isBoss;      // Grenadier(보스급 적)
            public int lastHp;
            public float lastHitTime = -999f;
            public bool dead;
            public Collider collider;

            public Vector3 HeadPosition
            {
                get
                {
                    if (collider != null) return new Vector3(collider.bounds.center.x, collider.bounds.max.y + 0.4f, collider.bounds.center.z);
                    return damageable.transform.position + Vector3.up * 2f;
                }
            }
        }

        readonly List<Target> m_Targets = new List<Target>();
        readonly HashSet<Damageable> m_Known = new HashSet<Damageable>();
        float m_NextScan;

        public List<Target> Targets { get { return m_Targets; } }

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.StageStarted += OnStageStarted;
        }

        void OnDisable()
        {
            if (M != null) M.StageStarted -= OnStageStarted;
        }

        void OnStageStarted(PlayerController pc)
        {
            m_Targets.Clear();
            m_Known.Clear();
            m_NextScan = 0f;
        }

        void Update()
        {
            // 파괴된 대상 정리
            for (int i = m_Targets.Count - 1; i >= 0; i--)
            {
                if (m_Targets[i].damageable == null) m_Targets.RemoveAt(i);
            }

            if (!M.InGameplay) return;

            // 1초마다 새로 생긴 Damageable이 있는지 확인
            if (Time.unscaledTime >= m_NextScan)
            {
                m_NextScan = Time.unscaledTime + 1f;
                Scan();
            }
        }

        void Scan()
        {
            Damageable[] all = Resources.FindObjectsOfTypeAll<Damageable>();
            for (int i = 0; i < all.Length; i++)
            {
                Damageable d = all[i];
                if (d == null || !d.gameObject.scene.IsValid()) continue; // 프리팹 원본(에셋)은 제외
                if (m_Known.Contains(d)) continue;
                if (d.GetComponent<PlayerController>() != null) continue; // 플레이어 제외

                m_Known.Add(d);
                Register(d);
            }
        }

        void Register(Damageable d)
        {
            Target t = new Target();
            t.damageable = d;
            t.isEnemy = d.GetComponentInParent<EnemyController>() != null || d.GetComponentInChildren<EnemyController>() != null;
            t.isBoss = d.GetComponentInParent<GrenadierBehaviour>() != null || d.GetComponentInChildren<GrenadierBehaviour>() != null;
            t.lastHp = d.currentHitPoints > 0 ? d.currentHitPoints : d.maxHitPoints;
            t.collider = d.GetComponent<Collider>();
            m_Targets.Add(t);

            d.OnReceiveDamage.AddListener(() => OnHit(t, false));
            d.OnDeath.AddListener(() => OnHit(t, true));
            d.OnResetDamage.AddListener(() => { t.lastHp = d.maxHitPoints; t.dead = false; });
        }

        void OnHit(Target t, bool killed)
        {
            if (t.damageable == null) return;

            int now = Mathf.Max(0, t.damageable.currentHitPoints);
            int damage = Mathf.Max(1, t.lastHp - now);
            t.lastHp = now;
            t.lastHitTime = Time.time;

            if (t.isEnemy)
            {
                M.ReportEnemyHit(t.damageable, damage);
                if (killed && !t.dead)
                {
                    t.dead = true;
                    M.ReportEnemyKilled(t.damageable);
                }
            }
            else if (killed && !t.dead)
            {
                t.dead = true;
                M.ReportObjectDestroyed(t.damageable);
            }
        }

        public Target Find(Damageable d)
        {
            for (int i = 0; i < m_Targets.Count; i++)
                if (m_Targets[i].damageable == d) return m_Targets[i];
            return null;
        }

        /// <summary>살아있는 적 목록 (미니맵 등에서 사용)</summary>
        public IEnumerable<Target> AliveEnemies()
        {
            for (int i = 0; i < m_Targets.Count; i++)
            {
                Target t = m_Targets[i];
                if (t.isEnemy && !t.dead && t.damageable != null && t.damageable.gameObject.activeInHierarchy && t.damageable.currentHitPoints > 0)
                    yield return t;
            }
        }
    }
}
