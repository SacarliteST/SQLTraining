namespace SqlTraining.IntegrationsTest.infrastructure;

[CollectionDefinition(Name)]
public sealed class IntegrationTestCollection : ICollectionFixture<SqlTrainingApplication>
{
    public const string Name = "Integration tests collection";
    public const string Category = "IntegrationTests";
}
