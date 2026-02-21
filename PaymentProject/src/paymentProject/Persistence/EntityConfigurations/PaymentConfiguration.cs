using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments").HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("Id").IsRequired();
        builder.Property(p => p.SenderId).HasColumnName("SenderId").IsRequired();
        builder.Property(p => p.RecipientId).HasColumnName("RecipientId").IsRequired();
        builder.Property(p => p.SenderAccount).HasColumnName("SenderAccount").IsRequired();
        builder.Property(p => p.RecipientAccount).HasColumnName("RecipientAccount").IsRequired();
        builder.Property(p => p.PaymentTime).HasColumnName("PaymentTime").IsRequired();
        builder.Property(p => p.PaymentTotal).HasColumnName("PaymentTotal").IsRequired();
        builder.Property(p => p.Currency).HasColumnName("Currency").IsRequired();
        builder.Property(p => p.PaymentStatus).HasColumnName("PaymentStatus").IsRequired();
        builder.Property(p => p.Explanation).HasColumnName("Explanation").IsRequired();
        builder.Property(p => p.PaymentType).HasColumnName("PaymentType").IsRequired();
        builder.Property(p => p.Password).HasColumnName("Password").IsRequired();
        builder.Property(p => p.CardNumber).HasColumnName("CardNumber").IsRequired();
        builder.Property(p => p.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(p => p.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(p => p.DeletedDate).HasColumnName("DeletedDate");

        builder.HasQueryFilter(p => !p.DeletedDate.HasValue);
    }
}