using System.Diagnostics;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;

namespace Nexora.Services;

public sealed class SystemDiagnostics
{
    public SystemSnapshot Collect()
    {
        var drive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory)!);
        var totalMemory = GetTotalPhysicalMemory();
        var availableMemory = GetAvailablePhysicalMemory();

        return new SystemSnapshot(
            Environment.OSVersion.VersionString,
            Environment.ProcessorCount,
            GetProcessorName(),
            GetGpuName(),
            totalMemory,
            availableMemory,
            drive.TotalSize,
            drive.AvailableFreeSpace);
    }

    private static string GetProcessorName()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(
                "SELECT Name FROM Win32_Processor");
            foreach (ManagementObject item in searcher.Get())
                return item["Name"]?.ToString() ?? "Unknown CPU";
        }
        catch
        {
            // Diagnostics must remain available if WMI is unavailable.
        }

        return "Unknown CPU";
    }

    private static string GetGpuName()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(
                "SELECT Name FROM Win32_VideoController");
            foreach (ManagementObject item in searcher.Get())
                return item["Name"]?.ToString() ?? "Unknown GPU";
        }
        catch
        {
            // Some systems restrict or do not expose this WMI class.
        }

        return "Unknown GPU";
    }

    private static ulong GetTotalPhysicalMemory()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(
                "SELECT TotalPhysicalMemory FROM Win32_ComputerSystem");
            foreach (ManagementObject item in searcher.Get())
                return Convert.ToUInt64(item["TotalPhysicalMemory"]);
        }
        catch { }

        return 0;
    }

    private static ulong GetAvailablePhysicalMemory()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(
                "SELECT FreePhysicalMemory FROM Win32_OperatingSystem");
            foreach (ManagementObject item in searcher.Get())
                return Convert.ToUInt64(item["FreePhysicalMemory"]) * 1024;
        }
        catch { }

        return 0;
    }
}

public sealed record SystemSnapshot(
    string OperatingSystem,
    int LogicalProcessors,
    string CpuName,
    string GpuName,
    ulong TotalMemoryBytes,
    ulong AvailableMemoryBytes,
    long SystemDriveTotalBytes,
    long SystemDriveFreeBytes);
