namespace ControlAsistencia.Core;

public sealed class AttendanceProcessor
{
    public AttendanceResult Process(AttendanceRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.WorkerCode))
        {
            throw new ArgumentException("El código del trabajador es obligatorio.", nameof(request));
        }

        if (request.ToleranceMinutes < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                "La tolerancia no puede ser negativa.");
        }

        if (request.IsHoliday)
        {
            return new AttendanceResult(
                AttendanceStatus.NoLaborable,
                0,
                null,
                "La fecha está configurada como feriado.");
        }

        if (request.Entry is null)
        {
            if (request.HasApprovedJustification)
            {
                return new AttendanceResult(
                    AttendanceStatus.Justificada,
                    0,
                    null,
                    "La ausencia tiene una justificación aprobada.");
            }

            return new AttendanceResult(
                AttendanceStatus.Ausente,
                0,
                null,
                "No existe marcación de entrada.");
        }

        if (request.Exit is null)
        {
            if (request.HasApprovedJustification)
            {
                return new AttendanceResult(
                    AttendanceStatus.Justificada,
                    CalculateLateMinutes(request),
                    null,
                    "La jornada incompleta tiene una justificación aprobada.");
            }

            return new AttendanceResult(
                AttendanceStatus.Incompleta,
                CalculateLateMinutes(request),
                null,
                "Existe entrada, pero falta la marcación de salida.");
        }

        var lateMinutes = CalculateLateMinutes(request);
        var workedMinutes = CalculateWorkedMinutes(request);
        var status = lateMinutes == 0
            ? AttendanceStatus.Puntual
            : AttendanceStatus.Tardanza;

        return new AttendanceResult(
            status,
            lateMinutes,
            workedMinutes,
            lateMinutes == 0
                ? "Ingreso dentro de la tolerancia."
                : $"Ingreso con {lateMinutes} minuto(s) de tardanza.");
    }

    private static int CalculateWorkedMinutes(AttendanceRequest request)
    {
        var entryDateTime = ResolveScheduledDateTime(
            request,
            request.Entry!.Value);
        var exitDateTime = ResolveScheduledDateTime(
            request,
            request.Exit!.Value);

        if (exitDateTime <= entryDateTime)
        {
            exitDateTime = exitDateTime.AddDays(1);
        }

        return (int)(exitDateTime - entryDateTime).TotalMinutes;
    }

    private static int CalculateLateMinutes(AttendanceRequest request)
    {
        if (request.Entry is null)
        {
            return 0;
        }

        var scheduleStart = request.WorkDate.ToDateTime(request.ScheduleStart);
        var entry = ResolveScheduledDateTime(request, request.Entry.Value);
        var difference = (int)(entry - scheduleStart).TotalMinutes;
        return Math.Max(0, difference - request.ToleranceMinutes);
    }

    private static DateTime ResolveScheduledDateTime(
        AttendanceRequest request,
        TimeOnly time)
    {
        var dateTime = request.WorkDate.ToDateTime(time);
        var isOvernightSchedule = request.ScheduleEnd <= request.ScheduleStart;

        if (isOvernightSchedule && time < request.ScheduleStart)
        {
            dateTime = dateTime.AddDays(1);
        }

        return dateTime;
    }
}
