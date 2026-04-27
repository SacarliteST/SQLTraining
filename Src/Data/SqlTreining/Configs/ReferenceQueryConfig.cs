using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.Template;

internal sealed class ReferenceQueryConfig : IEntityTypeConfiguration<ReferenceQuery>
{
    public void Configure(EntityTypeBuilder<ReferenceQuery> builder)
    {
        builder.ToTable("Reference_Query");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.QueryText).IsRequired().HasColumnType("text");
    }
}
