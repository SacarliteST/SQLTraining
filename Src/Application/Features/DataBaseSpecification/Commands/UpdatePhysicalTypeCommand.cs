namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда для изменения параметров существующего физического типа данных.
/// </summary>
/// <param name="Id">Уникальный идентификатор типа, который подлежит обновлению.</param>
/// <param name="TypeName">Новое наименование типа, если оно было изменено в спецификации СУБД.</param>
public sealed record UpdatePhysicalTypeCommand(string Id, string TypeName);
