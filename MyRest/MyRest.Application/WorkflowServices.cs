using MyRest.Domain.Entities;
using MyRest.Domain.Enums;
using MyRest.Domain.Repositories.Abstractions;
using MyRest.Domain.ValueObjects;

namespace MyRest.Application;

public enum WorkflowError { BadRequest, Forbidden, NotFound, Conflict }

public class WorkflowException(WorkflowError error, string message) : Exception(message)
{
    public WorkflowError Error { get; } = error;
}

public interface IWorkflowStore
{
    Task<T> WriteAsync<T>(Func<Task<T>> action, CancellationToken ct);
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

public record ManagerResponse(Guid Id, string FirstName, string LastName);

public record EmployeeResponse(
    Guid Id, string FirstName, string LastName, Guid ManagerId, string Status);

public record ShiftResponse(
    Guid Id, Guid ManagerId, DateTime ShiftDate, double DurationHours);

public record AssignmentResponse(
    Guid AssignmentId, Guid ShiftId, Guid EmployeeId, string Status);

public record EmployeeShiftResponse(
    Guid AssignmentId, Guid ShiftId, DateTime ShiftDate, double DurationHours, string Status);

public record ShiftColleagueResponse(Guid Id, string FirstName, string LastName);

public record CreatedVacationResponse(
    Guid Id, Guid EmployeeId, DateOnly StartDate, DateOnly EndDate, string Status);

public record VacationDecisionResponse(
    Guid Id, Guid EmployeeId, DateOnly StartDate, DateOnly EndDate,
    string Status, DateOnly? LastVacationDate);

public class PeopleService(
    IManagerRepository managers, IEmployeeRepository employees, IWorkflowStore store)
{
    public async Task<EmployeeResponse[]> GetEmployeesAsync(CancellationToken ct)
    {
        var items = await employees.GetAllAsync(ct);
        return items.Select(ToResponse).ToArray();
    }

    public async Task<EmployeeResponse> GetEmployeeAsync(Guid employeeId, CancellationToken ct)
    {
        var employee = await employees.GetByIdAsync(employeeId, ct)
            ?? throw new WorkflowException(WorkflowError.NotFound, "Сотрудник не найден.");

        return ToResponse(employee);
    }

    public async Task<ManagerResponse> CreateManagerAsync(
        string firstName, string lastName, string phone, CancellationToken ct)
    {
        var manager = new Manager(
            new PersonName(firstName), new PersonName(lastName), new PhoneNumber(phone));

        await managers.AddAsync(manager, ct);
        return new ManagerResponse(manager.Id, manager.FirstName.Value, manager.LastName.Value);
    }

    public async Task<EmployeeResponse> HireAsync(
        Guid managerId, string firstName, string lastName, string phone, CancellationToken ct)
    {
        var manager = await managers.GetByIdAsync(managerId, ct)
            ?? throw new WorkflowException(WorkflowError.NotFound, "Менеджер не найден.");

        var employee = manager.HireEmployee(
            new PersonName(firstName), new PersonName(lastName), new PhoneNumber(phone));

        await employees.AddAsync(employee, ct);
        return ToResponse(employee);
    }

    public Task<EmployeeResponse> FireAsync(Guid managerId, Guid employeeId, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var manager = await managers.GetByIdAsync(managerId, ct)
                ?? throw new WorkflowException(WorkflowError.NotFound, "Менеджер не найден.");

            var employee = await employees.GetByIdAsync(employeeId, ct)
                ?? throw new WorkflowException(WorkflowError.NotFound, "Сотрудник не найден.");

            if (!manager.FireEmployee(employee))
                throw new WorkflowException(WorkflowError.Conflict, "Сотрудник уже уволен.");

            return ToResponse(employee);
        }, ct);
    }

    private static EmployeeResponse ToResponse(Employee employee)
    {
        return new EmployeeResponse(employee.Id, employee.FirstName.Value,
            employee.LastName.Value, employee.ManagerId, employee.Status.ToString());
    }
}

