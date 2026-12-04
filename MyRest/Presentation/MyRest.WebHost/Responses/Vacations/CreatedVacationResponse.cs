namespace MyRest.WebHost.Responses.Vacations;

public record CreatedVacationResponse(
    Guid Id,
    Guid EmployeeId,
    DateOnly StartDate,
    DateOnly EndDate,
    string Status);