using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.Template;

internal sealed class MetaTableConfig : IEntityTypeConfiguration<MetaTable>
{
    public void Configure(EntityTypeBuilder<MetaTable> builder)
    {
        builder.ToTable("Meta_Table");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TableName).IsRequired().HasMaxLength(128);
        builder.HasOne(x => x.TargetDb).WithMany(t => t.MetaTables).HasForeignKey(x => x.TargetDbId).OnDelete(DeleteBehavior.Cascade);
    }
}
