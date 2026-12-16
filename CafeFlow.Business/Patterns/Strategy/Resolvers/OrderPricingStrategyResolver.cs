using CafeFlow.Business.Patterns.Strategy.Abstract;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.Strategy.Resolvers
{
    public class OrderPricingStrategyResolver
        : IOrderPricingStrategyResolver
    {
        private readonly IEnumerable<IOrderPricingStrategy> _strategies;

        public OrderPricingStrategyResolver(
            IEnumerable<IOrderPricingStrategy> strategies)
        {
            _strategies = strategies;
        }

        public IOrderPricingStrategy Resolve(OrderType orderType)
        {
            var strategy = _strategies.FirstOrDefault(
                x => x.OrderType == orderType);

            if (strategy == null)
            {
                throw new InvalidOperationException(
                    $"{orderType} için fiyatlandırma stratejisi bulunamadı.");
            }

            return strategy;
        }
    }
}