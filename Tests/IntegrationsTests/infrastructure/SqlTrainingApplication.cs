using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http;
using SqlTraining.Client;
using SqlTraining.Host;
using Testcontainers.PostgreSql;

namespace SqlTraining.IntegrationsTest.infrastructure;

/// <summary>
/// Фабрика тестового сервера приложения.
/// </summary>
public sealed class SqlTrainingApplication :
    WebApplicationFactory<IHostMarker>,
    IAsyncLifetime
{
    private const string TestDbName = "storage_test";
    private const string TestUser = "postgresTestUser";
    private const string TestPassword = "postgresTestPassword";

    /// <summary>
    /// Готовый фасад со всеми клиентами для использования в тестах.
    /// </summary>
    public SqlTrainingApiClient ApiClient { get; private set; } = null!;

    private IServiceProvider? serviceProvider;

    private readonly PostgreSqlContainer postgreContainer
        = new PostgreSqlBuilder()
                    .WithImage(DockerImages.PostgreSql)
                    .WithDatabase(TestDbName)
                    .WithUsername(TestUser)
                    .WithPassword(TestPassword)
                    .WithName($"{TestDbName}_PostgreSql_{Guid.NewGuid()}")
                    .WithCleanUp(true)
                    .Build();

    /// <summary>
    /// Инициализация тестового контейнера и клиентов.
    /// </summary>
    public async Task InitializeAsync()
    {
        await postgreContainer.StartAsync();

        serviceProvider = ConfigureClients();

        ApiClient = serviceProvider.GetRequiredService<SqlTrainingApiClient>();
    }

    /// <summary>
    /// Конфигурация веб-хоста.
    /// </summary>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var configurationValues = new Dictionary<string, string?>
        {
            {ConfigConstants.DbConnection, postgreContainer.GetConnectionString()},
            {ConfigConstants.DbProvider, DbProvider.PostgreSql.ToString()}
        };

        builder.ConfigureAppConfiguration(config => { config.AddInMemoryCollection(configurationValues); });
        base.ConfigureWebHost(builder);
    }

    private IServiceProvider ConfigureClients()
    {
        var settings = new Dictionary<string, string?>
        {
            { ConfigConstants.ApiUrl, ClientOptions.BaseAddress.ToString() },
        };

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        var services = new ServiceCollection();
        services.TryAddSingleton(Server);

        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IHttpMessageHandlerBuilderFilter,
            TestServerMessageFilter>());

        services.AddClient();
        services.AddTransient<IConfiguration>(_ => config);

        return services.BuildServiceProvider();
    }

    /// <summary>
    /// Очистка ресурсов контейнера.
    /// </summary>
    Task IAsyncLifetime.DisposeAsync()
    {
        return postgreContainer.StopAsync();
    }
}
