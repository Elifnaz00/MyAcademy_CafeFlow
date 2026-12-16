using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.DataAccess.Configurations
{
    public class OrderConfiguration
        : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders", table =>
            {
                table.HasCheckConstraint(
                    "CK_Orders_OrderType",
                    "[OrderType] IN (1, 2, 3)");

                table.HasCheckConstraint(
                    "CK_Orders_OrderStatus",
                    "[OrderStatus] IN (1, 2, 3, 4, 5)");

                table.HasCheckConstraint(
                    "CK_Orders_Prices",
                    "[SubTotal] >= 0 AND " +
                    "[DeliveryFee] >= 0 AND " +
                    "[TotalPrice] >= 0");

                table.HasCheckConstraint(
                    "CK_Orders_TotalPrice",
                    "[TotalPrice] = [SubTotal] + [DeliveryFee]");

                table.HasCheckConstraint(
                    "CK_Orders_DeliveryAddress",
                    "[OrderType] <> 1 OR " +
                    "([DeliveryAddress] IS NOT NULL AND " +
                    "LEN(LTRIM(RTRIM([DeliveryAddress]))) > 0)");

                table.HasCheckConstraint(
                    "CK_Orders_Table",
                    "([OrderType] = 3 AND [TableId] IS NOT NULL) OR " +
                    "([OrderType] <> 3 AND [TableId] IS NULL)");

                table.HasCheckConstraint(
                    "CK_Orders_DeliveryFee",
                    "[OrderType] = 1 OR [DeliveryFee] = 0");

                table.HasCheckConstraint(
                    "CK_Orders_Customer",
                    "[OrderType] = 3 OR [CustomerId] IS NOT NULL");

                table.HasCheckConstraint(
                    "CK_Orders_PickupTime",
                    "[OrderType] = 2 OR [PickupTime] IS NULL");

                table.HasCheckConstraint(
                    "CK_Orders_AddressUsage",
                    "[OrderType] = 1 OR [DeliveryAddress] IS NULL");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.OrderNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.OrderType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.OrderStatus)
    .HasConversion<int>()
    .HasDefaultValue(OrderStatus.Received)
    .HasSentinel(OrderStatus.Received);

            builder.Property(x => x.SubTotal)
                .HasPrecision(18, 2);

            builder.Property(x => x.DeliveryFee)
                .HasPrecision(18, 2);

            builder.Property(x => x.TotalPrice)
                .HasPrecision(18, 2);

            builder.Property(x => x.DeliveryAddress)
                .HasMaxLength(1000);

            builder.Property(x => x.Note)
                .HasMaxLength(500);

            builder.HasIndex(x => x.OrderNumber)
                .IsUnique();

            builder.HasIndex(x => x.OrderDate);

            builder.HasIndex(x => new
            {
                x.OrderStatus,
                x.OrderDate
            });

            builder.HasMany(x => x.OrderDetails)
                .WithOne(x => x.Order)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.OrderStatusHistories)
                .WithOne(x => x.Order)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Notifications)
                .WithOne(x => x.Order)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
