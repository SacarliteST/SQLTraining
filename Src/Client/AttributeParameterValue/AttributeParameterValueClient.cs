using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.AttributeParameterValue;

namespace SqlTraining.Client.AttributeParameterValue;

internal sealed class AttributeParameterValueClient : BaseCrudClient<AttributeParameterValueResponse, CreateAttributeParameterValueRequest, UpdateAttributeParameterValueRequest, string>, IAttributeParameterValueClient {
    public AttributeParameterValueClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.AttributeParameterValues.Values);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.AttributeParameterValues.ForValue(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.AttributeParameterValues.ForPagination(offset, limit));
}
