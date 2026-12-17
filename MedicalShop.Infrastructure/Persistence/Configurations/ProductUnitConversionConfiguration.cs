using MedicalShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedicalShop.Infrastructure.Persistence.Configurations
{
    public class ProductUnitConversionConfiguration : IEntityTypeConfiguration<ProductUnitConversion>
    {
        public void Configure(EntityTypeBuilder<ProductUnitConversion> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ConversionFactor)
                .HasPrecision(18, 4)
                .IsRequired();

            // Same product + same unit duplicate nahi hona chahiye
            builder.HasIndex(x => new { x.ProductId, x.UnitId })
                .IsUnique();

            builder.HasOne(x => x.Product)
                   .WithMany(x => x.UnitConversions)
                   .HasForeignKey(x => x.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Unit)
                  .WithMany()
                  .HasForeignKey(x => x.UnitId)
                  .OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.PackFormat)
                   .IsRequired()
                   .HasMaxLength(30);
        }
    }
}
