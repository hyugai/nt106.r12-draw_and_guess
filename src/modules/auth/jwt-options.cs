using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace auth;

// Bound from the "Jwt" configuration section (Jwt__Key, Jwt__Issuer,
// Jwt__Audience in compose.yaml). Used both to issue and to validate tokens.
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public const int MinKeyBytes = 32;

    [Required]
    public string Key { get; set; } = "";

    [Required]
    public string Issuer { get; set; } = "";

    [Required]
    public string Audience { get; set; } = "";

    [Range(1, 24 * 60)]
    public int ExpiresMinutes { get; set; } = 60;

    public bool HasUsableKey =>
        Encoding.UTF8.GetByteCount(Key ?? "") >= MinKeyBytes;

    public static SymmetricSecurityKey CreateSigningKey(string key) =>
        new(Encoding.UTF8.GetBytes(key));

    // When no usable key is configured every token is rejected, but the
    // server still starts (anonymous routes such as /health keep working).
    public TokenValidationParameters CreateValidationParameters() => new()
    {
        ValidateIssuer = true,
        ValidIssuer = Issuer,
        ValidateAudience = true,
        ValidAudience = Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKeys = HasUsableKey ? [CreateSigningKey(Key)] : [],
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30),
        NameClaimType = "unique_name"
    };
}
