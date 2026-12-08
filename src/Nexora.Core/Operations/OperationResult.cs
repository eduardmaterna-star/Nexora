namespace Nexora.Core.Operations;

public enum OperationStatus
{
    Succeeded,
    Failed,
    Cancelled,
    Rejected
}

public sealed record OperationResult(
    string OperationId,
    OperationStatus Status,
    string Message,
    DateTimeOffset StartedAt,
    DateTimeOffset FinishedAt,
    Exception? Exception = null)
{
    public TimeSpan Duration => FinishedAt - StartedAt;
}
