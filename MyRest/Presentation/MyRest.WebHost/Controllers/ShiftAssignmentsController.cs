using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using MyRest.Domain.Entities;
using MyRest.Domain.Enums;
using MyRest.Infrastructure.EntityFramework;
using Npgsql;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api")]
public class ShiftAssignmentsController(ApplicationDbContext db) : ControllerBase
{
    [HttpPost("managers/{managerId:guid}/shifts/{shiftId:guid}/employees/{employeeId:guid}")]
    [ShiftWriteConflict]
    [ProducesResponseType(typeof(AssignmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Assign(
        Guid managerId, Guid shiftId, Guid employeeId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);

        var shift = await db.Shifts.SingleOrDefaultAsync(
            shift => shift.Id == shiftId && shift.Manager.Id == managerId,
            cancellationToken);

        if (shift is null)
            return NotFound("Смена этого менеджера не найдена.");

        var employee = await db.Employees.SingleOrDefaultAsync(
            employee => employee.Id == employeeId, cancellationToken);

        if (employee is null)
            return NotFound("Сотрудник не найден.");

        if (employee.ManagerId != managerId)
            return StatusCode(StatusCodes.Status403Forbidden, "Сотрудник относится к другому менеджеру.");

        if (employee.Status != EmployeeStatus.Active)
            return Conflict("Уволенного сотрудника нельзя назначить на смену.");

        var alreadyAssigned = await db.ShiftAssignments.AnyAsync(
            assignment => assignment.Employee.Id == employeeId &&
                          assignment.Shift.Id == shiftId,
            cancellationToken);

        if (alreadyAssigned)
            return Conflict("Сотрудник уже назначен на эту смену.");

        var newAssignment = new ShiftAssignment(employee, shift);
        db.ShiftAssignments.Add(newAssignment);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return StatusCode(StatusCodes.Status201Created, new AssignmentResponse(
            newAssignment.Id, shiftId, employeeId, newAssignment.Status.ToString()));
    }

    [HttpGet("employees/{employeeId:guid}/shifts")]
    [ProducesResponseType(typeof(EmployeeShiftResponse[]), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEmployeeShifts(
        Guid employeeId, CancellationToken cancellationToken)
    {
        if (!await db.Employees.AnyAsync(employee => employee.Id == employeeId, cancellationToken))
            return NotFound("Сотрудник не найден.");

        var assignments = await db.ShiftAssignments.AsNoTracking()
            .Include(assignment => assignment.Shift)
            .Where(assignment => assignment.Employee.Id == employeeId)
            .OrderBy(assignment => assignment.Shift.ShiftDate)
            .ToArrayAsync(cancellationToken);

        return Ok(assignments.Select(assignment => new EmployeeShiftResponse(
            assignment.Id,
            assignment.Shift.Id,
            assignment.Shift.ShiftDate,
            assignment.Shift.Duration.Value,
            assignment.Status.ToString())).ToArray());
    }

    [HttpGet("employees/{employeeId:guid}/shifts/{shiftId:guid}/colleagues")]
    [ProducesResponseType(typeof(ShiftColleagueResponse[]), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetColleagues(
        Guid employeeId, Guid shiftId, CancellationToken cancellationToken)
    {
        var assignments = await db.ShiftAssignments.AsNoTracking()
            .Include(assignment => assignment.Employee)
            .Where(assignment => assignment.Shift.Id == shiftId &&
                                 assignment.Status != AssignmentStatus.Cancelled)
            .ToArrayAsync(cancellationToken);

        if (!assignments.Any(assignment => assignment.Employee.Id == employeeId))
            return NotFound("У сотрудника нет действующего назначения на эту смену.");

        var colleagues = assignments.Select(assignment => assignment.Employee)
            .Where(employee => employee.Id != employeeId)
            .DistinctBy(employee => employee.Id)
            .Select(employee => new ShiftColleagueResponse(
                employee.Id, employee.FirstName.Value, employee.LastName.Value))
            .ToArray();

        return Ok(colleagues);
    }

    [HttpPost("employees/{employeeId:guid}/shifts/{shiftId:guid}/attendance")]
    [ShiftWriteConflict]
    [ProducesResponseType(typeof(AssignmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> MarkAttendance(
        Guid employeeId, Guid shiftId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);

        var assignment = await db.ShiftAssignments
            .Include(item => item.Employee)
            .SingleOrDefaultAsync(item => item.Employee.Id == employeeId &&
                                          item.Shift.Id == shiftId, cancellationToken);

        if (assignment is null)
            return NotFound("Назначение сотрудника на эту смену не найдено.");

        if (!assignment.MarkAttendance(employeeId))
            return Conflict("Присутствие может отметить активный сотрудник по запланированному назначению.");

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Ok(new AssignmentResponse(
            assignment.Id, shiftId, employeeId, assignment.Status.ToString()));
    }
}

public record AssignmentResponse(
    Guid AssignmentId, Guid ShiftId, Guid EmployeeId, string Status);

public record EmployeeShiftResponse(
    Guid AssignmentId, Guid ShiftId, DateTime ShiftDate, double DurationHours, string Status);

public record ShiftColleagueResponse(Guid Id, string FirstName, string LastName);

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