using SqlTraining.Application.Services.Ddl;
using Testcontainers.PostgreSql;

namespace SqlTraining.Application.Services;

public sealed class ContainerFactory : IContainerFactory
{
    public Task<ISandboxContainer> CreateContainerAsync(string dbmsSystemName, string dockerImage)
    {
        if (dbmsSystemName.Equals("postgresql", StringComparison.OrdinalIgnoreCase))
        {
            var container = new PostgreSqlBuilder()
                .WithImage(dockerImage)
                .WithDatabase("sandbox_db")
                .WithUsername("sandbox_user")
                .WithPassword("sandbox_password")
                // Важно: автоматическое удаление контейнера после завершения
                .WithCleanUp(true)
                .Build();

            return Task.FromResult<ISandboxContainer>(new PostgreSqlSandboxContainer(container, new PostgreSqlConnectionProvider()));
        }

        throw new NotSupportedException($"Sandbox for DBMS '{dbmsSystemName}' is not supported.");
    }
}

// Реализация контейнера для PostgreSQL
public sealed class PostgreSqlSandboxContainer : ISandboxContainer
{
    private readonly PostgreSqlContainer container;

    public PostgreSqlSandboxContainer(PostgreSqlContainer container, IDbConnectionProvider connectionProvider)
    {
        this.container = container ?? throw new ArgumentNullException(nameof(container));
        ConnectionProvider = connectionProvider ?? throw new ArgumentNullException(nameof(connectionProvider));
    }

    public string ConnectionString => container.GetConnectionString();
    public IDbConnectionProvider ConnectionProvider { get; }

    public Task StartAsync() => container.StartAsync();

    // Освобождение ресурсов (остановка контейнера)
    public async ValueTask DisposeAsync()
    {
        await container.DisposeAsync();
    }
}
