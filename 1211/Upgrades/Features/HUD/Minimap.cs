using Gamekit3D;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #8] 미니맵. (M 키로 켜기/끄기)
    /// 플레이어 머리 위에 하늘에서 내려다보는 카메라를 하나 더 만들고,
    /// 그 화면을 RenderTexture(그림 파일처럼 쓰는 텍스처)에 그려서 오른쪽 아래에 표시합니다.
    /// 지도 위에 플레이어(흰 화살표), 적(빨강), 코인(노랑), 회복 아이템(초록)을 점으로 표시합니다.
    /// 지도는 카메라가 바라보는 방향이 항상 위쪽이 되도록 회전합니다.
    /// </summary>
    public class Minimap : MonoBehaviour
    {
        const float MapSize = 260f;      // 화면에 그려지는 크기
        const float WorldRadius = 28f;   // 지도에 보이는 반경(미터)
        const float Height = 45f;

        Camera m_MapCam;
        RenderTexture m_RT;
        bool m_Visible = true;
        float m_Yaw;

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void Start()
        {
            m_Visible = PlayerPrefs.GetInt("Upg_Minimap", 1) == 1;

            m_RT = new RenderTexture(512, 512, 16);
            m_RT.name = "MinimapRT";

            GameObject camGO = new GameObject("MinimapCamera");
            camGO.transform.SetParent(transform, false);
            m_MapCam = camGO.AddComponent<Camera>();
            m_MapCam.orthographic = true;
            m_MapCam.orthographicSize = WorldRadius;
            m_MapCam.nearClipPlane = 1f;
            m_MapCam.farClipPlane = Height + 60f;
            m_MapCam.clearFlags = CameraClearFlags.SolidColor;
            m_MapCam.backgroundColor = new Color(0.06f, 0.1f, 0.13f, 1f);
            m_MapCam.targetTexture = m_RT;
            m_MapCam.depth = -50f;
            int uiLayer = LayerMask.NameToLayer("UI");
            if (uiLayer >= 0) m_MapCam.cullingMask = ~(1 << uiLayer);
            m_MapCam.enabled = false;
        }

        void OnDestroy()
        {
            if (m_RT != null) m_RT.Release();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.M) && M.InGameplay && !M.IsBlocked)
            {
                m_Visible = !m_Visible;
                PlayerPrefs.SetInt("Upg_Minimap", m_Visible ? 1 : 0);
                M.Sfx.Play(SfxType.Click);
                M.Toast(m_Visible ? "MINIMAP ON" : "MINIMAP OFF");
            }
        }

        void LateUpdate()
        {
            if (m_MapCam == null) return;

            bool active = M.InGameplay && m_Visible && !M.IsBlocked;
            m_MapCam.enabled = active;
            if (!active) return;

            Camera view = UpgradeManager.ViewCamera;
            m_Yaw = view != null ? view.transform.eulerAngles.y : M.Player.transform.eulerAngles.y;

            Vector3 p = M.Player.transform.position;
            m_MapCam.transform.position = new Vector3(p.x, p.y + Height, p.z);
            m_MapCam.transform.rotation = Quaternion.Euler(90f, m_Yaw, 0f);
        }

        // 월드 위치 → 미니맵 위 좌표
        bool ToMap(Vector3 world, Rect map, out Vector2 pos)
        {
            Vector3 rel = world - M.Player.transform.position;
            rel = Quaternion.Euler(0f, -m_Yaw, 0f) * rel;
            float k = (map.width * 0.5f) / WorldRadius;
            pos = new Vector2(map.center.x + rel.x * k, map.center.y - rel.z * k);
            return map.Contains(pos);
        }

        void Dot(Vector2 p, float size, Color c)
        {
            UpgradeGUI.Fill(new Rect(p.x - size * 0.5f - 1f, p.y - size * 0.5f - 1f, size + 2f, size + 2f), new Color(0f, 0f, 0f, 0.7f));
            UpgradeGUI.Fill(new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size), c);
        }

        void OnGUI()
        {
            if (!M.InGameplay || !m_Visible || M.IsBlocked || m_RT == null) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            Rect map = new Rect(w - MapSize - 24f, UpgradeGUI.Height - MapSize - 24f, MapSize, MapSize);

            UpgradeGUI.Fill(new Rect(map.x - 4f, map.y - 4f, map.width + 8f, map.height + 8f), new Color(0f, 0f, 0f, 0.6f));
            if (Event.current.type == EventType.Repaint)
                GUI.DrawTexture(map, m_RT, ScaleMode.StretchToFill, false);
            UpgradeGUI.Border(map, 2f, new Color(1f, 0.82f, 0.35f, 0.9f));

            Vector2 pos;
            // 코인
            for (int i = 0; i < Coin.All.Count; i++)
                if (Coin.All[i] != null && ToMap(Coin.All[i].transform.position, map, out pos)) Dot(pos, 6f, new Color(1f, 0.85f, 0.1f));
            // 회복 아이템
            for (int i = 0; i < HeartPickup.All.Count; i++)
                if (HeartPickup.All[i] != null && ToMap(HeartPickup.All[i].transform.position, map, out pos)) Dot(pos, 8f, new Color(0.3f, 1f, 0.4f));
            // 적
            foreach (EnemyTracker.Target t in M.Tracker.AliveEnemies())
                if (ToMap(t.damageable.transform.position, map, out pos)) Dot(pos, t.isBoss ? 14f : 9f, new Color(1f, 0.2f, 0.2f));

            // 플레이어 (가운데 화살표 모양: 삼각형 대신 점 3개)
            Vector3 fwd = Quaternion.Euler(0f, -m_Yaw, 0f) * M.Player.transform.forward;
            Vector2 dir = new Vector2(fwd.x, -fwd.z).normalized;
            Vector2 c = map.center;
            Dot(c, 12f, Color.white);
            Dot(c + dir * 10f, 7f, Color.white);
            Dot(c + dir * 17f, 4f, Color.white);

            UpgradeGUI.Label(new Rect(map.x, map.y - 26f, map.width, 24f), "MAP  [M]", 16, new Color(1f, 0.85f, 0.4f), TextAnchor.MiddleLeft);
        }
    }
}
