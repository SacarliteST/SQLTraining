using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.MetaAttribute;

namespace SqlTraining.Client.MetaAttribute;

internal sealed class MetaAttributeClient : BaseCrudClient<MetaAttributeResponse, CreateMetaAttributeRequest, UpdateMetaAttributeRequest, string>, IMetaAttributeClient {
    public MetaAttributeClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.MetaAttributes.Attributes);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.MetaAttributes.ForAttribute(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.MetaAttributes.ForPagination(offset, limit));
}
