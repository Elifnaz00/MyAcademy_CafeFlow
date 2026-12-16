using CafeFlow.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.DataAccess.Configurations
{
    public class ProductSizeConfiguration
        : IEntityTypeConfiguration<ProductSize>
    {
        public void Configure(
            EntityTypeBuilder<ProductSize> builder)
        {
            builder.ToTable("ProductSizes", table =>
            {
                table.HasCheckConstraint(
                    "CK_ProductSizes_AdditionalPrice",
                    "[AdditionalPrice] >= 0");

                table.HasCheckConstraint(
                    "CK_ProductSizes_SizeType",
                    "[SizeType] IN (1, 2, 3, 4)");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.SizeType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.AdditionalPrice)
                .HasPrecision(18, 2);

            builder.Property(x => x.IsDefault)
                .HasDefaultValue(false);

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);

            builder.HasIndex(x => new
            {
                x.ProductId,
                x.SizeType
            }).IsUnique();  //Aynı ürüne iki tane Medium boyut tanımlanmasını engelliyoruz.

            builder.HasIndex(x => x.ProductId)
                .IsUnique()
                .HasFilter(
                    "[IsDefault] = 1 AND [IsActive] = 1");
        }
    }
}
