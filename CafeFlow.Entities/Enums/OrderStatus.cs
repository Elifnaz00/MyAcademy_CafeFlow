using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Entities.Enums
{
    public enum OrderStatus
    {
        Received = 1, //alındı
        Preparing = 2, //hazırlanıyor
        Ready = 3, //hazır
        Delivered = 4, //teslim edildi
        Cancelled = 5 //iptal edildi
    }





    //Bu enum State Pattern için temel oluşturacak.

    /*
     Alınan sipariş hazırlanmaya başlanabilir.



Hazırlanan sipariş hazır durumuna getirilebilir.



Alınan veya hazırlanan sipariş iptal edilebilir.



Teslim edilmiş veya iptal edilmiş siparişin durumu tekrar değiştirilemez.

    Bu kuralları ileride büyük bir switch-case bloğuyla değil, State Pattern sınıflarıyla yöneteceğiz.
     
     
     */
}
