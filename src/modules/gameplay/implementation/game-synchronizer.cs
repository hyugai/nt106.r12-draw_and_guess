namespace gameplay.implementation;

internal interface IGameSynchronizer
{
    Task ExecuteRoomActionAsync(
        Guid roomId,
        Func<IReadOnlyList<Func<Task>>> mutate,
        CancellationToken ct = default);
}

internal sealed class GameSynchronizer : IGameSynchronizer, IDisposable
{
    private sealed class RoomQueue
    {
        public SemaphoreSlim StateGate { get; } = new(1, 1);
        public Task LastDispatch { get; set; } = Task.CompletedTask;
        public int Users { get; set; }
    }

    private readonly Dictionary<Guid, RoomQueue> _rooms = new();
    private bool _disposed;

    public async Task ExecuteRoomActionAsync(
        Guid roomId,
        Func<IReadOnlyList<Func<Task>>> mutate,
        CancellationToken ct = default)
    {
        var room = Acquire(roomId);
        try
        {
            await room.StateGate.WaitAsync(ct);
            TaskCompletionSource? dispatchReady = null;
            Task? dispatch = null;
            try
            {
                var actions = mutate();
                if (actions.Count > 0)
                {
                    dispatchReady = new(TaskCreationOptions.RunContinuationsAsynchronously);
                    dispatch = DispatchAsync(room.LastDispatch, dispatchReady.Task, actions);
                    room.LastDispatch = dispatch;
                }
            }
            finally
            {
                room.StateGate.Release();
                dispatchReady?.SetResult();
            }

            if (dispatch is not null)
                await dispatch;
        }
        finally
        {
            Release(roomId, room);
        }
    }

    private static async Task DispatchAsync(Task previous, Task ready, IReadOnlyList<Func<Task>> actions)
    {
        try
        {
            await previous;
        }
        catch (Exception)
        {
            // The preceding caller observes its own failure.
        }

        await ready;
        foreach (var action in actions)
            await action();
    }

    private RoomQueue Acquire(Guid roomId)
    {
        lock (_rooms)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (!_rooms.TryGetValue(roomId, out var room))
            {
                room = new RoomQueue();
                _rooms.Add(roomId, room);
            }

            room.Users++;
            return room;
        }
    }

    private void Release(Guid roomId, RoomQueue room)
    {
        lock (_rooms)
        {
            if (--room.Users == 0)
            {
                _rooms.Remove(roomId);
                room.StateGate.Dispose();
            }
        }
    }

    public void Dispose()
    {
        lock (_rooms)
        {
            _disposed = true;
        }
    }
}
