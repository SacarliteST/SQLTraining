using SqlTraining.Client;

namespace SqlTraining.IntegrationsTest.infrastructure;

/// <summary>
/// Базовый класс тестирования контроллеров
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public abstract class SqlTrainingCrud
{
    protected readonly  SqlTrainingApiClient ApiClient;

    public SqlTrainingCrud(SqlTrainingApplication sqlTrainingApplication)
    {
        ApiClient = sqlTrainingApplication.ApiClient;
    }
}
