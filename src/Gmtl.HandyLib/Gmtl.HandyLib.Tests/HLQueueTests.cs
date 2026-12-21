using System;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLQueueTests
    {
        [Fact]
        public void Enqueue_ShouldIncreaseCount_AndRaiseEnqueuedEvent()
        {
            var queue = new HLQueue<string>();
            bool enqueuedRaised = false;

            queue.Enqueued += (_, _) => enqueuedRaised = true;

            queue.Enqueue("first");

            Assert.Equal(1, queue.Count);
            Assert.True(enqueuedRaised);
        }

        [Fact]
        public void Dequeue_ShouldReturnItemsInFifoOrder_AndRaiseDequeuedEvent()
        {
            var queue = new HLQueue<int>();
            bool dequeuedRaised = false;

            queue.Dequeued += (_, _) => dequeuedRaised = true;

            queue.Enqueue(10);
            queue.Enqueue(20);

            int dequeuedItem = queue.Dequeue();

            Assert.Equal(10, dequeuedItem);
            Assert.Equal(1, queue.Count);
            Assert.True(dequeuedRaised);
        }

        [Fact]
        public void Dequeue_OnEmptyQueue_ShouldThrowInvalidOperationException()
        {
            var queue = new HLQueue<object>();

            Assert.Throws<InvalidOperationException>(() => queue.Dequeue());
        }

        [Fact]
        public void EnqueueAndDequeue_WithoutSubscribers_ShouldNotThrow()
        {
            var queue = new HLQueue<int>();

            queue.Enqueue(1);
            int item = queue.Dequeue();

            Assert.Equal(1, item);
            Assert.Equal(0, queue.Count);
        }
    }
}