using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Enums
{
    public enum NotificationType
    {
        Kitchen = 1,
        Cashier = 2,
        Customer = 3
    }

    /* Bu enum Observer Pattern kapsamında kullanılacak.

Bir sipariş oluşturulduğunda üç farklı Observer sınıfımız ilgili bildirimleri oluşturabilecek. Gerçek SMS göndermek yerine bildirimleri veritabanına kaydederek çalışan bir simülasyon geliştireceğiz. */
}
