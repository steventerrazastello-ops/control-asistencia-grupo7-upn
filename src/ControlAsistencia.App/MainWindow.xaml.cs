using System.Globalization;
using System.Windows;
using ControlAsistencia.Core;

namespace ControlAsistencia.App;

public partial class MainWindow : Window
{
    private readonly AttendanceProcessor _processor = new();

    public MainWindow()
    {
        InitializeComponent();
    }

    private void ProcessButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var request = new AttendanceRequest(
                WorkerCodeTextBox.Text.Trim(),
                DateOnly.ParseExact(WorkDateTextBox.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                TimeOnly.ParseExact(ScheduleStartTextBox.Text.Trim(), "HH:mm", CultureInfo.InvariantCulture),
                TimeOnly.ParseExact(ScheduleEndTextBox.Text.Trim(), "HH:mm", CultureInfo.InvariantCulture),
                int.Parse(ToleranceTextBox.Text.Trim(), CultureInfo.InvariantCulture),
                ParseOptionalTime(EntryTextBox.Text),
                ParseOptionalTime(ExitTextBox.Text),
                HolidayCheckBox.IsChecked is true,
                JustificationCheckBox.IsChecked is true);

            var result = _processor.Process(request);
            ResultStatusText.Text = result.Status.ToString();
            LateMinutesText.Text = $"Minutos de tardanza: {result.LateMinutes}";
            WorkedMinutesText.Text = result.WorkedMinutes is null
                ? "Minutos trabajados: no disponible"
                : $"Minutos trabajados: {result.WorkedMinutes}";
            ResultDetailsText.Text = result.Detail;
        }
        catch (Exception exception)
        {
            ResultStatusText.Text = "Error de validación";
            LateMinutesText.Text = "Minutos de tardanza: -";
            WorkedMinutesText.Text = "Minutos trabajados: -";
            ResultDetailsText.Text = exception.Message;
        }
    }

    private static TimeOnly? ParseOptionalTime(string value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : TimeOnly.ParseExact(value.Trim(), "HH:mm", CultureInfo.InvariantCulture);
    }
}
