namespace history.implementation;

internal sealed class Match
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public DateTimeOffset CompletedAt { get; set; }
    public List<MatchPlayer> Players { get; set; } = [];
}
