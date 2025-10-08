using System;
namespace SHS.HyperCore.Utils.SpecialClasses
{
    [Serializable]
    public class DataPair<TKey, TValue>
    {
        public TKey Key;
        public TValue Value;

        public DataPair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
}