using System.Collections.Generic;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// 회복 아이템 오브젝트 (HealthDrops #18이 생성).
    /// 빨간 구슬이 둥둥 떠서 회전하고, 플레이어가 닿으면 체력 1칸 회복.
    /// 체력이 가득 차 있으면 먹어지지 않고 남아 있습니다. 30초가 지나면 깜빡이다 사라집니다.
    /// </summary>
    public class HeartPickup : MonoBehaviour
    {
        public static readonly List<HeartPickup> All = new List<HeartPickup>();

        const float Lifetime = 30f;
        const float PickupRadius = 1.4f;

        Vector3 m_Base;
        float m_Born;
        Renderer m_Renderer;

        public static HeartPickup Spawn(Vector3 position)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Upgrade_HeartPickup";
            Collider col = go.GetComponent<Collider>();
            if (col != null) Destroy(col); // 물리 충돌 없이 거리로 판정
            go.transform.position = position;
            go.transform.localScale = Vector3.one * 0.45f;

            Renderer r = go.GetComponent<Renderer>();
            r.material.color = new Color(1f, 0.15f, 0.25f);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            HeartPickup h = go.AddComponent<HeartPickup>();
            h.m_Renderer = r;
            return h;
        }

        void OnEnable() { All.Add(this); }
        void OnDisable() { All.Remove(this); }

        void Start()
        {
            m_Base = transform.position;
            m_Born = Time.time;
        }

        void Update()
        {
            float age = Time.time - m_Born;
            transform.position = m_Base + Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.15f);
            float pulse = 0.45f + Mathf.Sin(Time.time * 6f) * 0.05f;
            transform.localScale = Vector3.one * pulse;

            if (age > Lifetime - 5f && m_Renderer != null)
                m_Renderer.enabled = Mathf.Repeat(Time.time * 6f, 1f) > 0.4f;
            if (age > Lifetime) { Destroy(gameObject); return; }

            UpgradeManager M = UpgradeManager.Instance;
            if (M == null || !M.PlayerCanAct) return;

            Vector3 playerCenter = M.Player.transform.position + Vector3.up * 0.9f;
            if ((playerCenter - transform.position).sqrMagnitude < PickupRadius * PickupRadius)
            {
                if (M.HealPlayer(1))
                {
                    M.Sfx.Play(SfxType.Heal);
                    M.Toast("+1 HP", new Color(0.4f, 1f, 0.5f));
                    M.AddScore(30, "HEART");
                    Destroy(gameObject);
                }
            }
        }
    }
}
