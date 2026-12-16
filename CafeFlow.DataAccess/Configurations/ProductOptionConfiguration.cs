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
    public class ProductOptionConfiguration
         : IEntityTypeConfiguration<ProductOption>
    {
        public void Configure(
            EntityTypeBuilder<ProductOption> builder)
        {
            builder.ToTable("ProductOptions", table =>
            {
                table.HasCheckConstraint(
                    "CK_ProductOptions_AdditionalPrice",
                    "[AdditionalPrice] >= 0");

                table.HasCheckConstraint(
                    "CK_ProductOptions_OptionType",
                    "[OptionType] IN (1, 2, 3, 4)");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.OptionType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.AdditionalPrice)
                .HasPrecision(18, 2);

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);

            builder.HasIndex(x => new
            {
                x.ProductId,
                x.OptionType,
                x.Name
            }).IsUnique();
            //Aynı ürüne, aynı ek malzeme türünde, aynı isimli seçenek iki defa eklenemesin istiyoruz.
        }
    }
}
