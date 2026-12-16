using CafeFlow.Business.Patterns.Strategy.Abstract;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.Strategy.Concrete
{
    public class PickupPricingStrategy : IOrderPricingStrategy
    {
        public OrderType OrderType => OrderType.Pickup;

        public decimal CalculateDeliveryFee(decimal subTotal)
        {
            if (subTotal < 0)
                throw new ArgumentOutOfRangeException(nameof(subTotal));

            return 0m;
        }
    }
}