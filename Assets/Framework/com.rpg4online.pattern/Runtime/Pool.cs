using System;
using UnityEngine.Events;

namespace com.rpg4online.pattern
{
    public sealed class Pool<T> where T : class
    {
        private PoolSlot<T>[] _slots;
        private int _freeHand;     // -1 = none
        private int _freeCount;
        private Func<T> _objectFactory;
        private UnityAction<T> _onAcquire;
        private UnityAction<T> _onRelease;
        public int FreeCount  => _freeCount;
        public int Capacity   => _slots.Length;
        public int ActiveCount => Capacity - _freeCount;

        public Pool(Func<T> objectFactory, UnityAction<T> onAcquire = null, UnityAction<T> onRelease = null, int initialCapacity = 16)
        {
            if (objectFactory == null) throw new ArgumentNullException(nameof(objectFactory));
            if (initialCapacity <= 0) throw new ArgumentOutOfRangeException(nameof(initialCapacity), "Initial capacity must be greater than zero.");

            _objectFactory = objectFactory;
            _onAcquire = onAcquire;
            _onRelease = onRelease;
            _slots = new PoolSlot<T>[initialCapacity];
            _freeHand = -1;
            _freeCount = 0;
            for (int i = 0; i < _slots.Length; i++)
            {
                T obj = _objectFactory();
                _slots[i].Object = obj;
                _slots[i].Generation = 0;
                _slots[i].IsFree = true;
                _slots[i].NextFreeIndex = _freeHand;
                _freeHand = i;
                _freeCount++;
            }
        }

        public PoolHandle Acquire()
        {
            if (_freeHand == -1)
                Expand();

            int index = _freeHand;
            ref PoolSlot<T> slot = ref _slots[index];
            _freeHand = slot.NextFreeIndex;
            slot.Generation++;
            slot.IsFree = false;
            slot.NextFreeIndex = -1;
            _onAcquire?.Invoke(slot.Object);
            _freeCount--;
            return new PoolHandle(index, slot.Generation);
        }

        public void Release(PoolHandle handle)
        {
            ref PoolSlot<T> slot = ref _slots[handle.Index];
            if (slot.IsFree || slot.Generation != handle.Generation)
                return;

            slot.IsFree = true;
            slot.NextFreeIndex = _freeHand;
            _onRelease?.Invoke(slot.Object);
            _freeHand = handle.Index;
            _freeCount++;
        }

        /// <summary>
        /// Lấy object gắn với handle. Trả về null nếu handle không hợp lệ.
        /// </summary>
        public T GetObject(PoolHandle handle)
        {
            if (!handle.IsValid || handle.Index >= _slots.Length)
                return null;
            ref PoolSlot<T> slot = ref _slots[handle.Index];
            if (slot.Generation != handle.Generation || slot.IsFree)
                return null;
            return slot.Object;
        }

        /// <summary>
        /// Thu nhỏ mảng: chỉ loại bỏ slot free ở cuối mảng, không ảnh hưởng active slot.
        /// Nếu slot cuối đang active → dừng ngay, không thu nhỏ thêm.
        /// </summary>
        public void Shrink()
        {
            int newSize = _slots.Length;
            while (newSize > 1 && _slots[newSize - 1].IsFree)
                newSize--;

            if (newSize == _slots.Length)
                return; // không có gì để shrink

            // Rebuild free list từ đầu (bỏ các index >= newSize)
            _freeHand  = -1;
            _freeCount = 0;
            for (int i = 0; i < newSize; i++)
            {
                if (_slots[i].IsFree)
                {
                    _slots[i].NextFreeIndex = _freeHand;
                    _freeHand = i;
                    _freeCount++;
                }
            }

            Array.Resize(ref _slots, newSize);
        }

        private void Expand()
        {
            int oldSize = _slots.Length;
            int newSize = oldSize * 2;
            PoolSlot<T>[] newArray = new PoolSlot<T>[newSize];
            Array.Copy(_slots, newArray, oldSize);
            for (int i = oldSize; i < newSize; i++)
            {
                newArray[i].Object = _objectFactory();
                newArray[i].Generation = 0;
                newArray[i].IsFree = true;
                newArray[i].NextFreeIndex = _freeHand;
                _freeHand = i;
                _freeCount++;
            }
            _slots = newArray;
        }
    }
}
