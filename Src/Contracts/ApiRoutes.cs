namespace SqlTraining.Contracts;

/// <summary>
/// Пути к API
/// </summary>
public static class ApiRoutes
{
    /// <summary>
    /// Общий префикс Api
    /// </summary>
    public const string PrefixV1 = "api/v1";

    /// <summary>
    /// Маршруты для управления абстрактными типами данных.
    /// </summary>
    public static class AbstractTypes
    {
        /// <summary>
        /// Все абстрактные типы.
        /// </summary>
        public const string AbstractTypeObjects = PrefixV1 + "/abstract-types";

        /// <summary>
        /// Абстрактный тип по Id.
        /// </summary>
        public const string AbstractTypeObject = AbstractTypeObjects + "/{id}";

        /// <summary>
        /// Возвращает url для страницы с абстрактными типами.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                AbstractTypeObjects + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретный абстрактный тип.
        /// </summary>
        public static string ForAbstractType(string id) => ReplaceUrlSegment(AbstractTypeObject, "id", id);
    }

    /// <summary>
    /// Маршруты для управления попытками выполнения заданий.
    /// </summary>
    public static class Attempts
    {
        /// <summary>
        /// Все попытки.
        /// </summary>
        public const string AttemptObjects = PrefixV1 + "/attempts";

        /// <summary>
        /// Попытка по Id.
        /// </summary>
        public const string AttemptObject = AttemptObjects + "/{id}";

        /// <summary>
        /// Возвращает url для страницы с попытками.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                AttemptObjects + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретную попытку.
        /// </summary>
        public static string ForAttempt(string id) => ReplaceUrlSegment(AttemptObject, "id", id);
    }

    /// <summary>
    /// Маршруты для управления значениями параметров атрибутов.
    /// </summary>
    public static class AttributeParameterValues
    {
        /// <summary>
        /// Все значения параметров атрибутов.
        /// </summary>
        public const string Values = PrefixV1 + "/attribute-parameter-values";

        /// <summary>
        /// Значение параметра атрибута по Id.
        /// </summary>
        public const string Value = Values + "/{id}";

        /// <summary>
        /// Возвращает url для страницы со значениями параметров.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                Values + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретное значение параметра.
        /// </summary>
        public static string ForValue(string id) => ReplaceUrlSegment(Value, "id", id);
    }

    /// <summary>
    /// Маршруты для управления атомарными значениями ячеек данных (EAV).
    /// </summary>
    public static class CellValues
    {
        /// <summary>
        /// Все значения ячеек.
        /// </summary>
        public const string Values = PrefixV1 + "/cell-values";

        /// <summary>
        /// Значение ячейки по Id.
        /// </summary>
        public const string Value = Values + "/{id}";

        /// <summary>
        /// Возвращает url для страницы со значениями ячеек.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                Values + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретное значение ячейки.
        /// </summary>
        public static string ForValue(string id) => ReplaceUrlSegment(Value, "id", id);
    }

    /// <summary>
    /// Маршруты для управления строками данных (якорями EAV).
    /// </summary>
    public static class DataRecords
    {
        /// <summary>
        /// Все строки данных.
        /// </summary>
        public const string Records = PrefixV1 + "/data-records";

        /// <summary>
        /// Строка данных по Id.
        /// </summary>
        public const string Record = Records + "/{id}";

        /// <summary>
        /// Возвращает url для страницы со строками данных.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                Records + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретную строку данных.
        /// </summary>
        public static string ForRecord(string id) => ReplaceUrlSegment(Record, "id", id);
    }

    /// <summary>
    /// Маршруты для управления справочником СУБД.
    /// </summary>
    public static class DbmsDictionaries
    {
        /// <summary>
        /// Все записи справочника СУБД.
        /// </summary>
        public const string Dictionaries = PrefixV1 + "/dbms-dictionaries";

        /// <summary>
        /// Запись СУБД по Id.
        /// </summary>
        public const string Dictionary = Dictionaries + "/{id}";

        /// <summary>
        /// Возвращает url для страницы со справочником СУБД.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                Dictionaries + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретную запись СУБД.
        /// </summary>
        public static string ForDictionary(string id) => ReplaceUrlSegment(Dictionary, "id", id);
    }

    /// <summary>
    /// Маршруты для управления мета-атрибутами (колонками).
    /// </summary>
    public static class MetaAttributes
    {
        /// <summary>
        /// Все мета-атрибуты.
        /// </summary>
        public const string Attributes = PrefixV1 + "/meta-attributes";

        /// <summary>
        /// Мета-атрибут по Id.
        /// </summary>
        public const string Attribute = Attributes + "/{id}";

        /// <summary>
        /// Возвращает url для страницы с мета-атрибутами.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                Attributes + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретный мета-атрибут.
        /// </summary>
        public static string ForAttribute(string id) => ReplaceUrlSegment(Attribute, "id", id);
    }

    /// <summary>
    /// Маршруты для управления связями мета-таблиц (Foreign Keys).
    /// </summary>
    public static class MetaRelationships
    {
        /// <summary>
        /// Все связи.
        /// </summary>
        public const string Relationships = PrefixV1 + "/meta-relationships";

        /// <summary>
        /// Связь по Id.
        /// </summary>
        public const string Relationship = Relationships + "/{id}";

