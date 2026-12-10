using MedicalShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalShop.Infrastructure.Persistence.Configurations
{
    public class ProfileConfiguration : IEntityTypeConfiguration<Profile>
    {
        public void Configure(
           EntityTypeBuilder<Profile> builder)
        {
            builder.ToTable("Profile");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CompanyName)
                .HasMaxLength(100)
                .IsRequired();
            builder.Property(x=> x.GSTIN)
                  .HasMaxLength(20)
                  .IsRequired();
            builder.Property(x=> x.Address)
                .HasMaxLength(100)
                .IsRequired();
            builder.Property(x => x.State)
                .HasMaxLength(50);
            builder.Property(x => x.StateCode)
                .HasMaxLength(2);
            builder.Property(x => x.City)
                   .HasMaxLength(50);
            builder.Property(x => x.Pincode)
                  .HasMaxLength(20);


        }

    }
}
