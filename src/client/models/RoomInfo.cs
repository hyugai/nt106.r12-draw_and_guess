namespace Draw___Guess.Models
{
    public class PlayerInfo
    {
        public string Id { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public int Score { get; set; } = 0;
        public bool IsDrawer { get; set; } = false;
        public bool HasGuessed { get; set; } = false;
        public bool IsHost { get; set; } = false;
    }

    public class RoomInfo
    {
        public string RoomId { get; set; } = string.Empty;
        public string RoomName { get; set; } = string.Empty;
        public int PlayerCount { get; set; } = 0;
        public int MaxPlayers { get; set; } = 8;
        public bool HasPassword { get; set; } = false;
        public bool IsPlaying { get; set; } = false;
    }
}
