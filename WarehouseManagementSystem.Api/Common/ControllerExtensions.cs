using Microsoft.AspNetCore.Mvc;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Common;

public static class ControllerExtensions
{
    public static ActionResult<Result<T>> ToActionResult<T>(this ControllerBase controller, Result<T> result)
    {
        return result.Type switch
        {
            EnumResultType.Success => controller.Ok(result),
            EnumResultType.ValidationError => controller.BadRequest(result),
            EnumResultType.Unauthorized => controller.Unauthorized(result),
            EnumResultType.Forbidden => controller.StatusCode(StatusCodes.Status403Forbidden, result),
            EnumResultType.NotFound => controller.NotFound(result), 
            EnumResultType.Conflict => controller.Conflict(result),
            _ => controller.StatusCode(StatusCodes.Status500InternalServerError, result)
        };
    }
}
