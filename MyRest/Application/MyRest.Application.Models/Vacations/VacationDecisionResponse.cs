namespace MyRest.Application.Models.Vacations;

public record VacationDecisionResponse(
    Guid Id, Guid EmployeeId, DateOnly StartDate, DateOnly EndDate,
    string Status, DateOnly? LastVacationDate);