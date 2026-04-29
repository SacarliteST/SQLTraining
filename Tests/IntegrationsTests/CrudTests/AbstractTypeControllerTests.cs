using Shouldly;
using SqlTraining.IntegrationsTest.infrastructure;
using SqlTraining.TestsCommon;

namespace SqlTraining.IntegrationsTest.CrudTests;

/// <summary>
/// Интеграционные тесты для контроллера абстрактных типов данных.
/// </summary>
public sealed class AbstractTypeControllerTests : SqlTrainingCrud
{
    public AbstractTypeControllerTests(SqlTrainingApplication sqlTrainingApplication)
        : base(sqlTrainingApplication)
    {
    }

    [Fact(DisplayName = "Получение абстрактного типа по Id")]
    public async Task GetAbstractType_ByValidId_ShouldReturnAbstractType()
    {
        // Arrange
        var request = DataGenerator.GenerateValidCreateOrUpdateAbstractTypeRequest();
        var createdResponse = await ApiClient.AbstractTypes.CreateAsync(request);

        // Act
        var actualType = await ApiClient.AbstractTypes.GetByIdAsync(createdResponse.Id.ShouldNotBeNull(), default);

        // Assert
        actualType.ShouldNotBeNull();
        actualType.Id.ShouldBe(createdResponse.Id);
    }

    [Fact(DisplayName = "Добавление абстрактного типа")]
    public async Task CreateAbstractType_ShouldReturnCreatedAbstractType()
    {
        // Arrange
        var request = DataGenerator.GenerateValidCreateOrUpdateAbstractTypeRequest();

        // Act
        var createdResponse = await ApiClient.AbstractTypes.CreateAsync(request);

        // Assert
        createdResponse.ShouldNotBeNull();
        createdResponse.Id.ShouldNotBeNullOrWhiteSpace();

        var savedType = await ApiClient.AbstractTypes.GetByIdAsync(createdResponse.Id, default);
        savedType.ShouldNotBeNull();
    }

    [Fact(DisplayName = "Изменение данных абстрактного типа")]
    public async Task UpdateAbstractType_ShouldReturnUpdatedAbstractType()
    {
        // Arrange
        var createRequest = DataGenerator.GenerateValidCreateOrUpdateAbstractTypeRequest();
        var createdResponse = await ApiClient.AbstractTypes.CreateAsync(createRequest);

        var updateRequest = DataGenerator.GenerateValidCreateOrUpdateAbstractTypeRequest();

        // Act
        var updatedResponse = await ApiClient.AbstractTypes.UpdateAsync(
            createdResponse.Id.ShouldNotBeNull(),
            updateRequest);

        // Assert
        updatedResponse.ShouldNotBeNull();

        var actualType = await ApiClient.AbstractTypes.GetByIdAsync(createdResponse.Id, default);
        actualType.ShouldNotBeNull();

        actualType.TypeName.ShouldBe(updateRequest.TypeName);
    }

    [Fact(DisplayName = "Удаление абстрактного типа")]
    public async Task DeleteAbstractType_ShouldNotThrow()
    {
        // Arrange
        var request = DataGenerator.GenerateValidCreateOrUpdateAbstractTypeRequest();
        var createdResponse = await ApiClient.AbstractTypes.CreateAsync(request);

        // Act
        var act = async () => await ApiClient.AbstractTypes.DeleteAsync(createdResponse.Id.ShouldNotBeNull());

        // Assert
        await act.ShouldNotThrowAsync();

        var deletedType = await ApiClient.AbstractTypes.GetByIdAsync(createdResponse.Id, default);
        deletedType.ShouldBeNull();
    }

    [Fact(DisplayName = "Получение списка абстрактных типов с пагинацией")]
    public async Task GetWithPaging_ShouldReturnPageResponse()
    {
        // Arrange
        var request1 = DataGenerator.GenerateValidCreateOrUpdateAbstractTypeRequest();
        var request2 = DataGenerator.GenerateValidCreateOrUpdateAbstractTypeRequest();

        await ApiClient.AbstractTypes.CreateAsync(request1);
        await ApiClient.AbstractTypes.CreateAsync(request2);

        // Act
        var pageResponse = await ApiClient.AbstractTypes.GetWithPagingAsync(limit: 10, offset: 0);

        // Assert
        pageResponse.ShouldNotBeNull();
        pageResponse.Items.ShouldNotBeNull();
        pageResponse.Items.Count.ShouldBeGreaterThanOrEqualTo(2);
        pageResponse.Count.ShouldNotBeNull();
        pageResponse.Count!.Value.ShouldBeGreaterThanOrEqualTo(2);
    }
}
