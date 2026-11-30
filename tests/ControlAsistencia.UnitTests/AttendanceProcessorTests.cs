using ControlAsistencia.Core;

namespace ControlAsistencia.UnitTests;

[TestClass]
public sealed class AttendanceProcessorTests
{
    private readonly AttendanceProcessor _processor = new();

    [TestMethod]
    public void Process_EntryWithinTolerance_ReturnsPunctual()
    {
        var result = _processor.Process(CreateRequest(entry: "08:09", exit: "17:00"));

        Assert.AreEqual(AttendanceStatus.Puntual, result.Status);
        Assert.AreEqual(0, result.LateMinutes);
        Assert.AreEqual(531, result.WorkedMinutes);
    }

    [TestMethod]
    public void Process_EntryAtToleranceBoundary_ReturnsPunctual()
    {
        var result = _processor.Process(CreateRequest(entry: "08:10", exit: "17:00"));

        Assert.AreEqual(AttendanceStatus.Puntual, result.Status);
        Assert.AreEqual(0, result.LateMinutes);
    }

    [TestMethod]
    public void Process_EntryAfterTolerance_ReturnsExactLateMinutes()
    {
        var result = _processor.Process(CreateRequest(entry: "08:12", exit: "17:00"));

        Assert.AreEqual(AttendanceStatus.Tardanza, result.Status);
        Assert.AreEqual(2, result.LateMinutes);
    }

    [TestMethod]
    public void Process_EntryBeforeSchedule_DoesNotProduceNegativeLateMinutes()
    {
        var result = _processor.Process(CreateRequest(entry: "07:55", exit: "17:00"));

        Assert.AreEqual(AttendanceStatus.Puntual, result.Status);
        Assert.AreEqual(0, result.LateMinutes);
    }

    [TestMethod]
    public void Process_MissingEntry_ReturnsAbsent()
    {
        var result = _processor.Process(CreateRequest(entry: null, exit: null));

        Assert.AreEqual(AttendanceStatus.Ausente, result.Status);
        Assert.IsNull(result.WorkedMinutes);
    }

    [TestMethod]
    public void Process_MissingExit_ReturnsIncomplete()
    {
        var result = _processor.Process(CreateRequest(entry: "07:59", exit: null));

        Assert.AreEqual(AttendanceStatus.Incompleta, result.Status);
        Assert.IsNull(result.WorkedMinutes);
    }

    [TestMethod]
    public void Process_OvernightShift_CalculatesMinutesAcrossMidnight()
    {
        var request = CreateRequest(
            scheduleStart: "22:00",
            scheduleEnd: "06:00",
            tolerance: 0,
            entry: "22:00",
            exit: "06:00");

        var result = _processor.Process(request);

        Assert.AreEqual(AttendanceStatus.Puntual, result.Status);
        Assert.AreEqual(480, result.WorkedMinutes);
    }

    [TestMethod]
    public void Process_HolidayWithoutMarks_ReturnsNonWorkingDay()
    {
        var result = _processor.Process(
            CreateRequest(entry: null, exit: null, isHoliday: true));

        Assert.AreEqual(AttendanceStatus.NoLaborable, result.Status);
        Assert.AreEqual(0, result.LateMinutes);
    }

    [TestMethod]
    public void Process_IncompleteWithApprovedJustification_ReturnsJustified()
    {
        var result = _processor.Process(
            CreateRequest(
                entry: "08:00",
                exit: null,
                hasApprovedJustification: true));

        Assert.AreEqual(AttendanceStatus.Justificada, result.Status);
        Assert.IsNull(result.WorkedMinutes);
    }

    [TestMethod]
    public void Process_NegativeTolerance_ThrowsValidationError()
    {
        var action = () => _processor.Process(CreateRequest(tolerance: -1));

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(action);
    }

    [TestMethod]
    public void Process_BlankWorkerCode_ThrowsValidationError()
    {
        var action = () => _processor.Process(CreateRequest(workerCode: " "));

        Assert.ThrowsExactly<ArgumentException>(action);
    }

    [TestMethod]
    public void Process_ShortShiftAcrossMidnight_CalculatesTwentyMinutes()
    {
        var result = _processor.Process(
            CreateRequest(
                scheduleStart: "23:50",
                scheduleEnd: "00:10",
                tolerance: 0,
                entry: "23:50",
                exit: "00:10"));

        Assert.AreEqual(20, result.WorkedMinutes);
    }

    [TestMethod]
    public void Process_OvernightEntryAfterMidnight_UsesNextCalendarDay()
    {
        var result = _processor.Process(
            CreateRequest(
                scheduleStart: "22:00",
                scheduleEnd: "06:00",
                tolerance: 0,
                entry: "00:05",
                exit: "06:00"));

        Assert.AreEqual(AttendanceStatus.Tardanza, result.Status);
        Assert.AreEqual(125, result.LateMinutes);
        Assert.AreEqual(355, result.WorkedMinutes);
    }

    [TestMethod]
    public void Process_MissingEntryWithApprovedJustification_ReturnsJustified()
    {
        var result = _processor.Process(
            CreateRequest(
                entry: null,
                exit: null,
                hasApprovedJustification: true));

        Assert.AreEqual(AttendanceStatus.Justificada, result.Status);
        Assert.AreEqual(0, result.LateMinutes);
        Assert.IsNull(result.WorkedMinutes);
    }

    [TestMethod]
    public void Process_MissingExitAfterTolerance_PreservesLateMinutes()
    {
        var result = _processor.Process(
            CreateRequest(entry: "08:15", exit: null));

        Assert.AreEqual(AttendanceStatus.Incompleta, result.Status);
        Assert.AreEqual(5, result.LateMinutes);
        Assert.IsNull(result.WorkedMinutes);
    }

    [TestMethod]
    public void Process_NullRequest_ThrowsArgumentNullException()
    {
        var action = () => _processor.Process(null!);

        Assert.ThrowsExactly<ArgumentNullException>(action);
    }

    private static AttendanceRequest CreateRequest(
        string workerCode = "G7001",
        string scheduleStart = "08:00",
        string scheduleEnd = "17:00",
        int tolerance = 10,
        string? entry = "08:00",
        string? exit = "17:00",
        bool isHoliday = false,
        bool hasApprovedJustification = false)
    {
        return new AttendanceRequest(
            workerCode,
            new DateOnly(2026, 10, 20),
            TimeOnly.Parse(scheduleStart),
            TimeOnly.Parse(scheduleEnd),
            tolerance,
            entry is null ? null : TimeOnly.Parse(entry),
            exit is null ? null : TimeOnly.Parse(exit),
            isHoliday,
            hasApprovedJustification);
    }
}
