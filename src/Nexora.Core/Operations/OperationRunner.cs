namespace Nexora.Core.Operations;

/// <summary>Central execution policy; higher-risk operations require user approval.</summary>
public sealed class OperationRunner
{
    private readonly Func<OperationPreview, CancellationToken, Task<bool>> _approval;

    public OperationRunner(Func<OperationPreview, CancellationToken, Task<bool>> approval)
    {
        _approval = approval ?? throw new ArgumentNullException(nameof(approval));
    }

    public async Task<OperationResult> RunAsync(
        IOperation operation,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);
        var startedAt = DateTimeOffset.UtcNow;

        try
        {
            var preview = await operation.CreatePreviewAsync(cancellationToken).ConfigureAwait(false);
            if (!string.Equals(preview.OperationId, operation.Id, StringComparison.Ordinal))
            {
                return new OperationResult(operation.Id, OperationStatus.Failed,
                    "Preview operation ID does not match the operation.", startedAt, DateTimeOffset.UtcNow);
            }

            if (preview.Risk >= OperationRisk.Caution)
            {
                var approved = await _approval(preview, cancellationToken).ConfigureAwait(false);
                if (!approved)
                {
                    return new OperationResult(operation.Id, OperationStatus.Rejected,
                        "User declined the operation.", startedAt, DateTimeOffset.UtcNow);
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
            await operation.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            return new OperationResult(operation.Id, OperationStatus.Succeeded,
                "Operation completed.", startedAt, DateTimeOffset.UtcNow);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return new OperationResult(operation.Id, OperationStatus.Cancelled,
                "Operation was cancelled.", startedAt, DateTimeOffset.UtcNow);
        }
        catch (Exception ex)
        {
            return new OperationResult(operation.Id, OperationStatus.Failed,
                "Operation failed. See local diagnostic details.", startedAt, DateTimeOffset.UtcNow, ex);
        }
    }
}
