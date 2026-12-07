using auth.implementation;

namespace auth.tests.unit;

public sealed class AuthValidatorTests
{
    [Theory]
    [InlineData("abcd")]
    [InlineData("player_01")]
    [InlineData("_hidden")]
    [InlineData("A1234567890123456789")] // 20 chars
    public void ValidUsername_HasNoError(string username)
    {
        Assert.Null(AuthValidator.ValidateUsername(username));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]                    // too short
    [InlineData("A12345678901234567890")]  // 21 chars
    [InlineData("1player")]                // starts with digit
    [InlineData("play er")]                // whitespace
    [InlineData("player!")]                // symbol
    [InlineData("người_chơi")]             // non-ASCII
    public void InvalidUsername_HasError(string? username)
    {
        Assert.NotNull(AuthValidator.ValidateUsername(username));
    }

    [Theory]
    [InlineData("Abc123")]
    [InlineData("Passw0rd!")]
    public void ValidPassword_HasNoError(string password)
    {
        Assert.Null(AuthValidator.ValidatePassword(password));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Ab12")]      // too short
    [InlineData("abc123")]    // no upper case
    [InlineData("Abcdef")]    // no digit
    [InlineData("Abc 123")]   // whitespace
    public void InvalidPassword_HasError(string? password)
    {
        Assert.NotNull(AuthValidator.ValidatePassword(password));
    }

    [Fact]
    public void TooLongPassword_HasError()
    {
        string password = "A1" + new string('x', AuthValidator.MaxPasswordLength);
        Assert.NotNull(AuthValidator.ValidatePassword(password));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("player@uit.edu.vn")]
    public void OptionalOrValidEmail_HasNoError(string? email)
    {
        Assert.Null(AuthValidator.ValidateEmail(email));
    }

    [Theory]
    [InlineData("player")]
    [InlineData("player@")]
    [InlineData("player@uit")]
    [InlineData("pla yer@uit.edu.vn")]
    public void InvalidEmail_HasError(string email)
    {
        Assert.NotNull(AuthValidator.ValidateEmail(email));
    }

    [Fact]
    public void TooLongEmail_HasError()
    {
        string email = new string('a', 95) + "@b.com"; // 101 chars
        Assert.NotNull(AuthValidator.ValidateEmail(email));
    }
}
