using Nexora.Core.Operations;

namespace Nexora.Storage.History;

/// <summary>Privacy-conscious persisted summary of a completed or rejected operation.</summary>
public sealed record OperationHistoryEntry(
    string OperationId,
    OperationStatus Status,
    string Message,
    DateTimeOffset StartedAt,
    DateTimeOffset FinishedAt)
{
    public TimeSpan Duration => FinishedAt - StartedAt;

    public static OperationHistoryEntry FromResult(OperationResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return new OperationHistoryEntry(
            result.OperationId,
            result.Status,
            result.Message,
            result.StartedAt,
            result.FinishedAt);
    }
}
