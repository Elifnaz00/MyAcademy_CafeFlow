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
    public class OrderStatusHistoryConfiguration
         : IEntityTypeConfiguration<OrderStatusHistory>
    {
        public void Configure(
            EntityTypeBuilder<OrderStatusHistory> builder)
        {
            builder.ToTable("OrderStatusHistories", table =>
            {
                table.HasCheckConstraint(
                    "CK_OrderStatusHistories_OldStatus",
                    "[OldStatus] IS NULL OR " +
                    "[OldStatus] IN (1, 2, 3, 4, 5)");

                table.HasCheckConstraint(
                    "CK_OrderStatusHistories_NewStatus",
                    "[NewStatus] IN (1, 2, 3, 4, 5)");

                table.HasCheckConstraint(
                    "CK_OrderStatusHistories_StatusChange",
                    "[OldStatus] IS NULL OR " +
                    "[OldStatus] <> [NewStatus]");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.NewStatus)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.HasOne(x => x.ChangedByUser)
                .WithMany()
                .HasForeignKey(x => x.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.OrderId,
                x.CreatedAt
            });
        }
    }
}
