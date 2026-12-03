namespace draw_and_guess.contracts;

public sealed record PlayerIdentity(
    Guid UserId,
    string Username
);
