using System.Collections.Generic;
using Gamekit3D;
using Unity.Cinemachine;
using UnityEngine;

namespace Upgrades
{
    /// <summary>
    /// [업그레이드 #29] 마우스 감도 조절 ( [ 키 = 낮추기, ] 키 = 높이기 ).
    /// 원본 카메라는 Cinemachine(유니티 카메라 패키지)의 CinemachineInputAxisController가
    /// 마우스 입력에 곱하는 값(LegacyGain)으로 회전 속도를 정합니다.
    /// 처음 값을 기억해 두고 거기에 감도 배율(0.3배 ~ 3배)을 곱해서 적용합니다. 값은 저장됩니다.
    /// </summary>
    public class MouseSensitivity : MonoBehaviour
    {
        const float Min = 0.3f;
        const float Max = 3f;
        const float Step = 0.1f;

        float m_Sensitivity = 1f;
        float m_ShowUntil;

        // 각 축 컨트롤러의 원래 Gain 값
        readonly Dictionary<object, float> m_BaseGains = new Dictionary<object, float>();

        UpgradeManager M { get { return UpgradeManager.Instance; } }

        void OnEnable()
        {
            m_Sensitivity = PlayerPrefs.GetFloat("Upg_MouseSens", 1f);
            M.StageStarted += OnStageStarted;
        }

        void OnDisable()
        {
            if (M != null) M.StageStarted -= OnStageStarted;
        }

        void OnStageStarted(PlayerController pc)
        {
            m_BaseGains.Clear();
            Apply();
        }

        void Update()
        {
            if (!M.InGameplay || Time.timeScale <= 0f) return;

            float before = m_Sensitivity;
            if (Input.GetKeyDown(KeyCode.LeftBracket)) m_Sensitivity -= Step;
            if (Input.GetKeyDown(KeyCode.RightBracket)) m_Sensitivity += Step;
            m_Sensitivity = Mathf.Round(Mathf.Clamp(m_Sensitivity, Min, Max) * 10f) / 10f;

            if (!Mathf.Approximately(before, m_Sensitivity))
            {
                PlayerPrefs.SetFloat("Upg_MouseSens", m_Sensitivity);
                Apply();
                M.Sfx.Play(SfxType.Click);
                m_ShowUntil = Time.unscaledTime + 1.5f;
            }
        }

        void Apply()
        {
            if (!M.InGameplay || M.Player.cameraSettings == null) return;
            CameraSettings cs = M.Player.cameraSettings;
            ApplyTo(cs.keyboardAndMouseCamera);
            ApplyTo(cs.controllerCamera);
        }

        void ApplyTo(CinemachineVirtualCameraBase cam)
        {
            if (cam == null) return;
            CinemachineInputAxisController axis = cam.GetComponent<CinemachineInputAxisController>();
            if (axis == null) return;

            foreach (var controller in axis.Controllers)
            {
                float baseGain;
                if (!m_BaseGains.TryGetValue(controller, out baseGain))
                {
                    baseGain = controller.Input.LegacyGain;
                    m_BaseGains[controller] = baseGain;
                }
                controller.Input.LegacyGain = baseGain * m_Sensitivity;
            }
        }

        void OnGUI()
        {
            if (Time.unscaledTime > m_ShowUntil || !M.InGameplay || M.IsBlocked) return;

            UpgradeGUI.Begin();
            float w = UpgradeGUI.Width;
            Rect panel = new Rect(w * 0.5f - 200f, 640f, 400f, 80f);
            UpgradeGUI.Panel(panel, 0.75f);
            UpgradeGUI.Label(new Rect(panel.x, panel.y + 8f, panel.width, 30f), "MOUSE SENSITIVITY  x" + m_Sensitivity.ToString("0.0"), 22, Color.white, TextAnchor.UpperCenter);
            UpgradeGUI.Bar(new Rect(panel.x + 30f, panel.y + 46f, panel.width - 60f, 16f), (m_Sensitivity - Min) / (Max - Min),
                new Color(0.4f, 0.9f, 1f), new Color(0f, 0f, 0f, 0.6f));
        }
    }
}
