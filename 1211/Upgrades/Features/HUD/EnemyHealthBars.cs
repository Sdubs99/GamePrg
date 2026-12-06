using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #7] 적 체력바.
    /// 공격을 받은 적의 머리 위에 체력바를 4초 동안 표시합니다.
    /// 원본 게임에는 적 체력을 확인할 방법이 없었습니다.
    /// 깎인 체력은 흰색으로 잠깐 남았다가 줄어드는 "잔상" 효과가 있습니다.
    /// </summary>
    public class EnemyHealthBars : MonoBehaviour
    {
        const float ShowTime = 4f;
        const float MaxDistance = 35f;

        readonly System.Collections.Generic.Dictionary<EnemyTracker.Target, float> m_Ghost =
            new System.Collections.Generic.Dictionary<EnemyTracker.Target, float>();

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnGUI()
        {
            if (!M.InGameplay || M.IsBlocked) return;

            Camera cam = UpgradeManager.ViewCamera;
            if (cam == null) return;

            UpgradeGUI.Begin();
            foreach (EnemyTracker.Target t in M.Tracker.AliveEnemies())
            {
                float since = Time.time - t.lastHitTime;
                if (since > ShowTime) continue;

                Vector3 head = t.HeadPosition;
                if ((head - cam.transform.position).sqrMagnitude > MaxDistance * MaxDistance) continue;

                Vector2 g;
                if (!UpgradeGUI.WorldToGUI(cam, head, out g)) continue;

                float max = Mathf.Max(1, t.damageable.maxHitPoints);
                float hp = t.damageable.currentHitPoints / max;

                float ghost;
                if (!m_Ghost.TryGetValue(t, out ghost) || ghost < hp) ghost = hp;
                if (Event.current.type == EventType.Repaint)
                    ghost = Mathf.MoveTowards(ghost, hp, Time.unscaledDeltaTime * 0.8f);
                m_Ghost[t] = ghost;

                float alpha = Mathf.Clamp01((ShowTime - since) / 0.5f);
                float bw = t.isBoss ? 160f : 90f;
                Rect r = new Rect(g.x - bw * 0.5f, g.y - 14f, bw, 12f);

                UpgradeGUI.Fill(r, new Color(0f, 0f, 0f, 0.7f * alpha));
                Rect inner = new Rect(r.x + 2f, r.y + 2f, r.width - 4f, r.height - 4f);
                UpgradeGUI.Fill(new Rect(inner.x, inner.y, inner.width * ghost, inner.height), new Color(1f, 1f, 1f, 0.8f * alpha));
                Color hpColor = Color.Lerp(new Color(1f, 0.2f, 0.2f), new Color(0.3f, 1f, 0.3f), hp);
                hpColor.a = alpha;
                UpgradeGUI.Fill(new Rect(inner.x, inner.y, inner.width * hp, inner.height), hpColor);

                if (t.isBoss)
                    UpgradeGUI.Label(new Rect(r.x, r.y - 26f, r.width, 24f), "BOSS", 18, new Color(1f, 0.5f, 0.3f, alpha), TextAnchor.MiddleCenter);
            }
        }
    }
}
