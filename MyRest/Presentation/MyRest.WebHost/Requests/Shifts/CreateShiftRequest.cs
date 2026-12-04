using System.Text.Json.Serialization;

namespace MyRest.WebHost.Requests.Shifts;

public record CreateShiftRequest(
    [property: JsonRequired] DateTimeOffset ShiftDate,
    [property: JsonRequired] double DurationHours);