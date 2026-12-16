using CafeFlow.Entities.Abstract;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Concrete
{
    public class Order : BaseEntity
    {
        public string OrderNumber { get; set; } = null!;

        public OrderType OrderType { get; set; }

        public OrderStatus OrderStatus { get; set; }
            = OrderStatus.Received;

        public DateTime OrderDate { get; set; }
            = DateTime.UtcNow;

        public decimal SubTotal { get; set; }

        public decimal DeliveryFee { get; set; } //teslimat ücreti

        public decimal TotalPrice { get; set; }

        public string? Note { get; set; }

        // Müşteri bilgileri
        public int? CustomerId { get; set; }

        public Customer? Customer { get; set; }

        // Online teslimat bilgileri
        public string? DeliveryAddress { get; set; }

        // Gel-Al bilgileri
        public DateTime? PickupTime { get; set; }

        // QR masa siparişi bilgileri
        public int? TableId { get; set; }

        public Table? Table { get; set; }

        public ICollection<OrderDetail> OrderDetails { get; set; }
            = new List<OrderDetail>();


        public ICollection<OrderStatusHistory> OrderStatusHistories
        { get; set; } = new List<OrderStatusHistory>();

        public ICollection<Notification> Notifications
        { get; set; } = new List<Notification>();
    }


    /*
     * Neden üç farklı Order entity oluşturmadık?
Şöyle bir yapı da oluşturabilirdik:
DeliveryOrder
PickupOrder
DineInOrder


Ancak bütün siparişlerin ortak özellikleri var:

Sipariş numarası, sipariş tarihi, sipariş durumu, fiyat, ürünler ve müşteri bilgileri.

Bu nedenle veritabanında tek bir Order entity kullanacağız. Factory Method deseninde ise farklı sipariş oluşturma sınıflarımız olacak.
Delivery

OrderCreator


Pickup

OrderCreator


DineIn

OrderCreator



Order Entity

Orders tablosu


Neden bazı alanlar nullable?
Örneğin online teslimat siparişinde TableId alanına ihtiyacımız yok. QR siparişinde ise DeliveryAddress alanına ihtiyacımız yok.

Örnek sipariş kayıtları:
Id	OrderType	CustomerId	TableId	DeliveryAddress
1	Delivery	5	NULL	Manisa, ...
2	Pickup	8	NULL	NULL
3	DineIn	NULL	3	NULL

Ancak nullable olması her durumda boş bırakılabileceği anlamına gelmiyor. Sipariş türüne göre zorunlulukları backend tarafında kontrol edeceğiz.
Fiyat alanları neden ayrı?
Property	Örnek
SubTotal	350 ₺
DeliveryFee	40 ₺
TotalPrice	390 ₺

Formülümüz:

TotalPrice = SubTotal + DeliveryFee

Teslimat ücretini hesaplama sorumluluğunu Strategy Pattern üstlenecek.
     */
}
