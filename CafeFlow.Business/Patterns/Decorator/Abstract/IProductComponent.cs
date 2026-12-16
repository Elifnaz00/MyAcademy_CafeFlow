using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.Decorator.Abstract
{
    public interface IProductComponent
    {
        string GetDescription();

        decimal GetPrice();
    }
}
