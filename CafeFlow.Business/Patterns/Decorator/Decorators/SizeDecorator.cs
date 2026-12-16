using CafeFlow.Business.Patterns.Decorator.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.Decorator.Decorators
{
    public class SizeDecorator : ProductDecorator
    {
        private readonly string _sizeName;
        private readonly decimal _additionalPrice;

        public SizeDecorator(
            IProductComponent component,
            string sizeName,
            decimal additionalPrice) : base(component)
        {
            _sizeName = sizeName;
            _additionalPrice = additionalPrice;
        }

        public override string GetDescription()
        {
            return $"{base.GetDescription()} - {_sizeName}";
        }

        public override decimal GetPrice()
        {
            return base.GetPrice() + _additionalPrice;
        }
    }
}
