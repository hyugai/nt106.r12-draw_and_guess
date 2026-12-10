using System.Collections.Concurrent;

namespace draw_and_guess.gameplay.implementation;

internal interface IRoundTimer : IAsyncDisposable
{
    void StartRoundTimer(
        Guid roomId,
        int roundNumber,
        TimeSpan duration,
        Func<Guid, int, CancellationToken, Task> onTimeout);

    void CancelRoomTimer(Guid roomId);
}

internal sealed class RoundTimer : IRoundTimer
{
    private sealed class TimerEntry(int roundNumber, CancellationTokenSource cts) : IDisposable
    {
        public int RoundNumber { get; } = roundNumber;
        public CancellationTokenSource Cts { get; } = cts;
        public Task? RunnerTask { get; set; }

        public void Dispose() => Cts.Dispose();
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
        Func<Guid, int, CancellationToken, Task> onTimeout)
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
                previous.Cts.Cancel();
                previous.Dispose();
                return nextEntry;
            });

        nextEntry.RunnerTask = RunTimerLoopAsync(roomId, nextEntry, duration, onTimeout);
    }

    public void CancelRoomTimer(Guid roomId)
    {
        if (_entries.TryRemove(roomId, out var existing))
        {
            existing.Cts.Cancel();
            existing.Dispose();
        }
    }

    private async Task RunTimerLoopAsync(
        Guid roomId,
        TimerEntry entry,
        TimeSpan duration,
        Func<Guid, int, CancellationToken, Task> onTimeout)
    {
        var token = entry.Cts.Token;
        try
        {
            await Task.Delay(duration, _timeProvider, token).ConfigureAwait(false);

            if (token.IsCancellationRequested)
                return;

            if (_entries.TryGetValue(roomId, out var current) && ReferenceEquals(current, entry))
            {
                await onTimeout(roomId, entry.RoundNumber, _shutdownCts.Token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // Hủy hợp lệ khi vòng kết thúc sớm hoặc server tắt
        }
        finally
        {
            if (_entries.TryRemove(new KeyValuePair<Guid, TimerEntry>(roomId, entry)))
            {
                entry.Dispose();
            }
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
                entry.Cts.Cancel();
                if (entry.RunnerTask is not null)
                    activeTasks.Add(entry.RunnerTask);
                entry.Dispose();
            }
        }

        if (activeTasks.Count > 0)
            await Task.WhenAll(activeTasks).ConfigureAwait(false);

        _shutdownCts.Dispose();
    }
}