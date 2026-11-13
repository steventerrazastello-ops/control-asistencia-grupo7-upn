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

        if (request.Entry is null)
        {
            return new AttendanceResult(
                AttendanceStatus.Ausente,
                0,
                null,
                "No existe marcación de entrada.");
        }

        if (request.Exit is null)
        {
            return new AttendanceResult(
                AttendanceStatus.Incompleta,
                CalculateLateMinutes(request),
                null,
                "Existe entrada, pero falta la marcación de salida.");
        }

        if (request.Exit < request.Entry)
        {
            throw new ArgumentException(
                "La versión 1.1 todavía no procesa jornadas que cruzan medianoche.",
                nameof(request));
        }

        var lateMinutes = CalculateLateMinutes(request);
        var workedMinutes = (int)(request.Exit.Value - request.Entry.Value).TotalMinutes;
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

    private static int CalculateLateMinutes(AttendanceRequest request)
    {
        if (request.Entry is null)
        {
            return 0;
        }

        var difference = (int)(request.Entry.Value - request.ScheduleStart).TotalMinutes;
        return Math.Max(0, difference - request.ToleranceMinutes);
    }
}
