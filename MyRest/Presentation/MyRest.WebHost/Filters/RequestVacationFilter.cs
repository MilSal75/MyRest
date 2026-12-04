using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MyRest.Domain.ValueObjects.Base;

namespace MyRest.WebHost.Filters;

public class RequestValidationFilter<TRequest>(FluentValidation.IValidator<TRequest> validator)
    : IAsyncActionFilter where TRequest : class
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var request = context.ActionArguments.Values.OfType<TRequest>().FirstOrDefault();

        if (request is not null)
        {
            var result = await validator.ValidateAsync(request, context.HttpContext.RequestAborted);

            if (!result.IsValid)
            {
                context.Result = new BadRequestObjectResult(
                    new ValidationProblemDetails(result.ToDictionary())
                    {
                        Status = StatusCodes.Status400BadRequest
                    });

                return;
            }
        }

        await next();
    }
}