namespace ControlAsistencia.Core;

public sealed record AttendanceRequest(
    string WorkerCode,
    DateOnly WorkDate,
    TimeOnly ScheduleStart,
    TimeOnly ScheduleEnd,
    int ToleranceMinutes,
    TimeOnly? Entry,
    TimeOnly? Exit,
    bool IsHoliday,
    bool HasApprovedJustification);
