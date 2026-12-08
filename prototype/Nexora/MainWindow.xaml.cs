using System.Diagnostics;
using System.Windows;
using Nexora.Services;

namespace Nexora;

public partial class MainWindow : Window
{
    private readonly SystemDiagnostics _diagnostics = new();
    private readonly SafeCleanupService _cleanup = new();

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Diagnostics_Click(object sender, RoutedEventArgs e)
    {
        SetBusy(true, "Scanning system information...");
        try
        {
            var snapshot = await Task.Run(_diagnostics.Collect);
            CpuValue.Text = snapshot.CpuName;
            RamValue.Text = FormatBytes(snapshot.AvailableMemoryBytes);
            DiskValue.Text = FormatBytes((ulong)snapshot.SystemDriveFreeBytes);
            DetailsText.Text =
                $"OS: {snapshot.OperatingSystem}\n" +
                $"GPU: {snapshot.GpuName}\n" +
                $"Logical processors: {snapshot.LogicalProcessors}\n" +
                $"Total RAM: {FormatBytes(snapshot.TotalMemoryBytes)}\n" +
                $"System drive total: {FormatBytes((ulong)snapshot.SystemDriveTotalBytes)}";
            StatusText.Text = "Diagnostic scan completed.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Diagnostics failed: {ex.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void Cleanup_Click(object sender, RoutedEventArgs e)
    {
        var answer = MessageBox.Show(
            "This removes files and folders from your current Windows user temporary directory. " +
            "Files currently in use will be skipped. Continue?",
            "Confirm temporary file cleanup",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (answer != MessageBoxResult.Yes)
            return;

        SetBusy(true, "Cleaning current-user temporary files...");
        try
        {
            var result = await Task.Run(_cleanup.CleanCurrentUserTemp);
            StatusText.Text =
                $"Cleanup finished. Deleted {result.DeletedFiles} files and " +
                $"{result.DeletedDirectories} folders. Freed {FormatBytes((ulong)result.BytesFreed)}. " +
                $"Skipped: {result.SkippedItems}.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Cleanup failed: {ex.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void Repair_Click(object sender, RoutedEventArgs e)
    {
        var answer = MessageBox.Show(
            "This runs Windows image repair (DISM) followed by System File Checker (SFC). " +
            "It may take a long time and requires administrator permission. Continue?",
            "Confirm Windows repair",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (answer != MessageBoxResult.Yes)
            return;

        SetBusy(true, "Starting DISM and SFC. Windows may request administrator permission...");
        try
        {
            var result = await Task.Run(RunRepairCommands);
            StatusText.Text = result;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Repair could not be completed: {ex.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private static string RunRepairCommands()
    {
        RunElevated("DISM.exe", "/Online /Cleanup-Image /RestoreHealth");
        RunElevated("sfc.exe", "/scannow");
        return "DISM and SFC processes completed. Review the Windows output for detailed results.";
    }

    private static void RunElevated(string fileName, string arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            UseShellExecute = true,
            Verb = "runas"
        };

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Could not start {fileName}.");

        process.WaitForExit();
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"{fileName} returned exit code {process.ExitCode}.");
    }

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
        var unit = 0;

        while (value >= 1024 && unit < units.Length - 1)
        {
            value /= 1024;
            unit++;
        }

        return $"{value:0.##} {units[unit]}";
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Dashboard selected.";
    }
}
