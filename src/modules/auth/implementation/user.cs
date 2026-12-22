namespace auth.implementation;

internal sealed class User
{
    public Guid Id { get; set; }

    // Username as the user typed it (display form).
    public string Username { get; set; } = "";

    // Upper-invariant form, used for case-insensitive uniqueness.
    public string NormalizedUsername { get; set; } = "";

    // Empty for accounts that only sign in with Google.
    public string PasswordHash { get; set; } = "";

    // Google's stable account id ("sub"); null for password accounts.
    public string? GoogleSubject { get; set; }

    public string? Email { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? LastLoginAt { get; set; }

    public static string Normalize(string username) =>
        username.Trim().ToUpperInvariant();
}
