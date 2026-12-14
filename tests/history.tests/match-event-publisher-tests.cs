using System.Threading.Channels;
using contracts.history;
using history.implementation;

namespace history.tests;

public sealed class MatchEventPublisherTests
{
    [Fact]
    public async Task PublishAsync_EnqueuesCompletedMatch()
    {
        var channel = Channel.CreateBounded<MatchCompletedEvent>(1);
        var publisher = new MatchEventPublisher(channel);
        var match = new MatchCompletedEvent(
            Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UtcNow,
            [new MatchPlayerResult(Guid.NewGuid(), "player", 100)]);

        await publisher.PublishAsync(match);

        Assert.True(channel.Reader.TryRead(out var queued));
        Assert.NotNull(queued);
        Assert.Equal(match.MatchId, queued.MatchId);
        Assert.Equal(match.RoomId, queued.RoomId);
        Assert.Equal(match.CompletedAt, queued.CompletedAt);
        Assert.Equal(match.Players.ToArray(), queued.Players.ToArray());
    }

    [Fact]
    public async Task PublishAsync_SnapshotsPlayersBeforeWaitingForChannelSpace()
    {
        var channel = Channel.CreateBounded<MatchCompletedEvent>(1);
        var publisher = new MatchEventPublisher(channel);
        var player = new MatchPlayerResult(Guid.NewGuid(), "player", 100);
        var players = new List<MatchPlayerResult> { player };
        var match = new MatchCompletedEvent(
            Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UtcNow, players);
        await publisher.PublishAsync(match);

        var pendingPublish = publisher.PublishAsync(match with { MatchId = Guid.NewGuid() }).AsTask();
        Assert.False(pendingPublish.IsCompleted);
        players[0] = player with { FinalScore = 200 };

        Assert.True(channel.Reader.TryRead(out var first));
        await pendingPublish.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(channel.Reader.TryRead(out var second));

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.Equal(player, Assert.Single(first.Players));
        Assert.Equal(player, Assert.Single(second.Players));
    }
}
