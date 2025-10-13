using System.Collections.Generic;
using UnityEngine;

namespace SHS.HyperCore.Runtime.Sensories.Configs
{
    [CreateAssetMenu(
        fileName = "SfxLibraryConfig",
        menuName = "HyperCore/Sensories/SFX Library",
        order = 1)]
    public sealed class SfxLibraryConfig : ScriptableObject
    {
        [SerializeField]
        private List<SfxConfig> _sfxConfigs = new();

        [SerializeField]
        private List<SfxConfig> _bgmConfigs = new();

        public IReadOnlyList<SfxConfig> SfxConfigs => _sfxConfigs;
        public IReadOnlyList<SfxConfig> BgmConfigs => _bgmConfigs;

        public void GetSfxConfigs(List<SfxConfig> buffer)
        {
            if (buffer == null)
            {
                return;
            }

            buffer.Clear();
            if (_sfxConfigs == null || _sfxConfigs.Count == 0)
            {
                return;
            }

            buffer.AddRange(_sfxConfigs);
        }

        public void GetBgmConfigs(List<SfxConfig> buffer)
        {
            if (buffer == null)
            {
                return;
            }

            buffer.Clear();
            if (_bgmConfigs == null || _bgmConfigs.Count == 0)
            {
                return;
            }

            buffer.AddRange(_bgmConfigs);
        }
    }
}
