using auth.tests.support;
using contracts.auth;
using Microsoft.Extensions.DependencyInjection;

namespace auth.tests.unit;

// Invalid input must be rejected before any database access, so these tests
// use an unreachable connection string: reaching the database would fail.
public sealed class AuthServiceInputTests : IDisposable
{
    private const string Unreachable =
        "Host=127.0.0.1;Port=1;Database=none;Username=none;Password=none;Timeout=1";

    private readonly ServiceProvider _services = TestSettings.BuildServices(Unreachable);
    private readonly AsyncServiceScope _scope;
    private readonly IAuthService _auth;

    public AuthServiceInputTests()
    {
        _scope = _services.CreateAsyncScope();
        _auth = _scope.ServiceProvider.GetRequiredService<IAuthService>();
    }

    [Theory]
    [InlineData("", "Abc123", null)]
    [InlineData("ab", "Abc123", null)]
    [InlineData("1player", "Abc123", null)]
    [InlineData("player01", "abc", null)]
    [InlineData("player01", "abcdef1", null)]
    [InlineData("player01", "Abc123", "not-an-email")]
    public async Task Register_InvalidInput_ReturnsInvalidInput(
        string username, string password, string? email)
    {
        var result = await _auth.RegisterAsync(new RegisterRequest(username, password, email));

        Assert.False(result.Succeeded);
        Assert.Equal(RegisterError.InvalidInput, result.Error);
        Assert.Null(result.Auth);
        Assert.False(string.IsNullOrWhiteSpace(result.Message));
    }

    [Theory]
    [InlineData("", "Abc123")]
    [InlineData("   ", "Abc123")]
    [InlineData("player01", "")]
    [InlineData("player_name_that_is_too_long", "Abc123")]
    public async Task Login_MissingOrOversizedInput_ReturnsNull(string username, string password)
    {
        var result = await _auth.LoginAsync(new LoginRequest(username, password));

        Assert.Null(result);
    }

    public void Dispose()
    {
        _scope.Dispose();
        _services.Dispose();
    }
}
