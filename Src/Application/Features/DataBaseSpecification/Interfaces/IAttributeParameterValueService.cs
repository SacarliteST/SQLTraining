using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification.Interfaces;

/// <summary>
/// Сервис для управления значениями параметров, примененными к конкретным мета-атрибутам (колонкам).
/// </summary>
public interface IAttributeParameterValueService : IBaseCrudService<AttributeParameterValue, AttributeParameterValueDto, AttributeParameterValueId>
{
    /// <summary>
    /// Устанавливает новое значение параметра для указанного мета-атрибута.
    /// </summary>
    /// <param name="command">Команда с идентификаторами атрибута, определения параметра и устанавливаемым значением.</param>
    /// <param name="cancellationToken">Токен отмены асинхронной операции.</param>
    /// <returns>Объект передачи данных (DTO) созданного значения параметра.</returns>
    Task<AttributeParameterValueDto> CreateAsync(CreateAttributeParameterValueCommand command, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет существующее значение параметра у мета-атрибута.
    /// </summary>
    /// <param name="command">Команда с идентификатором записи и новым строковым значением параметра.</param>
    /// <param name="cancellationToken">Токен отмены асинхронной операции.</param>
    /// <returns>Объект передачи данных (DTO) обновленного значения параметра.</returns>
    Task<AttributeParameterValueDto> UpdateAsync(UpdateAttributeParameterValueCommand command, CancellationToken cancellationToken = default);
}