public class EmployeeVacationsService(IManagerRepository managers, IWorkflowStore store)
{
    public Task<CreatedVacationResponse> RequestAsync(
        Guid employeeId, DateOnly startDate, DateOnly endDate, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var employee = await store.FindEmployeeWithVacationsAsync(employeeId, ct)
                ?? throw new WorkflowException(WorkflowError.NotFound, "Сотрудник не найден.");

            Vacation vacation;
            try
            {
                vacation = employee.RequestVacation(startDate, endDate);
            }
            catch (ArgumentException exception)
            {
                throw new WorkflowException(WorkflowError.BadRequest, exception.Message);
            }
            catch (InvalidOperationException exception)
            {
                throw new WorkflowException(WorkflowError.Conflict, exception.Message);
            }

            store.AddVacation(vacation);
            return new CreatedVacationResponse(vacation.Id, employeeId, vacation.StartDate,
                vacation.EndDate, vacation.Status.ToString());
        }, ct);
    }

    public Task<VacationDecisionResponse> ApproveAsync(
        Guid employeeId, Guid vacationId, Guid managerId, CancellationToken ct)
    {
        return ReviewAsync(employeeId, vacationId, managerId,
            (manager, vacation) => manager.ApproveVacation(vacation.Employee, vacation), ct);
    }

    public Task<VacationDecisionResponse> RejectAsync(
        Guid employeeId, Guid vacationId, Guid managerId, CancellationToken ct)
    {
        return ReviewAsync(employeeId, vacationId, managerId,
            (manager, vacation) => manager.RejectVacation(vacation.Employee, vacation), ct);
    }

    private Task<VacationDecisionResponse> ReviewAsync(
        Guid employeeId, Guid vacationId, Guid managerId,
        Action<Manager, Vacation> decide, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var vacation = await store.FindVacationAsync(employeeId, vacationId, ct)
                ?? throw new WorkflowException(WorkflowError.NotFound, "Заявка этого сотрудника не найдена.");

            var manager = await managers.GetByIdAsync(managerId, ct)
                ?? throw new WorkflowException(WorkflowError.NotFound, "Менеджер не найден.");

            try
            {
                decide(manager, vacation);
            }
            catch (InvalidOperationException exception)
            {
                throw new WorkflowException(WorkflowError.Conflict, exception.Message);
            }

            return new VacationDecisionResponse(vacation.Id, employeeId, vacation.StartDate,
                vacation.EndDate, vacation.Status.ToString(), vacation.Employee.LastVacationDate);
        }, ct);
    }
}

