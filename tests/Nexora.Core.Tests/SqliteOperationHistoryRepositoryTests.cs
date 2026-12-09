using Nexora.Core.Operations;
using Nexora.Storage.History;

namespace Nexora.Core.Tests;

public sealed class SqliteOperationHistoryRepositoryTests
{
    [Fact]
    public async Task AddAndGetRecent_PersistsEntriesInNewestFirstOrder()
    {
        var directory = Path.Combine(Path.GetTempPath(), "NexoraTests", Guid.NewGuid().ToString("N"));
        var databasePath = Path.Combine(directory, "history.db");
        try
        {
            var repository = new SqliteOperationHistoryRepository(databasePath);
            var first = new OperationHistoryEntry("scan.first", OperationStatus.Succeeded, "First scan",
                DateTimeOffset.UtcNow.AddMinutes(-2), DateTimeOffset.UtcNow.AddMinutes(-1));
            var second = new OperationHistoryEntry("scan.second", OperationStatus.Failed, "Second scan",
                DateTimeOffset.UtcNow.AddSeconds(-30), DateTimeOffset.UtcNow.AddSeconds(-20));

            await repository.AddAsync(first);
            await repository.AddAsync(second);
            var entries = await repository.GetRecentAsync(10);

            Assert.Equal(2, entries.Count);
            Assert.Equal("scan.second", entries[0].OperationId);
            Assert.Equal(OperationStatus.Failed, entries[0].Status);
            Assert.Equal("scan.first", entries[1].OperationId);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task GetRecentAsync_RejectsOutOfRangeLimit()
    {
        var repository = new SqliteOperationHistoryRepository(Path.Combine(Path.GetTempPath(), "NexoraTests", Guid.NewGuid().ToString("N"), "history.db"));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => repository.GetRecentAsync(0));
    }

    [Fact]
    public async Task AddAsync_RejectsNegativeDuration()
    {
        var repository = new SqliteOperationHistoryRepository(Path.Combine(Path.GetTempPath(), "NexoraTests", Guid.NewGuid().ToString("N"), "history.db"));
        var entry = new OperationHistoryEntry("scan.invalid", OperationStatus.Succeeded, "Invalid timing",
            DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddSeconds(-1));

        await Assert.ThrowsAsync<ArgumentException>(() => repository.AddAsync(entry));
    }
}
