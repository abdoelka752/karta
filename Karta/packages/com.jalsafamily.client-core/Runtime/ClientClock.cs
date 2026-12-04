using System;
using System.Diagnostics;
namespace Jalsa.Client
{
    // UTC is a display hint only. Retry enforcement must use monotonic elapsed time.
    public interface IClientClock
    {
        DateTimeOffset GetUtcNow();
        long GetTimestamp();
        TimeSpan GetElapsedTime(long startTimestamp);
    }
    public sealed class MonotonicClientClock : IClientClock
    {
        public static readonly MonotonicClientClock Instance = new MonotonicClientClock();
        private MonotonicClientClock() { }
        public DateTimeOffset GetUtcNow() => DateTimeOffset.UtcNow;
        public long GetTimestamp() => Stopwatch.GetTimestamp();
        public TimeSpan GetElapsedTime(long startTimestamp) =>
            TimeSpan.FromTicks((long)((Stopwatch.GetTimestamp() - startTimestamp) * (TimeSpan.TicksPerSecond / (double)Stopwatch.Frequency)));
    }
}
