using Shouldly;
using SqlTraining.IntegrationsTest.infrastructure;
using SqlTraining.TestsCommon;
using Xunit;

namespace SqlTraining.IntegrationsTest.CrudTests;

public sealed class AttributeParameterValueControllerTests : SqlTrainingCrud
{
    public AttributeParameterValueControllerTests(SqlTrainingApplication sqlTrainingApplication)
        : base(sqlTrainingApplication) { }

    private async Task<(string AttributeId, string ParameterId)> CreateDependenciesAsync()
    {
        var dbms = await ApiClient.DbmsDictionaries.CreateAsync(DataGenerator.GenerateValidCreateDbmsDictionaryRequest());
        var db = await ApiClient.TargetDbs.CreateAsync(DataGenerator.GenerateValidCreateTargetDbRequest(dbms.Id));
        var absType = await ApiClient.AbstractTypes.CreateAsync(DataGenerator.GenerateValidCreateOrUpdateAbstractTypeRequest());

        var physType = await ApiClient.PhysicalTypes.CreateAsync(DataGenerator.GenerateValidCreatePhysicalTypeRequest(dbms.Id));
        var paramDef = await ApiClient.ParameterDefinitions.CreateAsync(DataGenerator.GenerateValidCreateParameterDefinitionRequest(physType.Id));

        var table = await ApiClient.MetaTables.CreateAsync(DataGenerator.GenerateValidCreateMetaTableRequest(db.Id));
        var attribute = await ApiClient.MetaAttributes.CreateAsync(DataGenerator.GenerateValidCreateMetaAttributeRequest(table.Id, absType.Id));

        return (attribute.Id, paramDef.Id);
    }

    [Fact]
    public async Task Create_ShouldReturnResponse()
    {
        var (attrId, paramId) = await CreateDependenciesAsync();
        var request = DataGenerator.GenerateValidCreateAttributeParameterValueRequest(attrId, paramId);

        var response = await ApiClient.AttributeParameterValues.CreateAsync(request);

        response.ShouldNotBeNull();
        response.ParameterValue.ShouldBe(request.ParameterValue);
    }

    [Fact]
    public async Task GetById_ShouldReturnData()
    {
        var (attrId, paramId) = await CreateDependenciesAsync();
        var created = await ApiClient.AttributeParameterValues.CreateAsync(DataGenerator.GenerateValidCreateAttributeParameterValueRequest(attrId, paramId));

        var result = await ApiClient.AttributeParameterValues.GetByIdAsync(created.Id, default);

        result.ShouldNotBeNull();
        result.Id.ShouldBe(created.Id);
    }

    [Fact]
    public async Task Update_ShouldChangeValue()
    {
        var (attrId, paramId) = await CreateDependenciesAsync();
        var created = await ApiClient.AttributeParameterValues.CreateAsync(DataGenerator.GenerateValidCreateAttributeParameterValueRequest(attrId, paramId));
        var updateRequest = DataGenerator.GenerateValidUpdateAttributeParameterValueRequest();

        var updated = await ApiClient.AttributeParameterValues.UpdateAsync(created.Id, updateRequest);

        updated.ShouldNotBeNull();
        updated.ParameterValue.ShouldBe(updateRequest.ParameterValue);
    }

    [Fact]
    public async Task Delete_ShouldRemoveRecord()
    {
        var (attrId, paramId) = await CreateDependenciesAsync();
        var created = await ApiClient.AttributeParameterValues.CreateAsync(DataGenerator.GenerateValidCreateAttributeParameterValueRequest(attrId, paramId));

        await ApiClient.AttributeParameterValues.DeleteAsync(created.Id);

        var result = await ApiClient.AttributeParameterValues.GetByIdAsync(created.Id, default);
        result.ShouldBeNull();
    }
}
