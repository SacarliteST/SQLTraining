using SqlTraining.Contracts.AttributeParameterValue;

namespace SqlTraining.Client.AttributeParameterValue;

/// <summary> Клиент для управления значениями параметров, привязанных к мета-атрибутам. </summary>
public interface IAttributeParameterValueClient : IBaseCrudClient<AttributeParameterValueResponse, CreateAttributeParameterValueRequest, UpdateAttributeParameterValueRequest, string> { }
