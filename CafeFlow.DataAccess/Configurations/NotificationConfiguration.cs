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
    public class NotificationConfiguration
       : IEntityTypeConfiguration<Notification>
    {
        public void Configure(
            EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("Notifications", table =>
            {
                table.HasCheckConstraint(
                    "CK_Notifications_NotificationType",
                    "[NotificationType] IN (1, 2, 3)");

                table.HasCheckConstraint(
                    "CK_Notifications_ReadStatus",
                    "([IsRead] = 0 AND [ReadAt] IS NULL) OR " +
                    "([IsRead] = 1 AND [ReadAt] IS NOT NULL)");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.NotificationType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Message)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(x => x.IsRead)
                .HasDefaultValue(false);

            builder.HasIndex(x => new
            {
                x.NotificationType,
                x.IsRead,
                x.CreatedAt
            });
        }
    }
}
