using Nexora.Core.Operations;

namespace Nexora.Core.Tests;

public sealed class OperationRunnerTests
{
    [Fact]
    public async Task SafeOperationRunsWithoutApproval()
    {
        var approvalCalls = 0;
        var operation = new FakeOperation(OperationRisk.Safe);
        var runner = new OperationRunner((_, _) => { approvalCalls++; return Task.FromResult(true); });
        var result = await runner.RunAsync(operation);
        Assert.Equal(OperationStatus.Succeeded, result.Status);
        Assert.True(operation.Executed);
        Assert.Equal(0, approvalCalls);
    }

    [Fact]
    public async Task CautionOperationRequiresApproval()
    {
        var operation = new FakeOperation(OperationRisk.Caution);
        var runner = new OperationRunner((_, _) => Task.FromResult(false));
        var result = await runner.RunAsync(operation);
        Assert.Equal(OperationStatus.Rejected, result.Status);
        Assert.False(operation.Executed);
    }

    [Fact]
    public async Task DangerousOperationRunsOnlyAfterApproval()
    {
        var operation = new FakeOperation(OperationRisk.Dangerous);
        var runner = new OperationRunner((_, _) => Task.FromResult(true));
        var result = await runner.RunAsync(operation);
        Assert.Equal(OperationStatus.Succeeded, result.Status);
        Assert.True(operation.Executed);
    }

    private sealed class FakeOperation(OperationRisk risk) : IOperation
    {
        public string Id => "test.fake";
        public bool Executed { get; private set; }
        public Task<OperationPreview> CreatePreviewAsync(CancellationToken cancellationToken) =>
            Task.FromResult(new OperationPreview(Id, "Fake operation", "Test only", risk, ["Test action"], false));
        public Task ExecuteAsync(CancellationToken cancellationToken)
        {
            Executed = true;
            return Task.CompletedTask;
        }
    }
}
