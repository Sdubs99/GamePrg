using System.Collections.Generic;
using UnityEngine;

namespace Upgrades
{
    public enum SfxType { Coin, Heal, Kill, Hit, Dash, DoubleJump, Heartbeat, Clear, Streak, Click, Death }

    /// <summary>
    /// [업그레이드 #27] 코드로 만든 효과음.
    /// 소리 파일 없이 사인파·노이즈를 직접 계산해서 AudioClip을 만듭니다.
    /// (코인 획득, 회복, 처치, 대시, 더블 점프, 심장박동, 스테이지 클리어 등)
    /// </summary>
    public class ProceduralSfx : MonoBehaviour
    {
        const int SampleRate = 44100;

        AudioSource m_Source;
        readonly Dictionary<SfxType, AudioClip> m_Clips = new Dictionary<SfxType, AudioClip>();

        public float volume = 0.35f;

        void Awake()
        {
            m_Source = gameObject.AddComponent<AudioSource>();
            m_Source.playOnAwake = false;
            m_Source.spatialBlend = 0f; // 2D 사운드
            m_Source.ignoreListenerPause = true;

            m_Clips[SfxType.Coin] = Notes("coin", new float[] { 988f, 1319f }, new float[] { 0.06f, 0.20f }, 0.5f);
            m_Clips[SfxType.Heal] = Notes("heal", new float[] { 523f, 659f, 784f, 1047f }, new float[] { 0.07f, 0.07f, 0.07f, 0.22f }, 0.15f);
            m_Clips[SfxType.Kill] = Sweep("kill", 220f, 55f, 0.28f, 0.45f);
            m_Clips[SfxType.Hit] = Sweep("hit", 700f, 300f, 0.07f, 0.6f);
            m_Clips[SfxType.Dash] = Whoosh("dash", 0.22f);
            m_Clips[SfxType.DoubleJump] = Sweep("djump", 420f, 980f, 0.14f, 0.1f);
            m_Clips[SfxType.Heartbeat] = Heartbeat("heartbeat");
            m_Clips[SfxType.Clear] = Notes("clear", new float[] { 523f, 659f, 784f, 1047f, 784f, 1047f }, new float[] { 0.12f, 0.12f, 0.12f, 0.22f, 0.1f, 0.5f }, 0.3f);
            m_Clips[SfxType.Streak] = Notes("streak", new float[] { 880f, 1175f, 1568f }, new float[] { 0.05f, 0.05f, 0.18f }, 0.35f);
            m_Clips[SfxType.Click] = Notes("click", new float[] { 1200f }, new float[] { 0.035f }, 0.2f);
            m_Clips[SfxType.Death] = Sweep("death", 440f, 90f, 0.9f, 0.15f);
        }

        public void Play(SfxType type, float volumeScale = 1f)
        {
            AudioClip clip;
            if (m_Source != null && m_Clips.TryGetValue(type, out clip))
                m_Source.PlayOneShot(clip, volume * volumeScale);
        }

        // ───────── 소리 생성 함수들 ─────────

        // 음 여러 개를 이어 붙인 멜로디 (사인파 + 약간의 사각파로 "게임기" 느낌)
        static AudioClip Notes(string name, float[] freqs, float[] durations, float squareMix)
        {
            float total = 0f;
            for (int i = 0; i < durations.Length; i++) total += durations[i];
            int count = Mathf.CeilToInt(total * SampleRate);
            float[] data = new float[count];

            int idx = 0;
            for (int n = 0; n < freqs.Length; n++)
            {
                int len = Mathf.CeilToInt(durations[n] * SampleRate);
                for (int i = 0; i < len && idx < count; i++, idx++)
                {
                    float t = (float)i / SampleRate;
                    float phase = 2f * Mathf.PI * freqs[n] * t;
                    float sine = Mathf.Sin(phase);
                    float square = sine >= 0f ? 1f : -1f;
                    float env = Envelope(i, len);
                    data[idx] = Mathf.Lerp(sine, square * 0.6f, squareMix) * env * 0.8f;
                }
            }
            return Make(name, data);
        }

        // 주파수가 미끄러지듯 변하는 소리 (처치 = 아래로, 점프 = 위로)
        static AudioClip Sweep(string name, float fromHz, float toHz, float duration, float noiseMix)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            float phase = 0f;
            System.Random rnd = new System.Random(1234);
            for (int i = 0; i < count; i++)
            {
                float k = (float)i / count;
                float f = Mathf.Lerp(fromHz, toHz, k);
                phase += 2f * Mathf.PI * f / SampleRate;
                float noise = (float)(rnd.NextDouble() * 2.0 - 1.0);
                float v = Mathf.Lerp(Mathf.Sin(phase), noise, noiseMix * (1f - k));
                data[i] = v * Envelope(i, count) * 0.8f;
            }
            return Make(name, data);
        }

        // 바람 가르는 소리 (노이즈를 부드럽게 걸러서 사용)
        static AudioClip Whoosh(string name, float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            System.Random rnd = new System.Random(42);
            float lp = 0f;
            for (int i = 0; i < count; i++)
            {
                float k = (float)i / count;
                float noise = (float)(rnd.NextDouble() * 2.0 - 1.0);
                float cutoff = Mathf.Lerp(0.05f, 0.35f, Mathf.Sin(k * Mathf.PI));
                lp += (noise - lp) * cutoff;
                data[i] = lp * Mathf.Sin(k * Mathf.PI) * 1.6f;
            }
            return Make(name, data);
        }

        // "쿵-쿵" 심장 박동
        static AudioClip Heartbeat(string name)
        {
            float duration = 0.45f;
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            AddThump(data, 0f, 0.09f, 60f, 1f);
            AddThump(data, 0.17f, 0.09f, 52f, 0.75f);
            return Make(name, data);
        }

        static void AddThump(float[] data, float start, float duration, float hz, float amp)
        {
            int s = Mathf.FloorToInt(start * SampleRate);
            int len = Mathf.CeilToInt(duration * SampleRate);
            for (int i = 0; i < len && s + i < data.Length; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 35f);
                data[s + i] += Mathf.Sin(2f * Mathf.PI * hz * t) * env * amp;
            }
        }

        // 소리 시작/끝을 부드럽게 (딸깍 소리 방지)
        static float Envelope(int i, int len)
        {
            int attack = Mathf.Min(220, len / 4);
            if (i < attack) return (float)i / attack;
            float k = (float)(i - attack) / Mathf.Max(1, len - attack);
            return Mathf.Pow(1f - k, 1.6f);
        }

        static AudioClip Make(string name, float[] data)
        {
            AudioClip clip = AudioClip.Create("upg_" + name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
