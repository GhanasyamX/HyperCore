using UnityEngine;
using UnityEngine.Audio;

namespace SHS.HyperCore.Runtime.Sensories.Configs
{
    [CreateAssetMenu(
        fileName = "SfxConfig",
        menuName = "HyperCore/Sensories/SFX Config",
        order = 0)]
    public sealed class SfxConfig : ScriptableObject
    {
        [SerializeField]
        private string _id = "sfx.id";

        [SerializeField]
        private AudioClip _clip;

        [SerializeField, Range(0f, 1f)]
        private float _volume = 1f;

        [SerializeField]
        private bool _loop;

        [SerializeField, Range(-3f, 3f)]
        private float _pitch = 1f;

        [SerializeField, Range(0f, 1f)]
        private float _spatialBlend;

        [SerializeField]
        private AudioMixerGroup _outputMixer;

        public string Id => _id;
        public AudioClip Clip => _clip;
        public float Volume => _volume;
        public bool Loop => _loop;
        public float Pitch => _pitch;
        public float SpatialBlend => _spatialBlend;
        public AudioMixerGroup OutputMixer => _outputMixer;

        private void OnValidate()
        {
            _id = string.IsNullOrWhiteSpace(_id) ? string.Empty : _id.Trim();
            _volume = Mathf.Clamp01(_volume);
            _pitch = Mathf.Clamp(_pitch, -3f, 3f);
            _spatialBlend = Mathf.Clamp01(_spatialBlend);
        }
    }
}
