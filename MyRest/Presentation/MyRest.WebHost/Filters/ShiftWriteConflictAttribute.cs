using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MyRest.WebHost.Filters;

public sealed class ShiftWriteConflictAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        var postgres = context.Exception.GetBaseException() as PostgresException;

        if (context.Exception is DbUpdateConcurrencyException ||
            postgres?.SqlState is PostgresErrorCodes.SerializationFailure
                or PostgresErrorCodes.DeadlockDetected
                or PostgresErrorCodes.ForeignKeyViolation)
        {
            context.Result = new ConflictObjectResult(
                "Данные изменились во время запроса. Обновите страницу и повторите действие.");
            context.ExceptionHandled = true;
        }
    }
}