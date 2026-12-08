namespace Nexora.Core.Operations;

/// <summary>Risk level used to decide whether an operation needs user approval.</summary>
public enum OperationRisk
{
    ReadOnly = 0,
    Safe = 1,
    Caution = 2,
    Dangerous = 3
}
