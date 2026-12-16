using CafeFlow.Business.Patterns.Decorator.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.Decorator.Decorators
{
    public abstract class ProductDecorator : IProductComponent
    {
        protected readonly IProductComponent _component;

        protected ProductDecorator(IProductComponent component)
        {
            _component = component;
        }

        public virtual string GetDescription()
        {
            return _component.GetDescription();
        }

        public virtual decimal GetPrice()
        {
            return _component.GetPrice();
        }
    }
}
