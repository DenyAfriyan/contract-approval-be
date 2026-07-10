using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace ContractApprovalBE.Services;

public class JwtTokenService(IOptions<JwtOptions> options) : IJwtTokenService
{
    private readonly JwtOptions _options = options.Value;

    public string GenerateToken(string username)
    {
        var now = DateTimeOffset.Now;
        var header = new Dictionary<string, object>
        {
            ["alg"] = "HS256",
            ["typ"] = "JWT"
        };
        var payload = new Dictionary<string, object>
        {
            ["sub"] = username,
            ["name"] = username,
            ["iss"] = _options.Issuer,
            ["aud"] = _options.Audience,
            ["iat"] = now.ToUnixTimeSeconds(),
            ["exp"] = now.AddMinutes(_options.ExpiryMinutes).ToUnixTimeSeconds()
        };

        var encodedHeader = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(header));
        var encodedPayload = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(payload));
        var unsignedToken = $"{encodedHeader}.{encodedPayload}";
        var signature = CreateSignature(unsignedToken);

        return $"{unsignedToken}.{signature}";
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            return null;
        }

        var unsignedToken = $"{parts[0]}.{parts[1]}";
        var expectedSignature = CreateSignature(unsignedToken);
        if (!CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(expectedSignature),
                Encoding.ASCII.GetBytes(parts[2])))
        {
            return null;
        }

        using var document = JsonDocument.Parse(Base64UrlDecode(parts[1]));
        var payload = document.RootElement;

        if (!StringEquals(payload, "iss", _options.Issuer) ||
            !StringEquals(payload, "aud", _options.Audience) ||
            !payload.TryGetProperty("exp", out var expElement))
        {
            return null;
        }

        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(expElement.GetInt64());
        if (expiresAt <= DateTimeOffset.Now)
        {
            return null;
        }

        var username = payload.TryGetProperty("name", out var nameElement)
            ? nameElement.GetString()
            : payload.GetProperty("sub").GetString();

        if (string.IsNullOrWhiteSpace(username))
        {
            return null;
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim("sub", username)
        };

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer"));
    }

    private string CreateSignature(string unsignedToken)
    {
        var secretBytes = Encoding.UTF8.GetBytes(_options.Secret);
        using var hmac = new HMACSHA256(secretBytes);
        return Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(unsignedToken)));
    }

    private static bool StringEquals(JsonElement payload, string propertyName, string expected)
    {
        return payload.TryGetProperty(propertyName, out var element) &&
               string.Equals(element.GetString(), expected, StringComparison.Ordinal);
    }

    private static string Base64UrlEncode(byte[] bytes)
    {
        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static byte[] Base64UrlDecode(string value)
    {
        var base64 = value.Replace('-', '+').Replace('_', '/');
        var padding = base64.Length % 4;
        if (padding > 0)
        {
            base64 = base64.PadRight(base64.Length + 4 - padding, '=');
        }

        return Convert.FromBase64String(base64);
    }
}
