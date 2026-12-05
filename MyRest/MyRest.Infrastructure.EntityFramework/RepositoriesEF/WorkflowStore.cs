using System.Data;
using Microsoft.EntityFrameworkCore;
using MyRest.Application.Models.Results;
using MyRest.Application.Services.Abstractions;
using MyRest.Domain.Entities;
using MyRest.Domain.Enums;
using Npgsql;

namespace MyRest.Infrastructure.EntityFramework.RepositoriesEF;

public class WorkflowStore(ApplicationDbContext db) : IWorkflowStore
{
    public async Task<OperationResult<T>> WriteAsync<T>(
     Func<Task<OperationResult<T>>> action, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, ct);

        try
        {
            var result = await action();
            if (!result.IsSuccessful)
                return result;

            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return result;
        }
        catch (Exception exception) when (exception is DbUpdateConcurrencyException ||
            exception.GetBaseException() is PostgresException
            {
                SqlState: PostgresErrorCodes.SerializationFailure
                    or PostgresErrorCodes.DeadlockDetected
                    or PostgresErrorCodes.ForeignKeyViolation
            })
        {
            return OperationResult<T>.Failure(OperationError.Conflict,
                "Данные изменились во время запроса. Обновите страницу и повторите действие.");
        }
    }

    public Task<Employee?> FindEmployeeWithVacationsAsync(Guid employeeId, CancellationToken ct) =>
        db.Employees.Include(employee => employee.Vacations)
            .SingleOrDefaultAsync(employee => employee.Id == employeeId, ct);

    public Task<Vacation?> FindVacationAsync(Guid employeeId, Guid vacationId, CancellationToken ct) =>
        db.Vacations.Include(vacation => vacation.Employee)
            .SingleOrDefaultAsync(vacation => vacation.Id == vacationId &&
                vacation.Employee.Id == employeeId, ct);

    public Task<Shift?> FindShiftAsync(Guid managerId, Guid shiftId, CancellationToken ct) =>
        db.Shifts.SingleOrDefaultAsync(
            shift => shift.Id == shiftId && shift.Manager.Id == managerId, ct);

    public Task<Shift[]> ListShiftsAsync(Guid managerId, CancellationToken ct) =>
        db.Shifts.AsNoTracking().Where(shift => shift.Manager.Id == managerId)
            .OrderBy(shift => shift.ShiftDate).ToArrayAsync(ct);

    public Task<ShiftAssignment?> FindAssignmentAsync(Guid employeeId, Guid shiftId, CancellationToken ct) =>
        db.ShiftAssignments.Include(item => item.Employee)
            .SingleOrDefaultAsync(item => item.Employee.Id == employeeId && item.Shift.Id == shiftId, ct);

    public Task<ShiftAssignment[]> ListEmployeeAssignmentsAsync(Guid employeeId, CancellationToken ct) =>
        db.ShiftAssignments.AsNoTracking().Include(item => item.Shift)
            .Where(item => item.Employee.Id == employeeId)
            .OrderBy(item => item.Shift.ShiftDate).ToArrayAsync(ct);

    public Task<ShiftAssignment[]> ListShiftParticipantsAsync(Guid shiftId, CancellationToken ct) =>
        db.ShiftAssignments.AsNoTracking().Include(item => item.Employee)
            .Where(item => item.Shift.Id == shiftId && item.Status != AssignmentStatus.Cancelled)
            .ToArrayAsync(ct);

    public Task<bool> HasAssignmentAsync(Guid employeeId, Guid shiftId, CancellationToken ct) =>
        db.ShiftAssignments.AnyAsync(item => item.Employee.Id == employeeId && item.Shift.Id == shiftId, ct);

    public Task<int> DeleteShiftAsync(Guid managerId, Guid shiftId, CancellationToken ct) =>
        db.Shifts.Where(shift => shift.Id == shiftId && shift.Manager.Id == managerId)
            .ExecuteDeleteAsync(ct);

    public void AddShift(Shift shift) => db.Shifts.Add(shift);

    public void AddAssignment(ShiftAssignment assignment) => db.ShiftAssignments.Add(assignment);

    public void AddVacation(Vacation vacation) => db.Vacations.Add(vacation);
}