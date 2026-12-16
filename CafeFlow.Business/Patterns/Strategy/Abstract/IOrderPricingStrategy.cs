using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.Strategy.Abstract
{
    public interface IOrderPricingStrategy
    {
        OrderType OrderType { get; }

        decimal CalculateDeliveryFee(decimal subTotal); //teslimat ücretini hesapla
    }
}
