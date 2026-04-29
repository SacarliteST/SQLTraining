using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlTraining.Domain;

namespace SqlTraining.Data.SqlTreining.Configs;

internal sealed class CellValueConfig : IEntityTypeConfiguration<CellValue>
{
    public void Configure(EntityTypeBuilder<CellValue> builder)
    {
        builder.ToTable("Cell_Value");
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.DataRecord).WithMany(d => d.CellValues).HasForeignKey(x => x.DataRecordId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.MetaAttribute).WithMany(m => m.CellValues).HasForeignKey(x => x.MetaAttributeId).OnDelete(DeleteBehavior.Restrict);
    }
}
