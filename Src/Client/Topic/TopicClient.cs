using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.Topic;

namespace SqlTraining.Client.Topic;

internal sealed class TopicClient : BaseCrudClient<TopicResponse, CreateTopicRequest, UpdateTopicRequest, string>, ITopicClient {
    public TopicClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.Topics.TopicObjects);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.Topics.ForTopic(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.Topics.ForPagination(offset, limit));
}
