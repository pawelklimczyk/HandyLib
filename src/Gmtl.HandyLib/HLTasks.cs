using System;
using System.Threading;
using System.Threading.Tasks;

namespace Gmtl.HandyLib
{
    /// <summary>
    /// System.Threading.Tasks extensions
    /// </summary>
    public class HLTasks
    {
        /// <summary>
        /// Sleep for tasks with cancellation token support
        /// </summary>
        /// <param name="seconds">sleep duration in seconds</param>
        /// <param name="tokens">external tokens</param>
        /// <returns></returns>
        public static async Task PrimitiveSleep(int seconds, params CancellationToken[] tokens)
        {
            try
            {
                if (tokens == null || tokens.Length == 0)
                {
                    await Task.Delay(TimeSpan.FromSeconds(seconds));
                }
                else
                {
                    using (CancellationTokenSource linkedCts =
                        CancellationTokenSource.CreateLinkedTokenSource(tokens))
                    {
                        await Task.Delay(TimeSpan.FromSeconds(seconds), linkedCts.Token);
                    }
                }
            }
            catch (OperationCanceledException) { }
        }
    }
}
