using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlTraining.Domain;

namespace SqlTraining.Data.SqlTreining.Configs;

internal sealed class ReferenceQueryConfig : IEntityTypeConfiguration<SqlQuery>
{
    public void Configure(EntityTypeBuilder<SqlQuery> builder)
    {
        builder.ToTable("Reference_Query");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.QueryText).IsRequired().HasColumnType("text");
    }
}
