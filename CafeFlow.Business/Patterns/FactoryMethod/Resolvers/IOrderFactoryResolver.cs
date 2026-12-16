using CafeFlow.Business.Patterns.FactoryMethod.Abstract;
using CafeFlow.Business.Patterns.FactoryMethod.Context;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.FactoryMethod.Resolvers
{
    public interface IOrderFactoryResolver
    {
        IOrderFactory Resolve(OrderType orderType);
    }
}
