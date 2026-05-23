using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification.Interfaces;

/// <summary>Интерфейс сервиса управления определениями параметров.</summary>
public interface IParameterDefinitionService : IBaseCrudService<ParameterDefinition, ParameterDefinitionDto, ParameterDefinitionId>
{
    /// <summary>
    /// Создает новое определение параметра.
    /// </summary>
    /// <param name="command">Данные для создания нового определения параметра.</param>
    /// <param name="ct">Токен отмены асинхронной операции.</param>
    /// <returns>DTO созданного определения параметра.</returns>
    Task<ParameterDefinitionDto> CreateAsync(CreateParameterDefinitionCommand command, CancellationToken ct = default);

    /// <summary>
    /// Обновляет существующее определение параметра.
    /// </summary>
    /// <param name="command">Данные для обновления определения параметра.</param>
    /// <param name="ct">Токен отмены асинхронной операции.</param>
    Task UpdateAsync(UpdateParameterDefinitionCommand command, CancellationToken ct = default);
}
