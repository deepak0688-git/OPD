using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;

namespace OPD.UI.Security;

/// <summary>
/// Authentication state provider backed by JWT token persisted in ProtectedLocalStorage.
/// </summary>
public class JwtAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly TokenStorageService _tokenStorageService;

    /// <summary>
    /// Gets the current user type extracted from JWT role claims.
    /// </summary>
    public string CurrentUserType { get; private set; } = string.Empty;

    public JwtAuthenticationStateProvider(TokenStorageService tokenStorageService)
    {
        _tokenStorageService = tokenStorageService;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var token = await _tokenStorageService.GetTokenAsync();
            if (string.IsNullOrWhiteSpace(token))
            {
                return Anonymous();
            }

            var claims = ParseClaims(token);
            if (IsTokenExpired(claims))
            {
                await _tokenStorageService.RemoveTokenAsync();
                CurrentUserType = string.Empty;
                return Anonymous();
            }

            CurrentUserType = ResolveUserType(claims);

            var identity = new ClaimsIdentity(claims, authenticationType: "jwt");
            return new AuthenticationState(new ClaimsPrincipal(identity));
        }
        catch
        {
            CurrentUserType = string.Empty;
            return Anonymous();
        }
    }

    public async Task MarkUserAsAuthenticatedAsync(string token)
    {
        await _tokenStorageService.SetTokenAsync(token);

        var claims = ParseClaims(token);
        CurrentUserType = ResolveUserType(claims);
        var identity = new ClaimsIdentity(claims, authenticationType: "jwt");
        var user = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }

    public async Task MarkUserAsLoggedOutAsync()
    {
        await _tokenStorageService.RemoveTokenAsync();
        CurrentUserType = string.Empty;
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous()));
    }

    private static AuthenticationState Anonymous()
    {
        return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
    }

    private static IEnumerable<Claim> ParseClaims(string jwt)
    {
        var payload = jwt.Split('.')[1];
        var jsonBytes = ParseBase64WithoutPadding(payload);
        var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(jsonBytes);

        if (keyValuePairs is null)
        {
            return Array.Empty<Claim>();
        }

        var claims = new List<Claim>();
        foreach (var kvp in keyValuePairs)
        {
            if (kvp.Value.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in kvp.Value.EnumerateArray())
                {
                    claims.Add(new Claim(kvp.Key, item.GetString() ?? string.Empty));
                }
            }
            else
            {
                claims.Add(new Claim(kvp.Key, kvp.Value.ToString()));
            }
        }

        return claims;
    }

    private static bool IsTokenExpired(IEnumerable<Claim> claims)
    {
        var expClaim = claims.FirstOrDefault(c => c.Type == "exp")?.Value;
        if (!long.TryParse(expClaim, out var expUnixTime))
        {
            return false;
        }

        var expiry = DateTimeOffset.FromUnixTimeSeconds(expUnixTime);
        return expiry <= DateTimeOffset.UtcNow;
    }

    private static byte[] ParseBase64WithoutPadding(string base64)
    {
        switch (base64.Length % 4)
        {
            case 2:
                base64 += "==";
                break;
            case 3:
                base64 += "=";
                break;
        }

        return Convert.FromBase64String(base64);
    }

    private static string ResolveUserType(IEnumerable<Claim> claims)
    {
        return claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role")?.Value
            ?? string.Empty;
    }
}
