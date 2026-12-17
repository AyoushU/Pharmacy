using MedicalShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace MedicalShop.Infrastructure.Persistence.Configurations
{
    public class ProductUnitConfiguration : IEntityTypeConfiguration<ProductUnit>
    {
        public void Configure(EntityTypeBuilder<ProductUnit> builder)
        {
            builder.HasKey(x => x.UnitId);

            builder.Property(x => x.UnitName)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(x => x.UnitName)
                .IsUnique();
        }
    }
}
