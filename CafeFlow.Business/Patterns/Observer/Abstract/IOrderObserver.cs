using CafeFlow.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.Observer.Abstract
{
    public interface IOrderObserver
    {
        Task UpdateAsync(Order order);
    }
}
