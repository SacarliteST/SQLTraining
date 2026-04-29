using Shouldly;
using SqlTraining.IntegrationsTest.infrastructure;
using SqlTraining.TestsCommon;
using Xunit;

namespace SqlTraining.IntegrationsTest.CrudTests;

/// <summary>
/// Интеграционные тесты для контроллера попыток выполнения SQL-заданий.
/// </summary>
public sealed class AttemptControllerTests : SqlTrainingCrud
{
    public AttemptControllerTests(SqlTrainingApplication sqlTrainingApplication)
        : base(sqlTrainingApplication)
    {
    }

    /// <summary>
    /// Вспомогательный метод для создания всей цепочки FK зависимостей перед созданием Attempt
    /// </summary>
    private async Task<(string TaskId, string QueryId)> CreateAttemptDependenciesAsync()
    {
        var dbms = await ApiClient.DbmsDictionaries.CreateAsync(DataGenerator.GenerateValidCreateDbmsDictionaryRequest());

        var targetDb = await ApiClient.TargetDbs.CreateAsync(DataGenerator.GenerateValidCreateTargetDbRequest(dbms.Id));

        var topic = await ApiClient.Topics.CreateAsync(DataGenerator.GenerateValidCreateTopicRequest());

        var sqlQuery = await ApiClient.SqlQueries.CreateAsync(DataGenerator.GenerateValidCreateSqlQueryRequest());

        var task = await ApiClient.SqlTasks.CreateAsync(DataGenerator.GenerateValidCreateSqlTaskRequest(targetDb.Id, topic.Id, sqlQuery.Id));

        return (task.Id, sqlQuery.Id);
    }

    [Fact(DisplayName = "Добавление попытки")]
    public async Task CreateAttempt_ShouldReturnCreatedAttempt()
    {
        // Arrange
        var (taskId, queryId) = await CreateAttemptDependenciesAsync();
        var request = DataGenerator.GenerateValidCreateAttemptRequest(taskId, queryId);

        // Act
        var createdResponse = await ApiClient.Attempts.CreateAsync(request);

        // Assert
        createdResponse.ShouldNotBeNull();
        createdResponse.Id.ShouldNotBeNullOrWhiteSpace();

        var savedAttempt = await ApiClient.Attempts.GetByIdAsync(createdResponse.Id, default);
        savedAttempt.ShouldNotBeNull();
        savedAttempt.TaskId.ShouldBe(taskId);
    }

    [Fact(DisplayName = "Получение попытки по Id")]
    public async Task GetAttempt_ByValidId_ShouldReturnAttempt()
    {
        // Arrange
        var (taskId, queryId) = await CreateAttemptDependenciesAsync();
        var request = DataGenerator.GenerateValidCreateAttemptRequest(taskId, queryId);
        var createdResponse = await ApiClient.Attempts.CreateAsync(request);

        // Act
        var actualAttempt = await ApiClient.Attempts.GetByIdAsync(createdResponse.Id.ShouldNotBeNull(), default);

        // Assert
        actualAttempt.ShouldNotBeNull();
        actualAttempt.Id.ShouldBe(createdResponse.Id);
    }

    [Fact(DisplayName = "Изменение данных попытки")]
    public async Task UpdateAttempt_ShouldReturnUpdatedAttempt()
    {
        // Arrange
        var (taskId, queryId) = await CreateAttemptDependenciesAsync();
        var createRequest = DataGenerator.GenerateValidCreateAttemptRequest(taskId, queryId);
        var createdResponse = await ApiClient.Attempts.CreateAsync(createRequest);

        var updateRequest = DataGenerator.GenerateValidUpdateAttemptRequest();

        // Act
        var updatedResponse = await ApiClient.Attempts.UpdateAsync(
            createdResponse.Id.ShouldNotBeNull(),
            updateRequest);

        // Assert
        updatedResponse.ShouldNotBeNull();

        var actualAttempt = await ApiClient.Attempts.GetByIdAsync(createdResponse.Id, default);
        actualAttempt.ShouldNotBeNull();
        actualAttempt.IsSuccess.ShouldBe(updateRequest.IsSuccess);
    }

    [Fact(DisplayName = "Удаление попытки")]
    public async Task DeleteAttempt_ShouldNotThrow()
    {
        // Arrange
        var (taskId, queryId) = await CreateAttemptDependenciesAsync();
        var request = DataGenerator.GenerateValidCreateAttemptRequest(taskId, queryId);
        var createdResponse = await ApiClient.Attempts.CreateAsync(request);

        // Act
        var act = async () => await ApiClient.Attempts.DeleteAsync(createdResponse.Id.ShouldNotBeNull());

        // Assert
        await act.ShouldNotThrowAsync();

        var deletedAttempt = await ApiClient.Attempts.GetByIdAsync(createdResponse.Id, default);
        deletedAttempt.ShouldBeNull();
    }

    [Fact(DisplayName = "Получение списка попыток с пагинацией")]
    public async Task GetWithPaging_ShouldReturnPageResponse()
    {
        // Arrange
        var (taskId, queryId) = await CreateAttemptDependenciesAsync();

        var request1 = DataGenerator.GenerateValidCreateAttemptRequest(taskId, queryId);
        var request2 = DataGenerator.GenerateValidCreateAttemptRequest(taskId, queryId);

        await ApiClient.Attempts.CreateAsync(request1);
        await ApiClient.Attempts.CreateAsync(request2);

        // Act
        var pageResponse = await ApiClient.Attempts.GetWithPagingAsync(limit: 10, offset: 0);

        // Assert
        pageResponse.ShouldNotBeNull();
        pageResponse.Items.ShouldNotBeNull();
        pageResponse.Items.Count.ShouldBeGreaterThanOrEqualTo(2);
        pageResponse.Count.ShouldNotBeNull();
        pageResponse.Count!.Value.ShouldBeGreaterThanOrEqualTo(2);
    }
}
