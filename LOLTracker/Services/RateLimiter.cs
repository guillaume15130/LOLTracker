using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace LOLTracker.Services
{
    // Riot API: 20 req/s, 100 req/2min
    public class RateLimiter
    {
        private readonly SemaphoreSlim _semaphore = new(1, 1);
        private readonly Queue<DateTime> _secondWindow = new();
        private readonly Queue<DateTime> _twoMinWindow = new();
        private const int MaxPerSecond = 18;
        private const int MaxPer2Min = 95;

        public async Task WaitAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var now = DateTime.UtcNow;
                CleanWindow(_secondWindow, now, TimeSpan.FromSeconds(1));
                CleanWindow(_twoMinWindow, now, TimeSpan.FromMinutes(2));

                if (_secondWindow.Count >= MaxPerSecond)
                {
                    var oldest = _secondWindow.Peek();
                    var wait = (oldest + TimeSpan.FromSeconds(1)) - DateTime.UtcNow;
                    if (wait > TimeSpan.Zero)
                        await Task.Delay(wait);
                }

                if (_twoMinWindow.Count >= MaxPer2Min)
                {
                    var oldest = _twoMinWindow.Peek();
                    var wait = (oldest + TimeSpan.FromMinutes(2)) - DateTime.UtcNow;
                    if (wait > TimeSpan.Zero)
                        await Task.Delay(wait);
                }

                now = DateTime.UtcNow;
                _secondWindow.Enqueue(now);
                _twoMinWindow.Enqueue(now);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private static void CleanWindow(Queue<DateTime> window, DateTime now, TimeSpan span)
        {
            while (window.Count > 0 && now - window.Peek() > span)
                window.Dequeue();
        }
    }
}
