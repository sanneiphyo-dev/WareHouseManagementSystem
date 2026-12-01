using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.UnitsOfMeasure;

public class UnitsOfMeasureService(
    AppDbContext db,
    ILogger<UnitsOfMeasureService> logger) : IUnitsOfMeasureService
{
    public async Task<Result<IReadOnlyList<UomResponse>>> GetUomsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await db.TblUnitsOfMeasures
                .AsNoTracking()
                .OrderBy(u => u.Code)
                .Select(u => new UomResponse { Id = u.Id, Code = u.Code, Name = u.Name })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<UomResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetUomsAsync => Unexpected error");
            return Result<IReadOnlyList<UomResponse>>.SystemError();
        }
    }

    public async Task<Result<UomResponse>> CreateUomAsync(
        CreateUomRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<UomResponse>.ValidationError("UOM code and name are required.");
            }

            var code = request.Code.Trim().ToLowerInvariant();
            var exists = await db.TblUnitsOfMeasures.AsNoTracking().AnyAsync(u => u.Code == code, cancellationToken);
            if (exists)
            {
                return Result<UomResponse>.Conflict("UOM code already exists.");
            }

            var entity = new TblUnitsOfMeasure { Code = code, Name = request.Name.Trim() };
            db.TblUnitsOfMeasures.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<UomResponse>.Success(
                new UomResponse { Id = entity.Id, Code = entity.Code, Name = entity.Name },
                "UOM created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateUomAsync => Unexpected error");
            return Result<UomResponse>.SystemError();
        }
    }
}
