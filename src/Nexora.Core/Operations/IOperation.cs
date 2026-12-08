namespace Nexora.Core.Operations;

/// <summary>A single allow-listed operation with a preview and explicit execution.</summary>
public interface IOperation
{
    string Id { get; }
    Task<OperationPreview> CreatePreviewAsync(CancellationToken cancellationToken);
    Task ExecuteAsync(CancellationToken cancellationToken);
}
