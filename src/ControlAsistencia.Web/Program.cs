using System.Globalization;
using ControlAsistencia.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<AttendanceProcessor>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/salud", () => Results.Ok(new { estado = "Disponible" }));

app.MapPost("/api/asistencia/procesar", (
    AttendanceWebRequest input,
    AttendanceProcessor processor) =>
{
    try
    {
        var request = new AttendanceRequest(
            input.WorkerCode?.Trim() ?? string.Empty,
            ParseDate(input.WorkDate),
            ParseRequiredTime(input.ScheduleStart, "inicio del horario"),
            ParseRequiredTime(input.ScheduleEnd, "fin del horario"),
            input.ToleranceMinutes,
            ParseOptionalTime(input.Entry, "hora de entrada"),
            ParseOptionalTime(input.Exit, "hora de salida"),
            input.IsHoliday,
            input.HasApprovedJustification);

        var result = processor.Process(request);

        return Results.Ok(new AttendanceWebResult(
            result.Status.ToString(),
            result.LateMinutes,
            result.WorkedMinutes,
            result.Detail));
    }
    catch (Exception exception) when (
        exception is ArgumentException or FormatException or OverflowException)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
});

app.Run();

static DateOnly ParseDate(string value)
{
    if (!DateOnly.TryParseExact(
            value,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var date))
    {
        throw new FormatException("La fecha debe tener el formato AAAA-MM-DD.");
    }

    return date;
}

static TimeOnly ParseRequiredTime(string value, string fieldName)
{
    return ParseOptionalTime(value, fieldName)
        ?? throw new FormatException($"La {fieldName} es obligatoria.");
}

static TimeOnly? ParseOptionalTime(string? value, string fieldName)
{
    if (string.IsNullOrWhiteSpace(value))
    {
        return null;
    }

    if (!TimeOnly.TryParseExact(
            value,
            "HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var time))
    {
        throw new FormatException($"La {fieldName} debe tener el formato HH:mm.");
    }

    return time;
}

internal sealed record AttendanceWebRequest(
    string WorkerCode,
    string WorkDate,
    string ScheduleStart,
    string ScheduleEnd,
    int ToleranceMinutes,
    string? Entry,
    string? Exit,
    bool IsHoliday,
    bool HasApprovedJustification);

internal sealed record AttendanceWebResult(
    string Status,
    int LateMinutes,
    int? WorkedMinutes,
    string Detail);
