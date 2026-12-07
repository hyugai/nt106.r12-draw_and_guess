using auth.implementation;
using auth.tests.support;
using Microsoft.Extensions.Time.Testing;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace auth.tests.unit;

public sealed class JwtTokenServiceTests
{
    private static readonly User Player = new()
    {
        Id = Guid.NewGuid(),
        Username = "player01"
    };

    private static async Task<TokenValidationResult> ValidateAsync(
        string token, string key = TestSettings.JwtKey)
    {
        var parameters = TestSettings.Jwt(key).CreateValidationParameters();
        return await new JsonWebTokenHandler().ValidateTokenAsync(token, parameters);
    }

    [Fact]
    public async Task CreatedToken_IsValid_AndCarriesIdentity()
    {
        // Arrange
        var service = new JwtTokenService(TestSettings.JwtOptionsFor(), TimeProvider.System);

        // Act
        var (token, expiresAt) = service.CreateToken(Player);
        var result = await ValidateAsync(token);

        // Assert
        Assert.True(result.IsValid, result.Exception?.Message);
        Assert.Equal(Player.Id.ToString(), result.Claims[JwtRegisteredClaimNames.Sub]);
        Assert.Equal(Player.Username, result.Claims[JwtRegisteredClaimNames.UniqueName]);
        Assert.InRange(expiresAt - DateTimeOffset.UtcNow,
            TimeSpan.FromMinutes(59), TimeSpan.FromMinutes(61));
    }

    [Fact]
    public async Task ExpiredToken_IsRejected()
    {
        // Arrange: issue a token two hours in the past (lifetime = 60 min)
        var clock = new FakeTimeProvider(DateTimeOffset.UtcNow.AddHours(-2));
        var service = new JwtTokenService(TestSettings.JwtOptionsFor(), clock);

        // Act
        var (token, _) = service.CreateToken(Player);
        var result = await ValidateAsync(token);

        // Assert
        Assert.False(result.IsValid);
        Assert.IsType<SecurityTokenExpiredException>(result.Exception);
    }

    [Fact]
    public async Task TamperedToken_IsRejected()
    {
        // Arrange
        var service = new JwtTokenService(TestSettings.JwtOptionsFor(), TimeProvider.System);
        var (token, _) = service.CreateToken(Player);

        // Act: replace the payload with one claiming a different user
        var parts = token.Split('.');
        var forged = new JsonWebTokenHandler().CreateToken(
            $$"""{"sub":"{{Guid.NewGuid()}}","unique_name":"admin"}""");
        parts[1] = forged.Split('.')[1];
        var result = await ValidateAsync(string.Join('.', parts));

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task TokenSignedWithAnotherKey_IsRejected()
    {
        // Arrange
        var otherKey = "another-signing-key-0123456789-abcdefgh";
        var service = new JwtTokenService(TestSettings.JwtOptionsFor(otherKey), TimeProvider.System);

        // Act
        var (token, _) = service.CreateToken(Player);
        var result = await ValidateAsync(token);

        // Assert
        Assert.False(result.IsValid);
    }
}
