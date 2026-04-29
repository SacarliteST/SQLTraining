using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Эталонный SQL-запрос, используемый для проверки решения пользователя.
/// </summary>
public sealed class SqlQuery : AuditableEntity<SqlQueryId, IdentityUserId>
{
    /// <summary>
    /// Текст эталонного запроса.
    /// </summary>
    public string QueryText { get; private set; }

    /// <summary>
    /// Флаг, указывающий на необходимость строгого совпадения порядка колонок.
    /// </summary>
    public bool StrictColumnOrder { get; private set; }

    /// <summary>
    /// Флаг, указывающий на необходимость строгого совпадения порядка строк.
    /// </summary>
    public bool StrictRowOrder { get; private set; }

    private SqlQuery(
        SqlQueryId id,
        string queryText,
        bool strictColumnOrder,
        bool strictRowOrder) : base(id)
    {
        QueryText = queryText;
        StrictColumnOrder = strictColumnOrder;
        StrictRowOrder = strictRowOrder;
    }

    /// <summary>
    /// Создает новый эталонный запрос.
    /// </summary>
    /// <param name="id">Идентификатор (если null, генерируется новый).</param>
    /// <param name="queryText">Текст запроса.</param>
    /// <param name="strictColumnOrder">Требуется ли строгий порядок колонок.</param>
    /// <param name="strictRowOrder">Требуется ли строгий порядок строк.</param>
    /// <param name="creatorId">Идентификатор пользователя, создающего запись.</param>
    /// <returns>Экземпляр эталонного запроса.</returns>
    public static SqlQuery Create(
        SqlQueryId? id,
        string queryText,
        bool strictColumnOrder,
        bool strictRowOrder,
        IdentityUserId creatorId)
    {
        var query = new SqlQuery(
            id ?? SqlQueryId.New(),
            queryText,
            strictColumnOrder,
            strictRowOrder);

        query.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return query;
    }

    /// <summary>
    /// Обновляет параметры эталонного запроса.
    /// </summary>
    /// <param name="queryText">Новый текст запроса.</param>
    /// <param name="strictColumnOrder">Новое требование к порядку колонок.</param>
    /// <param name="strictRowOrder">Новое требование к порядку строк.</param>
    /// <param name="updaterId">Идентификатор пользователя, вносящего изменения.</param>
    public void Update(
        string queryText,
        bool strictColumnOrder,
        bool strictRowOrder,
        IdentityUserId updaterId)
    {
        QueryText = queryText;
        StrictColumnOrder = strictColumnOrder;
        StrictRowOrder = strictRowOrder;

        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
