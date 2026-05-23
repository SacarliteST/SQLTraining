
using Microsoft.Extensions.Logging;

namespace SqlTraining.Application.Services;

public sealed class SqlSandboxService : ISqlSandboxService
{
    private readonly IContainerFactory containerFactory;
    private readonly ILogger<SqlSandboxService> logger;

    public SqlSandboxService(
        IContainerFactory containerFactory,
        ILogger<SqlSandboxService> logger)
    {
        this.containerFactory = containerFactory ?? throw new ArgumentNullException(nameof(containerFactory));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<SandboxExecutionResult> ValidateDdlScriptAsync(
        string dbmsSystemName,
        string dockerImage,
        string ddlScript,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dbmsSystemName);
        ArgumentException.ThrowIfNullOrWhiteSpace(dockerImage);
        ArgumentException.ThrowIfNullOrWhiteSpace(ddlScript);

        ISandboxContainer? sandboxContainer = null;

        try
        {
            // Обращение к полям без this.
            logger.LogInformation("Starting sandbox container for {Dbms} using image {Image}", dbmsSystemName, dockerImage);

            sandboxContainer = await containerFactory.CreateContainerAsync(dbmsSystemName, dockerImage);
            await sandboxContainer.StartAsync();

            logger.LogInformation("Sandbox container started successfully. Executing DDL script...");

            using var connection = sandboxContainer.ConnectionProvider.CreateConnection(sandboxContainer.ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = ddlScript;

            command.ExecuteNonQuery();

            logger.LogInformation("DDL script executed successfully in sandbox.");
            return SandboxExecutionResult.Success();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "DDL script validation failed in sandbox.");
            return SandboxExecutionResult.Failure(ex.Message);
        }
        finally
        {
            if (sandboxContainer != null)
            {
                try
                {
                    await sandboxContainer.DisposeAsync();
                    logger.LogInformation("Sandbox container disposed.");
                }
                catch (Exception disposeEx)
                {
                    logger.LogError(disposeEx, "Error disposing sandbox container.");
                }
            }
        }
    }
}
