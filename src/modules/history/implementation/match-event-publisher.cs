using System.Threading.Channels;
using draw_and_guess.contracts.history;

namespace draw_and_guess.history.implementation;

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
