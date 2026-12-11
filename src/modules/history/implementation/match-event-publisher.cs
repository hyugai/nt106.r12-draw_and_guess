using System.Threading.Channels;
using contracts.history;

namespace history.implementation;

internal sealed class MatchEventPublisher(
    Channel<MatchCompletedEvent> channel
) : IMatchEventPublisher
{
    public ValueTask PublishAsync(
        MatchCompletedEvent match,
        CancellationToken ct = default)
    {
        var snapshot = match with
        {
            Players = Array.AsReadOnly(match.Players.ToArray())
        };

        return channel.Writer.WriteAsync(snapshot, ct);
    }
}
