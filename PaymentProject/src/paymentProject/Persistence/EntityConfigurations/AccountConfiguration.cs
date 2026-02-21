using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts").HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("Id").IsRequired();
        builder.Property(a => a.RealPersonId).HasColumnName("RealPersonId");
        builder.Property(a => a.LegalPersonId).HasColumnName("LegalPersonId");
        builder.Property(a => a.BranchId).HasColumnName("BranchId").IsRequired();
        builder.Property(a => a.AccountNumber).HasColumnName("AccountNumber").IsRequired();
        builder.Property(a => a.IBAN).HasColumnName("IBAN").IsRequired();
        builder.Property(a => a.Currency).HasColumnName("Currency").IsRequired();
        builder.Property(a => a.AccountAmount).HasColumnName("AccountAmount").IsRequired();
        builder.Property(a => a.Country).HasColumnName("Country").IsRequired();
        builder.Property(a => a.AccountOpenDate).HasColumnName("AccountOpenDate").IsRequired();
        builder.Property(a => a.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(a => a.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(a => a.DeletedDate).HasColumnName("DeletedDate");

        builder.HasQueryFilter(a => !a.DeletedDate.HasValue);

        builder.HasOne(a => a.RealPerson)
        .WithMany(c => c.Accounts)
        .HasForeignKey(a => a.RealPersonId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.LegalPerson)
        .WithMany(c => c.Accounts)
        .HasForeignKey(a => a.LegalPersonId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Branch)
        .WithMany(c => c.Accounts)
        .HasForeignKey(a => a.BranchId)
        .OnDelete(DeleteBehavior.Cascade);

    }
}