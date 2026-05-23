namespace SqlTraining.Application.Features.Schema.interfaces;

public interface ISandboxExecutor
{
    Task ExecuteScriptAsync(string targetDbId, string sqlScript, CancellationToken ct);
}
