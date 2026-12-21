using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLTasksTests
    {
        [Fact]
        public async Task PrimitiveSleep_WithoutAnyToken_ShouldCompleteAfterConfiguredDuration()
        {
            var stopwatch = Stopwatch.StartNew();

            await HLTasks.PrimitiveSleep(1);

            stopwatch.Stop();
            Assert.True(stopwatch.ElapsedMilliseconds >= 900);
        }

        [Fact]
        public async Task PrimitiveSleep_WithUncancelledToken_ShouldCompleteAfterConfiguredDuration()
        {
            var stopwatch = Stopwatch.StartNew();

            await HLTasks.PrimitiveSleep(1, CancellationToken.None);

            stopwatch.Stop();
            Assert.True(stopwatch.ElapsedMilliseconds >= 900);
        }

        [Fact]
        public async Task PrimitiveSleep_WithCancelledToken_ShouldReturnWithoutThrowing()
        {
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            var stopwatch = Stopwatch.StartNew();
            await HLTasks.PrimitiveSleep(30, cts.Token);
            stopwatch.Stop();

            Assert.True(stopwatch.ElapsedMilliseconds < 5000);
        }

        [Fact]
        public async Task PrimitiveSleep_CancelledPartway_ShouldReturnBeforeFullDuration()
        {
            using var cts = new CancellationTokenSource();
            cts.CancelAfter(200);

            var stopwatch = Stopwatch.StartNew();
            await HLTasks.PrimitiveSleep(30, cts.Token);
            stopwatch.Stop();

            Assert.True(stopwatch.ElapsedMilliseconds < 5000);
        }
    }
}
