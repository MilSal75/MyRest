using MyRest.Application.Models.Shifts;
using MyRest.Application.Models.Results;

namespace MyRest.Application.Services.Abstractions;

public interface IShiftsService
{
    Task<OperationResult<ShiftResponse>> CreateAsync(
        Guid managerId, DateTimeOffset date, double hours, CancellationToken ct);
    Task<OperationResult<ShiftResponse[]>> GetAllAsync(Guid managerId, CancellationToken ct);
    Task<OperationResult<ShiftResponse>> GetByIdAsync(Guid managerId, Guid shiftId, CancellationToken ct);
    Task<OperationResult<bool>> DeleteAsync(Guid managerId, Guid shiftId, CancellationToken ct);
    Task<OperationResult<AssignmentResponse>> AssignAsync(
        Guid managerId, Guid shiftId, Guid employeeId, CancellationToken ct);
    Task<OperationResult<EmployeeShiftResponse[]>> GetEmployeeShiftsAsync(
        Guid employeeId, CancellationToken ct);
    Task<OperationResult<ShiftColleagueResponse[]>> GetColleaguesAsync(
        Guid employeeId, Guid shiftId, CancellationToken ct);
    Task<OperationResult<AssignmentResponse>> MarkAttendanceAsync(
        Guid employeeId, Guid shiftId, CancellationToken ct);
}