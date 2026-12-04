namespace MyRest.WebHost.Responses.Shifts;

public record EmployeeShiftResponse(
    Guid AssignmentId, Guid ShiftId, DateTime ShiftDate, double DurationHours, string Status);