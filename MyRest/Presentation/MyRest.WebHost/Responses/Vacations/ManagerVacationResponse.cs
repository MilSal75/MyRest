namespace MyRest.WebHost.Responses.Vacations;

public record ManagerVacationResponse(
    Guid Id, Guid EmployeeId, string FirstName, string LastName,
    DateOnly StartDate, DateOnly EndDate, string Status);