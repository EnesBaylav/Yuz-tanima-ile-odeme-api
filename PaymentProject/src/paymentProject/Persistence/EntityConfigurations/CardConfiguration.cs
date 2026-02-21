using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.ToTable("Cards").HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("Id").IsRequired();
        builder.Property(c => c.AccountId).HasColumnName("AccountId").IsRequired();
        builder.Property(c => c.CardHolderName).HasColumnName("CardHolderName").IsRequired();
        builder.Property(c => c.BankName).HasColumnName("BankName").IsRequired();
        builder.Property(c => c.CardType).HasColumnName("CardType").IsRequired();
        builder.Property(c => c.CardNumber).HasColumnName("CardNumber").IsRequired();
        builder.Property(c => c.CardCVV).HasColumnName("CardCVV").IsRequired();
        builder.Property(c => c.ExpirationDate).HasColumnName("ExpirationDate").IsRequired();
        builder.Property(c => c.CardPassword).HasColumnName("CardPassword").IsRequired();
        builder.Property(c => c.IBAN).HasColumnName("IBAN").IsRequired();
        builder.Property(c => c.CreditLimit).HasColumnName("CreditLimit").IsRequired();
        builder.Property(c => c.DailyTransactionLimit).HasColumnName("DailyTransactionLimit").IsRequired();
        builder.Property(c => c.PaymentType).HasColumnName("PaymentType").IsRequired();
        builder.Property(c => c.BankBINNumber).HasColumnName("BankBINNumber").IsRequired();
        builder.Property(c => c.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(c => c.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(c => c.DeletedDate).HasColumnName("DeletedDate");

        builder.HasQueryFilter(c => !c.DeletedDate.HasValue);

        builder.HasOne(c => c.Account)
        .WithMany(a => a.Cards)
        .HasForeignKey(c => c.AccountId)
        .OnDelete(DeleteBehavior.Cascade);

    }
}