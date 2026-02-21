using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class LegalPersonConfiguration : IEntityTypeConfiguration<LegalPerson>
{
    public void Configure(EntityTypeBuilder<LegalPerson> builder)
    {
        builder.ToTable("LegalPersons").HasKey(lp => lp.Id);

        builder.Property(lp => lp.Id).HasColumnName("Id").IsRequired();
        builder.Property(lp => lp.CompanyName).HasColumnName("CompanyName").IsRequired();
        builder.Property(lp => lp.TaxNumber).HasColumnName("TaxNumber").IsRequired();
        builder.Property(lp => lp.Adress).HasColumnName("Adress").IsRequired();
        builder.Property(lp => lp.Email).HasColumnName("Email").IsRequired();
        builder.Property(lp => lp.Title).HasColumnName("Title").IsRequired();
        builder.Property(lp => lp.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(lp => lp.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(lp => lp.DeletedDate).HasColumnName("DeletedDate");

        builder.HasQueryFilter(lp => !lp.DeletedDate.HasValue);
    }
}