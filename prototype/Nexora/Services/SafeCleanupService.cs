namespace Nexora.Services;

public sealed class SafeCleanupService
{
    public CleanupResult CleanCurrentUserTemp()
    {
        var tempPath = Path.GetFullPath(Path.GetTempPath());
        var root = Path.GetPathRoot(tempPath);

        if (string.IsNullOrWhiteSpace(root) ||
            string.Equals(tempPath, root, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("The temporary directory path is not safe.");
        }

        var deletedFiles = 0;
        var deletedDirectories = 0;
        long bytesFreed = 0;
        var skippedItems = 0;

        foreach (var file in Directory.EnumerateFiles(tempPath))
        {
            try
            {
                var info = new FileInfo(file);
                var length = info.Length;
                info.Delete();
                deletedFiles++;
                bytesFreed += length;
            }
            catch
            {
                skippedItems++;
            }
        }

        foreach (var directory in Directory.EnumerateDirectories(tempPath))
        {
            try
            {
                Directory.Delete(directory, recursive: true);
                deletedDirectories++;
            }
            catch
            {
                // In-use or protected entries are intentionally skipped.
                skippedItems++;
            }
        }

        return new CleanupResult(deletedFiles, deletedDirectories, bytesFreed, skippedItems);
    }
}

public sealed record CleanupResult(
    int DeletedFiles,
    int DeletedDirectories,
    long BytesFreed,
    int SkippedItems);
