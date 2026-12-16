using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Enums
{
    public enum OrderType
    {
        Delivery = 1,  //Online adres teslimatı
        Pickup = 2, //gel-al siparişi
        DineIn = 3  //QR ile masadan sipariş
    }

    //Bu enum özellikle Strategy ve Factory Method desenlerinde kullanılacak.
    //Örneğin müşteri Delivery seçtiğinde teslimat ücretini hesaplayan Strategy sınıfımız devreye girecek.
}
