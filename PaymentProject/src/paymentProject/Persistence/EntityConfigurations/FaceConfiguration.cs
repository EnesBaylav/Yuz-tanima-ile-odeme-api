using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class FaceConfiguration : IEntityTypeConfiguration<Face>
{
    public void Configure(EntityTypeBuilder<Face> builder)
    {
        builder.ToTable("Faces").HasKey(f => f.Id);

        builder.Property(f => f.Id).HasColumnName("Id").IsRequired();
        builder.Property(f => f.FaceEncoding).HasColumnName("FaceEncoding").IsRequired();
        builder.Property(f => f.FaceImage).HasColumnName("FaceImage").IsRequired();
        builder.Property(f => f.RealPersonId).HasColumnName("RealPersonId").IsRequired();
        builder.Property(f => f.CardId).HasColumnName("CardId").IsRequired();
        builder.Property(f => f.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(f => f.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(f => f.DeletedDate).HasColumnName("DeletedDate");

        builder.HasQueryFilter(f => !f.DeletedDate.HasValue);

        builder.HasOne(c => c.Card)
        .WithMany(a => a.Faces)
        .HasForeignKey(c => c.CardId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.RealPerson)
        .WithMany(a => a.Faces)
        .HasForeignKey(c => c.RealPersonId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}