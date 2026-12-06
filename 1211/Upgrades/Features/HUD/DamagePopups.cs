using System.Collections.Generic;
using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #6] 데미지 숫자 팝업.
    /// 적을 때리면 적 머리 위로 데미지 숫자가 튀어 올랐다가 사라집니다.
    /// 처치한 공격은 "KO!"와 함께 더 크게 표시됩니다.
    /// (월드 좌표를 화면 좌표로 바꾸는 Camera.WorldToScreenPoint 사용)
    /// </summary>
    public class DamagePopups : MonoBehaviour
    {
        class Popup
        {
            public Vector3 world;
            public string text;
            public Color color;
            public float start;
            public float size;
            public float drift;
        }

        const float Life = 0.9f;
        readonly List<Popup> m_Popups = new List<Popup>();

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.EnemyHit += OnEnemyHit;
            M.EnemyKilled += OnEnemyKilled;
            M.StageStarted += OnStageStarted;
        }

        void OnDisable()
        {
            if (M == null) return;
            M.EnemyHit -= OnEnemyHit;
            M.EnemyKilled -= OnEnemyKilled;
            M.StageStarted -= OnStageStarted;
        }

        void OnStageStarted(PlayerController pc)
        {
            m_Popups.Clear();
        }

        Vector3 HeadOf(Damageable d)
        {
            EnemyTracker.Target t = M.Tracker.Find(d);
            return t != null ? t.HeadPosition : d.transform.position + Vector3.up * 2f;
        }

        void OnEnemyHit(Damageable d, int damage)
        {
            Add(HeadOf(d), damage.ToString(), new Color(1f, 0.95f, 0.5f), 34f);
        }

        void OnEnemyKilled(Damageable d)
        {
            Add(HeadOf(d) + Vector3.up * 0.4f, "KO!", new Color(1f, 0.35f, 0.25f), 46f);
        }

        void Add(Vector3 world, string text, Color color, float size)
        {
            m_Popups.Add(new Popup
            {
                world = world,
                text = text,
                color = color,
                start = Time.unscaledTime,
                size = size,
                drift = Random.Range(-30f, 30f)
            });
        }

        void Update()
        {
            for (int i = m_Popups.Count - 1; i >= 0; i--)
                if (Time.unscaledTime - m_Popups[i].start > Life) m_Popups.RemoveAt(i);
        }

        void OnGUI()
        {
            if (!M.InGameplay || M.IsBlocked || m_Popups.Count == 0) return;

            Camera cam = UpgradeManager.ViewCamera;
            UpgradeGUI.Begin();
            for (int i = 0; i < m_Popups.Count; i++)
            {
                Popup p = m_Popups[i];
                Vector2 g;
                if (!UpgradeGUI.WorldToGUI(cam, p.world, out g)) continue;

                float k = (Time.unscaledTime - p.start) / Life;
                float rise = k * 70f;
                float scale = k < 0.15f ? Mathf.Lerp(1.6f, 1f, k / 0.15f) : 1f;
                Color c = p.color;
                c.a = 1f - Mathf.Clamp01((k - 0.6f) / 0.4f);
                int size = Mathf.RoundToInt(p.size * scale);
                UpgradeGUI.Label(new Rect(g.x - 100f + p.drift * k, g.y - 40f - rise, 200f, 60f), p.text, size, c, TextAnchor.MiddleCenter);
            }
        }
    }
}
