// AudioService.cs —— 音效总线：一次性音效走对象池，BGM 单通道
using System;
using System.Collections.Generic;
using UnityEngine;

namespace TTMJ.Services
{
    public class AudioService : MonoBehaviour
    {
        [Serializable]
        public class ClipEntry
        {
            public string key;
            public AudioClip clip;
            [Range(0f, 1f)] public float volume = 1f;
        }

        public static AudioService I { get; private set; }

        [Header("音源")]
        public ClipEntry[] clips;
        public AudioSource bgmSource;
        public AudioSource sfxSource;

        [Header("开关（接设置页）")]
        public bool sfxOn = true;
        public bool bgmOn = true;

        readonly Dictionary<string, ClipEntry> _map = new Dictionary<string, ClipEntry>();
        float _lastPlayTime;

        void Awake()
        {
            I = this;
            if (clips != null)
                foreach (var c in clips)
                    if (!string.IsNullOrEmpty(c.key)) _map[c.key] = c;
        }

        public void Play(string key, float volumeScale = 1f)
        {
            if (!sfxOn) return;
            if (!_map.TryGetValue(key, out var entry) || !entry.clip) return;
            // 同一音效 40ms 内去重，避免一次操作听两遍
            if (Time.unscaledTime - _lastPlayTime < 0.04f) return;
            _lastPlayTime = Time.unscaledTime;
            sfxSource.PlayOneShot(entry.clip, entry.volume * volumeScale);
        }

        public void PlayBgm(AudioClip clip, bool loop = true)
        {
            if (!bgmOn || !clip) return;
            if (bgmSource.clip == clip && bgmSource.isPlaying) return;
            bgmSource.clip = clip;
            bgmSource.loop = loop;
            bgmSource.Play();
        }

        public void StopBgm() => bgmSource.Stop();

        public void SetSfx(bool on)
        {
            sfxOn = on;
            if (!on) sfxSource.Stop();
        }

        public void SetBgm(bool on)
        {
            bgmOn = on;
            if (on) { if (!bgmSource.isPlaying) bgmSource.Play(); }
            else bgmSource.Pause();
        }
    }
}
