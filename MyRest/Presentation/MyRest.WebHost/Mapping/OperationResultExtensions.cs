using Microsoft.AspNetCore.Mvc;
using MyRest.Application.Models.Results;

namespace MyRest.WebHost.Mapping;

public static class OperationResultExtensions
{
    public static IActionResult ToActionResult<T>(
        this OperationResult<T> result, Func<T, IActionResult> onSuccess)
    {
        if (result.IsSuccessful)
            return onSuccess(result.Value!);

        return result.Error switch
        {
            OperationError.BadRequest => new BadRequestObjectResult(result.Message),
            OperationError.Forbidden => new ObjectResult(result.Message)
            {
                StatusCode = StatusCodes.Status403Forbidden
            },
            OperationError.NotFound => new NotFoundObjectResult(result.Message),
            OperationError.Conflict => new ConflictObjectResult(result.Message),
            _ => new StatusCodeResult(StatusCodes.Status500InternalServerError)
        };
    }
}