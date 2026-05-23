using SqlTraining.Contracts.ParameterDefinition;

namespace SqlTraining.Client.ParameterDefinition;

/// <summary> Клиент для управления определениями параметров конфигурации физических типов. </summary>
public interface IParameterDefinitionClient : IBaseCrudClient<ParameterDefinitionResponse, CreateParameterDefinitionRequest, UpdateParameterDefinitionRequest, string> { }
