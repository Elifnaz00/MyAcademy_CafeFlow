using CafeFlow.Business.Patterns.Observer.Abstract;
using CafeFlow.DataAccess.UnitOfWork;
using CafeFlow.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.Observer.Concrate
{
    public class OrderSubject : IOrderSubject
    {
        private readonly IEnumerable<IOrderObserver> _observers;
        private readonly IUnitOfWork _unitOfWork;

        public OrderSubject(
            IEnumerable<IOrderObserver> observers,
            IUnitOfWork unitOfWork)
        {
            _observers = observers;
            _unitOfWork = unitOfWork;
        }

        public async Task NotifyAsync(Order order)
        {
            foreach (var observer in _observers)
            {
                await observer.UpdateAsync(order);
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
