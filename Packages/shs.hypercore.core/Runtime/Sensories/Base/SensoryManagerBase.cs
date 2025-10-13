using SHS.HyperCore.Runtime.Utils;

namespace SHS.HyperCore.Runtime.Sensories
{
    public abstract class SensoryBaseManager: HyperMonoBase, ISensory
    {
        public abstract bool IsAvailable { get; }

        public abstract void Activate();

        public abstract void Deactivate();
    }
}