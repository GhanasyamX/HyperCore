namespace SHS.HyperCore.Runtime.Sensories
{
    public interface ISensory
    {
        bool IsAvailable { get; }
        void Activate();
        void Deactivate();
    }
}