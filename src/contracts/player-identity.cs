namespace contracts;

public sealed record PlayerIdentity(
    Guid UserId,
    string Username
);
