using CafeFlow.Entities.Abstract;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Concrete
{
    public class Notification : BaseEntity
    {
        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;

        public NotificationType NotificationType { get; set; } //Bildirimin hedefi: mutfak, kasa veya müşteri

        public string Title { get; set; } = null!;

        public string Message { get; set; } = null!;

        public bool IsRead { get; set; } = false;

        public DateTime? ReadAt { get; set; }
    }

    /*
     * 
     * 
     * Observer Pattern ile nasıl çalışacak?
Observer Pattern, bir nesnede gerçekleşen olaydan birden fazla nesnenin haberdar olmasını sağlayan davranışsal bir tasarım desenidir.

Bizim senaryomuzda yeni bir sipariş oluşturulduğunda mutfak, kasa ve müşteri bundan haberdar olacak.


    Observer kullanmanın avantajı nedir?
Observer kullanmasaydık OrderService içerisinde şöyle bir yapı oluşturabilirdik:
await CreateOrderAsync();

await NotifyKitchenAsync();

await NotifyCashierAsync();

await NotifyCustomerAsync();


Ancak ileride yeni bir bildirim türü eklemek istediğimizde sürekli OrderService sınıfını değiştirmemiz gerekebilirdi.

Observer Pattern ile servisimiz somut bildirim sınıflarına bağımlı olmayacak. Observer'lar DI üzerinden kaydedilecek ve sipariş başarıyla oluşturulduğunda bilgilendirilecek.

Bu yaklaşım SOLID prensiplerinden özellikle Open/Closed Principle (OCP) ve Single Responsibility Principle (SRP) ile uyumlu olacak.

Şimdilik gerçek SMS veya e-posta göndermeyeceğiz. Bildirimleri veritabanına kaydedeceğiz. Ayrıca bildirim işlemlerini sipariş transaction'ı başarıyla tamamlandıktan sonra tetikleyeceğiz. İleride bildirim hatalarının siparişin tekrar oluşturulmasına neden olmamasını da sağlayacağız.
    */
}
