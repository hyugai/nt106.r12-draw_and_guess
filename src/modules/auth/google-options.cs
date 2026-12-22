namespace auth;

// Bound from the "Google" section (Google__ClientId, Google__ClientSecret).
// Both come from a "Desktop app" OAuth client in Google Cloud Console.
// Google sign-in is switched off while either one is missing.
public sealed class GoogleOptions
{
    public const string SectionName = "Google";

    public string ClientId { get; set; } = "";

    public string ClientSecret { get; set; } = "";

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ClientId) &&
        !string.IsNullOrWhiteSpace(ClientSecret);
}
