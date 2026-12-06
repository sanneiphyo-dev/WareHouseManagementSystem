using System.Net.Http.Headers;
using System.Net.Http.Json;
using WarehouseManagementSystem.Api.Features.Auth;
using WareHouseManagementSystem.Database.Shared;

namespace WareHouseManagementSystem.App.Services;

public class AuthApiClient(IHttpClientFactory httpClientFactory)
{
    public const string ClientName = "WmsApi";

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        try
        {
            var client = httpClientFactory.CreateClient(ClientName);
            var response = await client.PostAsJsonAsync("api/Auth/login", request, ct);
            var result = await response.Content.ReadFromJsonAsync<Result<LoginResponse>>(ct);
            return result ?? Result<LoginResponse>.SystemError($"Login failed ({(int)response.StatusCode}).");
        }
        catch (Exception ex)
        {
            return Result<LoginResponse>.SystemError(ex.Message);
        }
    }

    public async Task<Result<MyMenusResponse>> GetMyMenusAsync(string accessToken, CancellationToken ct = default)
    {
        try
        {
            var client = httpClientFactory.CreateClient(ClientName);
            using var req = new HttpRequestMessage(HttpMethod.Get, "api/Auth/my-menus");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var response = await client.SendAsync(req, ct);
            var result = await response.Content.ReadFromJsonAsync<Result<MyMenusResponse>>(ct);
            return result ?? Result<MyMenusResponse>.SystemError($"Failed to load menus ({(int)response.StatusCode}).");
        }
        catch (Exception ex)
        {
            return Result<MyMenusResponse>.SystemError(ex.Message);
        }
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(refreshToken)) return;
            var client = httpClientFactory.CreateClient(ClientName);
            await client.PostAsJsonAsync("api/Auth/logout", new RefreshTokenRequest { RefreshToken = refreshToken }, ct);
        }
        catch
        {
        }
    }
}
