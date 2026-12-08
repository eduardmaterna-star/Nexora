using System.Management;

namespace Nexora.Windows.Diagnostics;

/// <summary>Best-effort, read-only Windows diagnostics based on WMI and system drive APIs.</summary>
public sealed class SystemSnapshotProvider
{
    public SystemSnapshot Collect()
    {
        var systemRoot = Path.GetPathRoot(Environment.SystemDirectory)
            ?? throw new InvalidOperationException("Could not determine Windows system drive.");
        var drive = new DriveInfo(systemRoot);
        return new SystemSnapshot(Environment.OSVersion.VersionString, Environment.ProcessorCount,
            QueryFirst("Win32_Processor", "Name") ?? "Unknown CPU",
            QueryFirst("Win32_VideoController", "Name") ?? "Unknown GPU",
            QueryUInt64("Win32_ComputerSystem", "TotalPhysicalMemory"),
            QueryUInt64("Win32_OperatingSystem", "FreePhysicalMemory") * 1024,
            (ulong)drive.TotalSize, (ulong)drive.AvailableFreeSpace);
    }

    private static string? QueryFirst(string className, string propertyName)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher($"SELECT {propertyName} FROM {className}");
            foreach (ManagementObject item in searcher.Get())
                return item[propertyName]?.ToString();
        }
        catch (ManagementException) { }
        catch (UnauthorizedAccessException) { }
        return null;
    }

    private static ulong QueryUInt64(string className, string propertyName)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher($"SELECT {propertyName} FROM {className}");
            foreach (ManagementObject item in searcher.Get())
                return Convert.ToUInt64(item[propertyName]);
        }
        catch (ManagementException) { }
        catch (UnauthorizedAccessException) { }
        catch (FormatException) { }
        return 0;
    }
}

public sealed record SystemSnapshot(string OperatingSystem, int LogicalProcessors, string CpuName,
    string GpuName, ulong TotalMemoryBytes, ulong AvailableMemoryBytes,
    ulong SystemDriveTotalBytes, ulong SystemDriveFreeBytes);
