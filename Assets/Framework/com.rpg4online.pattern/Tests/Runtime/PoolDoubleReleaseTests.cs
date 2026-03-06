using NUnit.Framework;
using System;

namespace com.rpg4online.pattern.Tests
{
    public class PoolDoubleReleaseTests
    {
        private Pool<string> _pool;

        [SetUp]
        public void SetUp()
        {
            int i = 0;
            _pool = new Pool<string>(() => $"obj_{i++}", initialCapacity: 3);
        }

        // ─────────────────────────────────────────
        // 1.1  WarmUp slot count is correct
        // ─────────────────────────────────────────
        [Test]
        public void WarmUp_FreeCountEqualsInitialCapacity()
        {
            Assert.AreEqual(3, _pool.FreeCount,   "After init with capacity=3, FreeCount must be 3");
            Assert.AreEqual(3, _pool.Capacity,    "Capacity must equal initialCapacity");
            Assert.AreEqual(0, _pool.ActiveCount, "No Acquire yet, ActiveCount must be 0");
        }

        // ─────────────────────────────────────────
        // 1.2  Acquire decreases FreeCount
        // ─────────────────────────────────────────
        [Test]
        public void Acquire_DecreasesFreeCount()
        {
            Assert.AreEqual(3, _pool.FreeCount);
            _pool.Acquire(); Assert.AreEqual(2, _pool.FreeCount, "After Acquire #1, FreeCount = 2");
            _pool.Acquire(); Assert.AreEqual(1, _pool.FreeCount, "After Acquire #2, FreeCount = 1");
            _pool.Acquire(); Assert.AreEqual(0, _pool.FreeCount, "After Acquire #3, FreeCount = 0");
        }

        // ─────────────────────────────────────────
        // 1.3  Release increases FreeCount
        // ─────────────────────────────────────────
        [Test]
        public void Release_IncreasesFreeCount()
        {
            var h0 = _pool.Acquire();
            var h1 = _pool.Acquire();
            var h2 = _pool.Acquire();
            Assert.AreEqual(0, _pool.FreeCount);

            _pool.Release(h1); Assert.AreEqual(1, _pool.FreeCount, "After Release #1, FreeCount = 1");
            _pool.Release(h0); Assert.AreEqual(2, _pool.FreeCount, "After Release #2, FreeCount = 2");
            _pool.Release(h2); Assert.AreEqual(3, _pool.FreeCount, "After Release #3, FreeCount = 3");
        }

        // ─────────────────────────────────────────
        // 2.1  Double-release is blocked
        // ─────────────────────────────────────────
        [Test]
        public void DoubleRelease_IsBlocked_FreeCountUnchanged()
        {
            var h = _pool.Acquire();

            _pool.Release(h);
            Assert.AreEqual(3, _pool.FreeCount, "After Release #1, FreeCount = 3");

            _pool.Release(h); // must be ignored
            Assert.AreEqual(3, _pool.FreeCount, "Double release must not increase FreeCount");

            var h1 = _pool.Acquire();
            var h2 = _pool.Acquire();
            Assert.AreNotEqual(h1.Index, h2.Index, "Must not have duplicate index");
        }

        // ─────────────────────────────────────────
        // 2.2  Stale handle is blocked
        // ─────────────────────────────────────────
        [Test]
        public void StaleHandle_IsBlocked()
        {
            var stale = _pool.Acquire();
            _pool.Release(stale);

            var fresh = _pool.Acquire(); // same index, new generation
            Assert.AreEqual(stale.Index, fresh.Index);
            Assert.AreEqual(stale.Generation + 1, fresh.Generation);

            int freeBefore = _pool.FreeCount;
            _pool.Release(stale); // stale -> generation mismatch -> blocked
            Assert.AreEqual(freeBefore, _pool.FreeCount,
                "Releasing a stale handle must not change FreeCount");
        }

        // ─────────────────────────────────────────
        // 4.1  Expand when pool is exhausted
        // ─────────────────────────────────────────
        [Test]
        public void Expand_TriggeredWhenFreeCountIsZero()
        {
            _pool.Acquire();
            _pool.Acquire();
            _pool.Acquire();
            Assert.AreEqual(0, _pool.FreeCount);
            Assert.AreEqual(3, _pool.Capacity);

            var h = _pool.Acquire(); // triggers Expand

            Assert.IsTrue(h.IsValid,           "Handle after Expand must be valid");
            Assert.AreEqual(6, _pool.Capacity, "Capacity must double: 3 x 2 = 6");
            Assert.AreEqual(2, _pool.FreeCount,"After Expand adds 3 and takes 1 -> FreeCount = 2");
        }

