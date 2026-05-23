using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlTraining.Domain;

namespace SqlTraining.Data.SqlTreining.Configs;

internal sealed class PhysicalTypeConfig : IEntityTypeConfiguration<PhysicalType>
{
    public void Configure(EntityTypeBuilder<PhysicalType> builder)
    {
        builder.ToTable("Physical_Type");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TypeName).IsRequired().HasMaxLength(64);
        builder.HasOne(x => x.Dbms).WithMany(d => d.PhysicalTypes).HasForeignKey(x => x.DbmsId).OnDelete(DeleteBehavior.Cascade);
    }
}
