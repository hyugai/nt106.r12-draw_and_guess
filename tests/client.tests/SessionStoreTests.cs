using Draw___Guess.Session;

namespace client.tests;

public sealed class SessionStoreTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "drawguess-tests", Guid.NewGuid().ToString("N"));
    private readonly DateTimeOffset _now = new(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private string FilePath => Path.Combine(_dir, "session.bin");

    private SessionStore CreateStore() => new(FilePath, () => _now);

    private AuthSession CreateSession(TimeSpan validFor) =>
        new(Guid.NewGuid(), "hoanganh", "jwt.token.value", _now + validFor);

    [Fact]
    public void SignIn_WithRemember_CanBeRestoredByNewStore()
    {
        var session = CreateSession(TimeSpan.FromHours(1));
        CreateStore().SignIn(session, remember: true);

        var restored = CreateStore().TryRestore();

        Assert.Equal(session, restored);
    }

    [Fact]
    public void SavedFile_DoesNotContainPlainToken()
    {
        CreateStore().SignIn(CreateSession(TimeSpan.FromHours(1)), remember: true);

        string raw = File.ReadAllText(FilePath);

        Assert.DoesNotContain("jwt.token.value", raw);
    }

    [Fact]
    public void SignIn_WithoutRemember_KeepsSessionInMemoryOnly()
    {
        var store = CreateStore();
        store.SignIn(CreateSession(TimeSpan.FromHours(1)), remember: false);

        Assert.Equal("jwt.token.value", store.AccessToken);
        Assert.False(File.Exists(FilePath));
        Assert.Null(CreateStore().TryRestore());
    }

    [Fact]
    public void SignOut_ClearsMemoryAndSavedFile()
    {
        var store = CreateStore();
        store.SignIn(CreateSession(TimeSpan.FromHours(1)), remember: true);

        store.SignOut();

        Assert.Null(store.Current);
        Assert.Null(store.AccessToken);
        Assert.False(File.Exists(FilePath));
    }

    [Fact]
    public void TryRestore_ExpiredToken_ReturnsNullAndDeletesFile()
    {
        CreateStore().SignIn(CreateSession(TimeSpan.FromSeconds(10)), remember: true);

        Assert.Null(CreateStore().TryRestore());
        Assert.False(File.Exists(FilePath));
    }

    [Fact]
    public void TryRestore_CorruptFile_ReturnsNull()
    {
        Directory.CreateDirectory(_dir);
        File.WriteAllBytes(FilePath, [1, 2, 3, 4]);

        Assert.Null(CreateStore().TryRestore());
        Assert.False(File.Exists(FilePath));
    }

    public void Dispose()
    {
        if (Directory.Exists(_dir))
            Directory.Delete(_dir, recursive: true);
    }
}
