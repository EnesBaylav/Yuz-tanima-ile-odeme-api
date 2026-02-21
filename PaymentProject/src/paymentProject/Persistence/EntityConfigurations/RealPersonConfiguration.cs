using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class RealPersonConfiguration : IEntityTypeConfiguration<RealPerson>
{
    public void Configure(EntityTypeBuilder<RealPerson> builder)
    {
        builder.ToTable("RealPersons").HasKey(rp => rp.Id);

        builder.Property(rp => rp.Id).HasColumnName("Id").IsRequired();
        builder.Property(rp => rp.FirstName).HasColumnName("FirstName").IsRequired();
        builder.Property(rp => rp.LastName).HasColumnName("LastName").IsRequired();
        builder.Property(rp => rp.IdentityNumber).HasColumnName("IdentityNumber").IsRequired();
        builder.Property(rp => rp.PhoneNumber).HasColumnName("PhoneNumber").IsRequired();
        builder.Property(rp => rp.Adress).HasColumnName("Adress").IsRequired();
        builder.Property(rp => rp.Email).HasColumnName("Email").IsRequired();
        builder.Property(rp => rp.BirthDate).HasColumnName("BirthDate").IsRequired();
        builder.Property(rp => rp.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(rp => rp.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(rp => rp.DeletedDate).HasColumnName("DeletedDate");

        builder.HasQueryFilter(rp => !rp.DeletedDate.HasValue);
    }
}