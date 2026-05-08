using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace OPD.UI.Security;

/// <summary>
/// Provides secure token storage using ProtectedLocalStorage.
/// </summary>
public class TokenStorageService
{
    private const string TokenKey = "authToken";
    private readonly ProtectedLocalStorage _protectedLocalStorage;

    public TokenStorageService(ProtectedLocalStorage protectedLocalStorage)
    {
        _protectedLocalStorage = protectedLocalStorage;
    }

    public async Task SetTokenAsync(string token)
    {
        await _protectedLocalStorage.SetAsync(TokenKey, token);
    }

    public async Task<string?> GetTokenAsync()
    {
        var result = await _protectedLocalStorage.GetAsync<string>(TokenKey);
        return result.Success ? result.Value : null;
    }

    public async Task RemoveTokenAsync()
    {
        await _protectedLocalStorage.DeleteAsync(TokenKey);
    }
}
