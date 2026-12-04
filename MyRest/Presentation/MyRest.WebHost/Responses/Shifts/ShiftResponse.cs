namespace MyRest.WebHost.Responses.Shifts;

public record ShiftResponse(Guid Id, Guid ManagerId, DateTime ShiftDate, double DurationHours);