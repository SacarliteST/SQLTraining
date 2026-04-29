using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.DbmsDictionary;

namespace SqlTraining.Client.DbmsDictionary;

internal sealed class DbmsDictionaryClient : BaseCrudClient<DbmsDictionaryResponse, CreateDbmsDictionaryRequest, UpdateDbmsDictionaryRequest, string>, IDbmsDictionaryClient {
    public DbmsDictionaryClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.DbmsDictionaries.Dictionaries);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.DbmsDictionaries.ForDictionary(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.DbmsDictionaries.ForPagination(offset, limit));
}
