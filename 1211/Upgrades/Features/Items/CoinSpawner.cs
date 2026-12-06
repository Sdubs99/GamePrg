using Gamekit3D;
using UnityEngine;
using UnityEngine.AI;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #19] 코인 수집 시스템.
    /// 스테이지가 시작되면 플레이어 주변 걸어갈 수 있는 땅(NavMesh: 적이 길찾기에 쓰는 지도) 위에
    /// 코인 30개를 무작위로 배치합니다. 부서지는 상자를 깨면 코인 2개가 튀어나옵니다.
    /// 오른쪽 위에 "COINS 획득수 / 전체수"가 표시되고, 전부 모으면 보너스 2000점을 받습니다.
    /// </summary>
    public class CoinSpawner : MonoBehaviour
    {
        public int coinsPerStage = 30;
        public float spawnRadius = 55f;

        int m_Spawned;
        bool m_AllCollectedAnnounced;
        float m_PopTime = -10f;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            M.StageStarted += OnStageStarted;
            M.ObjectDestroyed += OnObjectDestroyed;
            M.CoinCollected += OnCoinCollected;
        }

        void OnDisable()
        {
            if (M == null) return;
            M.StageStarted -= OnStageStarted;
            M.ObjectDestroyed -= OnObjectDestroyed;
            M.CoinCollected -= OnCoinCollected;
        }

        void OnStageStarted(PlayerController pc)
        {
            m_Spawned = 0;
            m_AllCollectedAnnounced = false;

            Vector3 center = pc.transform.position;
            int attempts = 0;
            while (m_Spawned < coinsPerStage && attempts < coinsPerStage * 20)
            {
                attempts++;
                Vector2 rnd = Random.insideUnitCircle * spawnRadius;
                Vector3 candidate = center + new Vector3(rnd.x, 0f, rnd.y);
                if (rnd.magnitude < 5f) continue; // 시작 지점 바로 옆은 제외

                NavMeshHit hit;
                // 높이 차이가 있는 지형도 찾을 수 있도록 넓게 검색
                if (NavMesh.SamplePosition(candidate, out hit, 8f, NavMesh.AllAreas))
                {
                    if (Mathf.Abs(hit.position.y - center.y) > 25f) continue;
                    Coin.Spawn(hit.position + Vector3.up * 1f);
                    m_Spawned++;
                }
            }

            if (m_Spawned > 0)
                M.Toast(m_Spawned + " COINS HIDDEN IN THIS STAGE!", new Color(1f, 0.85f, 0.2f));
        }

        void OnObjectDestroyed(Damageable d)
        {
            // 상자를 부수면 코인 2개
            for (int i = 0; i < 2; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-0.8f, 0.8f), 0.8f, Random.Range(-0.8f, 0.8f));
                Coin.Spawn(d.transform.position + offset);
                m_Spawned++;
            }
        }

        void OnCoinCollected(Vector3 pos)
        {
            m_PopTime = Time.unscaledTime;
            if (!m_AllCollectedAnnounced && m_Spawned > 0 && M.StageCoins >= m_Spawned)
            {
                m_AllCollectedAnnounced = true;
                M.AddScore(2000, "ALL COINS");
                M.Toast("ALL COINS COLLECTED!  +2000", new Color(1f, 0.85f, 0.2f));
                M.Sfx.Play(SfxType.Clear, 0.8f);
            }
        }

        void OnGUI()
        {
            if (!M.InGameplay || M.IsBlocked) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            Rect panel = new Rect(w - 300f, 150f, 280f, 50f);
            UpgradeGUI.Panel(panel);

            float pop = Mathf.Clamp01(1f - (Time.unscaledTime - m_PopTime) / 0.3f);
            int size = 26 + Mathf.RoundToInt(pop * 10f);
            UpgradeGUI.Fill(new Rect(panel.x + 14f, panel.y + 15f, 20f, 20f), new Color(1f, 0.78f, 0.1f));
            UpgradeGUI.Label(new Rect(panel.x + 44f, panel.y, 120f, panel.height), "COINS", 18, new Color(1f, 0.85f, 0.4f), TextAnchor.MiddleLeft);
            UpgradeGUI.Label(new Rect(panel.x, panel.y, panel.width - 14f, panel.height),
                M.StageCoins + " / " + m_Spawned, size, Color.Lerp(Color.white, new Color(1f, 0.85f, 0.2f), pop), TextAnchor.MiddleRight);
        }
    }
}
