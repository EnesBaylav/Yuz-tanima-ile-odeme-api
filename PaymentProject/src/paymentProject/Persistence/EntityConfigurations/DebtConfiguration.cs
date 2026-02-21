using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class DebtConfiguration : IEntityTypeConfiguration<Debt>
{
    public void Configure(EntityTypeBuilder<Debt> builder)
    {
        builder.ToTable("Debts").HasKey(d => d.Id);

        builder.Property(d => d.Id).HasColumnName("Id").IsRequired();
        builder.Property(d => d.CardId).HasColumnName("CardId").IsRequired();
        builder.Property(d => d.CreditDebt).HasColumnName("CreditDebt").IsRequired();
        builder.Property(d => d.InterestRate).HasColumnName("InterestRate").IsRequired();
        builder.Property(d => d.StatementDate).HasColumnName("StatementDate").IsRequired();
        builder.Property(d => d.LastPaymentTime).HasColumnName("LastPaymentTime").IsRequired();
        builder.Property(d => d.DelayInterest).HasColumnName("DelayInterest").IsRequired();
        builder.Property(d => d.MinimumAmount).HasColumnName("MinimumAmount").IsRequired();
        builder.Property(d => d.IsLastPayment).HasColumnName("IsLastPayment").IsRequired();
        builder.Property(d => d.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(d => d.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(d => d.DeletedDate).HasColumnName("DeletedDate");

        builder.HasQueryFilter(d => !d.DeletedDate.HasValue);

        builder.HasOne(c => c.Card)
        .WithMany(a => a.Debts)
        .HasForeignKey(c => c.CardId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}