namespace MyRest.Application.Models.Vacations;

public record ManagerVacationItem(
    Guid Id, Guid EmployeeId, string FirstName, string LastName,
    DateOnly StartDate, DateOnly EndDate, string Status);