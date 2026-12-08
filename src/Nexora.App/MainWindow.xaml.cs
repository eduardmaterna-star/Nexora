using Nexora.Core.Operations;
using Nexora.Windows.Diagnostics;
using System.Windows;

namespace Nexora.App;

public partial class MainWindow : Window
{
    private readonly SystemSnapshotProvider _snapshotProvider = new();
    private readonly OperationRunner _operationRunner = new((preview, _) =>
    {
        var text = $"{preview.Title}\n\n{preview.Description}\n\nPlanned changes:\n- " +
                    string.Join("\n- ", preview.PlannedChanges) +
                    $"\n\nRisk: {preview.Risk}\nAdministrator: {(preview.RequiresAdministrator ? "Yes" : "No")}\n\nProceed?";
        return Task.FromResult(MessageBox.Show(text, "Review operation", MessageBoxButton.YesNo,
            MessageBoxImage.Warning) == MessageBoxResult.Yes);
    });

    public MainWindow() => InitializeComponent();

    private async void Diagnostics_Click(object sender, RoutedEventArgs e)
    {
        SetBusy(true, "Scanning system information…");
        try
        {
            var snapshot = await Task.Run(_snapshotProvider.Collect);
            CpuCard.Text = snapshot.CpuName;
            RamCard.Text = FormatBytes(snapshot.AvailableMemoryBytes);
            DiskCard.Text = FormatBytes(snapshot.SystemDriveFreeBytes);
            ReportText.Text = $"Windows: {snapshot.OperatingSystem}\nGPU: {snapshot.GpuName}\nLogical processors: {snapshot.LogicalProcessors}\nInstalled RAM: {FormatBytes(snapshot.TotalMemoryBytes)}\nSystem drive: {FormatBytes(snapshot.SystemDriveTotalBytes)} total";
            StatusText.Text = "Scan completed. It did not change system settings.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Scan failed: {ex.Message}";
        }
        finally { SetBusy(false); }
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e) => StatusText.Text = "Dashboard selected.";
    private void History_Click(object sender, RoutedEventArgs e) => StatusText.Text = "Operation history is planned for a later F0 task.";
    private void Settings_Click(object sender, RoutedEventArgs e) => StatusText.Text = "Settings and localization are planned for a later F0 task.";

    private void SetBusy(bool busy, string? message = null)
    {
        IsEnabled = !busy;
        if (message is not null) StatusText.Text = message;
    }

    private static string FormatBytes(ulong bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double value = bytes;
        var index = 0;
        while (value >= 1024 && index < units.Length - 1) { value /= 1024; index++; }
        return $"{value:0.##} {units[index]}";
    }
}