        /// <summary>
        /// Возвращает url для страницы со связями.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                Relationships + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретную связь.
        /// </summary>
        public static string ForRelationship(string id) => ReplaceUrlSegment(Relationship, "id", id);
    }

    /// <summary>
    /// Маршруты для управления мета-таблицами.
    /// </summary>
    public static class MetaTables
    {
        /// <summary>
        /// Все мета-таблицы.
        /// </summary>
        public const string Tables = PrefixV1 + "/meta-tables";

        /// <summary>
        /// Мета-таблица по Id.
        /// </summary>
        public const string Table = Tables + "/{id}";

        /// <summary>
        /// Возвращает url для страницы с мета-таблицами.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                Tables + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретную мета-таблицу.
        /// </summary>
        public static string ForTable(string id) => ReplaceUrlSegment(Table, "id", id);
    }

    /// <summary>
    /// Маршруты для управления определениями параметров конфигурации.
    /// </summary>
    public static class ParameterDefinitions
    {
        /// <summary>
        /// Все определения параметров.
        /// </summary>
        public const string Definitions = PrefixV1 + "/parameter-definitions";

        /// <summary>
        /// Определение параметра по Id.
        /// </summary>
        public const string Definition = Definitions + "/{id}";

        /// <summary>
        /// Возвращает url для страницы с параметрами.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                Definitions + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретное определение параметра.
        /// </summary>
        public static string ForDefinition(string id) => ReplaceUrlSegment(Definition, "id", id);
    }

    /// <summary>
    /// Маршруты для управления физическими типами данных СУБД.
    /// </summary>
    public static class PhysicalTypes
    {
        /// <summary>
        /// Все физические типы.
        /// </summary>
        public const string Types = PrefixV1 + "/physical-types";

        /// <summary>
        /// Физический тип по Id.
        /// </summary>
        public const string Type = Types + "/{id}";

        /// <summary>
        /// Возвращает url для страницы с физическими типами.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                Types + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретный физический тип.
        /// </summary>
        public static string ForType(string id) => ReplaceUrlSegment(Type, "id", id);
    }

    /// <summary>
    /// Маршруты для управления эталонными SQL-запросами.
    /// </summary>
    public static class SqlQueries
    {
        /// <summary>
        /// Все эталонные запросы.
        /// </summary>
        public const string Queries = PrefixV1 + "/sql-queries";

        /// <summary>
        /// Эталонный запрос по Id.
        /// </summary>
        public const string Query = Queries + "/{id}";

        /// <summary>
        /// Возвращает url для страницы с запросами.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                Queries + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретный запрос.
        /// </summary>
        public static string ForQuery(string id) => ReplaceUrlSegment(Query, "id", id);
    }

    /// <summary>
    /// Маршруты для управления заданиями SQL-тренажера.
    /// </summary>
    public static class SqlTasks
    {
        /// <summary>
        /// Все задания.
        /// </summary>
        public const string Tasks = PrefixV1 + "/sql-tasks";

        /// <summary>
        /// Задание по Id.
        /// </summary>
        public const string Task = Tasks + "/{id}";

        /// <summary>
        /// Возвращает url для страницы с заданиями.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                Tasks + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретное задание.
        /// </summary>
        public static string ForTask(string id) => ReplaceUrlSegment(Task, "id", id);
    }

    /// <summary>
    /// Маршруты для управления целевыми базами данных (песочницами).
    /// </summary>
    public static class TargetDbs
    {
        /// <summary>
        /// Все целевые БД.
        /// </summary>
        public const string TargetDbObjects = PrefixV1 + "/target-dbs";

        /// <summary>
        /// Целевая БД по Id.
        /// </summary>
        public const string TargetDbObject = TargetDbObjects + "/{id}";

        /// <summary>
        /// Возвращает url для страницы с целевыми БД.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                TargetDbObjects + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретную целевую БД.
        /// </summary>
        public static string ForTargetDb(string id) => ReplaceUrlSegment(TargetDbObject, "id", id);
    }

    /// <summary>
    /// Маршруты для управления тематическими разделами.
    /// </summary>
    public static class Topics
    {
        /// <summary>
        /// Все темы.
        /// </summary>
        public const string TopicObjects = PrefixV1 + "/topics";

        /// <summary>
        /// Тема по Id.
        /// </summary>
        public const string TopicObject = TopicObjects + "/{id}";

        /// <summary>
        /// Возвращает url для страницы с темами.
        /// </summary>
        public static string ForPagination(int offset, int limit)
            => ReplaceUrlSegments(
                TopicObjects + "?offset={offset}&limit={limit}",
                ("offset", offset.ToString()),
                ("limit", limit.ToString()));

        /// <summary>
        /// Создаёт ссылку на конкретную тему.
        /// </summary>
        public static string ForTopic(string id) => ReplaceUrlSegment(TopicObject, "id", id);
    }

    private static string ReplaceUrlSegment(string template, string name, string value)
    {
        var escapedUri = Uri.EscapeDataString(value);
        return template.Replace('{' + name + '}', escapedUri);
    }

    private static string ReplaceUrlSegments(string template, params (string Name, string Value)[] segments)
        => segments.Aggregate(template, (current, segment) => ReplaceUrlSegment(current, segment.Name, segment.Value));
}
