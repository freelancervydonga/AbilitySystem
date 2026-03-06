using System;

namespace com.rpg4online.effects
{
    [System.Serializable]
    public struct GameplayTagContainer
    {
        public uint[] _chunks;
        public GameplayTagContainer(int tag)
        {
            this = default;
            AddTag(tag);
        }
        public bool HasTag(int tagIndex)
        {
            int chunkIndex = tagIndex >> 5;
            int bitIndex = tagIndex & 31;
            return (_chunks[chunkIndex] & (1u << bitIndex)) != 0;
        }
        private void EnsureCapacity(int tagIndex)
        {
            int reqSize = (tagIndex >> 5) + 1;
            if (_chunks == null || _chunks.Length < reqSize)
            {
                Array.Resize(ref _chunks, reqSize);
            }
        }
        public void AddTag(int tagIndex)
        {
            if (tagIndex < 0) return;
            EnsureCapacity(tagIndex);
            int chunkIndex = tagIndex >> 5;
            int bitIndex = tagIndex & 31;
            _chunks[chunkIndex] |= 1u << bitIndex;
        }
        public void RemoveTag(int tagIndex)
        {
            if (_chunks == null || tagIndex < 0) return;
            int chunkIndex = tagIndex >> 5;
            if (chunkIndex >= _chunks.Length) return;
            int bitIndex = tagIndex & 31;
            _chunks[chunkIndex] &= ~(1u << bitIndex);
        }
    }

}
