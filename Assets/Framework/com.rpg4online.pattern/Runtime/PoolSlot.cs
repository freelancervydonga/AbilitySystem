namespace com.rpg4online.pattern
{
    internal struct PoolSlot<T> where T : class
    {
        public T Object;
        public int Generation;
        public bool IsFree;
        public int NextFreeIndex;
    }
}