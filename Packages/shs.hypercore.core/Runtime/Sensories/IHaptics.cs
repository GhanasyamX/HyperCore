namespace SHS.HyperCore.Sensories
{
    public interface IHaptics
    {
        bool IsAvailable { get; }
        bool Supports(HapticType type);
        bool TryTrigger(HapticType type, float intensity = 1f);
        bool TryTriggerPattern(string patternId);
    }

    public interface IHapticsProvider
    {
        string Id { get; }
        bool IsAvailable { get; }
        bool Supports(HapticType type);
        bool TryTrigger(HapticType type, float intensity);
        bool TryTriggerPattern(string patternId);
    }

    public enum HapticType
    {
        Light,
        Medium,
        Heavy,
        Selection,
        Success,
        Warning,
        Failure
    }
}
