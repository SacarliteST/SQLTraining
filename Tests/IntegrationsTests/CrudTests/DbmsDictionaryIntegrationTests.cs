using Shouldly;
using SqlTraining.Contracts.DbmsDictionary;
using SqlTraining.IntegrationsTest.infrastructure;

namespace SqlTraining.IntegrationsTest.CrudTests;

[Collection(IntegrationTestCollection.Name)]
public class DbmsDictionaryIntegrationTests : SqlTrainingCrud
{
    public DbmsDictionaryIntegrationTests(SqlTrainingApplication app) : base(app) { }

    [Fact]
    public async Task Create_WithValidContainer_ShouldSaveToDb()
    {
        // Arrange
        var request = new CreateDbmsDictionaryRequest
        {
            DbmsName = "Postgres Test",
            DbmsSystemName = "postgresql",
            DockerImage = "postgres:15-alpine",
            DefaultPort = "5432",
            EnvUserKey = "POSTGRES_USER",
            EnvPasswordKey = "POSTGRES_PASSWORD",
            EnvDatabaseKey = "POSTGRES_DB",
            DefaultDatabase = "test_db",
            DefaultUsername = "admin",
            DefaultPassword = "password"
        };

        // Act
        var response = await ApiClient.DbmsDictionaries.CreateAsync(request);

        // Assert
        response.Id.ShouldNotBeNull();
        response.DbmsName.ShouldBe(request.DbmsName);

        // Проверяем, что запись реально в базе
        var getResponse = await ApiClient.DbmsDictionaries.GetByIdAsync(response.Id);
        getResponse.ShouldNotBeNull();
        getResponse.DockerImage.ShouldBe("postgres:15-alpine");
    }

    [Fact]
    public async Task Create_WithInvalidImage_ShouldReturnError()
    {
        // Arrange
        var request = new CreateDbmsDictionaryRequest
        {
            DbmsName = "Broken DB",
            DbmsSystemName = "postgres",
            DockerImage = "nonexistent-image-12345:latest",
            DefaultPort = "5432",
            EnvUserKey = "USER",
            EnvPasswordKey = "PASS",
            DefaultDatabase = "db",
            DefaultUsername = "u",
            DefaultPassword = "p"
        };

        // Act & Assert
        await Should.ThrowAsync<Exception>(async () =>
        {
            await ApiClient.DbmsDictionaries.CreateAsync(request);
        });
    }

    [Fact]
    public async Task Update_WhenConfigChanges_ShouldRevalidateContainer()
    {
        // Arrange
        var createRequest = new CreateDbmsDictionaryRequest
        {
            DbmsName = "Postgres Test",
            DbmsSystemName = "postgresql",
            DockerImage = "postgres:15-alpine",
            DefaultPort = "5432",
            EnvUserKey = "POSTGRES_USER",
            EnvPasswordKey = "POSTGRES_PASSWORD",
            EnvDatabaseKey = "POSTGRES_DB",
            DefaultDatabase = "test_db",
            DefaultUsername = "admin",
            DefaultPassword = "password"
        };

        var created = await ApiClient.DbmsDictionaries.CreateAsync(createRequest);

        // Act
        var updateRequest = new UpdateDbmsDictionaryRequest
        {
            DbmsName = "Updated",
            DbmsSystemName = "postgres",
            DockerImage = "postgres:invalid-tag-999",
            DefaultPort = "5432",
            EnvUserKey = "POSTGRES_USER",
            EnvPasswordKey = "POSTGRES_PASSWORD",
            EnvDatabaseKey = "POSTGRES_DB",
            DefaultDatabase = "test_db",
            DefaultUsername = "admin",
            DefaultPassword = "password"
        };

        // Assert
        await Should.ThrowAsync<Exception>(async () =>
        {
            await ApiClient.DbmsDictionaries.UpdateAsync(created.Id, updateRequest);
        });

        // Проверяем, что в базе остались старые данные
        var lastState = await ApiClient.DbmsDictionaries.GetByIdAsync(created.Id);
        lastState.ShouldNotBeNull();
        lastState.DbmsName.ShouldBe(createRequest.DbmsName);
        lastState.DockerImage.ShouldBe(createRequest.DockerImage);
    }
}
