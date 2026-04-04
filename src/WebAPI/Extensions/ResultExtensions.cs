using InventoryManager.CrossCutting.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManager.WebAPI.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(
        this Result<T> result,
        ControllerBase controller,
        int successStatusCode = StatusCodes.Status200OK)
    {
        if (result.IsSuccess)
        {
            return new ObjectResult(result.Value) { StatusCode = successStatusCode };
        }

        return result.ErrorType switch
        {
            ResultErrorType.NotFound => controller.NotFound(new { message = result.ErrorMessage }),
            ResultErrorType.Validation => controller.BadRequest(new { message = result.ErrorMessage }),
            _ => controller.UnprocessableEntity(new { message = result.ErrorMessage }),
        };
    }
}
