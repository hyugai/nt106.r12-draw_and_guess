namespace Draw___Guess.Services;

// Keeps the last username on this computer when the player ticks "Ghi nhớ tài khoản".
// The password and the access token are never stored.
internal sealed class RememberedAccount(string path)
{
    public static RememberedAccount Default { get; } = new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DrawAndGuess", "account.txt"));

    public string? Load()
    {
        try
        {
            var username = File.Exists(path) ? File.ReadAllText(path).Trim() : string.Empty;
            return username.Length == 0 ? null : username;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    // A null username forgets the saved one.
    public void Save(string? username)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                if (File.Exists(path))
                    File.Delete(path);
                return;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, username.Trim());
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Remembering the name is optional; signing in must still work.
        }
    }
}
