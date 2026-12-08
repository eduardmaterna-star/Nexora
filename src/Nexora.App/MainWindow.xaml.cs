using Nexora.Core.Operations;
using Nexora.Storage.History;
using Nexora.Windows.Diagnostics;
using System.Windows;

namespace Nexora.App;

public partial class MainWindow : Window
{
    private readonly SystemSnapshotProvider _snapshotProvider = new();
    private readonly IOperationHistoryRepository _historyRepository = new SqliteOperationHistoryRepository(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NEXORA", "operation-history.db"));

    public MainWindow() => InitializeComponent();

    private async void Diagnostics_Click(object sender, RoutedEventArgs e)
    {
        SetBusy(true, "Scanning system information…");
        var startedAt = DateTimeOffset.UtcNow;
        try
        {
            var snapshot = await Task.Run(_snapshotProvider.Collect);
            CpuCard.Text = snapshot.CpuName;
            RamCard.Text = FormatBytes(snapshot.AvailableMemoryBytes);
            DiskCard.Text = FormatBytes(snapshot.SystemDriveFreeBytes);
            ReportText.Text = $"Windows: {snapshot.OperatingSystem}\nGPU: {snapshot.GpuName}\nLogical processors: {snapshot.LogicalProcessors}\nInstalled RAM: {FormatBytes(snapshot.TotalMemoryBytes)}\nSystem drive: {FormatBytes(snapshot.SystemDriveTotalBytes)} total";
            StatusText.Text = "Scan completed. It did not change system settings.";
            await TrySaveHistoryAsync(new OperationHistoryEntry(
                "diagnostics.system-snapshot", OperationStatus.Succeeded, "Read-only system scan completed.",
                startedAt, DateTimeOffset.UtcNow));
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Scan failed: {ex.Message}";
            await TrySaveHistoryAsync(new OperationHistoryEntry(
                "diagnostics.system-snapshot", OperationStatus.Failed, "Read-only system scan failed.",
                startedAt, DateTimeOffset.UtcNow));
        }
        finally { SetBusy(false); }
    }

    private async void History_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var entries = await _historyRepository.GetRecentAsync(50);
            var text = entries.Count == 0
                ? "No recorded operations yet."
                : string.Join(Environment.NewLine + Environment.NewLine, entries.Select(entry =>
                    $"{entry.FinishedAt.ToLocalTime():g} · {entry.Status}\n{entry.OperationId}\n{entry.Message}"));
            MessageBox.Show(text, "NEXORA · Operation history", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"History could not be loaded. {ex.Message}", "NEXORA · History",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task TrySaveHistoryAsync(OperationHistoryEntry entry)
    {
        try { await _historyRepository.AddAsync(entry); }
        catch (Exception ex)
        {
            // History persistence must never turn a successful diagnostics scan into a failed scan.
            StatusText.Text += $" History could not be saved: {ex.Message}";
        }
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e) => StatusText.Text = "Dashboard selected.";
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