public class ShiftsService(
    IManagerRepository managers, IEmployeeRepository employees, IWorkflowStore store)
{
    public Task<ShiftResponse> CreateAsync(
        Guid managerId, DateTimeOffset date, double hours, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var manager = await RequireManagerAsync(managerId, ct);
            var shift = new Shift(manager, date.UtcDateTime, new ShiftDuration(hours));
            store.AddShift(shift);
            return ToResponse(shift, managerId);
        }, ct);
    }

    public async Task<ShiftResponse[]> GetAllAsync(Guid managerId, CancellationToken ct)
    {
        await RequireManagerAsync(managerId, ct);
        var shifts = await store.ListShiftsAsync(managerId, ct);
        return shifts.Select(shift => ToResponse(shift, managerId)).ToArray();
    }

    public async Task<ShiftResponse> GetByIdAsync(Guid managerId, Guid shiftId, CancellationToken ct)
    {
        var shift = await RequireShiftAsync(managerId, shiftId, ct);
        return ToResponse(shift, managerId);
    }

    public async Task DeleteAsync(Guid managerId, Guid shiftId, CancellationToken ct)
    {
        var deletedCount = await store.DeleteShiftAsync(managerId, shiftId, ct);

        if (deletedCount == 0)
            throw new WorkflowException(WorkflowError.NotFound, "Смена этого менеджера не найдена.");
    }

    public Task<AssignmentResponse> AssignAsync(
        Guid managerId, Guid shiftId, Guid employeeId, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var shift = await RequireShiftAsync(managerId, shiftId, ct);
            var employee = await employees.GetByIdAsync(employeeId, ct)
                ?? throw new WorkflowException(WorkflowError.NotFound, "Сотрудник не найден.");

            if (employee.ManagerId != managerId)
                throw new WorkflowException(WorkflowError.Forbidden, "Сотрудник относится к другому менеджеру.");

            if (employee.Status != EmployeeStatus.Active)
                throw new WorkflowException(WorkflowError.Conflict, "Уволенного сотрудника нельзя назначить на смену.");

            if (await store.HasAssignmentAsync(employeeId, shiftId, ct))
                throw new WorkflowException(WorkflowError.Conflict, "Сотрудник уже назначен на эту смену.");

            var assignment = new ShiftAssignment(employee, shift);
            store.AddAssignment(assignment);
            return ToResponse(assignment, shiftId, employeeId);
        }, ct);
    }

    public async Task<EmployeeShiftResponse[]> GetEmployeeShiftsAsync(Guid employeeId, CancellationToken ct)
    {
        if (await employees.GetByIdAsync(employeeId, ct) is null)
            throw new WorkflowException(WorkflowError.NotFound, "Сотрудник не найден.");

        var assignments = await store.ListEmployeeAssignmentsAsync(employeeId, ct);

        return assignments.Select(assignment => new EmployeeShiftResponse(
            assignment.Id, assignment.Shift.Id, assignment.Shift.ShiftDate,
            assignment.Shift.Duration.Value, assignment.Status.ToString())).ToArray();
    }

    public async Task<ShiftColleagueResponse[]> GetColleaguesAsync(
        Guid employeeId, Guid shiftId, CancellationToken ct)
    {
        var participants = await store.ListShiftParticipantsAsync(shiftId, ct);

        if (!participants.Any(item => item.Employee.Id == employeeId))
            throw new WorkflowException(WorkflowError.NotFound,
                "У сотрудника нет действующего назначения на эту смену.");

        return participants.Select(item => item.Employee)
            .Where(employee => employee.Id != employeeId)
            .DistinctBy(employee => employee.Id)
            .Select(employee => new ShiftColleagueResponse(
                employee.Id, employee.FirstName.Value, employee.LastName.Value))
            .ToArray();
    }

    public Task<AssignmentResponse> MarkAttendanceAsync(
        Guid employeeId, Guid shiftId, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var assignment = await store.FindAssignmentAsync(employeeId, shiftId, ct)
                ?? throw new WorkflowException(WorkflowError.NotFound, "Назначение сотрудника на эту смену не найдено.");

            if (!assignment.MarkAttendance(employeeId))
                throw new WorkflowException(WorkflowError.Conflict,
                    "Присутствие может отметить активный сотрудник по запланированному назначению.");

            return ToResponse(assignment, shiftId, employeeId);
        }, ct);
    }

    private async Task<Manager> RequireManagerAsync(Guid managerId, CancellationToken ct)
    {
        return await managers.GetByIdAsync(managerId, ct)
            ?? throw new WorkflowException(WorkflowError.NotFound, "Менеджер не найден.");
    }

    private async Task<Shift> RequireShiftAsync(Guid managerId, Guid shiftId, CancellationToken ct)
    {
        return await store.FindShiftAsync(managerId, shiftId, ct)
            ?? throw new WorkflowException(WorkflowError.NotFound, "Смена этого менеджера не найдена.");
    }

    private static ShiftResponse ToResponse(Shift shift, Guid managerId) =>
        new(shift.Id, managerId, shift.ShiftDate, shift.Duration.Value);

    private static AssignmentResponse ToResponse(ShiftAssignment assignment, Guid shiftId, Guid employeeId) =>
        new(assignment.Id, shiftId, employeeId, assignment.Status.ToString());
}