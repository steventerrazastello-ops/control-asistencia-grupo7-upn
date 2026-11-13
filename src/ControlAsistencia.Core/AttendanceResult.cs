namespace ControlAsistencia.Core;

public sealed record AttendanceResult(
    AttendanceStatus Status,
    int LateMinutes,
    int? WorkedMinutes,
    string Detail);
