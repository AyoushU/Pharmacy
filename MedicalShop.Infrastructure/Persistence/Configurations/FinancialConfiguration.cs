using MedicalShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalShop.Infrastructure.Persistence.Configurations
{
    public class FinancialConfiguration : IEntityTypeConfiguration<FinancialYear>
    {
        public void Configure(EntityTypeBuilder<FinancialYear> builder)
        {
            builder.ToTable("FinancialYear");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.StartDate)
                .IsRequired();
            builder.Property(x => x.EndDate)
               .IsRequired();
            builder.Property(x => x.IsActive)
                .IsRequired();
            builder.Property(x => x.IsClose)
                .IsRequired();
            builder.HasIndex(x=> x.Name)
                .IsUnique();
            builder.HasIndex(x => x.IsActive)
                  .IsUnique()
                  .HasFilter("[IsActive]= 1");  // current year only allow
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(

               "CK_FinancialYear_DateRange",
                    "[EndDate]> [StartDate]");
                t.HasCheckConstraint(

            "CK_FinancialYear_ActivateNotClose",
                 "[IsActive]= 0 OR [IsClose]= 0");
            });
            }
    }
}
