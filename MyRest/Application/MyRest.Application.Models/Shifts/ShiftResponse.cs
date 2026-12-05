namespace MyRest.Application.Models.Shifts;

public record ShiftResponse(
    Guid Id,
    Guid ManagerId,
    DateTime ShiftDate,
    double DurationHours);