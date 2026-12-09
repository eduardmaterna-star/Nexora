using Nexora.App.Localization;
using Nexora.Core.Operations;
using Nexora.Storage.History;
using Nexora.Windows.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Nexora.App;

public partial class MainWindow : Window
{
    private readonly UiLocalization _localization = new();
    private readonly SystemSnapshotProvider _snapshotProvider = new();
    private readonly IOperationHistoryRepository _historyRepository = new SqliteOperationHistoryRepository(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NEXORA", "operation-history.db"));
    private bool _hasScanned;

    public MainWindow()
    {
        InitializeComponent();
        LanguageSelector.SelectionChanged += LanguageSelector_SelectionChanged;
        LanguageSelector.SelectedIndex = _localization.CurrentLanguage == UiLanguage.Czech ? 0 : 1;
        ApplyLocalization();
    }

    private void LanguageSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (LanguageSelector.SelectedItem is not ComboBoxItem item ||
            !Enum.TryParse<UiLanguage>(item.Tag?.ToString(), out var language))
        {
            return;
        }

        _localization.SetLanguage(language);
        ApplyLocalization();
    }

    private void ApplyLocalization()
    {
        LanguageCaption.Text = _localization.Get("language");
        WorkspaceLabel.Text = _localization.Get("workspace");
        DashboardButton.Content = _localization.Get("dashboard");
        DiagnosticsButton.Content = _localization.Get("diagnostics");
        HistoryButton.Content = _localization.Get("history");
        SettingsButton.Content = _localization.Get("settings");
        ModulesNoteText.Text = _localization.Get("modulesNote");
        HeadlineText.Text = _localization.Get("headline");
        DescriptionText.Text = _localization.Get("description");
        CpuLabel.Text = _localization.Get("cpu");
        RamLabel.Text = _localization.Get("availableRam");
        DiskLabel.Text = _localization.Get("freeDisk");
        ScanTitleText.Text = _localization.Get("scanTitle");
        ScanDescriptionText.Text = _localization.Get("scanDescription");
        RunScanButton.Content = _localization.Get("runScan");
        SystemReportTitleText.Text = _localization.Get("systemReport");
        FooterText.Text = _localization.Get("footer");
        EngineeringPreviewText.Text = _localization.Get("engineeringPreview");

        if (!_hasScanned)
        {
            CpuCard.Text = _localization.Get("notScanned");
            RamCard.Text = _localization.Get("notScanned");
            DiskCard.Text = _localization.Get("notScanned");
            ReportText.Text = _localization.Get("scanToDisplay");
            StatusText.Text = _localization.Get("ready");
        }
    }

    private async void Diagnostics_Click(object sender, RoutedEventArgs e)
    {
        SetBusy(true, _localization.Get("scanning"));
        var startedAt = DateTimeOffset.UtcNow;
        try
        {
            var snapshot = await Task.Run(_snapshotProvider.Collect);
            CpuCard.Text = snapshot.CpuName;
            RamCard.Text = FormatBytes(snapshot.AvailableMemoryBytes);
            DiskCard.Text = FormatBytes(snapshot.SystemDriveFreeBytes);
            ReportText.Text = string.Join(Environment.NewLine,
                $"{_localization.Get("cpuName")}: {snapshot.CpuName}",
                $"{_localization.Get("gpuName")}: {snapshot.GpuName}",
                $"{_localization.Get("logicalProcessors")}: {snapshot.LogicalProcessors}",
                $"{_localization.Get("installedRam")}: {FormatBytes(snapshot.TotalMemoryBytes)}",
                $"{_localization.Get("systemDrive")}: {FormatBytes(snapshot.SystemDriveTotalBytes)}");
            _hasScanned = true;
            StatusText.Text = _localization.Get("scanSucceeded");
            await TrySaveHistoryAsync(new OperationHistoryEntry(
                "diagnostics.system-snapshot", OperationStatus.Succeeded, "Read-only system scan completed.",
                startedAt, DateTimeOffset.UtcNow));
        }
        catch (Exception ex)
        {
            StatusText.Text = $"{_localization.Get("scanFailed")} {ex.Message}";
            await TrySaveHistoryAsync(new OperationHistoryEntry(
                "diagnostics.system-snapshot", OperationStatus.Failed, "Read-only system scan failed.",
                startedAt, DateTimeOffset.UtcNow));
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void History_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var entries = await _historyRepository.GetRecentAsync(50);
            var text = entries.Count == 0
                ? _localization.Get("historyEmpty")
                : string.Join(Environment.NewLine + Environment.NewLine, entries.Select(entry =>
                    $"{entry.FinishedAt.ToLocalTime():g} · {entry.Status}{Environment.NewLine}{entry.OperationId}{Environment.NewLine}{entry.Message}"));
            MessageBox.Show(text, _localization.Get("historyTitle"), MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"{_localization.Get("historyLoadFailed")} {ex.Message}",
                _localization.Get("historyErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task TrySaveHistoryAsync(OperationHistoryEntry entry)
    {
        try
        {
            await _historyRepository.AddAsync(entry);
        }
        catch (Exception ex)
        {
            // History persistence must never turn a successful diagnostics scan into a failed scan.
            StatusText.Text += $"{_localization.Get("historySaveFailed")} {ex.Message}";
        }
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e) =>
        StatusText.Text = _localization.Get("dashboardSelected");

    private void Settings_Click(object sender, RoutedEventArgs e) =>
        StatusText.Text = _localization.Get("settingsInfo");

    private void SetBusy(bool busy, string? message = null)
    {
        IsEnabled = !busy;
        if (message is not null)
            StatusText.Text = message;
    }

    private static string FormatBytes(ulong bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double value = bytes;
        var index = 0;
        while (value >= 1024 && index < units.Length - 1)
        {
            value /= 1024;
            index++;
        }

        return $"{value:0.##} {units[index]}";
    }
}
