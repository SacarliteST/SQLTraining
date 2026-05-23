using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.MetaTable;

namespace SqlTraining.Client.MetaTable;

internal sealed class MetaTableClient : BaseCrudClient<MetaTableResponse, CreateMetaTableRequest, UpdateMetaTableRequest, string>, IMetaTableClient {
    public MetaTableClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.MetaTables.Tables);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.MetaTables.ForTable(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.MetaTables.ForPagination(offset, limit));
}