        // ─────────────────────────────────────────
        // 4.3  Old handles remain valid after Expand
        // ─────────────────────────────────────────
        [Test]
        public void OldHandles_RemainValid_AfterExpand()
        {
            var h0 = _pool.Acquire();
            var h1 = _pool.Acquire();
            var h2 = _pool.Acquire();
            var h3 = _pool.Acquire(); // triggers Expand

            Assert.IsNotNull(_pool.GetObject(h0), "h0 must still be valid after Expand");
            Assert.IsNotNull(_pool.GetObject(h1), "h1 must still be valid after Expand");
            Assert.IsNotNull(_pool.GetObject(h2), "h2 must still be valid after Expand");
            Assert.IsNotNull(_pool.GetObject(h3), "h3 (new handle) must be valid");

            _pool.Release(h0);
            Assert.AreEqual(3, _pool.FreeCount, "Release h0 after Expand -> FreeCount correct");
        }

        // ─────────────────────────────────────────
        // 4.7  Shrink does not touch active slots
        // ─────────────────────────────────────────
        [Test]
        public void Shrink_DoesNotAffectActiveHandles()
        {
            var h0 = _pool.Acquire();
            var h1 = _pool.Acquire();
            // slots[2] is still free -> Shrink may trim it

            _pool.Shrink();

            Assert.IsNotNull(_pool.GetObject(h0), "h0 must still be valid after Shrink");
            Assert.IsNotNull(_pool.GetObject(h1), "h1 must still be valid after Shrink");
            Assert.AreEqual(2, _pool.ActiveCount, "ActiveCount must not change after Shrink");

            _pool.Release(h0);
            _pool.Release(h1);
            Assert.AreEqual(_pool.Capacity, _pool.FreeCount,
                "After releasing all, FreeCount must equal Capacity");
        }

        // ─────────────────────────────────────────
        // Stress test
        // ─────────────────────────────────────────
        [Test]
        public void StressTest_AlternatingAcquireRelease_NoCorruption()
        {
            const int iterations = 10000;
            const int batchSize  = 50;

            var active = new System.Collections.Generic.List<PoolHandle>(batchSize);
            var seen   = new System.Collections.Generic.HashSet<int>(); // active indices

            for (int iter = 0; iter < iterations; iter++)
            {
                active.Clear();
                seen.Clear();

                for (int i = 0; i < batchSize; i++)
                {
                    var h = _pool.Acquire();

                    Assert.IsTrue(h.IsValid,
                        $"[iter={iter}, i={i}] Handle must be valid");
                    Assert.IsFalse(seen.Contains(h.Index),
                        $"[iter={iter}, i={i}] Index {h.Index} issued twice (duplicate)!");

                    active.Add(h);
                    seen.Add(h.Index);
                }

                // Release in random order (Fisher-Yates shuffle)
                for (int i = active.Count - 1; i > 0; i--)
                {
                    int j = UnityEngine.Random.Range(0, i + 1);
                    (active[i], active[j]) = (active[j], active[i]);
                }

                foreach (var h in active)
                    _pool.Release(h);

                // Double release all -> must be ignored
                foreach (var h in active)
                    _pool.Release(h);
            }

            // After the loop, pool must still work correctly
            seen.Clear();
            for (int i = 0; i < batchSize; i++)
            {
                var h = _pool.Acquire();
                Assert.IsFalse(seen.Contains(h.Index),
                    $"Final check: index {h.Index} is duplicate after stress test");
                seen.Add(h.Index);
            }
        }

        /// <summary>
        /// After WarmUp (JIT compile + pool has enough capacity),
        /// subsequent Acquire/Release calls must not create any GC allocation.
        /// PoolHandle is a struct -> returned by value, no alloc.
        /// Pool.Acquire/Release only operates on struct arrays -> no alloc.
        /// </summary>
        [Test]
        public void NoGCAlloc_AfterWarmUp()
        {
            const int warmUpRounds  = 200;
            const int measureRounds = 10000;
            const int batchSize     = 16;

            // Pre-allocate array to avoid alloc inside the test itself
            var handles = new PoolHandle[batchSize];

            // WarmUp: JIT compile + expand pool to sufficient capacity
            for (int i = 0; i < warmUpRounds; i++)
            {
                for (int j = 0; j < batchSize; j++)
                    handles[j] = _pool.Acquire();
                for (int j = 0; j < batchSize; j++)
                    _pool.Release(handles[j]);
            }

            // Force GC to clean up WarmUp garbage
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
            GC.WaitForPendingFinalizers();
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);

            // Measure GC allocation
            long memBefore = GC.GetTotalMemory(forceFullCollection: false);

            for (int i = 0; i < measureRounds; i++)
            {
                for (int j = 0; j < batchSize; j++)
                    handles[j] = _pool.Acquire();
                for (int j = 0; j < batchSize; j++)
                    _pool.Release(handles[j]);
            }

            long memAfter  = GC.GetTotalMemory(forceFullCollection: false);
            long allocated = memAfter - memBefore;

            Assert.AreEqual(0, allocated,
                $"GC alloc detected: {allocated} bytes after {measureRounds * batchSize * 2} Acquire/Release ops. " +
                $"Pool.Acquire/Release must be zero-alloc after WarmUp.");
        }
    }
}

