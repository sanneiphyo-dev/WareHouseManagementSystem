using System.Net.Http.Headers;
using System.Net.Http.Json;
using WarehouseManagementSystem.Api.Features.Auth;
using WareHouseManagementSystem.Database.Shared;

namespace WarehosueManagemenySystem.App.Services;

public class AuthApiClient(IHttpClientFactory httpClientFactory)
{
    public const string ClientName = "WmsApi";

    public async Task<Result<LoginResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var client = httpClientFactory.CreateClient(ClientName);
            var response = await client.PostAsJsonAsync("api/Auth/login", request, cancellationToken);
            var result = await response.Content.ReadFromJsonAsync<Result<LoginResponse>>(cancellationToken);
            return result ?? Result<LoginResponse>.SystemError("Empty response from server.");
        }
        catch (Exception ex)
        {
            return Result<LoginResponse>.SystemError($"API connection failed: {ex.Message}");
        }
    }

    public async Task<Result<MyMenusResponse>> GetMyMenusAsync(
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var client = httpClientFactory.CreateClient(ClientName);
            using var req = new HttpRequestMessage(HttpMethod.Get, "api/Auth/my-menus");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await client.SendAsync(req, cancellationToken);
            var result = await response.Content.ReadFromJsonAsync<Result<MyMenusResponse>>(cancellationToken);
            return result ?? Result<MyMenusResponse>.SystemError("Failed to load menus.");
        }
        catch (Exception ex)
        {
            return Result<MyMenusResponse>.SystemError($"API connection failed: {ex.Message}");
        }
    }

    public async Task LogoutAsync(
        string accessToken,
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(refreshToken))
            {
                return;
            }

            var client = httpClientFactory.CreateClient(ClientName);
            using var req = new HttpRequestMessage(HttpMethod.Post, "api/Auth/logout")
            {
                Content = JsonContent.Create(new LogoutRequest { RefreshToken = refreshToken })
            };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            await client.SendAsync(req, cancellationToken);
        }
        catch
        {
            // Best-effort server revoke
        }
    }
}
