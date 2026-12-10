using System.Collections.Concurrent;

namespace draw_and_guess.gameplay.implementation;

internal interface IGameSynchronizer : IDisposable
{
    Task ExecuteRoomActionAsync(
        Guid roomId,
        Func<CancellationToken, ValueTask<IReadOnlyList<Func<CancellationToken, Task>>>> mutation,
        CancellationToken ct = default);

    void RemoveRoom(Guid roomId);
}

internal sealed class GameSynchronizer : IGameSynchronizer
{
    private sealed class RoomGates
    {
        public SemaphoreSlim StateGate { get; } = new(1, 1);
        public SemaphoreSlim NotificationGate { get; } = new(1, 1);
        public int ActiveUsers;
        public bool IsRemoved;
    }

    private readonly ConcurrentDictionary<Guid, RoomGates> _rooms = new();
    private bool _disposed;

    public async Task ExecuteRoomActionAsync(
        Guid roomId,
        Func<CancellationToken, ValueTask<IReadOnlyList<Func<CancellationToken, Task>>>> mutation,
        CancellationToken ct = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(mutation);

        var gates = AcquireGates(roomId);
        IReadOnlyList<Func<CancellationToken, Task>> postActions;

        try
        {
            await gates.StateGate.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                postActions = await mutation(ct).ConfigureAwait(false);
            }
            finally
            {
                gates.StateGate.Release();
            }

            if (postActions.Count > 0)
            {
                await gates.NotificationGate.WaitAsync(ct).ConfigureAwait(false);
                try
                {
                    foreach (var action in postActions)
                    {
                        await action(ct).ConfigureAwait(false);
                    }
                }
                finally
                {
                    gates.NotificationGate.Release();
                }
            }
        }
        finally
        {
            ReleaseGates(roomId, gates);
        }
    }

    public void RemoveRoom(Guid roomId)
    {
        if (_rooms.TryRemove(roomId, out var gates))
        {
            gates.IsRemoved = true;
        }
    }

    private RoomGates AcquireGates(Guid roomId)
    {
        while (true)
        {
            var gates = _rooms.GetOrAdd(roomId, static _ => new RoomGates());
            Interlocked.Increment(ref gates.ActiveUsers);

            if (!gates.IsRemoved && _rooms.TryGetValue(roomId, out var current) && ReferenceEquals(current, gates))
            {
                return gates;
            }

            Interlocked.Decrement(ref gates.ActiveUsers);
        }
    }

    private void ReleaseGates(Guid roomId, RoomGates gates)
    {
        if (Interlocked.Decrement(ref gates.ActiveUsers) == 0 && gates.IsRemoved)
        {
            _rooms.TryRemove(new KeyValuePair<Guid, RoomGates>(roomId, gates));
        }
    }

    public void Dispose()
    {
        _disposed = true;
        _rooms.Clear();
    }
}