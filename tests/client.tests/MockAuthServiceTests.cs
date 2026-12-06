using Draw___Guess.Services;

namespace client.tests;

public class MockAuthServiceTests
{
    [Theory]
    [InlineData("admin", "Demo@123", true)]
    [InlineData("  ADMIN  ", "Demo@123", true)]
    [InlineData("client", "Demo@123", true)]
    [InlineData("admin", "wrongpass", false)]
    [InlineData("unknown_user", "Demo@123", false)]
    [InlineData("", "Demo@123", false)]
    [InlineData("admin", "   ", false)]
    public async Task LoginAsync_ReturnsExpectedResult(string user, string pass, bool expected)
    {
        var auth = new MockAuthService();
        var result = await auth.LoginAsync(user, pass);
        Assert.Equal(expected, result.Succeeded);
    }

    [Fact]
    public async Task RegisterAsync_NewUser_SucceedsAndAllowsLogin()
    {
        var auth = new MockAuthService();
        string uniqueUser = $"user_{Guid.NewGuid():N}"[..16];

        bool registered = (await auth.RegisterAsync($" {uniqueUser} ", $" {uniqueUser}@uit.edu.vn ", "Pass123")).Succeeded;
        bool loggedIn = (await auth.LoginAsync(uniqueUser, "Pass123")).Succeeded;

        Assert.True(registered);
        Assert.True(loggedIn);
    }

    [Theory]
    [InlineData("", "a@b.com", "123456")]
    [InlineData("newuser", "", "123456")]
    [InlineData("newuser", "a@b.com", "12345")]
    [InlineData("admin", "dup@uit.edu.vn", "Demo@123")]
    public async Task RegisterAsync_InvalidOrDuplicate_ReturnsFalse(string user, string email, string pass)
    {
        var auth = new MockAuthService();
        bool result = (await auth.RegisterAsync(user, email, pass)).Succeeded;
        Assert.False(result);
    }

    [Fact]
    public async Task SendOtpAsync_CompletesSuccessfully()
    {
        var auth = new MockAuthService();
        await auth.SendOtpAsync("admin@uit.edu.vn");
    }

    [Theory]
    [InlineData("", "NewPass1", false)]
    [InlineData("123456", "12345", false)]
    public async Task ResetPasswordAsync_InvalidOtpOrShortPassword_ReturnsFalse(string otp, string newPass, bool expected)
    {
        var auth = new MockAuthService();
        bool result = await auth.ResetPasswordAsync("admin@uit.edu.vn", otp, newPass);
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task ResetPasswordAsync_ValidRequest_UpdatesRegisteredUserPassword()
    {
        var auth = new MockAuthService();
        string uniqueUser = $"rst_{Guid.NewGuid():N}"[..16];
        string email = $"{uniqueUser}@uit.edu.vn";

        Assert.True((await auth.RegisterAsync(uniqueUser, email, "OldPass1")).Succeeded);
        Assert.True(await auth.ResetPasswordAsync(email, "654321", "NewPass1"));

        Assert.False((await auth.LoginAsync(uniqueUser, "OldPass1")).Succeeded);
        Assert.True((await auth.LoginAsync(uniqueUser, "NewPass1")).Succeeded);
    }
}
