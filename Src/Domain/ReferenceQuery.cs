namespace SqlPenitrator.Domain;

public sealed class ReferenceQuery
{
    public Guid Id { get; private set; }
    public string QueryText { get; private set; } = string.Empty;
    public bool StrictColumnOrder { get; private set; }
    public bool StrictRowOrder { get; private set; }

    private ReferenceQuery(Guid? id, string queryText, bool strictColumnOrder, bool strictRowOrder)
    {
        Id = id ?? Guid.NewGuid();
        QueryText = queryText;
        StrictColumnOrder = strictColumnOrder;
        StrictRowOrder = strictRowOrder;
    }

    public static ReferenceQuery Create(Guid? id, string queryText, bool strictColumnOrder, bool strictRowOrder)
        => new(id, queryText, strictColumnOrder, strictRowOrder);

    public void Update(string queryText, bool strictColumnOrder, bool strictRowOrder)
    {
        QueryText = queryText;
        StrictColumnOrder = strictColumnOrder;
        StrictRowOrder = strictRowOrder;
    }
}
