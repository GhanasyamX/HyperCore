using System.Collections.Generic;
using SHS.HyperCore.DI;
using SHS.HyperCore.Runtime.Sensories.Configs;
using SHS.HyperCore.Runtime.Utils;
using UnityEngine;

namespace SHS.HyperCore.Runtime.Sensories
{
    public class SfxManager : SensoryBaseManager, ISfxManager
    {
        public override bool IsAvailable => _isActive;
        [Header("Audio Sources")]
        [SerializeField] private AudioSource _bgmSource;
        [SerializeField] private AudioSource _sfxSource;

        [Header("Sound Library")]
        [SerializeField] private SfxLibraryConfig _library;
        private readonly List<SfxConfig> _sfxBuffer = new();
        private readonly List<SfxConfig> _bgmBuffer = new();

        private bool _isActive = true;
        private bool _isSfxMuted = false;
        private bool _isBgmMuted = false;
        private string _currentBgmId;

        private readonly Dictionary<string, SfxConfig> _sfxLookup = new();
        private readonly Dictionary<string, SfxConfig> _bgmLookup = new();
        private readonly Dictionary<string, List<AudioSource>> _activeSfxSources = new();

        protected override void Awake()
        {
            base.Awake();
            EnsurePrimarySources();
            RebuildLookup();
            ServiceLocator.Register<ISfxManager>(this);
        }

        private void OnValidate()
        {
            EnsurePrimarySources();
            RebuildLookup();
        }

        public override void Activate()
        {
            _isActive = true;
        }

        public override void Deactivate()
        {
            _isActive = false;
            StopBgm();
            StopAllSfx();
        }


        public void MuteBgm(bool mute)
        {
            _isBgmMuted = mute;
            ApplyMuteState(_bgmSource, mute);
        }

        private static void ApplyMuteState(AudioSource source, bool mute)
        {
            if (source == null)
            {
                return;
            }

            source.mute = mute;
        }

        private void ApplyMuteState(IEnumerable<AudioSource> sources, bool mute)
        {
            if (sources == null)
            {
                return;
            }

            foreach (var source in sources)
            {
                ApplyMuteState(source, mute);
            }
        }

        public void MuteSfx(bool mute)
        {
            _isSfxMuted = mute;
            if (_sfxSource != null)
            {
                _sfxSource.mute = mute;
            }

            foreach (var kvp in _activeSfxSources)
            {
                ApplyMuteState(kvp.Value, mute);
            }
        }

        public void PauseBgm()
        {
            _bgmSource?.Pause();
        }


        public void PlayBgm(string bgmId)
        {
            if (!_isActive)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(bgmId))
            {
                Debug.LogWarning("[SfxManager] Requested to play BGM with an empty id.");
                return;
            }

            var normalizedId = bgmId.Trim();

            if (!TryGetBgmConfig(normalizedId, out var config))
            {
                Debug.LogWarning($"[SfxManager] No BGM config found for id '{bgmId}'.");
                return;
            }

            if (config.Clip == null)
            {
                Debug.LogWarning($"[SfxManager] Config '{bgmId}' does not contain an audio clip.");
                return;
            }

            var source = EnsureSource(ref _bgmSource, $"{nameof(SfxManager)}_BGM");
            ConfigureSource(source, config);
            source.loop = config.Loop;

            if (!source.isPlaying || _currentBgmId != normalizedId)
            {
                source.Play();
            }

            _currentBgmId = normalizedId;
            ApplyMuteState(source, _isBgmMuted);
        }

        public void PlaySfx(string sfxId)
        {
            Debug.Log($"PlaySfx: {sfxId}");
            if (!_isActive)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(sfxId))
            {
                Debug.LogWarning("[SfxManager] Requested to play SFX with an empty id.");
                return;
            }

            var normalizedId = sfxId.Trim();

            if (!TryGetSfxConfig(normalizedId, out var config))
            {
                Debug.LogWarning($"[SfxManager] No SFX config found for id '{sfxId}'.");
                return;
            }

            if (config.Clip == null)
            {
                Debug.LogWarning($"[SfxManager] Config '{sfxId}' does not contain an audio clip.");
                return;
            }

            if (_isSfxMuted)
            {
                return;
            }

