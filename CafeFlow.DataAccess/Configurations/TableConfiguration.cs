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
    public class TableConfiguration
         : IEntityTypeConfiguration<Table>
    {
        public void Configure(
            EntityTypeBuilder<Table> builder)
        {
            builder.ToTable("Tables", table =>
            {
                table.HasCheckConstraint(
                    "CK_Tables_TableNumber",
                    "[TableNumber] > 0");

                table.HasCheckConstraint(
                    "CK_Tables_Capacity",
                    "[Capacity] > 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.QrCode)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);

            builder.HasIndex(x => x.TableNumber)
                .IsUnique();

            builder.HasIndex(x => x.QrCode)
                .IsUnique();

            builder.HasMany(x => x.Orders)
                .WithOne(x => x.Table)
                .HasForeignKey(x => x.TableId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        /*
         * Kural	Kullanılan yöntem
Masa numarası benzersiz olmalı	Unique Index
QR kod benzersiz olmalı	Unique Index
Masa kapasitesi pozitif olmalı	Check Constraint
Masa numarası pozitif olmalı	Check Constraint
Sipariş geçmişi olan masa silinememeli	DeleteBehavior.Restrict



        QrCode alanında index bulunduğu için SQL Server uygun gördüğünde Index Seek kullanarak ilgili masa kaydına erişebilir.

Yani bu index hem veri bütünlüğü hem de sorgu performansı açısından faydalı.
        */
    }
}
