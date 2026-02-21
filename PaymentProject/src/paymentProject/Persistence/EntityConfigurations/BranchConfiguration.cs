using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches").HasKey(b => b.Id);

        builder.Property(b => b.Id).HasColumnName("Id").IsRequired();
        builder.Property(b => b.BankId).HasColumnName("BankId").IsRequired();
        builder.Property(b => b.BranchName).HasColumnName("BranchName").IsRequired();
        builder.Property(b => b.BranchAdress).HasColumnName("BranchAdress").IsRequired();
        builder.Property(b => b.BranchNumber).HasColumnName("BranchNumber").IsRequired();
        builder.Property(b => b.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(b => b.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(b => b.DeletedDate).HasColumnName("DeletedDate");

        builder.HasQueryFilter(b => !b.DeletedDate.HasValue);

        builder.HasOne(b => b.Bank)
        .WithMany(c => c.Branches)
        .HasForeignKey(b => b.BankId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}