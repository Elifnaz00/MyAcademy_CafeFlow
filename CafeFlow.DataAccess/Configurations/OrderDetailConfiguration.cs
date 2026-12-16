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
    public class OrderDetailConfiguration
        : IEntityTypeConfiguration<OrderDetail>
    {
        public void Configure(
            EntityTypeBuilder<OrderDetail> builder)
        {
            builder.ToTable("OrderDetails", table =>
            {
                table.HasCheckConstraint(
                    "CK_OrderDetails_Quantity",
                    "[Quantity] > 0");

                table.HasCheckConstraint(
                    "CK_OrderDetails_SizeType",
                    "[SizeType] IN (1, 2, 3, 4)");

                table.HasCheckConstraint(
                    "CK_OrderDetails_Prices",
                    "[BasePrice] >= 0 AND " +
                    "[SizeAdditionalPrice] >= 0 AND " +
                    "[OptionsTotalPrice] >= 0 AND " +
                    "[UnitPrice] >= 0 AND " +
                    "[LineTotal] >= 0");

                table.HasCheckConstraint(
                    "CK_OrderDetails_UnitPrice",
                    "[UnitPrice] = [BasePrice] + " +
                    "[SizeAdditionalPrice] + [OptionsTotalPrice]");

                table.HasCheckConstraint(
                    "CK_OrderDetails_LineTotal",
                    "[LineTotal] = [UnitPrice] * [Quantity]");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ProductName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.SizeType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.BasePrice)
                .HasPrecision(18, 2);

            builder.Property(x => x.SizeAdditionalPrice)
                .HasPrecision(18, 2);

            builder.Property(x => x.OptionsTotalPrice)
                .HasPrecision(18, 2);

            builder.Property(x => x.UnitPrice)
                .HasPrecision(18, 2);

            builder.Property(x => x.LineTotal)
                .HasPrecision(18, 2);

            builder.Property(x => x.Note)
                .HasMaxLength(500);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ProductSize)
                .WithMany()
                .HasForeignKey(x => x.ProductSizeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.OrderDetailOptions)
                .WithOne(x => x.OrderDetail)
                .HasForeignKey(x => x.OrderDetailId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
