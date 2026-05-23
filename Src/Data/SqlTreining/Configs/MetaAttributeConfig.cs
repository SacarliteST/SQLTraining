using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlTraining.Domain;

namespace SqlTraining.Data.SqlTreining.Configs;

internal sealed class MetaAttributeConfig : IEntityTypeConfiguration<MetaAttribute>
{
    public void Configure(EntityTypeBuilder<MetaAttribute> builder)
    {
        builder.ToTable("Meta_Attribute");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.AttributeName).IsRequired().HasMaxLength(128);
        builder.HasOne(x => x.MetaTable).WithMany(t => t.Attributes).HasForeignKey(x => x.MetaTableId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.PhysicalTypeId).WithMany().HasForeignKey(x => x.PhysicalTypeId).OnDelete(DeleteBehavior.Restrict);
    }
}
