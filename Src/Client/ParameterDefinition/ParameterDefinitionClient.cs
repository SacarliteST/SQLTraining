using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.ParameterDefinition;

namespace SqlTraining.Client.ParameterDefinition;

internal sealed class ParameterDefinitionClient : BaseCrudClient<ParameterDefinitionResponse, CreateParameterDefinitionRequest, UpdateParameterDefinitionRequest, string>, IParameterDefinitionClient {
    public ParameterDefinitionClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.ParameterDefinitions.Definitions);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.ParameterDefinitions.ForDefinition(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.ParameterDefinitions.ForPagination(offset, limit));
}
