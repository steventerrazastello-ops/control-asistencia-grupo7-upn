namespace ControlAsistencia.Core;

public sealed record AttendanceRequest(
    string WorkerCode,
    DateOnly WorkDate,
    TimeOnly ScheduleStart,
    int ToleranceMinutes,
    TimeOnly? Entry,
    TimeOnly? Exit);
