using CafeFlow.Business.Patterns.Strategy.Abstract;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.Strategy.Concrete
{
    public class DeliveryPricingStrategy : IOrderPricingStrategy
    {
        public OrderType OrderType => OrderType.Delivery;

        public decimal CalculateDeliveryFee(decimal subTotal)
        {
            if (subTotal < 0)
                throw new ArgumentOutOfRangeException(nameof(subTotal));

            if (subTotal == 0 || subTotal >= 500m)
                return 0m;

            return 40m;
        }
    }
}