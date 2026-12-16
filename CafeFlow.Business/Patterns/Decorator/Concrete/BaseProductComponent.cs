using CafeFlow.Business.Patterns.Decorator.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.Decorator.Concrete
{
    public class BaseProductComponent : IProductComponent
    {
        private readonly string _productName;
        private readonly decimal _basePrice;

        public BaseProductComponent(
            string productName,
            decimal basePrice)
        {
            _productName = productName;
            _basePrice = basePrice;
        }

        public string GetDescription()
        {
            return _productName;
        }

        public decimal GetPrice()
        {
            return _basePrice;
        }
    }
}
