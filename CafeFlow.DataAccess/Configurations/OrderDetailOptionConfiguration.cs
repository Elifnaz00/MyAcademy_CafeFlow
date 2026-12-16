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
  
        public class OrderDetailOptionConfiguration
       : IEntityTypeConfiguration<OrderDetailOption>
        {
            public void Configure(
                EntityTypeBuilder<OrderDetailOption> builder)
            {
                builder.ToTable("OrderDetailOptions", table =>
                {
                    table.HasCheckConstraint(
                        "CK_OrderDetailOptions_AdditionalPrice",
                        "[AdditionalPrice] >= 0");

                    table.HasCheckConstraint(
                        "CK_OrderDetailOptions_OptionType",
                        "[OptionType] IN (1, 2, 3, 4)");
                });

                builder.HasKey(x => x.Id);

                builder.Property(x => x.OptionName)
                    .IsRequired()
                    .HasMaxLength(100);

                builder.Property(x => x.OptionType)
                    .HasConversion<int>()
                    .IsRequired();

                builder.Property(x => x.AdditionalPrice)
                    .HasPrecision(18, 2);

                builder.HasOne(x => x.ProductOption)
                    .WithMany()
                    .HasForeignKey(x => x.ProductOptionId)
                    .OnDelete(DeleteBehavior.Restrict);

                builder.HasIndex(x => new
                {
                    x.OrderDetailId,
                    x.ProductOptionId
                }).IsUnique();
            }
        }
    }

