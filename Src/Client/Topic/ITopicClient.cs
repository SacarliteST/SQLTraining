using SqlTraining.Contracts.Topic;

namespace SqlTraining.Client.Topic;

/// <summary> Клиент для взаимодействия с API тематических разделов (дерево тем). </summary>
public interface ITopicClient : IBaseCrudClient<TopicResponse, CreateTopicRequest, UpdateTopicRequest, string> { }
