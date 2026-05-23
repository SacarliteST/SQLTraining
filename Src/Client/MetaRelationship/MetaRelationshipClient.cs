using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.MetaRelationship;

namespace SqlTraining.Client.MetaRelationship;

internal sealed class MetaRelationshipClient : BaseCrudClient<MetaRelationshipResponse, CreateMetaRelationshipRequest, UpdateMetaRelationshipRequest, string>, IMetaRelationshipClient {
    public MetaRelationshipClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.MetaRelationships.Relationships);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.MetaRelationships.ForRelationship(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.MetaRelationships.ForPagination(offset, limit));
}
