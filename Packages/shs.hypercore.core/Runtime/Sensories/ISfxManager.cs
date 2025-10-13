namespace SHS.HyperCore.Runtime.Sensories
{
    public interface ISfxManager:ISensory
    {
        void PlaySfx(string sfxId);
        void StopSfx(string sfxId);
        void PlayBgm(string bgmId);
        void PauseBgm();
        void ResumeBgm();
        void StopBgm();
        void MuteBgm(bool mute);
        void MuteSfx(bool mute);
        // void SetVolume(float volume);
    }
}
