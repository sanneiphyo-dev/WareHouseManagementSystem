using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Auth;

public interface IAuthService
{
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<Result<LoginResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> LogoutAsync(int userId, LogoutRequest request, CancellationToken cancellationToken = default);
    Task<Result<MyMenusResponse>> GetMyMenusAsync(int userId, CancellationToken cancellationToken = default);
}
