using System;

namespace com.rpg4online.pattern
{
    public readonly struct PoolHandle : IEquatable<PoolHandle>
    {
        public readonly int Index;
        public readonly int Generation;

        public static readonly PoolHandle Invalid = new PoolHandle(-1, -1);

        public PoolHandle(int index, int generation)
        {
            Index = index;
            Generation = generation;
        }

        public bool IsValid => Index >= 0;

        public bool Equals(PoolHandle other)
            => Index == other.Index && Generation == other.Generation;

        public override string ToString() => $"Handle(idx={Index}, gen={Generation})";
    }
}