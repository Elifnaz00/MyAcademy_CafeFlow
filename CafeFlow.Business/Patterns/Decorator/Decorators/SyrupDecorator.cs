using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CafeFlow.Business.Patterns.Decorator.Abstract;


namespace CafeFlow.Business.Patterns.Decorator.Decorators
{
   
        public class SyrupDecorator : ProductDecorator
        {
            private readonly string _optionName;
            private readonly decimal _additionalPrice;

            public SyrupDecorator(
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

