using SqlPenitrator.Client.Template;

namespace SqlPenitrator.IntegrationsTest.infrastructure;

/// <summary>
/// Базовый класс тестирования контроллеров
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public abstract class ApiTestBase
{
    protected readonly ITemplateClient TemplateClient;

    public ApiTestBase(TestApplication testApplication)
    {
        TemplateClient = testApplication.TemplateClient;
    }
}
