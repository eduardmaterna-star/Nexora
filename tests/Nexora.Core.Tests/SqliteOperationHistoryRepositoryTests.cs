using Nexora.Core.Operations;
using Nexora.Storage.History;

namespace Nexora.Core.Tests;

public sealed class SqliteOperationHistoryRepositoryTests
{
    [Fact]
    public async Task AddAndGetRecent_PersistsEntriesInNewestFirstOrder()
    {
        var directory = CreateTempDirectory();
        try
        {
            var repository = new SqliteOperationHistoryRepository(Path.Combine(directory, "history.db"));
            var now = DateTimeOffset.UtcNow;
            var first = new OperationHistoryEntry("scan.first", OperationStatus.Succeeded, "First scan",
                now.AddMinutes(-2), now.AddMinutes(-1));
            var second = new OperationHistoryEntry("scan.second", OperationStatus.Failed, "Second scan",
                now.AddSeconds(-30), now.AddSeconds(-20));

            await repository.AddAsync(first);
            await repository.AddAsync(second);
            var entries = await repository.GetRecentAsync(10);

            Assert.Equal(2, entries.Count);
            Assert.Equal("scan.second", entries[0].OperationId);
            Assert.Equal(OperationStatus.Failed, entries[0].Status);
            Assert.Equal("Second scan", entries[0].Message);
            Assert.Equal("scan.first", entries[1].OperationId);
            Assert.Equal(OperationStatus.Succeeded, entries[1].Status);
        }
        finally
        {
            DeleteTempDirectory(directory);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1001)]
    public async Task GetRecentAsync_RejectsOutOfRangeLimit(int limit)
    {
        var directory = CreateTempDirectory();
        try
        {
            var repository = new SqliteOperationHistoryRepository(Path.Combine(directory, "history.db"));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => repository.GetRecentAsync(limit));
        }
        finally
        {
            DeleteTempDirectory(directory);
        }
    }

    [Fact]
    public async Task AddAsync_RejectsNegativeDuration()
    {
        var directory = CreateTempDirectory();
        try
        {
            var repository = new SqliteOperationHistoryRepository(Path.Combine(directory, "history.db"));
            var entry = new OperationHistoryEntry("scan.invalid", OperationStatus.Succeeded, "Invalid timing",
                DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddSeconds(-1));

            await Assert.ThrowsAsync<ArgumentException>(() => repository.AddAsync(entry));
        }
        finally
        {
            DeleteTempDirectory(directory);
        }
    }

    [Fact]
    public async Task AddAsync_RejectsOversizedMessage()
    {
        var directory = CreateTempDirectory();
        try
        {
            var repository = new SqliteOperationHistoryRepository(Path.Combine(directory, "history.db"));
            var entry = new OperationHistoryEntry("scan.invalid", OperationStatus.Succeeded,
                new string('x', 1001), DateTimeOffset.UtcNow, DateTimeOffset.UtcNow);

            await Assert.ThrowsAsync<ArgumentException>(() => repository.AddAsync(entry));
        }
        finally
        {
            DeleteTempDirectory(directory);
        }
    }

    private static string CreateTempDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "NexoraTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return directory;
    }

    private static void DeleteTempDirectory(string directory)
    {
        if (Directory.Exists(directory))
            Directory.Delete(directory, recursive: true);
    }
}
