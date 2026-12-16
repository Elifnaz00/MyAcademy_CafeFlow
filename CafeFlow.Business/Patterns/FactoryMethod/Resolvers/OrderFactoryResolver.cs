using CafeFlow.Business.Patterns.FactoryMethod.Abstract;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.FactoryMethod.Resolvers
{
    public class OrderFactoryResolver : IOrderFactoryResolver
    {
        private readonly IEnumerable<IOrderFactory> _factories;

        public OrderFactoryResolver(
            IEnumerable<IOrderFactory> factories)
        {
            _factories = factories;
        }

        public IOrderFactory Resolve(OrderType orderType)
        {
            var factory = _factories
                .FirstOrDefault(x => x.OrderType == orderType);

            if (factory == null)
            {
                throw new InvalidOperationException(
                    $"{orderType} sipariş türü için Factory bulunamadı.");
            }

            return factory;
        }
    }
}
