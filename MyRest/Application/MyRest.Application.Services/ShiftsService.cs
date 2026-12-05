using MyRest.Application.Models.Shifts;
using MyRest.Application.Models.Results;
using MyRest.Application.Services.Abstractions;
using MyRest.Domain.Entities;
using MyRest.Domain.Enums;
using MyRest.Domain.Repositories.Abstractions;
using MyRest.Domain.ValueObjects;
using static MyRest.Application.Models.Results.OperationError;

namespace MyRest.Application.Services;

public class ShiftsService(
    IManagerRepository managers, IEmployeeRepository employees, IWorkflowStore store) : IShiftsService
{
    private const string ShiftNotFound = "Смена этого менеджера не найдена.";

    public Task<OperationResult<ShiftResponse>> CreateAsync(
        Guid managerId, DateTimeOffset date, double hours, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var manager = await managers.GetByIdAsync(managerId, ct);
            if (manager is null)
                return OperationResult<ShiftResponse>.Failure(NotFound, "Менеджер не найден.");

            if (!double.IsFinite(hours) || hours < 1 || hours > 12)
                return OperationResult<ShiftResponse>.Failure(BadRequest, "Смена должна быть от 1 до 12 часов.");

            var shift = new Shift(manager, date.UtcDateTime, new ShiftDuration(hours));
            store.AddShift(shift);
            return OperationResult<ShiftResponse>.Success(ToResponse(shift, managerId));
        }, ct);
    }

    public async Task<OperationResult<ShiftResponse[]>> GetAllAsync(Guid managerId, CancellationToken ct)
    {
        if (await managers.GetByIdAsync(managerId, ct) is null)
            return OperationResult<ShiftResponse[]>.Failure(NotFound, "Менеджер не найден.");

        var shifts = await store.ListShiftsAsync(managerId, ct);
        return OperationResult<ShiftResponse[]>.Success(
            shifts.Select(shift => ToResponse(shift, managerId)).ToArray());
    }

    public async Task<OperationResult<ShiftResponse>> GetByIdAsync(Guid managerId, Guid shiftId, CancellationToken ct)
    {
        var shift = await store.FindShiftAsync(managerId, shiftId, ct);
        if (shift is null)
            return OperationResult<ShiftResponse>.Failure(NotFound, ShiftNotFound);

        return OperationResult<ShiftResponse>.Success(ToResponse(shift, managerId));
    }

    public async Task<OperationResult<bool>> DeleteAsync(Guid managerId, Guid shiftId, CancellationToken ct)
    {
        var deletedCount = await store.DeleteShiftAsync(managerId, shiftId, ct);
        if (deletedCount == 0)
            return OperationResult<bool>.Failure(NotFound, ShiftNotFound);

        return OperationResult<bool>.Success(true);
    }

    public Task<OperationResult<AssignmentResponse>> AssignAsync(
        Guid managerId, Guid shiftId, Guid employeeId, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var shift = await store.FindShiftAsync(managerId, shiftId, ct);
            if (shift is null)
                return OperationResult<AssignmentResponse>.Failure(NotFound, ShiftNotFound);

            var employee = await employees.GetByIdAsync(employeeId, ct);
            if (employee is null)
                return OperationResult<AssignmentResponse>.Failure(NotFound, "Сотрудник не найден.");

            if (employee.ManagerId != managerId)
                return OperationResult<AssignmentResponse>.Failure(Forbidden, "Сотрудник относится к другому менеджеру.");

            if (employee.Status != EmployeeStatus.Active)
                return OperationResult<AssignmentResponse>.Failure(Conflict,
                    "Уволенного сотрудника нельзя назначить на смену.");

            if (await store.HasAssignmentAsync(employeeId, shiftId, ct))
                return OperationResult<AssignmentResponse>.Failure(Conflict, "Сотрудник уже назначен на эту смену.");

            var assignment = new ShiftAssignment(employee, shift);
            store.AddAssignment(assignment);
            return OperationResult<AssignmentResponse>.Success(ToResponse(assignment, shiftId, employeeId));
        }, ct);
    }

    public async Task<OperationResult<EmployeeShiftResponse[]>> GetEmployeeShiftsAsync(
        Guid employeeId, CancellationToken ct)
    {
        if (await employees.GetByIdAsync(employeeId, ct) is null)
            return OperationResult<EmployeeShiftResponse[]>.Failure(NotFound, "Сотрудник не найден.");

        var assignments = await store.ListEmployeeAssignmentsAsync(employeeId, ct);
        var response = assignments.Select(assignment => new EmployeeShiftResponse(
            assignment.Id, assignment.Shift.Id, assignment.Shift.ShiftDate,
            assignment.Shift.Duration.Value, assignment.Status.ToString())).ToArray();

        return OperationResult<EmployeeShiftResponse[]>.Success(response);
    }

    public async Task<OperationResult<ShiftColleagueResponse[]>> GetColleaguesAsync(
        Guid employeeId, Guid shiftId, CancellationToken ct)
    {
        var participants = await store.ListShiftParticipantsAsync(shiftId, ct);
        if (!participants.Any(item => item.Employee.Id == employeeId))
            return OperationResult<ShiftColleagueResponse[]>.Failure(NotFound,
                "У сотрудника нет действующего назначения на эту смену.");

        var response = participants.Select(item => item.Employee)
            .Where(employee => employee.Id != employeeId)
            .DistinctBy(employee => employee.Id)
            .Select(employee => new ShiftColleagueResponse(
                employee.Id, employee.FirstName.Value, employee.LastName.Value))
            .ToArray();

        return OperationResult<ShiftColleagueResponse[]>.Success(response);
    }

    public Task<OperationResult<AssignmentResponse>> MarkAttendanceAsync(
        Guid employeeId, Guid shiftId, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var assignment = await store.FindAssignmentAsync(employeeId, shiftId, ct);
            if (assignment is null)
                return OperationResult<AssignmentResponse>.Failure(NotFound,
                    "Назначение сотрудника на эту смену не найдено.");

            if (!assignment.MarkAttendance(employeeId))
                return OperationResult<AssignmentResponse>.Failure(Conflict,
                    "Присутствие может отметить активный сотрудник по запланированному назначению.");

            return OperationResult<AssignmentResponse>.Success(ToResponse(assignment, shiftId, employeeId));
        }, ct);
    }

    private static ShiftResponse ToResponse(Shift shift, Guid managerId) =>
        new(shift.Id, managerId, shift.ShiftDate, shift.Duration.Value);

    private static AssignmentResponse ToResponse(ShiftAssignment assignment, Guid shiftId, Guid employeeId) =>
        new(assignment.Id, shiftId, employeeId, assignment.Status.ToString());
}