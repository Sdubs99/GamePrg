using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #20] 코인 자석.
    /// 플레이어 반경 5m 안에 들어온 코인이 플레이어 쪽으로 빨려 들어옵니다.
    /// 가까울수록 더 빨리 끌려오도록 거리에 반비례하는 속도를 줬습니다.
    /// </summary>
    public class CoinMagnet : MonoBehaviour
    {
        public float radius = 5f;
        public float pullSpeed = 9f;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void Update()
        {
            if (!M.PlayerCanAct) return;

            Vector3 target = M.Player.transform.position + Vector3.up * 0.9f;
            for (int i = 0; i < Coin.All.Count; i++)
            {
                Coin c = Coin.All[i];
                if (c == null) continue;
                Vector3 toPlayer = target - c.basePosition;
                float dist = toPlayer.magnitude;
                if (dist < radius && dist > 0.01f)
                {
                    float speed = pullSpeed * (1.5f - dist / radius);
                    c.basePosition += toPlayer / dist * speed * Time.deltaTime;
                }
            }
        }
    }
}
