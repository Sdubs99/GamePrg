using System.Collections.Generic;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// 코인 오브젝트 (CoinSpawner #19가 생성).
    /// 금색 원판이 회전하며 위아래로 떠 있고, 플레이어가 가까이 오면 획득됩니다.
    /// 코인 자석(#20)이 켜져 있으면 플레이어 쪽으로 끌려옵니다.
    /// </summary>
    public class Coin : MonoBehaviour
    {
        public static readonly List<Coin> All = new List<Coin>();

        const float PickupRadius = 1.3f;

        public Vector3 basePosition;
        float m_Phase;

        public static Coin Spawn(Vector3 position)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "Upgrade_Coin";
            Collider col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            go.transform.position = position;
            go.transform.localScale = new Vector3(0.6f, 0.04f, 0.6f);
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            Renderer r = go.GetComponent<Renderer>();
            r.material.color = new Color(1f, 0.78f, 0.1f);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            Coin c = go.AddComponent<Coin>();
            c.basePosition = position;
            c.m_Phase = Random.value * 10f;
            return c;
        }

        void OnEnable() { All.Add(this); }
        void OnDisable() { All.Remove(this); }

        void Update()
        {
            // 회전 + 위아래 둥실
            transform.rotation = Quaternion.Euler(90f, Time.time * 180f + m_Phase * 36f, 0f);
            transform.position = basePosition + Vector3.up * (Mathf.Sin(Time.time * 2.5f + m_Phase) * 0.15f);

            UpgradeManager M = UpgradeManager.Instance;
            if (M == null || !M.PlayerCanAct) return;

            Vector3 playerCenter = M.Player.transform.position + Vector3.up * 0.9f;
            if ((playerCenter - transform.position).sqrMagnitude < PickupRadius * PickupRadius)
            {
                M.RegisterCoin(transform.position);
                Destroy(gameObject);
            }
        }
    }
}
