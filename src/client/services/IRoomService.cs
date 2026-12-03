using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Draw___Guess.Services;

public interface IRoomService
{
    IReadOnlyList<PlayerInfo> CurrentPlayers { get; }
    Task<string> CreateRoomAsync(RoomSettings s);
    Task<bool> JoinRoomAsync(string code);
    event Action<IReadOnlyList<PlayerInfo>>? PlayersChanged;
    event Action<ChatMessage>? ChatReceived;
}
