using CafeFlow.Business.Patterns.Decorator.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.Decorator.Decorators
{
    public class ExtraShotDecorator : ProductDecorator
    {
        private readonly string _optionName;
        private readonly decimal _additionalPrice;

        public ExtraShotDecorator(
            IProductComponent component,
            string optionName,
            decimal additionalPrice) : base(component)
        {
            _optionName = optionName;
            _additionalPrice = additionalPrice;
        }

        public override string GetDescription()
        {
            return $"{base.GetDescription()} + {_optionName}";
        }

        public override decimal GetPrice()
        {
            return base.GetPrice() + _additionalPrice;
        }
    }
}
