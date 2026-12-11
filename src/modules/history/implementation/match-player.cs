namespace history.implementation;

internal sealed class MatchPlayer
{
    public Guid MatchId { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public int FinalScore { get; set; }
    public Match Match { get; set; } = null!;
}
