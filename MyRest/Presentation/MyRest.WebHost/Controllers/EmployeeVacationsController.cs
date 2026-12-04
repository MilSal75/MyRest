// Подать и одобрить заявку на отпуск.
using MyRest.WebHost.Filters;
using System.Data;
using MyRest.WebHost.Requests.Vacations;
using MyRest.WebHost.Responses.Vacations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyRest.Domain.Entities;
using MyRest.Domain.Exceptions;
using MyRest.Infrastructure.EntityFramework;
using Npgsql;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/employees/{employeeId:guid}/vacations")]
public class EmployeeVacationsController(ApplicationDbContext db) : ControllerBase
{
    [HttpPost]
    [TypeFilter(typeof(RequestValidationFilter<CreateVacationRequest>))]
    [ProducesResponseType(typeof(CreatedVacationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RequestVacation(
        Guid employeeId,
        CreateVacationRequest request,
        CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);

        var employee = await db.Employees
            .Include(employee => employee.Vacations)
            .SingleOrDefaultAsync(employee => employee.Id == employeeId, cancellationToken);

        if (employee is null)
        {
            return NotFound("Сотрудник с таким идентификатором не найден.");
        }

        Vacation vacation;
        try
        {
            vacation = employee.RequestVacation(request.StartDate, request.EndDate);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(exception.Message);
        }

        db.Vacations.Add(vacation);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception exception) when (exception.GetBaseException() is PostgresException
        { SqlState: PostgresErrorCodes.SerializationFailure })
        {
            return Conflict("Данные изменились во время запроса. Повтори попытку.");
        }

        var response = new CreatedVacationResponse(
            vacation.Id, employeeId, vacation.StartDate, vacation.EndDate,
            vacation.Status.ToString());

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("{vacationId:guid}/approve")]
    [TypeFilter(typeof(RequestValidationFilter<VacationDecisionRequest>))]
    [ProducesResponseType(typeof(VacationDecisionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> ApproveVacation(
        Guid employeeId,
        Guid vacationId,
        VacationDecisionRequest request,
        CancellationToken cancellationToken)
    {
        return ReviewVacation(
            employeeId, vacationId, request.ManagerId,
            (manager, vacation) => manager.ApproveVacation(vacation.Employee, vacation),
            cancellationToken);
    }

    [HttpPost("{vacationId:guid}/reject")]
    [TypeFilter(typeof(RequestValidationFilter<VacationDecisionRequest>))]
    [ProducesResponseType(typeof(VacationDecisionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> RejectVacation(
        Guid employeeId,
        Guid vacationId,
        VacationDecisionRequest request,
        CancellationToken cancellationToken)
    {
        return ReviewVacation(
            employeeId, vacationId, request.ManagerId,
            (manager, vacation) => manager.RejectVacation(vacation.Employee, vacation),
            cancellationToken);
    }

    private async Task<IActionResult> ReviewVacation(
        Guid employeeId,
        Guid vacationId,
        Guid managerId,
        Action<Manager, Vacation> decide,
        CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);

        var vacation = await db.Vacations
            .Include(vacation => vacation.Employee)
            .SingleOrDefaultAsync(
                vacation => vacation.Id == vacationId && vacation.Employee.Id == employeeId,
                cancellationToken);

        if (vacation is null)
        {
            return NotFound("Заявка этого сотрудника не найдена.");
        }

        var manager = await db.Managers.SingleOrDefaultAsync(
            manager => manager.Id == managerId, cancellationToken);

        if (manager is null)
        {
            return NotFound("Менеджер с таким идентификатором не найден.");
        }

        try
        {
            decide(manager, vacation);
        }
        catch (EmployeeNotBelongManagerException exception)
        {
            return StatusCode(StatusCodes.Status403Forbidden, exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(exception.Message);
        }

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception exception) when (exception.GetBaseException() is PostgresException
        { SqlState: PostgresErrorCodes.SerializationFailure })
        {
            return Conflict("Данные изменились во время запроса. Повтори попытку.");
        }

        return Ok(new VacationDecisionResponse(
            vacation.Id, employeeId, vacation.StartDate, vacation.EndDate,
            vacation.Status.ToString(), vacation.Employee.LastVacationDate));
    }
}
