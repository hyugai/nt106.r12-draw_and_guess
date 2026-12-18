using System.Collections.Concurrent;

namespace gameplay.implementation;

internal interface IRoundTimer : IAsyncDisposable
{
    void StartRoundTimer(
        Guid roomId,
        int roundNumber,
        TimeSpan duration,
        Func<Guid, int, CancellationToken, Task> onTimeout,
        TimeSpan? hintInterval = null,
        Func<Guid, int, CancellationToken, Task>? onHint = null);

    void CancelRoomTimer(Guid roomId);
}

internal sealed class RoundTimer : IRoundTimer
{
    private sealed class TimerEntry : IDisposable
    {
        private readonly object _sync = new();
        private readonly CancellationTokenSource _cts;
        private bool _disposed;

        public TimerEntry(int roundNumber, CancellationTokenSource cts)
        {
            RoundNumber = roundNumber;
            _cts = cts;
            Token = cts.Token;
        }

        public int RoundNumber { get; }
        public CancellationToken Token { get; }
        public Task? RunnerTask { get; set; }

        public void Cancel()
        {
            lock (_sync)
            {
                if (!_disposed)
                    _cts.Cancel();
            }
        }

        public void Dispose()
        {
            lock (_sync)
            {
                if (_disposed)
                    return;
                _disposed = true;
                _cts.Dispose();
            }
        }
    }

    private readonly ConcurrentDictionary<Guid, TimerEntry> _entries = new();
    private readonly TimeProvider _timeProvider;
    private readonly CancellationTokenSource _shutdownCts = new();
    private int _disposed;

    public RoundTimer(TimeProvider? timeProvider = null)
    {
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public void StartRoundTimer(
        Guid roomId,
        int roundNumber,
        TimeSpan duration,
        Func<Guid, int, CancellationToken, Task> onTimeout,
        TimeSpan? hintInterval = null,
        Func<Guid, int, CancellationToken, Task>? onHint = null)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        ArgumentNullException.ThrowIfNull(onTimeout);

        if (duration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration), "Round duration must be positive.");

        var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_shutdownCts.Token);
        var nextEntry = new TimerEntry(roundNumber, linkedCts);

        _entries.AddOrUpdate(
            roomId,
            _ => nextEntry,
            (_, previous) =>
            {
                previous.Cancel();
                return nextEntry;
            });

        nextEntry.RunnerTask = RunTimerLoopAsync(roomId, nextEntry, duration, onTimeout, hintInterval, onHint);
    }

    public void CancelRoomTimer(Guid roomId)
    {
        if (_entries.TryRemove(roomId, out var existing))
        {
            existing.Cancel();
        }
    }

    private async Task RunTimerLoopAsync(
        Guid roomId,
        TimerEntry entry,
        TimeSpan duration,
        Func<Guid, int, CancellationToken, Task> onTimeout,
        TimeSpan? hintInterval,
        Func<Guid, int, CancellationToken, Task>? onHint)
    {
        var token = entry.Token;
        var tasks = new List<Task>();

        if (hintInterval is { } interval && interval > TimeSpan.Zero && onHint is not null)
        {
            for (var offset = interval; offset < duration; offset += interval)
            {
                tasks.Add(RunScheduledCallbackAsync(roomId, entry, offset, token, onHint));
            }
        }

        tasks.Add(RunScheduledCallbackAsync(roomId, entry, duration, token, onTimeout));

        try
        {
            await Task.WhenAll(tasks).ConfigureAwait(false);
        }
        finally
        {
            _entries.TryRemove(new KeyValuePair<Guid, TimerEntry>(roomId, entry));
            entry.Dispose();
        }
    }

    private async Task RunScheduledCallbackAsync(
        Guid roomId,
        TimerEntry entry,
        TimeSpan delay,
        CancellationToken token,
        Func<Guid, int, CancellationToken, Task> callback)
    {
        try
        {
            await Task.Delay(delay, _timeProvider, token).ConfigureAwait(false);

            if (token.IsCancellationRequested)
                return;

            if (_entries.TryGetValue(roomId, out var current) && ReferenceEquals(current, entry))
            {
                await callback(roomId, entry.RoundNumber, _shutdownCts.Token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // Hủy hợp lệ khi vòng kết thúc sớm hoặc server tắt
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        await _shutdownCts.CancelAsync().ConfigureAwait(false);

        var activeTasks = new List<Task>();
        foreach (var pair in _entries)
        {
            if (_entries.TryRemove(pair.Key, out var entry))
            {
                entry.Cancel();
                if (entry.RunnerTask is not null)
                    activeTasks.Add(entry.RunnerTask);
            }
        }

        if (activeTasks.Count > 0)
            await Task.WhenAll(activeTasks).ConfigureAwait(false);

        _shutdownCts.Dispose();
    }
}