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
        return channel.Writer.WriteAsync(match, ct);
    }
}
