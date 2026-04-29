using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlTraining.Domain;

namespace SqlTraining.Data.SqlTreining.Configs;

internal sealed class TypeMappingConfig : IEntityTypeConfiguration<TypeMapping>
{
    public void Configure(EntityTypeBuilder<TypeMapping> builder)
    {
        builder.ToTable("Type_Mapping");
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.AbstractType).WithMany(a => a.TypeMappings).HasForeignKey(x => x.AbstractTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PhysicalType).WithMany().HasForeignKey(x => x.PhysicalTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Dbms).WithMany(d => d.TypeMappings).HasForeignKey(x => x.DbmsId).OnDelete(DeleteBehavior.Restrict);
    }
}
