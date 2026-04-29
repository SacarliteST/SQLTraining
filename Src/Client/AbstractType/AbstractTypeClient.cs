using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.AbstractType;

namespace SqlTraining.Client.AbstractType;

internal sealed class AbstractTypeClient : BaseCrudClient<AbstractTypeResponse, CreateOrUpdateAbstractTypeRequest, CreateOrUpdateAbstractTypeRequest, string>, IAbstractTypeClient {
    public AbstractTypeClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.AbstractTypes.AbstractTypeObjects);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.AbstractTypes.ForAbstractType(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.AbstractTypes.ForPagination(offset, limit));
}