            AudioSource source;
            if (config.Loop)
            {
                source = CreateAdditionalSource(config);
                source.loop = true;
                AddActiveSource(normalizedId, source);
                source.Play();
            }
            else
            {
                source = CreateAdditionalSource(config);
                source.loop = false;
                AddActiveSource(normalizedId, source);
                source.Play();
                ScheduleRelease(normalizedId, source, config);
            }
        }

        public void ResumeBgm()
        {
            if (_bgmSource == null)
            {
                return;
            }

            if (_isBgmMuted)
            {
                return;
            }

            _bgmSource.UnPause();
        }

        public void StopBgm()
        {
            if (_bgmSource == null)
            {
                return;
            }

            _bgmSource.Stop();
            _bgmSource.clip = null;
            _currentBgmId = null;
        }

        public void StopSfx(string sfxId)
        {
            if (string.IsNullOrWhiteSpace(sfxId))
            {
                return;
            }

            var normalizedId = sfxId.Trim();

            if (!_activeSfxSources.TryGetValue(normalizedId, out var sources))
            {
                return;
            }

            for (var index = sources.Count - 1; index >= 0; index--)
            {
                var source = sources[index];
                if (source == null)
                {
                    sources.RemoveAt(index);
                    continue;
                }

                source.Stop();
                Destroy(source);
                sources.RemoveAt(index);
            }

            if (sources.Count == 0)
            {
                _activeSfxSources.Remove(normalizedId);
            }
        }

        private bool TryGetSfxConfig(string id, out SfxConfig config)
        {
            config = null;

            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            var normalizedId = id.Trim();

            if (_sfxLookup.TryGetValue(normalizedId, out config))
            {
                return true;
            }

            RebuildLookup();
            return _sfxLookup.TryGetValue(normalizedId, out config);
        }

        private bool TryGetBgmConfig(string id, out SfxConfig config)
        {
            config = null;

            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            var normalizedId = id.Trim();

            if (_bgmLookup.TryGetValue(normalizedId, out config))
            {
                return true;
            }

            RebuildLookup();
            return _bgmLookup.TryGetValue(normalizedId, out config);
        }

        private void RebuildLookup()
        {
            _sfxLookup.Clear();
            _bgmLookup.Clear();

            PullSfxConfigs(_sfxBuffer);
            PullBgmConfigs(_bgmBuffer);

            PopulateLookup(_sfxBuffer, _sfxLookup, "SFX");
            PopulateLookup(_bgmBuffer, _bgmLookup, "BGM");
        }

        private void PopulateLookup(IEnumerable<SfxConfig> configs, Dictionary<string, SfxConfig> target, string categoryLabel)
        {
            if (configs == null)
            {
                return;
            }

            foreach (var config in configs)
            {
                if (config == null || string.IsNullOrWhiteSpace(config.Id))
                {
                    continue;
                }

                var normalizedId = config.Id.Trim();
                if (!target.ContainsKey(normalizedId))
                {
                    target.Add(normalizedId, config);
                    continue;
                }

                Debug.LogWarning($"[SfxManager] Duplicate {categoryLabel} config id detected: '{normalizedId}'. Only the first entry will be used.");
            }
        }

        private void PullSfxConfigs(List<SfxConfig> buffer)
        {
            buffer.Clear();

            if (_library == null)
            {
                return;
            }

            _library.GetSfxConfigs(buffer);
        }

        private void PullBgmConfigs(List<SfxConfig> buffer)
        {
            buffer.Clear();

            if (_library == null)
            {
                return;
            }

            _library.GetBgmConfigs(buffer);
        }

        private void AddActiveSource(string id, AudioSource source)
        {
            if (!_activeSfxSources.TryGetValue(id, out var list))
            {
                list = new List<AudioSource>();
                _activeSfxSources.Add(id, list);
            }

            list.Add(source);
            ApplyMuteState(source, _isSfxMuted);
        }

        private void ScheduleRelease(string id, AudioSource source, SfxConfig config)
        {
            if (source == null || config?.Clip == null)
            {
                return;
            }

            var duration = config.Clip.length;
            var pitch = Mathf.Abs(source.pitch);
            if (pitch > 0.0001f)
            {
                duration /= pitch;
            }

            CallAfterDelay(duration, () =>
            {
                if (source != null)
                {
                    Destroy(source);
                }

                RemoveSourceFromActive(id, source);
            });
        }

        private void RemoveSourceFromActive(string id, AudioSource source)
        {
            if (!_activeSfxSources.TryGetValue(id, out var list))
            {
                return;
            }

            list.Remove(source);
            if (list.Count == 0)
            {
                _activeSfxSources.Remove(id);
            }
        }

        private void StopAllSfx()
        {
            if (_activeSfxSources.Count == 0)
            {
                return;
            }

            var activeIds = new List<string>(_activeSfxSources.Keys);
            foreach (var id in activeIds)
            {
                StopSfx(id);
            }
        }

        private AudioSource CreateAdditionalSource(SfxConfig config)
        {
            var source = gameObject.AddComponent<AudioSource>();
            ConfigureSource(source, config);
            return source;
        }

        private void ConfigureSource(AudioSource source, SfxConfig config)
        {
            if (source == null || config == null)
            {
                return;
            }

            source.clip = config.Clip;
            source.playOnAwake = false;
            source.volume = Mathf.Clamp01(config.Volume);
            source.pitch = Mathf.Clamp(config.Pitch, -3f, 3f);
            source.spatialBlend = Mathf.Clamp01(config.SpatialBlend);
            source.loop = config.Loop;
            source.outputAudioMixerGroup = config.OutputMixer;
        }

        private void EnsurePrimarySources()
        {
            EnsureSource(ref _bgmSource, $"{nameof(SfxManager)}_BGM");
            EnsureSource(ref _sfxSource, $"{nameof(SfxManager)}_SFX");
        }

        private AudioSource EnsureSource(ref AudioSource source, string name)
        {
            if (source != null)
            {
                return source;
            }

            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.name = name;
            return source;
        }
    }
}
