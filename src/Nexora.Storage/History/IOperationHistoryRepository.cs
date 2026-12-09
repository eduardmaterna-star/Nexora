namespace Nexora.Storage.History;

public interface IOperationHistoryRepository
{
    Task AddAsync(OperationHistoryEntry entry, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OperationHistoryEntry>> GetRecentAsync(int limit = 100, CancellationToken cancellationToken = default);
}
