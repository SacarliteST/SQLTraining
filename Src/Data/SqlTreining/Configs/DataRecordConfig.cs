using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.Template;

internal sealed class DataRecordConfig : IEntityTypeConfiguration<DataRecord>
{
    public void Configure(EntityTypeBuilder<DataRecord> builder)
    {
        builder.ToTable("Data_Record");
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.MetaTable).WithMany(m => m.DataRecords).HasForeignKey(x => x.MetaTableId).OnDelete(DeleteBehavior.Cascade);
    }
}
