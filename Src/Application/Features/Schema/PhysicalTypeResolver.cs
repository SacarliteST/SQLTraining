using System.Text;
using SqlTraining.Application.Features.Schema.Commands;
using SqlTraining.Domain;

namespace SqlTraining.Application.Services;

public sealed class PhysicalTypeResolver
{
    public string Resolve(
        PhysicalType physicalType,
        IReadOnlyList<ParameterDefinition> parameterDefinitions,
        IReadOnlyList<CreateAttributeParameterValueCommand> userValues)
    {
        ArgumentNullException.ThrowIfNull(physicalType);
        ArgumentNullException.ThrowIfNull(parameterDefinitions);
        ArgumentNullException.ThrowIfNull(userValues);

        var sb = new StringBuilder(physicalType.TypeName);

        // Преобразуем пользовательские значения в словарь для поиска O(1).
        // First() защищает от глюка, если фронт случайно пришлет дублирующиеся ключи.
        var userValuesDict = userValues
            .GroupBy(v => v.ParameterDefinitionId)
            .ToDictionary(g => g.Key, g => g.First().ParameterValue);

        // Гарантируем правильный порядок применения параметров (например, сначала длина, потом точность)
        var sortedParams = parameterDefinitions.OrderBy(p => p.SortOrder).ToList();

        foreach (var paramDef in sortedParams)
        {
            userValuesDict.TryGetValue(paramDef.Id.ToString(), out var userValue);
            var finalValue = userValue ?? paramDef.DefaultValue;

            // Fail-Fast проверка обязательных параметров
            if (paramDef.IsRequired && string.IsNullOrWhiteSpace(finalValue))
            {
                throw new InvalidOperationException(
                    $"Parameter '{paramDef.DisplayName}' is required for type '{physicalType.TypeName}'.");
            }

            if (!string.IsNullOrWhiteSpace(finalValue))
            {
                // Защита от внедрения спецсимволов в параметры (базовый SQL Injection)
                var sanitizedValue = finalValue.Replace("'", "").Replace(";", "");

                var valueWithAffixes = $"{paramDef.ValuePrefix}{sanitizedValue}{paramDef.ValueSuffix}";

                // Подставляем значение в шаблон (например: "({value})")
                var sqlFragment = paramDef.SqlFragment.Replace("{value}", valueWithAffixes);

                sb.Append(sqlFragment);
            }
        }

        return sb.ToString();
    }
}
