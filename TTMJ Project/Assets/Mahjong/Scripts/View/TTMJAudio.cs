// TTMJAudio.cs —— 无外部音频素材的轻量音效：启动时合成木鱼/落桌/碰杠/胡牌/金币音
// 不追求商业音源，只保证操作有即时反馈；后续可直接替换 clips 里的 AudioClip。
using System;
using System.Collections.Generic;
using UnityEngine;

namespace TTMJ.View
{
    public class TTMJAudio : MonoBehaviour
    {
        public AudioSource source;
        public bool muted = false;

        readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>(12);
        float _lastPlay;

        void Awake()
        {
            if (!source) source = GetComponent<AudioSource>();
            if (!source)
            {
                source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
            }
            BuildClips();
        }

        void BuildClips()
        {
            _clips["click"] = Tone("click", 0.07f, 920f, 680f, 0.16f, false);
            _clips["tap"] = Tone("tap", 0.08f, 520f, 420f, 0.18f, false);
            _clips["draw"] = Tone("draw", 0.12f, 260f, 210f, 0.12f, true);
            _clips["discard"] = Tone("discard", 0.16f, 120f, 78f, 0.28f, true);
            _clips["peng"] = Chord("peng", 0.18f, new float[] { 520f, 780f }, 0.22f);
            _clips["gang"] = Chord("gang", 0.24f, new float[] { 380f, 620f, 900f }, 0.24f);
            _clips["hu"] = Chord("hu", 0.55f, new float[] { 660f, 880f, 1100f, 1320f }, 0.30f);
            _clips["win"] = Chord("win", 0.85f, new float[] { 523f, 659f, 784f, 1046f }, 0.32f);
            _clips["lose"] = Tone("lose", 0.55f, 320f, 110f, 0.18f, false);
            _clips["coin"] = Tone("coin", 0.22f, 1400f, 1800f, 0.18f, false);
            _clips["whoosh"] = Tone("whoosh", 0.20f, 180f, 520f, 0.12f, true);
        }

        public void Play(string key, float volume = 1f)
        {
            if (muted || !source || string.IsNullOrEmpty(key)) return;
            if (Time.unscaledTime - _lastPlay < 0.025f) return;
            AudioClip clip = null;
            if (!_clips.TryGetValue(key, out clip) || !clip) return;
            _lastPlay = Time.unscaledTime;
            source.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        public void ToggleMute()
        {
            muted = !muted;
            if (muted && source) source.Stop();
        }

        static AudioClip Tone(string name, float duration, float startHz, float endHz, float volume, bool noise)
        {
            int rate = 44100;
            int samples = Mathf.Max(1, (int)(duration * rate));
            var data = new float[samples];
            var rnd = new System.Random(name.GetHashCode());
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)samples;
                float hz = Mathf.Lerp(startHz, endHz, t);
                phase += hz * 2f * Mathf.PI / rate;
                float env = Mathf.Pow(1f - t, 2.4f);
                float s = Mathf.Sin(phase) * 0.72f;
                if (noise)
                {
                    float n = (float)(rnd.NextDouble() * 2.0 - 1.0);
                    s = s * 0.45f + n * 0.55f;
                }
                data[i] = s * env * volume;
            }
            var clip = AudioClip.Create(name, samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip Chord(string name, float duration, float[] hz, float volume)
        {
            int rate = 44100;
            int samples = Mathf.Max(1, (int)(duration * rate));
            var data = new float[samples];
            float[] phases = new float[hz.Length];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)samples;
                float env = Mathf.Pow(1f - t, 1.8f);
                float s = 0f;
                for (int k = 0; k < hz.Length; k++)
                {
                    phases[k] += hz[k] * 2f * Mathf.PI / rate;
                    s += Mathf.Sin(phases[k]) * (0.5f + 0.5f * Mathf.Cos(k * 0.7f));
                }
                s /= hz.Length;
                data[i] = s * env * volume;
            }
            var clip = AudioClip.Create(name, samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
