using MyRest.Application.Models.Results;
using MyRest.Domain.Entities;

namespace MyRest.Application.Services.Abstractions;

public interface IWorkflowStore
{
    Task<OperationResult<T>> WriteAsync<T>(
        Func<Task<OperationResult<T>>> action, CancellationToken ct);

    Task<Employee?> FindEmployeeWithVacationsAsync(Guid employeeId, CancellationToken ct);
    Task<Vacation?> FindVacationAsync(Guid employeeId, Guid vacationId, CancellationToken ct);
    Task<Shift?> FindShiftAsync(Guid managerId, Guid shiftId, CancellationToken ct);
    Task<Shift[]> ListShiftsAsync(Guid managerId, CancellationToken ct);
    Task<ShiftAssignment?> FindAssignmentAsync(Guid employeeId, Guid shiftId, CancellationToken ct);
    Task<ShiftAssignment[]> ListEmployeeAssignmentsAsync(Guid employeeId, CancellationToken ct);
    Task<ShiftAssignment[]> ListShiftParticipantsAsync(Guid shiftId, CancellationToken ct);
    Task<bool> HasAssignmentAsync(Guid employeeId, Guid shiftId, CancellationToken ct);
    Task<int> DeleteShiftAsync(Guid managerId, Guid shiftId, CancellationToken ct);
    void AddShift(Shift shift);
    void AddAssignment(ShiftAssignment assignment);
    void AddVacation(Vacation vacation);
}