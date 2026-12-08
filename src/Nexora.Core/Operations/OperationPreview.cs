namespace Nexora.Core.Operations;

/// <summary>Human-readable plan shown before an operation is executed.</summary>
public sealed record OperationPreview(
    string OperationId,
    string Title,
    string Description,
    OperationRisk Risk,
    IReadOnlyList<string> PlannedChanges,
    bool RequiresAdministrator);
