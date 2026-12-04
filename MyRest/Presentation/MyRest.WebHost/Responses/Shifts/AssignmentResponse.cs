namespace MyRest.WebHost.Responses.Shifts;

public record AssignmentResponse(Guid AssignmentId, Guid ShiftId, Guid EmployeeId, string Status);