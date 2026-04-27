namespace SqlPenitrator.Domain;

public sealed class TypeMapping
{
    public Guid Id { get; private set; }
    public Guid AbstractTypeId { get; private set; }
    public Guid PhysicalTypeId { get; private set; }
    public Guid DbmsId { get; private set; }
    public bool IsDefault { get; private set; }

    public AbstractType AbstractType { get; private set; } = null!;
    public PhysicalType PhysicalType { get; private set; } = null!;
    public DbmsDictionary Dbms { get; private set; } = null!;

    private TypeMapping(Guid? id, Guid abstractTypeId, Guid physicalTypeId, Guid dbmsId, bool isDefault)
    {
        Id = id ?? Guid.NewGuid();
        AbstractTypeId = abstractTypeId;
        PhysicalTypeId = physicalTypeId;
        DbmsId = dbmsId;
        IsDefault = isDefault;
    }

    public static TypeMapping Create(Guid? id, Guid abstractTypeId, Guid physicalTypeId, Guid dbmsId, bool isDefault)
        => new(id, abstractTypeId, physicalTypeId, dbmsId, isDefault);

    public void Update(bool isDefault)
    {
        IsDefault = isDefault;
    }
}
