using Draw___Guess.Services;

namespace client.tests;

public class MockRoomServiceTests
{
    [Fact]
    public void SetLocalPlayer_SetsSelfAndHost_TrimsName_AndFiresPlayersChanged()
    {
        var room = new MockRoomService();
        IReadOnlyList<PlayerInfo>? eventPlayers = null;
        room.PlayersChanged += list => eventPlayers = list;

        room.SetLocalPlayer("  Alice  ", 0, isHost: true);

        Assert.Single(room.CurrentPlayers);
        var player = room.CurrentPlayers[0];
        Assert.Equal("Alice", player.Name);
        Assert.True(player.IsSelf);
        Assert.True(player.IsHost);
        Assert.False(player.IsDrawing);
        Assert.Equal(0, player.Score);
        Assert.NotNull(eventPlayers);
        Assert.Single(eventPlayers!);
    }

    [Fact]
    public void SetLocalPlayer_BlankName_DefaultsToNguoiChoi()
    {
        var room = new MockRoomService();
        room.SetLocalPlayer("   ", 0, isHost: false);

        Assert.Single(room.CurrentPlayers);
        Assert.Equal("Người chơi", room.CurrentPlayers[0].Name);
    }

    [Fact]
    public void JoinPlayer_AllocatesDistinctIcons_AndRejectsCaseInsensitiveDuplicates()
    {
        var room = new MockRoomService();
        var p1 = room.JoinPlayer("  Bob  ", isHost: true);
        var p2 = room.JoinPlayer("Charlie");
        var duplicate = room.JoinPlayer("bob");
        var blank = room.JoinPlayer("   ");

        Assert.NotNull(p1);
        Assert.NotNull(p2);
        Assert.Null(duplicate);
        Assert.Null(blank);
        Assert.Equal(2, room.CurrentPlayers.Count);
        Assert.NotEqual(p1!.AvatarIndex, p2!.AvatarIndex);
        Assert.Equal(IconPoolManager.DefaultPoolSize - 2, room.GetAvailableIcons().Count);
    }

    [Fact]
    public void RemovePlayer_RemovesMatchingPlayer_AndFiresEventOnlyWhenRemoved()
    {
        var room = new MockRoomService();
        room.JoinPlayer("Alice");
        room.JoinPlayer("Bob");

        int eventCount = 0;
        room.PlayersChanged += _ => eventCount++;

        room.RemovePlayer("  ALICE ");
        Assert.Equal(1, eventCount);
        Assert.Single(room.CurrentPlayers);
        Assert.Equal("Bob", room.CurrentPlayers[0].Name);

        room.RemovePlayer("NonExistent");
        room.RemovePlayer("  ");
        Assert.Equal(1, eventCount);
    }

    [Fact]
    public void LeaveRoom_ClearsAllPlayers_AndFiresEvent()
    {
        var room = new MockRoomService();
        room.JoinPlayer("Alice");
        room.JoinPlayer("Bob");

        IReadOnlyList<PlayerInfo>? lastSnapshot = null;
        room.PlayersChanged += list => lastSnapshot = list;

        room.LeaveRoom();

        Assert.Empty(room.CurrentPlayers);
        Assert.NotNull(lastSnapshot);
        Assert.Empty(lastSnapshot!);
    }

    [Fact]
    public async Task CreateRoomAsync_ReturnsSixCharLowercaseAlphanumericCode()
    {
        var room = new MockRoomService();
        bool changedFired = false;
        room.PlayersChanged += _ => changedFired = true;

        string code = await room.CreateRoomAsync(new RoomSettings());

        Assert.Equal(6, code.Length);
        Assert.All(code, c => Assert.True((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')));
        Assert.True(changedFired);
    }

    [Theory]
    [InlineData("ab12cd", true)]
    [InlineData("  AB12CD  ", true)]
    [InlineData("abc", false)]
    [InlineData("abcdefg", false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    public async Task JoinRoomAsync_ValidatesCodeLengthAndFiresChatOnSuccess(string code, bool expected)
    {
        var room = new MockRoomService();
        ChatMessage? systemChat = null;
        room.ChatReceived += msg => systemChat = msg;

        bool result = await room.JoinRoomAsync(code);

        Assert.Equal(expected, result);
        if (expected)
        {
            Assert.NotNull(systemChat);
            Assert.True(systemChat!.IsSystem);
            Assert.Contains(code.Trim().ToLowerInvariant(), systemChat.Text);
        }
        else
        {
            Assert.Null(systemChat);
        }
    }
}
